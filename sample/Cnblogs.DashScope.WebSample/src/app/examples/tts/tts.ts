import {
  ChangeDetectionStrategy,
  Component,
  OnDestroy,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

interface SpeechSynthesisResult {
  audioBase64: string;
  mimeType: string;
  usage: {
    characters?: number;
    inputTokens?: number | null;
    outputTokens?: number | null;
    totalTokens?: number | null;
  } | null;
}

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

/** A speech synthesis model and the system voices it takes: the voice list differs per version. */
interface TtsModel {
  readonly id: string;
  readonly voices: readonly string[];
}

const MODELS: readonly TtsModel[] = [
  {
    id: 'cosyvoice-v3-flash',
    voices: [
      'longanyang',
      'longanhuan',
      'longanhuan_v3',
      'longxiaochun_v3',
      'longxiaoxia_v3',
      'longwan_v3',
      'loongbella_v3',
    ],
  },
  {
    id: 'cosyvoice-v2',
    voices: [
      'longxiaochun_v2',
      'longxiaoxia_v2',
      'longwan_v2',
      'longcheng_v2',
      'longhua_v2',
      'loongbella_v2',
      'longanrou',
    ],
  },
];

/** Decodes one base64 payload into an object url the audio element can play. */
function base64ToBlobUrl(base64: string, mimeType: string): string {
  const binary = atob(base64);
  const bytes = new Uint8Array(binary.length);
  for (let i = 0; i < binary.length; i++) {
    bytes[i] = binary.charCodeAt(i);
  }

  return URL.createObjectURL(new Blob([bytes], { type: mimeType }));
}

/** Speech synthesis: text in, playable audio out, through the .NET bridge. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-tts',
  templateUrl: './tts.html',
  styleUrl: './tts.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Tts implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS.map((option) => option.id);
  protected readonly formats = ['mp3', 'wav'];

  protected readonly model = signal(MODELS[0].id);
  protected readonly text = signal('你好，欢迎来到博客园！博客园成立于 2004 年，代码改变世界。');
  protected readonly voices = computed(
    () => MODELS.find((option) => option.id === this.model())?.voices ?? [],
  );
  protected readonly voice = signal(MODELS[0].voices[0]);
  protected readonly format = signal('mp3');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly audioUrl = signal('');
  protected readonly mimeType = signal('');
  protected readonly usage = signal<SpeechSynthesisResult['usage']>(null);
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly hasAudio = computed(() => this.audioUrl().length > 0);
  protected readonly fileName = computed(() => `speech.${this.format()}`);

  private operationId = '';
  private cancelRequested = false;

  constructor() {
    this.i18n.registerExample(strings);
  }

  /** The voices belong to one model version, switching the model picks its first voice. */
  protected selectModel(model: string): void {
    this.model.set(model);
    this.voice.set(this.voices()[0]);
  }

  protected async run(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    const request = {
      model: this.model(),
      text: this.text(),
      voice: this.voice(),
      format: this.format(),
    };

    this.operationId = newOperationId();
    this.cancelRequested = false;
    this.revokeAudio();
    this.audioUrl.set('');
    this.mimeType.set('');
    this.usage.set(null);
    this.errorMessage.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const result = JSON.parse(
        await bridge.getSpeechSynthesisAsync(JSON.stringify(request), this.operationId),
      ) as SpeechSynthesisResult;
      this.audioUrl.set(base64ToBlobUrl(result.audioBase64, result.mimeType));
      this.mimeType.set(result.mimeType);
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

  private revokeAudio(): void {
    const url = this.audioUrl();
    if (url.length > 0) {
      URL.revokeObjectURL(url);
    }
  }

  ngOnDestroy(): void {
    this.revokeAudio();
  }
}
