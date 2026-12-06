import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

interface CodeInterpreterUsage {
  inputTokens?: number;
  outputTokens?: number;
  reasoningTokens?: number | null;
  totalTokens?: number;
  codeInterpreterCalls?: number;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-code-interpreter',
  templateUrl: './code-interpreter.html',
  styleUrl: './code-interpreter.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CodeInterpreter {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, qwen3.7-plus / qwen3.7-flash by the
  // multimodal generation endpoint (the backend picks it by the model); the qwen3.8 and qwen4
  // models do not support the code interpreter
  protected readonly models = ['qwen3.7-max', 'qwen3.7-plus', 'qwen3.7-flash'];

  protected readonly model = signal('qwen3.7-max');
  protected readonly question = signal('123的21次方是多少？');
  // the model reaches for the interpreter while it thinks: with thinking off it answers from memory
  protected readonly enableThinking = signal(true);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly code = signal('');
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<CodeInterpreterUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.code().length > 0 || this.content().length > 0 || this.reasoning().length > 0,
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
      const request = {
        model: this.model(),
        question: this.question(),
        enableThinking: this.enableThinking(),
      };

      this.operationId = newOperationId();
      this.code.set('');
      this.content.set('');
      this.reasoning.set('');
      this.usage.set(null);
      this.requestId.set('');
      this.errorMessage.set('');
      this.status.set('running');

      await bridge.runCodeInterpreterAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (
              event.reasoning !== null &&
              event.reasoning !== undefined &&
              event.reasoning.length > 0
            ) {
              this.reasoning.update((current) => current + event.reasoning);
            }
            if (event.content !== null && event.content !== undefined && event.content.length > 0) {
              this.content.update((current) => current + event.content);
            }
            if (event.requestId) {
              this.requestId.set(event.requestId);
            }
            break;
          case 'event':
            if (event.eventType === 'code') {
              const data = (event.data ?? {}) as { code?: string };
              this.code.set(data.code ?? '');
            } else if (event.eventType === 'usage') {
              this.usage.set((event.data ?? {}) as CodeInterpreterUsage);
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
