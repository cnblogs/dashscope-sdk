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

type RunStatus = 'idle' | 'creating' | 'polling' | 'done' | 'error';

interface GeneratedImage {
  url: string;
  failed: boolean;
}

interface ImageTaskResponse {
  taskId: string;
}

interface ImageTaskSnapshot {
  status: string;
  results?: { url?: string | null }[] | null;
  message?: string | null;
}

const POLL_INTERVAL_MS = 2000;
const TIMEOUT_SECONDS = 300;

/** The size vocabulary and the image count differ per model, from the Bailian docs of the models. */
interface ModelProfile {
  readonly id: string;
  readonly sizes: readonly string[];
  readonly counts: readonly number[];
}

const MODELS: readonly ModelProfile[] = [
  // a pixel area from 512*512 to 2048*2048, 1 to 6 images
  {
    id: 'qwen-image-3.0',
    sizes: ['1024*1024', '1280*720', '720*1280', '2048*2048'],
    counts: [1, 2, 3, 4],
  },
  // size tiers, one image per task
  { id: 'wan2.7-image', sizes: ['1K', '2K'], counts: [1] },
];

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-image-generation',
  templateUrl: './image-generation.html',
  styleUrl: './image-generation.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImageGeneration {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS.map((profile) => profile.id);
  protected readonly profile = computed(
    () => MODELS.find((candidate) => candidate.id === this.model()) ?? MODELS[0],
  );
  protected readonly sizes = computed(() => this.profile().sizes);
  protected readonly counts = computed(() => this.profile().counts);

  protected readonly model = signal(MODELS[0].id);
  protected readonly prompt = signal('一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。');
  protected readonly size = signal(MODELS[0].sizes[0]);
  protected readonly count = signal(MODELS[0].counts[0]);

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly taskStatus = signal('');
  protected readonly taskId = signal('');
  protected readonly elapsedSeconds = signal(0);
  protected readonly images = signal<GeneratedImage[]>([]);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.runStatus() === 'creating' || this.runStatus() === 'polling',
  );
  protected readonly hasImages = computed(() => this.images().length > 0);
  protected readonly placeholders = computed(() =>
    Array.from({ length: this.count() }, (_, i) => i),
  );

  private pollTimer: ReturnType<typeof setTimeout> | null = null;
  private elapsedTimer: ReturnType<typeof setInterval> | null = null;

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.stopTimers());
  }

  protected statusLabel(status: string): string {
    const key = `image-generation.status.${status}`;
    const translated = this.i18n.t(key);
    // Unknown statuses fall back to the raw string from the server.
    return translated === key ? status : translated;
  }

  protected badgeClass(status: string): string {
    return status === 'SUCCEEDED'
      ? 'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/50 dark:text-emerald-300'
      : status === 'RUNNING'
        ? 'bg-indigo-50 text-indigo-700 dark:bg-indigo-950/50 dark:text-indigo-300'
        : status === 'PENDING'
          ? 'bg-slate-100 text-slate-600 dark:bg-slate-800 dark:text-slate-300'
          : 'bg-red-50 text-red-700 dark:bg-red-950/50 dark:text-red-300';
  }

  /** Switching the model swaps the size and count lists: clamp both to the new choices. */
  protected onModelChange(modelId: string): void {
    this.model.set(modelId);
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

    this.stopTimers();
    this.runStatus.set('creating');
    this.taskStatus.set('');
    this.taskId.set('');
    this.images.set([]);
    this.errorMessage.set('');
    this.elapsedSeconds.set(0);
    this.elapsedTimer = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    const request = {
      model: this.model(),
      prompt: this.prompt(),
      size: this.size(),
      n: this.count(),
    };

    let taskId: string;
    try {
      const response = JSON.parse(
        await bridge.createImageSynthesisTaskAsync(JSON.stringify(request), newOperationId()),
      ) as ImageTaskResponse;
      taskId = response.taskId;
    } catch (e) {
      this.fail(this.describeError(e));
      return;
    }

    this.taskId.set(taskId);
    this.runStatus.set('polling');
    this.schedulePoll(bridge, taskId);
  }

  private schedulePoll(bridge: BridgeApi, taskId: string): void {
    this.pollTimer = setTimeout(() => {
      void this.poll(bridge, taskId);
    }, POLL_INTERVAL_MS);
  }

  private async poll(bridge: BridgeApi, taskId: string): Promise<void> {
    if (this.runStatus() !== 'polling') {
      return;
    }

    if (this.elapsedSeconds() >= TIMEOUT_SECONDS) {
      this.fail(this.i18n.t('image-generation.timeout'));
      return;
    }

    let snapshot: ImageTaskSnapshot;
    try {
      snapshot = JSON.parse(
        await bridge.getImageSynthesisTaskAsync(taskId, newOperationId()),
      ) as ImageTaskSnapshot;
    } catch (e) {
      this.fail(this.describeError(e));
      return;
    }

    this.taskStatus.set(snapshot.status);
    switch (snapshot.status) {
      case 'PENDING':
      case 'RUNNING':
        this.schedulePoll(bridge, taskId);
        break;
      case 'SUCCEEDED': {
        this.stopTimers();
        const urls = (snapshot.results ?? [])
          .map((result) => result.url)
          .filter((url): url is string => typeof url === 'string' && url.length > 0);
        if (urls.length === 0) {
          this.fail(this.i18n.t('image-generation.noResult'));
          break;
        }

        this.images.set(urls.map((url) => ({ url, failed: false })));
        this.runStatus.set('done');
        break;
      }
      default:
        this.fail(snapshot.message || this.statusLabel(snapshot.status));
        break;
    }
  }

  private fail(message: string): void {
    this.stopTimers();
    this.runStatus.set('error');
    this.errorMessage.set(message);
  }

  private stopTimers(): void {
    if (this.pollTimer !== null) {
      clearTimeout(this.pollTimer);
      this.pollTimer = null;
    }

    if (this.elapsedTimer !== null) {
      clearInterval(this.elapsedTimer);
      this.elapsedTimer = null;
    }
  }

  private describeError(error: unknown): string {
    return error instanceof Error ? error.message : String(error);
  }
}
