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
import { BridgeApi, newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'error';

interface InputImage {
  /** What goes onto the wire: a base64 data uri or a public url. */
  payload: string;
  /** What the thumbnail shows, the same as the payload. */
  preview: string;
  /** File name of an upload, empty for urls. */
  name: string;
}

interface GeneratedImage {
  url: string;
  failed: boolean;
}

interface ImageUsage {
  imageCount?: number | null;
  inputTokens?: number | null;
  outputTokens?: number | null;
  totalTokens?: number | null;
}

interface ImagesResponse {
  images?: { url?: string | null }[] | null;
  usage?: ImageUsage | null;
  requestId?: string | null;
}

/** The editing models of the README section 图像编辑, all through the same synchronous API. */
const MODELS = [
  'qwen-image-3.0',
  'qwen-image-3.0-pro',
  'qwen-image-2.1-turbo',
  'qwen-image-2.1-pro',
  'qwen-image-2.0-pro',
  'qwen-image-2.0',
];

const MODEL_SIZES: Record<string, string[]> = {
  'qwen-image-3.0': ['1024*1024', '1280*720', '720*1280', '2048*2048'],
  'qwen-image-3.0-pro': ['1024*1024', '1280*720', '720*1280', '2048*2048'],
  'qwen-image-2.1-turbo': ['1024*1024', '1280*720', '720*1280', '2048*2048'],
  'qwen-image-2.1-pro': ['1024*1024', '1280*720', '720*1280', '2048*2048'],
  'qwen-image-2.0-pro': ['1328*1328', '1024*1024', '2048*2048'],
  'qwen-image-2.0': ['1328*1328', '1024*1024', '2048*2048'],
};

const MAX_INPUT_IMAGES = 3;

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-image-editing',
  templateUrl: './image-editing.html',
  styleUrl: './image-editing.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImageEditing {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;
  protected readonly maxInputImages = MAX_INPUT_IMAGES;

  protected readonly modelId = signal(MODELS[0]);
  protected readonly sizes = computed(() => MODEL_SIZES[this.modelId()] ?? []);
  protected readonly instruction = signal('把天空和太阳改成夜晚的星空和月亮，草地和猫保持不变。');
  protected readonly size = signal(MODEL_SIZES[MODELS[0]][0]);
  protected readonly inputImages = signal<InputImage[]>([]);
  protected readonly urlDraft = signal('');

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly elapsedSeconds = signal(0);
  protected readonly images = signal<GeneratedImage[]>([]);
  protected readonly usage = signal<ImageUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly notice = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.runStatus() === 'running');
  protected readonly hasImages = computed(() => this.images().length > 0);
  protected readonly usageLabel = computed(() => {
    const usage = this.usage();
    if (usage === null) {
      return '';
    }

    const parts = [
      this.i18n.t('image-editing.imageCount', { count: usage.imageCount ?? this.images().length }),
    ];
    const tokens = usage.totalTokens ?? 0;
    if (tokens > 0) {
      parts.push(this.i18n.t('image-editing.tokens', { tokens }));
    }

    return parts.join(' · ');
  });

  private bridge: BridgeApi | null = null;
  private operationId = '';
  private cancelRequested = false;
  private elapsedTimer: ReturnType<typeof setInterval> | null = null;

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.stopTimer());
  }

  /** Switching the model swaps the size list: clamp the size to the new choices. */
  protected onModelChange(modelId: string): void {
    this.modelId.set(modelId);
    const sizes = this.sizes();
    if (sizes.includes(this.size()) === false) {
      this.size.set(sizes[0]);
    }
  }

  protected removeInputImage(index: number): void {
    this.inputImages.update((current) => current.filter((_, i) => i !== index));
  }

  protected async onFiles(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const files = [...(input.files ?? [])];
    input.value = '';
    const free = MAX_INPUT_IMAGES - this.inputImages().length;
    for (const file of files.slice(0, free)) {
      try {
        const dataUri = await this.readShrunkDataUri(file);
        this.inputImages.update((current) => [
          ...current,
          { payload: dataUri, preview: dataUri, name: file.name },
        ]);
      } catch {
        this.errorMessage.set(this.i18n.t('image-editing.uploadFailed'));
      }
    }
  }

  protected addUrl(): void {
    const url = this.urlDraft().trim();
    if (url.length === 0) {
      return;
    }

    if (url.startsWith('https://') === false && url.startsWith('http://') === false) {
      this.errorMessage.set(this.i18n.t('image-editing.invalidUrl'));
      return;
    }

    this.errorMessage.set('');
    if (this.inputImages().length >= MAX_INPUT_IMAGES) {
      return;
    }

    this.inputImages.update((current) => [...current, { payload: url, preview: url, name: '' }]);
    this.urlDraft.set('');
  }

  protected onImageError(index: number): void {
    this.images.update((current) =>
      current.map((image, i) => (i === index ? { ...image, failed: true } : image)),
    );
  }

  protected cancel(): void {
    this.cancelRequested = true;
    this.bridge?.cancel(this.operationId);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.runStatus.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    if (this.inputImages().length === 0) {
      this.runStatus.set('error');
      this.errorMessage.set(this.i18n.t('image-editing.needImage'));
      return;
    }

    if (this.instruction().trim().length === 0) {
      this.runStatus.set('error');
      this.errorMessage.set(this.i18n.t('image-editing.needInstruction'));
      return;
    }

    let bridge: BridgeApi;
    try {
      bridge = await this.dotnet.load();
    } catch (e) {
      this.runStatus.set('error');
      this.errorMessage.set(this.describeError(e));
      return;
    }

    this.stopTimer();
    this.bridge = bridge;
    this.operationId = newOperationId();
    this.cancelRequested = false;
    this.runStatus.set('running');
    this.images.set([]);
    this.usage.set(null);
    this.requestId.set('');
    this.notice.set('');
    this.errorMessage.set('');
    this.elapsedSeconds.set(0);
    this.elapsedTimer = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    const request = {
      model: this.modelId(),
      prompt: this.instruction().trim(),
      images: this.inputImages().map((image) => image.payload),
      size: this.size(),
      n: 1,
    };

    try {
      const response = JSON.parse(
        await bridge.editImagesAsync(JSON.stringify(request), this.operationId),
      ) as ImagesResponse;
      const urls = (response.images ?? [])
        .map((image) => image.url)
        .filter((url): url is string => typeof url === 'string' && url.length > 0);
      if (urls.length === 0) {
        this.fail(this.i18n.t('image-editing.noResult'));
        return;
      }

      this.images.set(urls.map((url) => ({ url, failed: false })));
      this.usage.set(response.usage ?? null);
      this.requestId.set(response.requestId ?? '');
      this.stopTimer();
      this.runStatus.set('done');
    } catch (e) {
      if (this.cancelRequested) {
        this.stopTimer();
        this.runStatus.set('idle');
        this.notice.set(this.i18n.t('examplePage.cancelled'));
        return;
      }

      this.fail(this.describeError(e));
    }
  }

  /** Local images go over the wire as base64 data uris, oversized ones are shrunk first. */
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
      return canvas.toDataURL(file.type === 'image/png' ? 'image/png' : 'image/jpeg', 0.9);
    });
  }

  private fail(message: string): void {
    this.stopTimer();
    this.runStatus.set('error');
    this.errorMessage.set(message);
  }

  private stopTimer(): void {
    if (this.elapsedTimer !== null) {
      clearInterval(this.elapsedTimer);
      this.elapsedTimer = null;
    }
  }

  private describeError(error: unknown): string {
    return error instanceof Error ? error.message : String(error);
  }
}
