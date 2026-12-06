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

interface Preset {
  id: 'extract' | 'sentiment' | 'custom';
  instruction: string;
  input: string;
  schema: string;
}

const PRESETS: Preset[] = [
  {
    id: 'extract',
    instruction: '从文本中提取姓名和城市，以 JSON 输出，格式为 {"name":"...","city":"..."}',
    input: '张三住在杭州，李四住在上海。请提取第一个人的信息。',
    schema: '',
  },
  {
    id: 'sentiment',
    instruction:
      '对输入文本做情感分类，以 JSON 输出，格式为 {"sentiment":"positive|neutral|negative","confidence":0到1之间的小数}',
    input: '这家店的菜品非常好吃，服务也很贴心，下次还会再来！',
    schema: '',
  },
  {
    id: 'custom',
    instruction: '按给定的 JSON Schema 输出结果，不要输出 schema 之外的字段。',
    input: '一本书名为《三体》，作者刘慈欣，2008 年出版。',
    schema: `{
  "type": "object",
  "properties": {
    "title": { "type": "string" },
    "author": { "type": "string" },
    "year": { "type": "number" }
  },
  "required": ["title", "author", "year"],
  "additionalProperties": false
}`,
  },
];

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-structured-output',
  templateUrl: './structured-output.html',
  styleUrl: './structured-output.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StructuredOutput {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen3.7-max is served by the text generation endpoint, the other qwen models by the multimodal
  // generation endpoint: the backend picks the endpoint by the model
  protected readonly models = ['qwen3.7-max', 'qwen3.7-plus', 'qwen3.8-flash', 'qwen4-max'];
  protected readonly presets = PRESETS;

  protected readonly model = signal('qwen3.7-max');
  protected readonly presetId = signal<Preset['id']>('extract');
  protected readonly instruction = signal(PRESETS[0].instruction);
  protected readonly input = signal(PRESETS[0].input);
  protected readonly schema = signal(PRESETS[0].schema);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly raw = signal('');
  protected readonly parsed = signal<string | null>(null);
  protected readonly parseOk = signal(false);
  protected readonly usage = signal<Usage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly pretty = computed(() => (this.parseOk() ? (this.parsed() ?? '') : this.raw()));
  protected readonly hasSchema = computed(() => this.schema().trim().length > 0);

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected applyPreset(id: Preset['id']): void {
    const preset = this.presets.find((p) => p.id === id) ?? PRESETS[0];
    this.presetId.set(id);
    this.instruction.set(preset.instruction);
    this.input.set(preset.input);
    this.schema.set(preset.schema);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const schema = this.schema().trim();
    const request = {
      model: this.model(),
      instruction: this.instruction(),
      input: this.input(),
      ...(schema.length > 0 ? { schema } : {}),
    };

    const operationId = newOperationId();
    this.raw.set('');
    this.parsed.set(null);
    this.parseOk.set(false);
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.status.set('running');

    let reply = '';
    try {
      const bridge = await this.dotnet.load();
      await bridge.generateStructuredOutputAsync(JSON.stringify(request), operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.content) {
              reply += event.content;
              this.raw.set(reply);
            }
            if (event.usage) {
              this.usage.set(event.usage);
            }
            if (event.requestId) {
              this.requestId.set(event.requestId);
            }
            break;
          case 'done':
            this.parse(reply);
            this.status.set('done');
            break;
          case 'cancelled':
            this.parse(reply);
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
        this.parse(reply);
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

  private parse(reply: string): void {
    if (reply.trim().length === 0) {
      return;
    }

    try {
      const value: unknown = JSON.parse(reply);
      this.parsed.set(JSON.stringify(value, null, 2));
      this.parseOk.set(true);
    } catch {
      this.parseOk.set(false);
    }
  }
}
