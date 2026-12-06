import { JsonPipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent, Usage } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

/** One chunk of the stream as the OpenAI compatible endpoint sends it (shape only). */
interface RawChunkShape {
  readonly id?: string;
  readonly object?: string;
  readonly created?: number;
  readonly model?: string;
  readonly choices?: ReadonlyArray<{
    readonly index?: number;
    readonly delta?: Record<string, unknown> | null;
    readonly finishReason?: string | null;
  }>;
  readonly usage?: Record<string, unknown> | null;
}

const PCM_SAMPLE_RATE = 24000;
const PCM_BYTES_PER_SECOND = PCM_SAMPLE_RATE * 2; // 16 bit mono

function writeAscii(target: Uint8Array, offset: number, text: string): void {
  for (let i = 0; i < text.length; i++) {
    target[offset + i] = text.charCodeAt(i);
  }
}

/** Collects the decoded pcm chunks, a wav file is them plus a 44 byte header. */
class PcmCollector {
  private readonly parts: Uint8Array[] = [];
  private total = 0;

  /** The joined pcm length in bytes. */
  get byteLength(): number {
    return this.total;
  }

  append(base64: string): void {
    const binary = atob(base64);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
      bytes[i] = binary.charCodeAt(i);
    }

    this.parts.push(bytes);
    this.total += bytes.length;
  }

  /** The joined pcm as a playable object url (24 kHz, 16 bit, mono). */
  toWavBlobUrl(): string {
    const pcm = new Uint8Array(this.total);
    let offset = 0;
    for (const part of this.parts) {
      pcm.set(part, offset);
      offset += part.length;
    }

    const wav = new Uint8Array(44 + pcm.length);
    const view = new DataView(wav.buffer);
    writeAscii(wav, 0, 'RIFF');
    view.setUint32(4, 36 + pcm.length, true);
    writeAscii(wav, 8, 'WAVE');
    writeAscii(wav, 12, 'fmt ');
    view.setUint32(16, 16, true);
    view.setUint16(20, 1, true); // pcm
    view.setUint16(22, 1, true); // mono
    view.setUint32(24, PCM_SAMPLE_RATE, true);
    view.setUint32(28, PCM_BYTES_PER_SECOND, true);
    view.setUint16(32, 2, true); // bytes per sample
    view.setUint16(34, 16, true); // bits per sample
    writeAscii(wav, 36, 'data');
    view.setUint32(40, pcm.length, true);
    wav.set(pcm, 44);
    return URL.createObjectURL(new Blob([wav], { type: 'audio/wav' }));
  }
}

/** Chat completions through the OpenAI compatible endpoint, with optional voice output. */
@Component({
  imports: [FormsModule, JsonPipe, CodeBlock],
  selector: 'app-openai-compatible',
  templateUrl: './openai-compatible.html',
  styleUrl: './openai-compatible.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OpenAiCompatible {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly snippet = csharpSnippet;
  protected readonly models = [
    'qwen3.7-plus',
    'qwen3.8-flash',
    'deepseek-v4-pro',
    'qwen3.5-omni-flash',
  ];
  /** Only the omni models deliver their audio output through this endpoint. */
  protected readonly omniModel = 'qwen3.5-omni-flash';

  protected readonly model = signal('qwen3.7-plus');
  protected readonly prompt = signal('用一句话介绍博客园。');
  protected readonly voiceOutput = signal(false);
  protected readonly voice = signal('Tina');

  protected readonly isOmni = computed(() => this.model() === this.omniModel);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly rawChunks = signal<RawChunkShape[]>([]);
  protected readonly audioUrl = signal('');
  protected readonly audioSeconds = signal(0);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.content().length > 0 || this.reasoning().length > 0 || this.audioUrl().length > 0,
  );

  private operationId = '';
  private collector: PcmCollector | null = null;

  constructor() {
    this.i18n.registerExample(strings);
    this.destroyRef.onDestroy(() => {
      this.revokeAudio();
    });
  }

  protected selectModel(model: string): void {
    this.model.set(model);
    if (this.isOmni() === false) {
      this.voiceOutput.set(false);
    }
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const voice = this.isOmni() && this.voiceOutput() ? this.voice().trim() : null;
    if (this.isOmni() && this.voiceOutput() && (voice?.length ?? 0) === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('openai-compatible.voiceHint'));
      return;
    }

    const request = {
      model: this.model(),
      prompt: this.prompt(),
      voice,
    };

    this.operationId = newOperationId();
    this.content.set('');
    this.reasoning.set('');
    this.usage.set(null);
    this.rawChunks.set([]);
    this.collector = voice === null ? null : new PcmCollector();
    this.revokeAudio();
    this.audioUrl.set('');
    this.audioSeconds.set(0);
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      await bridge.openAiChatAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            // the envelopes carry null for the fields a chunk does not carry
            if (event.reasoning) {
              this.reasoning.update((current) => current + event.reasoning);
            }
            if (event.content) {
              this.content.update((current) => current + event.content);
            }
            if (event.usage) {
              this.usage.set(event.usage);
            }
            break;
          case 'audio':
            this.collector?.append(event.audioBase64);
            break;
          case 'event':
            if (event.eventType === 'chunk' && event.data) {
              this.rawChunks.update((chunks) => [...chunks, event.data as RawChunkShape]);
            }
            break;
          case 'done':
            this.finishAudio();
            this.status.set('done');
            break;
          case 'cancelled':
            this.status.set('cancelled');
            break;
          case 'error':
            this.status.set('error');
            this.errorMessage.set(event.message);
            break;
        }
      });

      if (this.status() === 'running') {
        // The stream ended without a done event (e.g. the connection dropped).
        this.finishAudio();
        this.status.set('done');
      }
    } catch (e) {
      this.status.set('error');
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }
  }

  protected cancel(): void {
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
  }

  private finishAudio(): void {
    if (this.collector === null) {
      return;
    }

    this.audioSeconds.set(Math.round(this.collector.byteLength / PCM_BYTES_PER_SECOND));
    this.audioUrl.set(this.collector.toWavBlobUrl());
    this.collector = null;
  }

  private revokeAudio(): void {
    const url = this.audioUrl();
    if (url.length > 0) {
      URL.revokeObjectURL(url);
    }
  }
}
