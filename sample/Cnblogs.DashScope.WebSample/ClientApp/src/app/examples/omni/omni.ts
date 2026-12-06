import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent, Usage } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

/** One Qwen-Omni model and the modalities it reads, from the table in the README. */
interface OmniModel {
  readonly id: string;
  readonly image: boolean;
  readonly audio: boolean;
  /** The model thinks by default and reports its reasoning. */
  readonly thinking: boolean;
}

const MODELS: readonly OmniModel[] = [
  {
    id: 'qwen3.8-omni-flash',
    image: true,
    audio: true,
    thinking: true,
  },
  {
    id: 'qwen3.5-omni-flash',
    image: true,
    audio: true,
    thinking: false,
  },
  {
    id: 'qwen3.5-omni-plus',
    image: true,
    audio: true,
    thinking: false,
  },
];

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

/** The request JSON the bridge deserializes into an OmniUnderstandingRequestDto. */
interface OmniUnderstandingRequest {
  model: string;
  question: string;
  imageUrl?: string;
  imageBase64?: string;
  imageFormat?: string;
  audioUrl?: string;
  audioBase64?: string;
  audioFormat?: string;
  enableThinking?: boolean;
}

/** Reads one uploaded file as base64 plus its media type. */
async function fileToBase64(file: File): Promise<{ base64: string; format: string }> {
  const bytes = new Uint8Array(await file.arrayBuffer());
  let binary = '';
  for (let i = 0; i < bytes.length; i += 0x8000) {
    binary += String.fromCharCode(...bytes.subarray(i, i + 0x8000));
  }

  return { base64: btoa(binary), format: file.type || 'application/octet-stream' };
}

/** Omni understanding: text plus image and / or audio in one request, a streamed text answer. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-omni',
  templateUrl: './omni.html',
  styleUrl: './omni.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Omni {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;

  protected readonly modelId = signal(MODELS[0].id);
  protected readonly current = computed(
    () => MODELS.find((model) => model.id === this.modelId()) ?? MODELS[0],
  );
  protected readonly capabilityText = computed(() =>
    this.i18n.t(`omni.capability.${this.modelId()}`),
  );
  protected readonly includeImage = signal(true);
  protected readonly includeAudio = signal(false);
  protected readonly imageUrl = signal(
    'https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg',
  );
  protected readonly imageFile = signal<File | null>(null);
  protected readonly audioUrl = signal(
    'https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3',
  );
  protected readonly audioFile = signal<File | null>(null);
  protected readonly question = signal('图片里有什么？请用一句话回答。');
  protected readonly enableThinking = signal(true);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.content().length > 0 || this.reasoning().length > 0,
  );

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected selectModel(id: string): void {
    this.modelId.set(id);
  }

  protected onImageFile(event: Event): void {
    this.imageFile.set((event.target as HTMLInputElement).files?.[0] ?? null);
  }

  protected onAudioFile(event: Event): void {
    this.audioFile.set((event.target as HTMLInputElement).files?.[0] ?? null);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const model = this.current();

    const request: OmniUnderstandingRequest = {
      model: model.id,
      question: this.question(),
    };
    if (this.includeImage()) {
      const file = this.imageFile();
      if (file !== null) {
        const { base64, format } = await fileToBase64(file);
        request.imageBase64 = base64;
        request.imageFormat = format;
      } else {
        request.imageUrl = this.imageUrl().trim();
      }
    }
    if (this.includeAudio()) {
      const file = this.audioFile();
      if (file !== null) {
        const { base64, format } = await fileToBase64(file);
        request.audioBase64 = base64;
        request.audioFormat = format;
      } else {
        request.audioUrl = this.audioUrl().trim();
      }
    }
    if (model.thinking) {
      request.enableThinking = this.enableThinking();
    }

    this.operationId = newOperationId();
    this.content.set('');
    this.reasoning.set('');
    this.usage.set(null);
    this.errorMessage.set('');
    this.requestId.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      await bridge.understandOmniAsync(JSON.stringify(request), this.operationId, (chunk) => {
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
            if (event.requestId) {
              this.requestId.set(event.requestId);
            }
            break;
          case 'done':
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
}
