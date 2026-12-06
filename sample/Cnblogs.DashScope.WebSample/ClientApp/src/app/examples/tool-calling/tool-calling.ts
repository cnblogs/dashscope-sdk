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

interface ToolOption {
  id: 'weather' | 'calculate' | 'time';
  labelKey: string;
  signatureKey: string;
}

interface TraceStep {
  kind: 'tool_call' | 'tool_result';
  name: string;
  arguments?: string;
  result?: string;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-tool-calling',
  templateUrl: './tool-calling.html',
  styleUrl: './tool-calling.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ToolCalling {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, the other qwen models by the multimodal
  // generation endpoint: the backend picks the endpoint by the model
  protected readonly models = ['qwen3.7-max', 'qwen3.7-plus', 'qwen3.8-flash', 'qwen4-max'];
  protected readonly toolOptions: ToolOption[] = [
    {
      id: 'weather',
      labelKey: 'tool-calling.toolWeather',
      signatureKey: 'tool-calling.toolWeatherSignature',
    },
    {
      id: 'calculate',
      labelKey: 'tool-calling.toolCalculate',
      signatureKey: 'tool-calling.toolCalculateSignature',
    },
    {
      id: 'time',
      labelKey: 'tool-calling.toolTime',
      signatureKey: 'tool-calling.toolTimeSignature',
    },
  ];

  protected readonly model = signal('qwen3.7-max');
  protected readonly question = signal('杭州今天天气怎么样？');
  protected readonly selectedTools = signal<Set<string>>(new Set(['weather', 'calculate', 'time']));

  protected readonly status = signal<RunStatus>('idle');
  protected readonly trace = signal<TraceStep[]>([]);
  protected readonly content = signal('');
  protected readonly reasoning = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.trace().length > 0 || this.content().length > 0 || this.reasoning().length > 0,
  );

  private operationId = '';

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected toggleTool(id: string, checked: boolean): void {
    this.selectedTools.update((current) => {
      const next = new Set(current);
      if (checked) {
        next.add(id);
      } else {
        next.delete(id);
      }

      return next;
    });
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    if (this.selectedTools().size === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('tool-calling.needTool'));
      return;
    }

    try {
      const bridge = await this.dotnet.load();
      const request = {
        model: this.model(),
        question: this.question(),
        tools: [...this.selectedTools()],
      };

      this.operationId = newOperationId();
      this.trace.set([]);
      this.content.set('');
      this.reasoning.set('');
      this.usage.set(null);
      this.requestId.set('');
      this.errorMessage.set('');
      this.status.set('running');

      await bridge.runToolCallingAsync(JSON.stringify(request), this.operationId, (chunk) => {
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
            if (event.usage) {
              this.usage.set(event.usage);
            }
            if (event.requestId) {
              this.requestId.set(event.requestId);
            }
            break;
          case 'event':
            if (event.eventType === 'tool_call' || event.eventType === 'tool_result') {
              const kind: TraceStep['kind'] = event.eventType;
              const data = (event.data ?? {}) as {
                name?: string;
                arguments?: string;
                result?: string;
              };
              const step: TraceStep = {
                kind,
                name: data.name ?? '',
                arguments: data.arguments,
                result: data.result,
              };
              this.trace.update((current) => [...current, step]);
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
