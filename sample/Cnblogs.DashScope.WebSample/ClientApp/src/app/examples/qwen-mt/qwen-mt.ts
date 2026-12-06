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

interface TermPair {
  source: string;
  target: string;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-qwen-mt',
  templateUrl: './qwen-mt.html',
  styleUrl: './qwen-mt.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QwenMt {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen-mt-flash', 'qwen-mt-plus', 'qwen-mt-lite'];
  protected readonly languages = ['auto', 'zh', 'en', 'ja', 'ko', 'de', 'fr', 'ru'];

  protected readonly model = signal('qwen-mt-flash');
  protected readonly text = signal('机器学习正在改变世界。');
  protected readonly sourceLang = signal('auto');
  protected readonly targetLang = signal('en');
  protected readonly domains = signal('');
  protected readonly terms = signal<TermPair[]>([]);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(() => this.content().length > 0);

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected addTerm(): void {
    this.terms.update((current) => [...current, { source: '', target: '' }]);
  }

  protected removeTerm(index: number): void {
    this.terms.update((current) => current.filter((_, i) => i !== index));
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    if (this.text().trim().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('qwen-mt.emptyText'));
      return;
    }

    try {
      const bridge = await this.dotnet.load();
      const request = {
        model: this.model(),
        text: this.text(),
        sourceLang: this.sourceLang(),
        targetLang: this.targetLang(),
        domains: this.domains().trim().length > 0 ? this.domains().trim() : undefined,
        terms: this.terms()
          .filter((term) => term.source.trim().length > 0 && term.target.trim().length > 0)
          .map((term) => ({ source: term.source.trim(), target: term.target.trim() })),
      };

      this.operationId = newOperationId();
      this.content.set('');
      this.usage.set(null);
      this.requestId.set('');
      this.errorMessage.set('');
      this.status.set('running');

      await bridge.translateTextAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.content && event.content.length > 0) {
              this.content.update((current) => current + event.content);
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
}
