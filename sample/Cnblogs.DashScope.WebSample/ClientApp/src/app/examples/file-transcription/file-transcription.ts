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

type RunStatus = 'idle' | 'creating' | 'polling' | 'done' | 'cancelled' | 'error';
type AudioSource = 'url' | 'upload';

interface TranscriptionTaskResponse {
  taskId: string;
}

interface TranscriptionTaskSnapshot {
  status: string;
  text?: string | null;
  languages?: string[] | null;
  channels?: number[] | null;
  durationSeconds?: number | null;
  requestId?: string | null;
  message?: string | null;
}

const POLL_INTERVAL_MS = 2000;
const TIMEOUT_SECONDS = 300;

const DEFAULT_AUDIO_URL = 'https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3';

/** File transcription: an async task over long recordings, polled until the transcript is in. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-file-transcription',
  templateUrl: './file-transcription.html',
  styleUrl: './file-transcription.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FileTranscription {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly sources: readonly AudioSource[] = ['url', 'upload'];
  // the model families of the transcription endpoint, all alive on the shared domain
  protected readonly models = ['qwen-audio-3.1-asr-flash-filetrans', 'fun-asr', 'paraformer-v2'];

  protected readonly model = signal('qwen-audio-3.1-asr-flash-filetrans');
  protected readonly source = signal<AudioSource>('url');
  protected readonly fileUrl = signal(DEFAULT_AUDIO_URL);
  protected readonly fileName = signal('');
  protected readonly audioBase64 = signal('');
  protected readonly audioMimeType = signal('');

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly taskStatus = signal('');
  protected readonly taskId = signal('');
  protected readonly elapsedSeconds = signal(0);
  protected readonly transcript = signal('');
  protected readonly languages = signal<string[]>([]);
  protected readonly channels = signal<number[]>([]);
  protected readonly durationSeconds = signal<number | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.runStatus() === 'creating' || this.runStatus() === 'polling',
  );
  protected readonly hasTranscript = computed(() => this.transcript().length > 0);

  private operationId = '';
  private pollTimer: ReturnType<typeof setTimeout> | null = null;
  private elapsedTimer: ReturnType<typeof setInterval> | null = null;

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.stopTimers());
  }

  protected selectSource(source: AudioSource): void {
    this.source.set(source);
    if (this.isRunning()) {
      this.cancel();
    }
  }

  protected statusLabel(status: string): string {
    const key = `file-transcription.status.${status}`;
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

  protected async onFile(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file === undefined) {
      return;
    }

    const dataUri = await this.readDataUri(file);
    this.fileName.set(file.name);
    this.audioMimeType.set(dataUri.slice(5, dataUri.indexOf(';')));
    this.audioBase64.set(dataUri.slice(dataUri.indexOf(',') + 1));
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.runStatus.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    if (this.source() === 'upload' && this.audioBase64().length === 0) {
      this.runStatus.set('error');
      this.errorMessage.set(this.i18n.t('file-transcription.pickFile'));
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
    this.operationId = newOperationId();
    this.runStatus.set('creating');
    this.taskStatus.set('');
    this.taskId.set('');
    this.transcript.set('');
    this.languages.set([]);
    this.channels.set([]);
    this.durationSeconds.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.elapsedSeconds.set(0);
    this.elapsedTimer = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    const request =
      this.source() === 'upload'
        ? {
            model: this.model(),
            audioBase64: this.audioBase64(),
            audioFormat: this.audioMimeType().split('/')[1] ?? 'mpeg',
          }
        : { model: this.model(), fileUrl: this.fileUrl() };

    let taskId: string;
    try {
      const response = JSON.parse(
        await bridge.createFileTranscriptionTaskAsync(JSON.stringify(request), this.operationId),
      ) as TranscriptionTaskResponse;
      taskId = response.taskId;
    } catch (e) {
      if (this.isCancelRequested()) {
        return;
      }

      this.fail(this.describeError(e));
      return;
    }

    this.taskId.set(taskId);
    this.runStatus.set('polling');
    this.schedulePoll(bridge, taskId);
  }

  protected cancel(): void {
    if (this.isRunning() === false) {
      return;
    }

    this.stopTimers();
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
    this.runStatus.set('cancelled');
  }

  private isCancelRequested(): boolean {
    return this.runStatus() === 'cancelled';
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
      this.fail(this.i18n.t('examplePage.error'));
      return;
    }

    let snapshot: TranscriptionTaskSnapshot;
    try {
      // a fresh operation per poll: cancel always reaches the one in flight
      this.operationId = newOperationId();
      snapshot = JSON.parse(
        await bridge.getFileTranscriptionTaskAsync(taskId, this.operationId),
      ) as TranscriptionTaskSnapshot;
    } catch (e) {
      if (this.isCancelRequested()) {
        return;
      }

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
        this.transcript.set(snapshot.text ?? '');
        this.languages.set(snapshot.languages ?? []);
        this.channels.set(snapshot.channels ?? []);
        this.durationSeconds.set(snapshot.durationSeconds ?? null);
        this.requestId.set(snapshot.requestId ?? '');
        if (snapshot.text === null || snapshot.text === undefined) {
          this.fail(snapshot.message || this.statusLabel(snapshot.status));
          break;
        }

        this.runStatus.set('done');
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

  private readDataUri(file: File): Promise<string> {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = () => reject(reader.error ?? new Error('reading the file failed'));
      reader.readAsDataURL(file);
    });
  }

  private describeError(error: unknown): string {
    return error instanceof Error ? error.message : String(error);
  }
}
