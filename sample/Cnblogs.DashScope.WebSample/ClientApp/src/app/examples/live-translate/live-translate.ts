import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnDestroy,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { StreamEvent, newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { MicCapture, PcmStreamPlayer, startMicCapture } from '../../shared/media/mic-capture';
import { strings } from './i18n';
import { csharpSnippet } from './code';

type TranslateStatus = 'idle' | 'starting' | 'running' | 'stopped' | 'error';

interface TranscriptTurn {
  role: 'source' | 'translation';
  text: string;
}

const MODELS = ['qwen3.8-livetranslate-flash-realtime', 'qwen3.5-livetranslate-flash-realtime'];
// The source language of the input audio, auto = let the server detect it.
const SOURCE_LANGUAGES = ['auto', 'zh', 'en'];
const TARGET_LANGUAGES = ['en', 'zh', 'ja', 'ko', 'de', 'fr', 'es', 'ru', 'pt', 'th'];
// The reply arrives in audio chunks, the indicator outlives a chunk by this long.
const ANSWERING_HOLD_MS = 800;

/** Realtime speech translation over the qwen-livetranslate realtime websocket. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-live-translate',
  templateUrl: './live-translate.html',
  styleUrl: './live-translate.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LiveTranslate implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;
  protected readonly sourceLanguages = SOURCE_LANGUAGES;
  protected readonly targetLanguages = TARGET_LANGUAGES;

  protected readonly model = signal(MODELS[0]);
  protected readonly sourceLanguage = signal(SOURCE_LANGUAGES[0]);
  protected readonly targetLanguage = signal(TARGET_LANGUAGES[0]);
  protected readonly hotwords = signal('');

  protected readonly status = signal<TranslateStatus>('idle');
  // the server VAD detected the speech of the user
  protected readonly listening = signal(false);
  // the audio of the translation is arriving
  protected readonly answering = signal(false);
  protected readonly turns = signal<TranscriptTurn[]>([]);
  protected readonly sourceDraft = signal('');
  protected readonly translationDraft = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.status() === 'running' || this.status() === 'starting',
  );
  protected readonly hasConversation = computed(
    () =>
      this.turns().length > 0 ||
      this.translationDraft().length > 0 ||
      this.sourceDraft().length > 0,
  );
  protected readonly callStateClass = computed(() => {
    if (this.listening()) {
      return 'animate-pulse bg-emerald-500';
    }
    return this.answering() ? 'animate-pulse bg-indigo-500' : 'bg-slate-400';
  });

  private operationId = '';
  private mic?: MicCapture;
  private readonly player = new PcmStreamPlayer(24000);
  private answeringTimer?: ReturnType<typeof setTimeout>;

  constructor() {
    this.i18n.registerExample(strings);
    this.destroyRef.onDestroy(() => this.cleanup());
  }

  protected async start(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    this.status.set('starting');
    this.turns.set([]);
    this.sourceDraft.set('');
    this.translationDraft.set('');
    this.errorMessage.set('');

    let mic: MicCapture;
    try {
      mic = await startMicCapture((pcmBase64) => void this.sendAudio(pcmBase64));
    } catch {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('live-translate.micDenied'));
      return;
    }
    this.mic = mic;

    this.operationId = newOperationId();
    try {
      const bridge = await this.dotnet.load();
      await bridge.startLiveTranslateAsync(
        JSON.stringify({
          model: this.model(),
          sourceLanguage: this.sourceLanguage(),
          targetLanguage: this.targetLanguage(),
          hotwords: this.parseHotwords(),
        }),
        this.operationId,
        (chunk) => this.handleEvent(chunk),
      );
    } catch (e) {
      this.status.set('error');
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }

    this.cleanup();
    if (this.isRunning()) {
      this.status.set('stopped');
    }
  }

  protected stop(): void {
    this.dotnet
      .load()
      .then((bridge) => bridge.stopLiveTranslateAsync(this.operationId))
      .catch(() => {
        /* the session is gone with the runtime */
      });
  }

  private async sendAudio(pcmBase64: string): Promise<void> {
    // the audio goes in once the configuration of the session was confirmed
    if (this.status() !== 'running') {
      return;
    }

    const bridge = await this.dotnet.load();
    await bridge.sendLiveTranslateAudioAsync(this.operationId, pcmBase64);
  }

  /** One `源词=译词` (or `source=target`) pair per line. */
  private parseHotwords(): Record<string, string> {
    const hotwords: Record<string, string> = {};
    for (const line of this.hotwords().split('\n')) {
      const pair = line.split('=');
      const source = pair[0]?.trim();
      const target = pair[1]?.trim();
      if (source && target) {
        hotwords[source] = target;
      }
    }

    return hotwords;
  }

  private handleEvent(chunk: string): void {
    const event = parseStreamEvent(chunk);
    switch (event.type) {
      case 'started':
        this.status.set('running');
        break;
      case 'audio':
        this.player.play(event.audioBase64);
        this.answering.set(true);
        clearTimeout(this.answeringTimer);
        this.answeringTimer = setTimeout(() => this.answering.set(false), ANSWERING_HOLD_MS);
        break;
      case 'event':
        this.handleChatEvent(event);
        break;
      case 'done':
      case 'cancelled':
        this.status.set('stopped');
        this.cleanup();
        break;
      case 'error':
        this.status.set('error');
        this.errorMessage.set(event.message);
        this.cleanup();
        break;
    }
  }

  private handleChatEvent(event: Extract<StreamEvent, { type: 'event' }>): void {
    switch (event.eventType) {
      case 'conversation.item.input_audio_transcription.delta':
        this.sourceDraft.update((current) => current + (event.delta ?? ''));
        break;
      case 'conversation.item.input_audio_transcription.text':
        this.sourceDraft.set(event.text ?? '');
        break;
      case 'conversation.item.input_audio_transcription.completed':
        this.sourceDraft.set('');
        this.commitTurn('source', event.transcript ?? '');
        break;
      case 'response.audio_transcript.delta':
        this.translationDraft.update((current) => current + (event.delta ?? ''));
        break;
      case 'response.audio_transcript.text':
        this.translationDraft.set(event.text ?? '');
        break;
      case 'response.audio_transcript.done':
        this.commitTurn('translation', event.transcript ?? this.translationDraft());
        break;
      case 'input_audio_buffer.speech_started':
        this.listening.set(true);
        break;
      case 'input_audio_buffer.speech_stopped':
        this.listening.set(false);
        break;
    }
  }

  private commitTurn(role: 'source' | 'translation', text: string): void {
    const trimmed = text.trim();
    if (trimmed.length === 0) {
      return;
    }

    if (role === 'translation') {
      this.translationDraft.set('');
    }
    this.turns.update((current) => [...current, { role, text: trimmed }]);
  }

  private cleanup(): void {
    this.mic?.stop();
    this.mic = undefined;
    this.player.stop();
    this.listening.set(false);
    this.answering.set(false);
    clearTimeout(this.answeringTimer);
    this.answeringTimer = undefined;
  }

  ngOnDestroy(): void {
    this.stop();
    this.cleanup();
  }
}
