import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'uploading' | 'running' | 'done' | 'cancelled' | 'error';

interface HostedFileUploadResponse {
  fileId: string;
  filename: string;
  bytes: number;
  status: string;
}

interface HostedFileChatRequest {
  model: string;
  fileId: string;
  question: string;
}

interface HostedFileUsage {
  inputTokens?: number;
  outputTokens?: number;
  totalTokens?: number;
}

type HostedFileDelta =
  | { type: 'delta'; content?: string; usage?: HostedFileUsage | null; requestId?: string }
  | { type: 'done' }
  | { type: 'cancelled' }
  | { type: 'error'; message: string };

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-hosted-file',
  templateUrl: './hosted-file.html',
  styleUrl: './hosted-file.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HostedFile {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // qwen-doc-turbo reads one hosted file per request; qwen-long took several, it retires on 2027-03-01
  protected readonly models = ['qwen-doc-turbo'];

  protected readonly model = signal('qwen-doc-turbo');
  protected readonly question = signal('项目经理是谁？合同金额是多少？');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly uploadedFile = signal<HostedFileUploadResponse | null>(null);
  protected readonly content = signal('');
  protected readonly usage = signal<HostedFileUsage | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(
    () => this.status() === 'uploading' || this.status() === 'running',
  );
  protected readonly isUploading = computed(() => this.status() === 'uploading');

  private operationId = '';
  private selectedFile: File | null = null;

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
    if (this.selectedFile != null) {
      // A newly picked file invalidates the previous upload.
      this.uploadedFile.set(null);
    }
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }
    if (this.selectedFile == null && this.uploadedFile() == null) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('hosted-file.needFile'));
      return;
    }

    this.content.set('');
    this.usage.set(null);
    this.errorMessage.set('');
    this.requestId.set('');

    try {
      const bridge = await this.dotnet.load();
      let fileId = this.uploadedFile()?.fileId ?? '';
      if (this.selectedFile != null && fileId.length === 0) {
        this.status.set('uploading');
        const uploadResponse = JSON.parse(
          await bridge.uploadHostedFileAsync(
            JSON.stringify({
              fileBase64: await readFileAsBase64(this.selectedFile),
              filename: this.selectedFile.name,
            }),
            newOperationId(),
          ),
        ) as HostedFileUploadResponse;
        this.uploadedFile.set(uploadResponse);
        fileId = uploadResponse.fileId;
      }

      this.operationId = newOperationId();
      this.status.set('running');
      const request: HostedFileChatRequest = {
        model: this.model(),
        fileId,
        question: this.question(),
      };
      await bridge.hostedFileChatAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk) as HostedFileDelta;
        switch (event.type) {
          case 'delta':
            if (event.content !== undefined && event.content !== null && event.content.length > 0) {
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

async function readFileAsBase64(file: File): Promise<string> {
  const dataUrl = await new Promise<string>((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(reader.result as string);
    reader.onerror = () => reject(reader.error ?? new Error('reading the file failed'));
    reader.readAsDataURL(file);
  });
  const commaAt = dataUrl.indexOf(',');
  return commaAt < 0 ? dataUrl : dataUrl.slice(commaAt + 1);
}
