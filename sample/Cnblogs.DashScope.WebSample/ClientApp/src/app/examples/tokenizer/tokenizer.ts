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

interface TokenizationRequest {
  model: string;
  text: string;
}

interface TokenizationResponse {
  requestId: string;
  inputTokens?: number | null;
  tokenIds: number[];
  tokens: string[];
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-tokenizer',
  templateUrl: './tokenizer.html',
  styleUrl: './tokenizer.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Tokenizer {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // the tokenizer endpoint serves these three models only, and they retire on 2027-03-01
  protected readonly models = ['qwen-plus', 'qwen-max', 'qwen-turbo'];

  protected readonly model = signal('qwen-plus');
  protected readonly text = signal('代码改变世界');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly tokenRows = signal<{ token: string; id: number }[]>([]);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly tokenCount = computed(() => this.tokenRows().length);

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }
    if (this.text().trim().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('tokenizer.needText'));
      return;
    }

    const request: TokenizationRequest = { model: this.model(), text: this.text() };

    this.operationId = newOperationId();
    this.tokenRows.set([]);
    this.errorMessage.set('');
    this.requestId.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const response = JSON.parse(
        await bridge.tokenizeTextAsync(JSON.stringify(request), this.operationId),
      ) as TokenizationResponse;
      const ids = response.tokenIds ?? [];
      const tokens = response.tokens ?? [];
      this.tokenRows.set(tokens.map((token, index) => ({ token, id: ids[index] ?? -1 })));
      this.requestId.set(response.requestId);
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
    this.status.set('done');
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
  }
}
