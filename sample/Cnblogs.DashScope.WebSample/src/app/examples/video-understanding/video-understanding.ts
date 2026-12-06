import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

interface VisionUsage {
  inputTokens?: number;
  outputTokens?: number;
  totalTokens?: number;
  reasoningTokens?: number | null;
  imageTokens?: number | null;
  videoTokens?: number | null;
}

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

/** Video understanding: a public video plus a question, the vl model answers with text. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-video-understanding',
  templateUrl: './video-understanding.html',
  styleUrl: './video-understanding.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VideoUnderstanding {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen3.7-plus'];

  protected readonly model = signal('qwen3.7-plus');
  protected readonly videoUrl = signal(
    'https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20251208/zpupby/3e81ef38-98f0-4d55-bbb6-259334ca18d0.mp4',
  );
  protected readonly fps = signal(2);
  protected readonly maxFrames = signal<number | null>(null);
  protected readonly question = signal('这段视频里发生了什么？');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly usage = signal<VisionUsage | null>(null);
  protected readonly requestId = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(() => this.content().length > 0);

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

    const url = this.videoUrl().trim();
    if (url.length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('video-understanding.needUrl'));
      return;
    }

    const maxFrames = this.maxFrames();
    const request = {
      model: this.model(),
      videoUrl: url,
      question: this.question(),
      fps: this.fps(),
      ...(maxFrames !== null && maxFrames > 0 ? { maxFrames } : {}),
    };

    this.operationId = newOperationId();
    this.content.set('');
    this.usage.set(null);
    this.requestId.set('');
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      await bridge.understandVideoAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.content != null && event.content.length > 0) {
              this.content.update((current) => current + event.content);
            }
            if (event.usage) {
              this.usage.set(event.usage as VisionUsage);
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
