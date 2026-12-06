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

/** The supported parameters and sizes differ per model, taken from each model's Bailian docs. */
interface ModelProfile {
  id: string;
  sizes: string[];
  counts: number[];
  negativePrompt: boolean;
  seed: boolean;
  promptExtend: boolean;
  watermark: boolean;
  thinkingMode: boolean;
}

const MODELS: ModelProfile[] = [
  {
    id: 'z-image-turbo',
    sizes: ['512*512', '1024*1024', '720*1280', '1280*720', '832*1248', '1248*832'],
    counts: [1],
    negativePrompt: false,
    seed: true,
    promptExtend: true,
    watermark: false,
    thinkingMode: false,
  },
  {
    id: 'qwen-image-2.0-pro',
    sizes: ['1024*1024', '1280*720', '720*1280', '2048*2048'],
    counts: [1, 2, 3, 4],
    negativePrompt: true,
    seed: true,
    promptExtend: true,
    watermark: true,
    thinkingMode: false,
  },
  {
    id: 'qwen-image-3.0',
    sizes: ['1024*1024', '1280*720', '720*1280', '2048*2048'],
    counts: [1, 2, 3, 4],
    negativePrompt: true,
    seed: true,
    promptExtend: true,
    watermark: true,
    thinkingMode: false,
  },
  {
    id: 'wan2.7-image',
    sizes: ['1K', '2K'],
    counts: [1],
    negativePrompt: false,
    seed: false,
    promptExtend: false,
    watermark: true,
    thinkingMode: true,
  },
];

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-text-to-image',
  templateUrl: './text-to-image.html',
  styleUrl: './text-to-image.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TextToImage {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;

  protected readonly modelId = signal(MODELS[0].id);
  protected readonly profile = computed(
    () => MODELS.find((model) => model.id === this.modelId()) ?? MODELS[0],
  );
  protected readonly prompt = signal('一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。');
  protected readonly negativePrompt = signal('');
  protected readonly size = signal(MODELS[0].sizes[0]);
  protected readonly count = signal(1);
  protected readonly seed = signal('');
  protected readonly promptExtend = signal(false);
  protected readonly watermark = signal(false);
  protected readonly thinkingMode = signal(false);

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly elapsedSeconds = signal(0);
  protected readonly images = signal<GeneratedImage[]>([]);
  protected readonly usage = signal<ImageUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly notice = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.runStatus() === 'running');
  protected readonly hasImages = computed(() => this.images().length > 0);
  protected readonly placeholders = computed(() =>
    Array.from({ length: this.count() }, (_, i) => i),
  );
  protected readonly usageLabel = computed(() => {
    const usage = this.usage();
    if (usage === null) {
      return '';
    }

    const parts = [
      this.i18n.t('text-to-image.imageCount', { count: usage.imageCount ?? this.images().length }),
    ];
    const tokens = usage.totalTokens ?? 0;
    if (tokens > 0) {
      parts.push(this.i18n.t('text-to-image.tokens', { tokens }));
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

  /** Switching the model swaps the size and count lists: clamp both to the new choices. */
  protected onModelChange(modelId: string): void {
    this.modelId.set(modelId);
    const profile = this.profile();
    if (profile.sizes.includes(this.size()) === false) {
      this.size.set(profile.sizes[0]);
    }

    if (profile.counts.includes(this.count()) === false) {
      this.count.set(profile.counts[0]);
    }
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

    const profile = this.profile();
    const seed = Number(this.seed());
    const request: Record<string, unknown> = {
      model: profile.id,
      prompt: this.prompt().trim(),
      size: this.size(),
      n: this.count(),
    };
    if (profile.negativePrompt && this.negativePrompt().trim().length > 0) {
      request['negativePrompt'] = this.negativePrompt().trim();
    }

    if (profile.seed && this.seed().trim().length > 0 && Number.isFinite(seed) && seed >= 0) {
      request['seed'] = Math.floor(seed);
    }

    if (profile.promptExtend) {
      request['promptExtend'] = this.promptExtend();
    }

    if (profile.watermark) {
      request['watermark'] = this.watermark();
    }

    if (profile.thinkingMode) {
      request['thinkingMode'] = this.thinkingMode();
    }

    try {
      const response = JSON.parse(
        await bridge.generateImagesAsync(JSON.stringify(request), this.operationId),
      ) as ImagesResponse;
      const urls = (response.images ?? [])
        .map((image) => image.url)
        .filter((url): url is string => typeof url === 'string' && url.length > 0);
      if (urls.length === 0) {
        this.fail(this.i18n.t('text-to-image.noResult'));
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
