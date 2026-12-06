import {
  ChangeDetectionStrategy,
  Component,
  OnDestroy,
  computed,
  inject,
  signal,
} from '@angular/core';
import { parseStreamEvent, newOperationId } from '../../core/dotnet/bridge-api';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { startMicCapture, MicCapture } from '../../shared/media/mic-capture';
import { strings } from './i18n';
import { csharpSnippet } from './code';

type RecognitionStatus = 'idle' | 'starting' | 'running' | 'stopped' | 'error';

/** Realtime ASR: the mic streams PCM through the .NET bridge into the recognition websocket. */
@Component({
  imports: [CodeBlock],
  selector: 'app-asr-realtime',
  templateUrl: './asr-realtime.html',
  styleUrl: './asr-realtime.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AsrRealtime implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = ['qwen-audio-3.1-asr-flash-streaming', 'paraformer-realtime-v2'];
  protected readonly model = signal('qwen-audio-3.1-asr-flash-streaming');

  protected readonly status = signal<RecognitionStatus>('idle');
  protected readonly committed = signal('');
  protected readonly interim = signal('');
  protected readonly errorMessage = signal('');
  protected readonly elapsedSeconds = signal(0);

  protected readonly isRunning = computed(
    () => this.status() === 'running' || this.status() === 'starting',
  );

  private operationId = '';
  private mic?: MicCapture;
  private ticker?: ReturnType<typeof setInterval>;

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async start(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    this.status.set('starting');
    this.committed.set('');
    this.interim.set('');
    this.errorMessage.set('');
    this.elapsedSeconds.set(0);

    let mic: MicCapture;
    try {
      mic = await startMicCapture((pcmBase64) => void this.sendAudio(pcmBase64));
    } catch {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('asr-realtime.micDenied'));
      return;
    }

    this.mic = mic;
    this.operationId = newOperationId();
    this.ticker = setInterval(() => this.elapsedSeconds.update((s) => s + 1), 1000);

    try {
      const bridge = await this.dotnet.load();
      await bridge.startSpeechRecognitionAsync(
        JSON.stringify({ model: this.model(), sampleRate: 16000 }),
        this.operationId,
        (chunk) => this.handleEvent(chunk),
      );
    } catch (e) {
      this.status.set('error');
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }

    this.teardownMic();
    if (this.status() === 'running' || this.status() === 'starting') {
      this.status.set('stopped');
    }
  }

  protected selectModel(event: Event): void {
    this.model.set((event.target as HTMLSelectElement).value);
  }

  protected stop(): void {
    this.teardownMic();
    this.dotnet
      .load()
      .then((bridge) => bridge.stopSpeechRecognitionAsync(this.operationId))
      .catch(() => {
        /* the session unrolls on its own when the runtime is gone */
      });
  }

  private async sendAudio(pcmBase64: string): Promise<void> {
    if (this.status() !== 'running') {
      return;
    }

    const bridge = await this.dotnet.load();
    await bridge.sendSpeechRecognitionAudioAsync(this.operationId, pcmBase64);
  }

  private handleEvent(chunk: string): void {
    const event = parseStreamEvent(chunk);
    switch (event.type) {
      case 'started':
        this.status.set('running');
        break;
      case 'asr':
        if (event.sentenceEnd === true) {
          this.committed.update((current) => current + (event.text ?? ''));
          this.interim.set('');
        } else {
          this.interim.set(event.text ?? '');
        }
        break;
      case 'done':
        this.status.set('stopped');
        this.teardownMic();
        break;
      case 'cancelled':
        this.status.set('stopped');
        this.teardownMic();
        break;
      case 'error':
        this.status.set('error');
        this.errorMessage.set(event.message);
        this.teardownMic();
        break;
    }
  }

  private teardownMic(): void {
    this.mic?.stop();
    this.mic = undefined;
    if (this.ticker !== undefined) {
      clearInterval(this.ticker);
      this.ticker = undefined;
    }
  }

  ngOnDestroy(): void {
    this.stop();
  }
}
