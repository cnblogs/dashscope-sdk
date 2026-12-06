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

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-prefix-completion',
  templateUrl: './prefix-completion.html',
  styleUrl: './prefix-completion.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PrefixCompletion {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // the partial flag lives on both TextChatMessage and MultimodalMessage, this page picks the
  // multimodal endpoint model of the partial mode doc, the bridge routes it there
  protected readonly models = ['qwen3-vl-plus'];

  protected readonly model = signal('qwen3-vl-plus');
  protected readonly prompt = signal('请补全这个 C# 函数，不要添加其他内容');
  protected readonly prefix = signal('public int Fibonacci(int n)');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly continuation = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly fullText = computed(() => this.prefix() + this.continuation());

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
      prompt: this.prompt(),
      prefix: this.prefix(),
    };

    this.operationId = newOperationId();
    this.continuation.set('');
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.status.set('running');

    let reply = '';
    try {
      const bridge = await this.dotnet.load();
      await bridge.continuePrefixAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.content) {
              reply += event.content;
              this.continuation.set(reply);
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
