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

interface ApplicationCallRequest {
  appId: string;
  prompt: string;
  modelId?: string;
  enableThinking?: boolean;
  hasThoughts?: boolean;
  enableWebSearch?: boolean;
  flowStreamMode?: string;
}

interface ApplicationThought {
  thought?: string | null;
  actionType?: string | null;
  actionName?: string | null;
  observation?: string | null;
}

interface ApplicationWorkflowMessage {
  nodeName: string;
  nodeType: string;
  nodeStatus: string;
  content?: string | null;
}

type ApplicationDelta =
  | {
      type: 'delta';
      content?: string;
      thoughts?: ApplicationThought[] | null;
      workflowMessage?: ApplicationWorkflowMessage | null;
      usage?: ApplicationUsageModel | null;
      requestId?: string;
    }
  | { type: 'done' }
  | { type: 'cancelled' }
  | { type: 'error'; message: string };

interface ApplicationUsageModel {
  inputTokens?: number;
  outputTokens?: number;
}

interface TraceEntry {
  kind: 'thought' | 'workflow';
  label: string;
  text: string;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-application',
  templateUrl: './application.html',
  styleUrl: './application.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Application {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly flowStreamModes = ['', 'message_format', 'message_format_plus'];

  // The id of a Bailian application of the visitor, no demo default: applications are personal.
  protected readonly appId = signal('');
  protected readonly prompt = signal('用一句话介绍你自己');
  protected readonly modelId = signal('');
  protected readonly enableThinking = signal(false);
  protected readonly hasThoughts = signal(false);
  protected readonly enableWebSearch = signal(false);
  protected readonly flowStreamMode = signal('');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly trace = signal<TraceEntry[]>([]);
  protected readonly usage = signal<ApplicationUsageModel | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasTrace = computed(() => this.trace().length > 0);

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
    if (this.appId().trim().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('application.needAppId'));
      return;
    }

    const request: ApplicationCallRequest = {
      appId: this.appId().trim(),
      prompt: this.prompt(),
    };
    if (this.modelId().trim().length > 0) {
      request.modelId = this.modelId().trim();
    }
    if (this.enableThinking()) {
      request.enableThinking = true;
    }
    if (this.hasThoughts()) {
      request.hasThoughts = true;
    }
    if (this.enableWebSearch()) {
      request.enableWebSearch = true;
    }
    if (this.flowStreamMode().length > 0) {
      request.flowStreamMode = this.flowStreamMode();
    }

    this.operationId = newOperationId();
    this.content.set('');
    this.trace.set([]);
    this.usage.set(null);
    this.errorMessage.set('');
    this.requestId.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      await bridge.callApplicationAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk) as ApplicationDelta;
        switch (event.type) {
          case 'delta': {
            if (event.content !== undefined && event.content !== null && event.content.length > 0) {
              this.content.update((current) => current + event.content);
            }
            for (const thought of event.thoughts ?? []) {
              this.appendThought(thought);
            }
            if (event.workflowMessage != null) {
              this.appendWorkflowMessage(event.workflowMessage);
            }
            if (event.usage) {
              this.usage.set(event.usage);
            }
            if (event.requestId) {
              this.requestId.set(event.requestId);
            }
            break;
          }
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

  private appendThought(thought: ApplicationThought): void {
    const parts = [thought.thought, thought.observation]
      .filter((part): part is string => typeof part === 'string' && part.length > 0)
      .join('\n');
    if (parts.length === 0) {
      return;
    }

    const label = thought.actionName || thought.actionType || '';
    this.trace.update((current) => [
      ...current,
      { kind: 'thought', label, text: parts.slice(-2000) },
    ]);
  }

  private appendWorkflowMessage(message: ApplicationWorkflowMessage): void {
    const text = (message.content ?? '').trim();
    if (text.length === 0 && message.nodeStatus === 'executing') {
      return;
    }

    const label = `${message.nodeName} (${message.nodeType}) · ${message.nodeStatus}`;
    this.trace.update((current) => [
      ...current,
      { kind: 'workflow', label, text: text.slice(0, 2000) },
    ]);
  }
}
