import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

interface RerankResult {
  index: number;
  relevanceScore: number;
  document?: string;
}

interface RerankResponse {
  results: RerankResult[];
  usage?: { totalTokens?: number } | null;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-rerank',
  templateUrl: './rerank.html',
  styleUrl: './rerank.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Rerank {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = [
    'qwen3-rerank',
    'qwen3.7-text-rerank',
    'gte-rerank-v2',
    'qwen3-vl-rerank',
  ];

  protected readonly model = signal('qwen3-rerank');
  protected readonly query = signal('什么是文本重排模型？');
  protected readonly documents = signal(
    '文本重排模型根据查询与文档的相关性对候选文档重新排序。\n' +
      '向量检索通过余弦相似度从候选集中粗筛出相关文档。\n' +
      '语音合成模型可以把文字转换为自然流畅的语音。\n' +
      '图像生成模型根据提示词创作出各种风格的图片。',
  );

  protected readonly status = signal<RunStatus>('idle');
  protected readonly results = signal<RerankResult[]>([]);
  protected readonly totalTokens = signal<number | null>(null);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async run(): Promise<void> {
    if (!this.apiKeyStore.hasKey()) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const documents = this.documentList();
    if (this.query().trim().length === 0 || documents.length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('rerank.needInput'));
      return;
    }

    const request = { model: this.model(), query: this.query(), documents };

    this.operationId = newOperationId();
    this.results.set([]);
    this.totalTokens.set(null);
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const responseJson = await bridge.rerankDocumentsAsync(
        JSON.stringify(request),
        this.operationId,
      );
      const response = JSON.parse(responseJson) as RerankResponse;
      this.results.set(response.results);
      this.totalTokens.set(response.usage?.totalTokens ?? null);
      if (this.status() === 'running') {
        this.status.set('done');
      }
    } catch (e) {
      if (this.status() === 'running') {
        this.status.set('error');
        this.errorMessage.set(e instanceof Error ? e.message : String(e));
      }
    }
  }

  protected cancel(): void {
    this.status.set('cancelled');
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
  }

  protected scorePercent(score: number): number {
    return Math.max(0, Math.min(1, score)) * 100;
  }

  private documentList(): string[] {
    return this.documents()
      .split('\n')
      .map((line) => line.trim())
      .filter((line) => line.length > 0);
  }
}
