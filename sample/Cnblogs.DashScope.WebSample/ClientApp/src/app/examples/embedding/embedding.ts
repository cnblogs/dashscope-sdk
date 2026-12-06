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

interface EmbeddingUsage {
  inputTokens?: number;
  totalTokens?: number;
}

interface EmbeddingsResponse {
  vectors: number[][];
  usage?: EmbeddingUsage | null;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-embedding',
  templateUrl: './embedding.html',
  styleUrl: './embedding.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Embedding {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = [
    'text-embedding-v4',
    'text-embedding-v3',
    'qwen3.7-text-embedding',
    'qwen3.7-text-embedding-flash',
  ];

  protected readonly model = signal('text-embedding-v4');
  protected readonly text1 = signal('机器学习是人工智能的一个分支，它让计算机从数据中学习规律。');
  protected readonly text2 = signal('深度学习通过多层神经网络提取特征，是当前 AI 浪潮的核心技术。');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly vectors = signal<number[][]>([]);
  protected readonly usage = signal<EmbeddingUsage | null>(null);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly dimensions = computed(() => this.vectors()[0]?.length ?? 0);
  protected readonly preview = computed(() => this.vectors().map((vector) => vector.slice(0, 8)));
  protected readonly similarity = computed(() =>
    cosineSimilarity(this.vectors()[0], this.vectors()[1]),
  );
  protected readonly similarityText = computed(() => {
    const similarity = this.similarity();
    return similarity === null ? '-' : similarity.toFixed(4);
  });
  protected readonly similarityPercent = computed(() => {
    const similarity = this.similarity();
    if (similarity === null) {
      return 0;
    }
    return Math.max(0, Math.min(1, similarity)) * 100;
  });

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
    if (this.text1().trim().length === 0 || this.text2().trim().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('embedding.needTwoTexts'));
      return;
    }

    const request = { model: this.model(), texts: [this.text1(), this.text2()] };

    this.operationId = newOperationId();
    this.vectors.set([]);
    this.usage.set(null);
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const responseJson = await bridge.getEmbeddingsAsync(
        JSON.stringify(request),
        this.operationId,
      );
      const response = JSON.parse(responseJson) as EmbeddingsResponse;
      this.vectors.set(response.vectors);
      this.usage.set(response.usage ?? null);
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
}

function cosineSimilarity(a: number[] | undefined, b: number[] | undefined): number | null {
  if (a === undefined || b === undefined || a.length === 0 || a.length !== b.length) {
    return null;
  }

  let dot = 0;
  let normA = 0;
  let normB = 0;
  for (let i = 0; i < a.length; i++) {
    dot += a[i] * b[i];
    normA += a[i] * a[i];
    normB += b[i] * b[i];
  }
  const norm = Math.sqrt(normA) * Math.sqrt(normB);
  return norm === 0 ? null : dot / norm;
}
