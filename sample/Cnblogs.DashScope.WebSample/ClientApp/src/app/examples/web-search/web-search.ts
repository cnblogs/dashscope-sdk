import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent, Usage } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

interface SearchSource {
  index: number;
  title: string;
  siteName: string;
  icon: string;
  url: string;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-web-search',
  templateUrl: './web-search.html',
  styleUrl: './web-search.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WebSearch {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, the other qwen models by the multimodal
  // generation endpoint: the backend picks the endpoint by the model
  protected readonly models = ['qwen3.7-max', 'qwen3.7-plus', 'qwen3.8-flash', 'qwen4-max'];
  protected readonly strategies = ['turbo', 'standard', 'max'];

  protected readonly model = signal('qwen3.7-max');
  protected readonly question = signal('今天杭州的天气怎么样？');
  protected readonly strategy = signal('standard');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly answer = signal('');
  protected readonly sources = signal<SearchSource[]>([]);
  protected readonly searchCount = signal<number | null>(null);
  protected readonly usage = signal<Usage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(() => this.answer().length > 0 || this.isRunning());

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const request = {
      model: this.model(),
      question: this.question(),
      strategy: this.strategy(),
    };

    this.operationId = newOperationId();
    this.answer.set('');
    this.sources.set([]);
    this.searchCount.set(null);
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.status.set('running');

    let reply = '';
    try {
      const bridge = await this.dotnet.load();
      await bridge.searchWebAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'event':
            if (event.eventType === 'search' && event.data) {
              const results = event.data['results'];
              if (Array.isArray(results)) {
                this.sources.set(results as SearchSource[]);
              }
            } else if (event.eventType === 'searchUsage' && event.data) {
              const count = event.data['count'];
              if (typeof count === 'number') {
                this.searchCount.set(count);
              }
            }
            break;
          case 'delta':
            if (event.content) {
              reply += event.content;
              this.answer.set(reply);
            }
            if (event.usage) {
              this.usage.set(event.usage);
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

  private operationId = '';
}
