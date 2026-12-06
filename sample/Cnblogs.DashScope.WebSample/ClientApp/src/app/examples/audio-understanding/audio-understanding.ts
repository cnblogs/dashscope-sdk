import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

interface AudioUnderstandingResult {
  content: string | null;
  usage: {
    inputTokens?: number;
    outputTokens?: number;
    totalTokens?: number | null;
    audioTokens?: number | null;
  } | null;
}

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

/** Audio understanding: an audio clip plus a question, the model answers with text. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-audio-understanding',
  templateUrl: './audio-understanding.html',
  styleUrl: './audio-understanding.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AudioUnderstanding {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen3.8-omni-flash', 'qwen3.5-omni-plus'];

  protected readonly model = signal('qwen3.8-omni-flash');
  protected readonly audioUrl = signal(
    'https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3',
  );
  protected readonly question = signal('这段音频里说了什么？');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly usage = signal<AudioUnderstandingResult['usage']>(null);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(() => this.content().length > 0);

  private operationId = '';
  private cancelRequested = false;

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const url = this.audioUrl().trim();
    if (url.length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('audio-understanding.urlHint'));
      return;
    }

    const request = {
      model: this.model(),
      question: this.question(),
      audioUrl: url,
    };

    this.operationId = newOperationId();
    this.cancelRequested = false;
    this.content.set('');
    this.usage.set(null);
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const result = JSON.parse(
        await bridge.getMultimodalGenerationAsync(JSON.stringify(request), this.operationId),
      ) as AudioUnderstandingResult;
      this.content.set(result.content ?? '');
      this.usage.set(result.usage);
      this.status.set('done');
    } catch (e) {
      if (this.cancelRequested) {
        this.status.set('cancelled');
        return;
      }

      this.status.set('error');
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }
  }

  protected cancel(): void {
    this.cancelRequested = true;
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
  }
}
