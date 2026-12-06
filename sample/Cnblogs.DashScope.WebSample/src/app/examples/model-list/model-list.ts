import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'error';

interface ModelCatalogQuery {
  name?: string;
  capability?: string;
  pageNo: number;
  pageSize: number;
}

interface ModelCatalogEntry {
  model: string;
  name: string;
  provider: string;
  capabilities: string[];
  features: string[];
  contextWindow?: number | null;
  maxInputTokens?: number | null;
  maxOutputTokens?: number | null;
  publishedTime?: string | null;
}

interface ModelCatalogResponse {
  requestId: string;
  total: number;
  pageNo: number;
  pageSize: number;
  models: ModelCatalogEntry[];
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-model-list',
  templateUrl: './model-list.html',
  styleUrl: './model-list.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ModelList {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly capabilities = ['', 'TG', 'Reasoning', 'VU', 'IG'];
  protected readonly pageSizes = [10, 20, 50, 100, 200];

  protected readonly name = signal('qwen');
  protected readonly capability = signal('');
  protected readonly pageNo = signal(1);
  protected readonly pageSize = signal(20);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly models = signal<ModelCatalogEntry[]>([]);
  protected readonly total = signal(0);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly totalPages = computed(() =>
    this.total() === 0 ? 1 : Math.ceil(this.total() / this.pageSize()),
  );

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const request: ModelCatalogQuery = {
      pageNo: Math.max(1, Math.floor(this.pageNo()) || 1),
      pageSize: this.pageSize(),
    };
    if (this.name().trim().length > 0) {
      request.name = this.name().trim();
    }
    if (this.capability().length > 0) {
      request.capability = this.capability();
    }

    this.status.set('running');
    this.errorMessage.set('');

    try {
      const bridge = await this.dotnet.load();
      this.operationId = newOperationId();
      const response = JSON.parse(
        await bridge.listModelsAsync(JSON.stringify(request), this.operationId),
      ) as ModelCatalogResponse;
      this.models.set(response.models);
      this.total.set(response.total);
      this.requestId.set(response.requestId);
      if (this.pageNo() !== response.pageNo) {
        this.pageNo.set(response.pageNo);
      }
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

  protected turnPage(delta: number): void {
    const next = this.pageNo() + delta;
    if (next < 1 || (this.total() > 0 && next > this.totalPages())) {
      return;
    }

    this.pageNo.set(next);
    void this.run();
  }

  private operationId = '';
}
