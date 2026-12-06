import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId, parseStreamEvent, Usage } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';
type MediaType = 'audio' | 'video';

const DEFAULT_AUDIO_URL =
  'https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav';

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-livetranslate-file',
  templateUrl: './livetranslate-file.html',
  styleUrl: './livetranslate-file.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LivetranslateFile {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly mediaTypes: MediaType[] = ['audio', 'video'];
  protected readonly audioFormats = ['wav', 'mp3'];
  protected readonly languages = ['', 'zh', 'en', 'ja', 'ko', 'de', 'fr', 'ru'];

  protected readonly mediaType = signal<MediaType>('audio');
  protected readonly mediaUrl = signal(DEFAULT_AUDIO_URL);
  protected readonly audioFormat = signal('wav');
  protected readonly sourceLang = signal('');
  protected readonly targetLang = signal('en');
  protected readonly audioOutput = signal(false);

  protected readonly status = signal<RunStatus>('idle');
  protected readonly content = signal('');
  protected readonly audioObjectUrl = signal('');
  protected readonly usage = signal<Usage | null>(null);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasOutput = computed(
    () => this.content().length > 0 || this.audioObjectUrl().length > 0,
  );

  private operationId = '';
  private audioChunks: BlobPart[] = [];

  constructor() {
    this.i18n.registerExample(strings);
    inject(DestroyRef).onDestroy(() => this.revokeAudioUrl());
  }

  protected setMediaType(type: MediaType): void {
    this.mediaType.set(type);
    if (type === 'video') {
      // The sample video of the official doc (a Spring Festival clip).
      this.mediaUrl.set(
        'https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20241115/cqqkru/1.mp4',
      );
      this.audioOutput.set(false);
    } else if (this.mediaUrl().includes('/1.mp4')) {
      this.mediaUrl.set(DEFAULT_AUDIO_URL);
      this.audioFormat.set('wav');
    }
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
        mediaUrl: this.mediaUrl().trim(),
        mediaType: this.mediaType(),
        audioFormat: this.mediaType() === 'audio' ? this.audioFormat() : undefined,
        sourceLang: this.sourceLang().trim().length > 0 ? this.sourceLang().trim() : undefined,
        targetLang: this.targetLang().trim(),
        audioOutput: this.mediaType() === 'audio' ? this.audioOutput() : false,
      };

      this.operationId = newOperationId();
      this.revokeAudioUrl();
      this.audioChunks = [];
      this.content.set('');
      this.usage.set(null);
      this.errorMessage.set('');
      this.status.set('running');

      await bridge.translateMediaAsync(JSON.stringify(request), this.operationId, (chunk) => {
        const event = parseStreamEvent(chunk);
        switch (event.type) {
          case 'delta':
            if (event.content && event.content.length > 0) {
              this.content.update((current) => current + event.content);
            }
            if (event.usage) {
              this.usage.set(event.usage);
            }
            break;
          case 'audio':
            this.audioChunks.push(this.decodeBase64(event.audioBase64));
            break;
          case 'done':
            if (this.audioChunks.length > 0) {
              const blob = new Blob(this.audioChunks, { type: 'audio/wav' });
              this.audioObjectUrl.set(URL.createObjectURL(blob));
            }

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

  /** Decode one base64 wav chunk; the chunks are joined after decoding, not as base64. */
  private decodeBase64(base64: string): ArrayBuffer {
    const binary = atob(base64);
    const buffer = new ArrayBuffer(binary.length);
    const bytes = new Uint8Array(buffer);
    for (let i = 0; i < binary.length; i++) {
      bytes[i] = binary.charCodeAt(i);
    }

    return buffer;
  }

  private revokeAudioUrl(): void {
    const url = this.audioObjectUrl();
    if (url.length > 0) {
      URL.revokeObjectURL(url);
      this.audioObjectUrl.set('');
    }
  }
}
