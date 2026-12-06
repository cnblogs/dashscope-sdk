import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  ElementRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import {
  ChatCompletionRequest,
  ChatMessage,
  newOperationId,
  parseStreamEvent,
  Usage,
} from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

interface ChatTurn {
  role: 'user' | 'assistant';
  content: string;
  reasoning: string;
  usage: Usage | null;
  requestId: string;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-multi-turn-chat',
  templateUrl: './multi-turn-chat.html',
  styleUrl: './multi-turn-chat.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MultiTurnChat {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, the other qwen models by the multimodal
  // generation endpoint: the backend picks the endpoint by the model
  protected readonly models = ['qwen3.7-max', 'qwen3.7-plus', 'qwen3.8-flash', 'qwen4-max'];

  protected readonly model = signal('qwen3.7-max');
  protected readonly systemPrompt = signal('');
  protected readonly enableThinking = signal(false);
  protected readonly input = signal('');

  protected readonly turns = signal<ChatTurn[]>([]);
  protected readonly streamingContent = signal('');
  protected readonly streamingReasoning = signal('');
  protected readonly status = signal<RunStatus>('idle');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly isEmpty = computed(
    () => this.turns().length === 0 && this.isRunning() === false,
  );
  protected readonly canSend = computed(
    () => this.isRunning() === false && this.input().trim().length > 0,
  );

  private readonly scroller = viewChild<ElementRef<HTMLDivElement>>('scroller');
  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
    effect(() => {
      // Keep the latest message in view while the conversation grows or streams.
      const position =
        this.turns().length + this.streamingContent().length + this.streamingReasoning().length;
      const element = this.scroller()?.nativeElement;
      if (element && position > 0) {
        element.scrollTop = element.scrollHeight;
      }
    });
  }

  protected async send(): Promise<void> {
    const message = this.input().trim();
    if (message.length === 0 || this.isRunning()) {
      return;
    }

    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const history: ChatMessage[] = this.turns().map((turn) => ({
      role: turn.role,
      content: turn.content,
    }));
    const system = this.systemPrompt().trim();
    const request: ChatCompletionRequest = {
      model: this.model(),
      messages:
        system.length > 0
          ? [{ role: 'system', content: system }, ...history, { role: 'user', content: message }]
          : [...history, { role: 'user', content: message }],
      enableThinking: this.enableThinking(),
    };

    this.operationId = newOperationId();
    this.turns.update((current) => [
      ...current,
      { role: 'user', content: message, reasoning: '', usage: null, requestId: '' },
    ]);
    this.input.set('');
    this.streamingContent.set('');
    this.streamingReasoning.set('');
    this.errorMessage.set('');
    this.status.set('running');

    let reply = '';
    let reasoning = '';
    let usage: Usage | null = null;
    let requestId = '';
    try {
      const bridge = await this.dotnet.load();
      await bridge.chatCompletionAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.reasoning) {
              reasoning += event.reasoning;
              this.streamingReasoning.set(reasoning);
            }
            if (event.content) {
              reply += event.content;
              this.streamingContent.set(reply);
            }
            if (event.usage) {
              usage = event.usage;
            }
            if (event.requestId) {
              requestId = event.requestId;
            }
            break;
          case 'done':
            this.finishTurn(reply, reasoning, usage, requestId);
            this.status.set('done');
            break;
          case 'cancelled':
            this.finishTurn(reply, reasoning, usage, requestId);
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
        this.finishTurn(reply, reasoning, usage, requestId);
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

  protected newConversation(): void {
    this.turns.set([]);
    this.streamingContent.set('');
    this.streamingReasoning.set('');
    this.status.set('idle');
    this.errorMessage.set('');
  }

  private finishTurn(
    reply: string,
    reasoning: string,
    usage: Usage | null,
    requestId: string,
  ): void {
    if (reply.length > 0) {
      this.turns.update((current) => [
        ...current,
        { role: 'assistant', content: reply, reasoning, usage, requestId },
      ]);
    }

    this.streamingContent.set('');
    this.streamingReasoning.set('');
  }
}
