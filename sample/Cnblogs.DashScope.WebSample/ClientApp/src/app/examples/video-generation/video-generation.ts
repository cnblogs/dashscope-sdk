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

interface VideoTaskResponse {
  taskId: string;
}

interface VideoTaskSnapshot {
  status: string;
  videoUrl?: string | null;
  message?: string | null;
}

const POLL_INTERVAL_MS = 5000;
const TIMEOUT_SECONDS = 600;

/** What each model takes, from its Bailian docs: wan3.0-video starts at 480P, the wan2.7 models at 720P. */
interface ModelProfile {
  readonly id: string;
  readonly resolution: string;
  readonly duration: number;
  readonly ratio?: string;
}

const MODELS: readonly ModelProfile[] = [
  { id: 'wan3.0-video', resolution: '480P', duration: 5, ratio: '16:9' },
  { id: 'wan2.7-i2v-2026-04-25', resolution: '720P', duration: 5 },
];

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-video-generation',
  templateUrl: './video-generation.html',
  styleUrl: './video-generation.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VideoGeneration {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS.map((profile) => profile.id);
  protected readonly profile = computed(
    () => MODELS.find((candidate) => candidate.id === this.model()) ?? MODELS[0],
  );

  protected readonly model = signal(MODELS[0].id);
  protected readonly prompt = signal('一只猫在草地上奔跑');
  protected readonly imageUrl = signal('');

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly taskStatus = signal('');
  protected readonly taskId = signal('');
  protected readonly elapsedSeconds = signal(0);
  protected readonly videoUrl = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.runStatus() === 'creating' || this.runStatus() === 'polling',
  );
  protected readonly elapsedText = computed(() => {
    const total = this.elapsedSeconds();
    const minutes = Math.floor(total / 60);
    const seconds = (total % 60).toString().padStart(2, '0');
    return `${minutes}:${seconds}`;
  });

  private pollTimer: ReturnType<typeof setTimeout> | null = null;
  private elapsedTimer: ReturnType<typeof setInterval> | null = null;

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.stopTimers());
  }

  protected statusLabel(status: string): string {
    const key = `video-generation.status.${status}`;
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
    this.videoUrl.set('');
    this.errorMessage.set('');
    this.elapsedSeconds.set(0);
    this.elapsedTimer = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    const profile = this.profile();
    const request = {
      model: profile.id,
      prompt: this.prompt(),
      imageUrl: this.imageUrl().trim(),
      resolution: profile.resolution,
      ratio: profile.ratio,
      duration: profile.duration,
    };

    let taskId: string;
    try {
      const response = JSON.parse(
        await bridge.createVideoSynthesisTaskAsync(JSON.stringify(request), newOperationId()),
      ) as VideoTaskResponse;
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
      this.fail(this.i18n.t('video-generation.timeout'));
      return;
    }

    let snapshot: VideoTaskSnapshot;
    try {
      snapshot = JSON.parse(
        await bridge.getVideoSynthesisTaskAsync(taskId, newOperationId()),
      ) as VideoTaskSnapshot;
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
      case 'SUCCEEDED':
        this.stopTimers();
        if (typeof snapshot.videoUrl === 'string' && snapshot.videoUrl.length > 0) {
          this.videoUrl.set(snapshot.videoUrl);
          this.runStatus.set('done');
        } else {
          this.fail(this.i18n.t('video-generation.noVideo'));
        }

        break;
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
