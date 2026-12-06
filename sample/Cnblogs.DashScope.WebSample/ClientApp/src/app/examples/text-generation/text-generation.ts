import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import {
  ChatCompletionRequest,
  newOperationId,
  parseStreamEvent,
  Usage,
} from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-text-generation',
  templateUrl: './text-generation.html',
  styleUrl: './text-generation.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TextGeneration {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, the other qwen models by the multimodal
  // generation endpoint: the backend picks the endpoint by the model
  protected readonly models = [
    'qwen3.7-max',
    'qwen3.7-plus',
    'qwen3.8-flash',
    'qwen4-max',
    'deepseek-v4-flash-0731',
    'deepseek-v4-pro',
  ];

  protected readonly model = signal('qwen3.7-max');
  protected readonly prompt = signal('用一句话介绍你自己');
  protected readonly temperature = signal(0.7);
  protected readonly maxTokens = signal(2048);
  protected readonly enableThinking = signal(true);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.content().length > 0 || this.reasoning().length > 0,
  );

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

    try {
      const bridge = await this.dotnet.load();
      const request: ChatCompletionRequest = {
        model: this.model(),
        messages: [{ role: 'user', content: this.prompt() }],
        temperature: this.temperature(),
        maxTokens: this.maxTokens(),
        enableThinking: this.enableThinking(),
      };

      this.operationId = newOperationId();
      this.content.set('');
      this.reasoning.set('');
      this.usage.set(null);
      this.errorMessage.set('');
      this.requestId.set('');
      this.status.set('running');

      await bridge.chatCompletionAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            // a missing part arrives as null (no reasoning while thinking is off)
            if (event.reasoning) {
              this.reasoning.update((current) => current + event.reasoning);
            }
            if (event.content) {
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
