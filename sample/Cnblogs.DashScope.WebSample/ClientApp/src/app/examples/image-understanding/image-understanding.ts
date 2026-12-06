import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

interface VisionUsage {
  inputTokens?: number;
  outputTokens?: number;
  totalTokens?: number;
  reasoningTokens?: number | null;
  imageTokens?: number | null;
  videoTokens?: number | null;
}

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';
type SourceMode = 'url' | 'upload';

/** Image understanding: an image plus a question, the qwen-vl model answers with text. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-image-understanding',
  templateUrl: './image-understanding.html',
  styleUrl: './image-understanding.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImageUnderstanding {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen3.7-plus', 'qwen3.8-flash', 'qwen4-max'];

  protected readonly model = signal('qwen3.7-plus');
  protected readonly sourceMode = signal<SourceMode>('url');
  protected readonly imageUrl = signal(
    'https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/mqqmiy/animal_01.jpg',
  );
  protected readonly imageBase64 = signal('');
  protected readonly imageFormat = signal('');
  protected readonly fileName = signal('');
  protected readonly question = signal('这张图片里有什么？');
  protected readonly enableThinking = signal(true);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<VisionUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.content().length > 0 || this.reasoning().length > 0,
  );

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async onFile(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }

    try {
      const dataUri = await this.readShrunkDataUri(file);
      this.imageBase64.set(dataUri.slice(dataUri.indexOf(',') + 1));
      this.imageFormat.set(dataUri.slice(5, dataUri.indexOf(';')));
      this.fileName.set(file.name);
      this.errorMessage.set('');
    } catch {
      this.errorMessage.set(this.i18n.t('examplePage.error'));
    }
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const byUpload = this.sourceMode() === 'upload';
    if (byUpload && this.imageBase64().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('image-understanding.needImage'));
      return;
    }

    const url = this.imageUrl().trim();
    if (!byUpload && url.length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('image-understanding.needImage'));
      return;
    }

    const request = {
      model: this.model(),
      question: this.question(),
      ...(byUpload
        ? { imageBase64: this.imageBase64(), imageFormat: this.imageFormat() }
        : { imageUrl: url }),
      enableThinking: this.enableThinking(),
    };

    this.operationId = newOperationId();
    this.content.set('');
    this.reasoning.set('');
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      await bridge.understandImagesAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.reasoning != null && event.reasoning.length > 0) {
              this.reasoning.update((current) => current + event.reasoning);
            }
            if (event.content != null && event.content.length > 0) {
              this.content.update((current) => current + event.content);
            }
            if (event.usage) {
              this.usage.set(event.usage as VisionUsage);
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

  /** Reads the file as a data uri; big images are shrunk in a canvas before encoding. */
  private readShrunkDataUri(file: File): Promise<string> {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = () => reject(reader.error ?? new Error('reading the file failed'));
      reader.readAsDataURL(file);
    }).then(async (dataUri) => {
      if (file.size <= 1_500_000) {
        return dataUri;
      }

      const image = await new Promise<HTMLImageElement>((resolve, reject) => {
        const element = new Image();
        element.onload = () => resolve(element);
        element.onerror = () => reject(new Error('decoding the image failed'));
        element.src = dataUri;
      });
      const scale = Math.min(1, 1536 / Math.max(image.naturalWidth, image.naturalHeight));
      const canvas = document.createElement('canvas');
      canvas.width = Math.max(1, Math.round(image.naturalWidth * scale));
      canvas.height = Math.max(1, Math.round(image.naturalHeight * scale));
      canvas.getContext('2d')?.drawImage(image, 0, 0, canvas.width, canvas.height);
      return canvas.toDataURL('image/jpeg', 0.85);
    });
  }
}
