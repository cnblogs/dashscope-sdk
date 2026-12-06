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

type ChatStatus = 'idle' | 'starting' | 'running' | 'stopped' | 'error';

interface TranscriptTurn {
  role: 'user' | 'assistant';
  text: string;
}

const MODELS = [
  'qwen-audio-3.1-realtime-plus',
  'qwen-audio-3.1-realtime-flash',
  'qwen-audio-3.0-realtime-plus',
  'qwen-audio-3.0-realtime-flash',
];
// The system voices of the qwen-audio realtime models; a voice id of a cloned voice works too.
const VOICES = ['longanqian', 'longanqian_v3.1'];
// The reply arrives in audio chunks, the indicator outlives a chunk by this long.
const ANSWERING_HOLD_MS = 800;

/** Realtime voice conversation over the qwen-audio realtime websocket. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-audio-chat',
  templateUrl: './audio-chat.html',
  styleUrl: './audio-chat.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AudioChat implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;
  protected readonly voices = VOICES;

  protected readonly model = signal(MODELS[0]);
  protected readonly voice = signal(VOICES[0]);
  protected readonly instructions = signal('');

  protected readonly status = signal<ChatStatus>('idle');
  // the server VAD detected the speech of the user
  protected readonly listening = signal(false);
  // the audio of the reply is arriving
  protected readonly answering = signal(false);
  protected readonly turns = signal<TranscriptTurn[]>([]);
  protected readonly userDraft = signal('');
  protected readonly assistantDraft = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.status() === 'running' || this.status() === 'starting',
  );
  protected readonly hasConversation = computed(
    () =>
      this.turns().length > 0 || this.assistantDraft().length > 0 || this.userDraft().length > 0,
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
    this.userDraft.set('');
    this.assistantDraft.set('');
    this.errorMessage.set('');

    let mic: MicCapture;
    try {
      mic = await startMicCapture((pcmBase64) => void this.sendAudio(pcmBase64));
    } catch {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('audio-chat.micDenied'));
      return;
    }
    this.mic = mic;

    this.operationId = newOperationId();
    try {
      const bridge = await this.dotnet.load();
      await bridge.startAudioChatAsync(
        JSON.stringify({
          model: this.model(),
          voice: this.voice(),
          instructions: this.instructions().trim(),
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
      .then((bridge) => bridge.stopAudioChatAsync(this.operationId))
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
    await bridge.sendAudioChatAudioAsync(this.operationId, pcmBase64);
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
        this.userDraft.set(event.transcript ?? '');
        break;
      case 'conversation.item.input_audio_transcription.completed':
        this.userDraft.set('');
        this.commitTurn('user', event.transcript ?? '');
        break;
      case 'response.audio_transcript.delta':
        this.assistantDraft.update((current) => current + (event.delta ?? ''));
        break;
      case 'response.audio_transcript.done':
        this.commitTurn('assistant', event.text ?? this.assistantDraft());
        break;
      case 'input_audio_buffer.speech_started':
        this.listening.set(true);
        break;
      case 'input_audio_buffer.speech_stopped':
        this.listening.set(false);
        break;
    }
  }

  private commitTurn(role: 'user' | 'assistant', text: string): void {
    const trimmed = text.trim();
    if (trimmed.length === 0) {
      return;
    }

    if (role === 'assistant') {
      this.assistantDraft.set('');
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
