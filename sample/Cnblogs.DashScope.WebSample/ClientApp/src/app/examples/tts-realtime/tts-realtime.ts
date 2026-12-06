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
import { newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { PcmStreamPlayer } from '../../shared/media/mic-capture';
import { strings } from './i18n';
import { csharpSnippet } from './code';

type RunStatus = 'idle' | 'starting' | 'running' | 'done' | 'stopped' | 'cancelled' | 'error';

interface TtsRealtimeUsage {
  characters?: number | null;
  inputTokens?: number | null;
  outputTokens?: number | null;
  totalTokens?: number | null;
}

/** Realtime speech synthesis: text goes in once, pcm audio streams back over the websocket. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-tts-realtime',
  templateUrl: './tts-realtime.html',
  styleUrl: './tts-realtime.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TtsRealtime implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen3-tts-flash-realtime'];
  // the voices this model answers with (probed; e.g. Sunshine is not licensed on realtime)
  protected readonly voices = [
    'Cherry',
    'Serena',
    'Ethan',
    'Chelsie',
    'Jada',
    'Ryan',
    'Nofish',
    'Jennifer',
    'Elias',
  ];
  protected readonly sampleRates = [16000, 24000, 48000];

  protected readonly model = signal('qwen3-tts-flash-realtime');
  protected readonly voice = signal('Cherry');
  protected readonly sampleRate = signal(24000);
  protected readonly text = signal('你好，欢迎来到博客园！博客园成立于 2004 年，代码改变世界。');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly chunkCount = signal(0);
  protected readonly receivedBytes = signal(0);
  protected readonly usage = signal<TtsRealtimeUsage | null>(null);
  protected readonly audioUrl = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.status() === 'starting' || this.status() === 'running',
  );
  protected readonly hasAudio = computed(() => this.audioUrl().length > 0);

  private operationId = '';
  private player?: PcmStreamPlayer;
  // chunks collected for the assembled wav shown after the session ended
  private chunks: string[] = [];
  private finished = true;

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.teardown());
  }

  /** The voices belong to one model version, switching the model keeps the first voice. */
  protected selectModel(model: string): void {
    this.model.set(model);
  }

  protected async start(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    this.revokeAudio();
    this.operationId = newOperationId();
    this.chunks = [];
    this.finished = false;
    this.chunkCount.set(0);
    this.receivedBytes.set(0);
    this.usage.set(null);
    this.audioUrl.set('');
    this.errorMessage.set('');
    this.status.set('starting');
    this.player = new PcmStreamPlayer(this.sampleRate());

    try {
      const bridge = await this.dotnet.load();
      await bridge.startTtsRealtimeAsync(
        JSON.stringify({
          model: this.model(),
          text: this.text(),
          voice: this.voice(),
          format: 'pcm',
          sampleRate: this.sampleRate(),
        }),
        this.operationId,
        (chunk) => this.handleEvent(chunk),
      );
    } catch (e) {
      if (this.finished === false) {
        this.status.set('error');
        this.errorMessage.set(e instanceof Error ? e.message : String(e));
        this.finished = true;
      }
    } finally {
      this.player?.stop();
      this.player = undefined;
    }
  }

  protected stop(): void {
    if (this.isRunning() === false) {
      return;
    }

    this.finished = true;
    this.status.set('stopped');
    this.dotnet
      .load()
      .then((bridge) => bridge.stopTtsRealtimeAsync(this.operationId))
      .catch(() => {
        /* the session unrolls on its own when the runtime is gone */
      });
  }

  private handleEvent(chunk: string): void {
    // envelopes of a session the page already stopped are dropped
    if (this.finished && this.isRunning() === false) {
      return;
    }

    const event = parseStreamEvent(chunk);
    switch (event.type) {
      case 'started':
        this.status.set('running');
        break;
      case 'audio':
        this.chunks.push(event.audioBase64);
        this.chunkCount.update((count) => count + 1);
        this.receivedBytes.update(
          (bytes) => bytes + Math.floor((event.audioBase64.length * 3) / 4),
        );
        this.player?.play(event.audioBase64);
        break;
      case 'event':
        if (event.eventType === 'response.done') {
          this.usage.set((event.data as TtsRealtimeUsage | null) ?? null);
        }
        break;
      case 'done':
        this.assembleAudio();
        this.status.set('done');
        this.finished = true;
        break;
      case 'cancelled':
        this.status.set('stopped');
        this.finished = true;
        break;
      case 'error':
        this.status.set('error');
        this.errorMessage.set(event.message);
        this.finished = true;
        break;
    }
  }

  /** Wrap the collected 16-bit mono pcm chunks into a wav blob the audio element can play. */
  private assembleAudio(): void {
    const sampleRate = this.sampleRate();
    const pcm = this.chunks.map((chunk) => {
      const binary = atob(chunk);
      const bytes = new Uint8Array(binary.length);
      for (let i = 0; i < binary.length; i++) {
        bytes[i] = binary.charCodeAt(i);
      }

      return bytes;
    });
    const dataSize = pcm.reduce((sum, chunk) => sum + chunk.length, 0);
    const wav = new Uint8Array(44 + dataSize);
    const view = new DataView(wav.buffer);
    const writeText = (offset: number, text: string): void => {
      for (let i = 0; i < text.length; i++) {
        view.setUint8(offset + i, text.charCodeAt(i));
      }
    };

    writeText(0, 'RIFF');
    view.setUint32(4, 36 + dataSize, true);
    writeText(8, 'WAVE');
    writeText(12, 'fmt ');
    view.setUint32(16, 16, true);
    view.setUint16(20, 1, true); // pcm
    view.setUint16(22, 1, true); // mono
    view.setUint32(24, sampleRate, true);
    view.setUint32(28, sampleRate * 2, true); // byte rate
    view.setUint16(32, 2, true); // block align
    view.setUint16(34, 16, true); // bits per sample
    writeText(36, 'data');
    view.setUint32(40, dataSize, true);
    let offset = 44;
    for (const chunk of pcm) {
      wav.set(chunk, offset);
      offset += chunk.length;
    }

    this.audioUrl.set(URL.createObjectURL(new Blob([wav], { type: 'audio/wav' })));
  }

  private revokeAudio(): void {
    const url = this.audioUrl();
    if (url.length > 0) {
      URL.revokeObjectURL(url);
      this.audioUrl.set('');
    }
  }

  private teardown(): void {
    this.player?.stop();
    this.player = undefined;
    this.revokeAudio();
  }

  ngOnDestroy(): void {
    this.teardown();
  }
}
