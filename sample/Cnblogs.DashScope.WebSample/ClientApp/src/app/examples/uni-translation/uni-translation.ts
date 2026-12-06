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

type RunStatus = 'idle' | 'running' | 'creating' | 'polling' | 'done' | 'cancelled' | 'error';
type Mode = 'texts' | 'file';

interface TermPair {
  source: string;
  target: string;
}

interface UniUsage {
  inputTokens?: number;
  outputTokens?: number;
  totalTokens?: number;
}

interface UniSyncResponse {
  fileType?: string | null;
  translatedTexts?: string[] | null;
  translatedFileUrl?: string | null;
  usage?: UniUsage | null;
  requestId?: string | null;
}

interface UniTaskResponse {
  taskId: string;
}

interface UniTaskSnapshot {
  status: string;
  success?: boolean | null;
  fileUrl?: string | null;
  fileType?: string | null;
  message?: string | null;
  usage?: UniUsage | null;
  requestId?: string | null;
}

const DEFAULT_FILE_URL =
  'https://maas-infra-public.oss-cn-hangzhou.aliyuncs.com/lzhe/test/03bc3a6a-a02b-11f1-8874-00163e79676e.jpg';
const POLL_INTERVAL_MS = 2000;
const TIMEOUT_SECONDS = 300;

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-uni-translation',
  templateUrl: './uni-translation.html',
  styleUrl: './uni-translation.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UniTranslation {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly languages = ['auto', 'zh', 'en', 'ja', 'ko', 'de', 'fr', 'ru'];
  protected readonly formatHints = ['', 'image', 'pdf', 'docx', 'audio'];

  protected readonly mode = signal<Mode>('texts');
  protected readonly sourceTexts = signal(
    '机器学习正在改变世界。\n全场9折\n这款商品支持七天无理由退换。',
  );
  protected readonly fileUrl = signal(DEFAULT_FILE_URL);
  protected readonly sourceLang = signal('');
  protected readonly targetLang = signal('en');
  protected readonly domainHint = signal('');
  protected readonly formatHint = signal('');
  protected readonly imageSegment = signal(false);
  protected readonly glossary = signal<TermPair[]>([{ source: '机器学习', target: 'ML' }]);

  protected readonly runStatus = signal<RunStatus>('idle');
  protected readonly taskStatus = signal('');
  protected readonly taskId = signal('');
  protected readonly elapsedSeconds = signal(0);
  protected readonly translatedTexts = signal<string[]>([]);
  protected readonly translatedFileUrl = signal('');
  protected readonly fileType = signal('');
  protected readonly usage = signal<UniUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () =>
      this.runStatus() === 'running' ||
      this.runStatus() === 'creating' ||
      this.runStatus() === 'polling',
  );
  protected readonly hasTextResults = computed(() => this.translatedTexts().length > 0);
  protected readonly hasFileResult = computed(() => this.translatedFileUrl().length > 0);

  private pollTimer: ReturnType<typeof setTimeout> | null = null;
  private elapsedTimer: ReturnType<typeof setInterval> | null = null;
  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.stopTimers());
  }

  protected setMode(mode: Mode): void {
    this.mode.set(mode);
    // The default sample image contains English text: the doc example translates it to Chinese.
    if (mode === 'file' && this.targetLang() === 'en') {
      this.targetLang.set('zh');
    }
  }

  protected addTerm(): void {
    this.glossary.update((current) => [...current, { source: '', target: '' }]);
  }

  protected removeTerm(index: number): void {
    this.glossary.update((current) => current.filter((_, i) => i !== index));
  }

  protected statusLabel(status: string): string {
    const key = `uni-translation.status.${status}`;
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
    this.resetOutput();
    this.operationId = newOperationId();
    this.elapsedTimer = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    const request = {
      sourceTexts:
        this.mode() === 'texts'
          ? this.sourceTexts()
              .split('\n')
              .map((line) => line.trim())
              .filter((line) => line.length > 0)
          : undefined,
      fileUrl: this.mode() === 'file' ? this.fileUrl().trim() : undefined,
      sourceLang: this.sourceLang().trim().length > 0 ? this.sourceLang().trim() : undefined,
      targetLang: this.targetLang().trim(),
      domainHint: this.domainHint().trim().length > 0 ? this.domainHint().trim() : undefined,
      formatHint:
        this.mode() === 'file' && this.formatHint().length > 0 ? this.formatHint() : undefined,
      glossary: this.glossary()
        .filter((term) => term.source.trim().length > 0 && term.target.trim().length > 0)
        .map((term) => ({ source: term.source.trim(), target: term.target.trim() })),
      imageSegment: this.mode() === 'file' ? this.imageSegment() : undefined,
    };

    if (this.mode() === 'texts') {
      await this.runTexts(bridge, request);
    } else {
      await this.runFile(bridge, request);
    }
  }

  protected cancel(): void {
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
    this.stopTimers();
    if (this.runStatus() === 'polling') {
      this.runStatus.set('cancelled');
    }
  }

  private async runTexts(bridge: BridgeApi, request: Record<string, unknown>): Promise<void> {
    this.runStatus.set('running');
    try {
      const response = JSON.parse(
        await bridge.translateUniAsync(JSON.stringify(request), this.operationId),
      ) as UniSyncResponse;
      this.fileType.set(response.fileType ?? '');
      this.translatedTexts.set(response.translatedTexts ?? []);
      this.usage.set(response.usage ?? null);
      this.requestId.set(response.requestId ?? '');
      this.runStatus.set('done');
    } catch (e) {
      this.fail(this.describeError(e));
    } finally {
      this.stopTimers();
    }
  }

  private async runFile(bridge: BridgeApi, request: Record<string, unknown>): Promise<void> {
    this.runStatus.set('creating');
    let taskId: string;
    try {
      const response = JSON.parse(
        await bridge.createUniTranslationTaskAsync(JSON.stringify(request), this.operationId),
      ) as UniTaskResponse;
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
      this.fail(this.i18n.t('uni-translation.timeout'));
      return;
    }

    let snapshot: UniTaskSnapshot;
    try {
      snapshot = JSON.parse(
        await bridge.getUniTranslationTaskAsync(taskId, newOperationId()),
      ) as UniTaskSnapshot;
    } catch (e) {
      this.fail(this.describeError(e));
      return;
    }

    this.taskStatus.set(snapshot.status);
    this.usage.set(snapshot.usage ?? null);
    switch (snapshot.status) {
      case 'PENDING':
      case 'RUNNING':
        this.schedulePoll(bridge, taskId);
        break;
      case 'SUCCEEDED':
        this.stopTimers();
        if (snapshot.success === false) {
          this.fail(snapshot.message || this.statusLabel(snapshot.status));
          break;
        }

        this.fileType.set(snapshot.fileType ?? '');
        this.translatedFileUrl.set(snapshot.fileUrl ?? '');
        this.requestId.set(snapshot.requestId ?? '');
        this.runStatus.set('done');
        break;
      default:
        this.fail(snapshot.message || this.statusLabel(snapshot.status));
        break;
    }
  }

  private resetOutput(): void {
    this.runStatus.set('idle');
    this.taskStatus.set('');
    this.taskId.set('');
    this.elapsedSeconds.set(0);
    this.translatedTexts.set([]);
    this.translatedFileUrl.set('');
    this.fileType.set('');
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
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
