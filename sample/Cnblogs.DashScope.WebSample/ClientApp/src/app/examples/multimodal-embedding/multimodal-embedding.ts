import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal,
  WritableSignal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { csharpSnippet } from './code';
import { strings } from './i18n';

type RunStatus = 'idle' | 'running' | 'done' | 'cancelled' | 'error';

interface MultimodalEmbeddingRequest {
  model: string;
  texts: string[];
  images: string[];
}

interface MultimodalEmbeddingItem {
  index: number;
  type: string;
  dimensions: number;
}

interface MultimodalEmbeddingUsage {
  inputTokens?: number;
  outputTokens?: number | null;
  totalTokens?: number | null;
  imageTokens?: number | null;
}

interface MultimodalEmbeddingResponse {
  requestId: string;
  items: MultimodalEmbeddingItem[];
  vectors: number[][];
  usage?: MultimodalEmbeddingUsage | null;
}

@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-multimodal-embedding',
  templateUrl: './multimodal-embedding.html',
  styleUrl: './multimodal-embedding.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MultimodalEmbedding {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  // Models that compute one vector per content from a single member (no fusion).
  protected readonly models = [
    'tongyi-embedding-vision-plus',
    'tongyi-embedding-vision-flash',
    'qwen3-vl-embedding',
  ];

  protected readonly model = signal('tongyi-embedding-vision-plus');
  protected readonly text1 = signal('一只在草地上的猫');
  protected readonly text2 = signal('两块路牌');
  protected readonly image1Url = signal('');
  protected readonly image2Url = signal('');

  protected readonly status = signal<RunStatus>('idle');
  protected readonly items = signal<MultimodalEmbeddingItem[]>([]);
  protected readonly vectors = signal<number[][]>([]);
  protected readonly usage = signal<MultimodalEmbeddingUsage | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly requestId = signal('');

  protected readonly isRunning = computed(() => this.status() === 'running');
  protected readonly imageCount = computed(() => {
    let count = 0;
    if (this.imageContent(this.image1Url(), this.image1Data()).length > 0) {
      count++;
    }
    if (this.imageContent(this.image2Url(), this.image2Data()).length > 0) {
      count++;
    }
    return count;
  });

  /** Cosine similarities, rows are the texts, columns are the images. */
  protected readonly matrix = computed(() => {
    const vectors = this.vectors();
    const texts = vectors.slice(0, this.textCount);
    const images = vectors.slice(this.textCount);
    return texts.map((text) => images.map((image) => cosineSimilarity(text, image)));
  });

  /** For each text, the 1-based image positions sorted by similarity, best first. */
  protected readonly rankings = computed(() => {
    return this.matrix().map((row) =>
      row
        .map((similarity, column) => ({ similarity: similarity ?? -2, position: column + 1 }))
        .sort((left, right) => right.similarity - left.similarity)
        .map((entry) => entry.position),
    );
  });

  /** One line per text: `文本 1 的图片排序: 图片 1 > 图片 2`. */
  protected rankingText(textIndex: number): string {
    const ranking = this.rankings()[textIndex] ?? [];
    const joined = ranking
      .map((position) => `${this.i18n.t('multimodal-embedding.imageWord')} ${position}`)
      .join(' > ');
    return this.i18n.t('multimodal-embedding.ranking', { index: textIndex + 1, ranking: joined });
  }

  private readonly textCount = 2;
  private readonly image1Data = signal('');
  private readonly image2Data = signal('');
  private imageReads: Promise<void>[] = [];
  private operationId = '';

  /** First six vector components per item, for the preview line. */
  protected readonly previews = computed(() =>
    this.vectors().map((vector) =>
      vector
        .slice(0, 6)
        .map((value) => value.toFixed(4))
        .join(', '),
    ),
  );

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected onImage1Selected(event: Event): void {
    this.imageReads.push(this.readSelectedImage(event, this.image1Data));
  }

  protected onImage2Selected(event: Event): void {
    this.imageReads.push(this.readSelectedImage(event, this.image2Data));
  }

  protected imageContent(url: string, dataUri: string): string {
    if (dataUri.length > 0) {
      return dataUri;
    }
    return url.trim();
  }

  protected async run(): Promise<void> {
    // A picked file is read asynchronously; wait for pending reads before validating.
    await Promise.all(this.imageReads);
    this.imageReads = [];
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }
    if (this.text1().trim().length === 0 || this.text2().trim().length === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('multimodal-embedding.needTwoTexts'));
      return;
    }
    if (this.imageCount() === 0) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('multimodal-embedding.needImage'));
      return;
    }

    const request: MultimodalEmbeddingRequest = {
      model: this.model(),
      texts: [this.text1().trim(), this.text2().trim()],
      images: [
        this.imageContent(this.image1Url(), this.image1Data()),
        this.imageContent(this.image2Url(), this.image2Data()),
      ].filter((image) => image.length > 0),
    };

    this.operationId = newOperationId();
    this.items.set([]);
    this.vectors.set([]);
    this.usage.set(null);
    this.errorMessage.set('');
    this.requestId.set('');
    this.status.set('running');

    try {
      const bridge = await this.dotnet.load();
      const response = JSON.parse(
        await bridge.getMultimodalEmbeddingsAsync(JSON.stringify(request), this.operationId),
      ) as MultimodalEmbeddingResponse;
      this.items.set(response.items);
      this.vectors.set(response.vectors);
      this.usage.set(response.usage ?? null);
      this.requestId.set(response.requestId);
      if (this.status() === 'running') {
        this.status.set('done');
      }
    } catch (e) {
      if (this.status() === 'running') {
        this.status.set('error');
        this.errorMessage.set(e instanceof Error ? e.message : String(e));
      }
    }
  }

  protected cancel(): void {
    this.status.set('cancelled');
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* runtime failed to load, nothing to cancel */
      });
  }

  private async readSelectedImage(event: Event, target: WritableSignal<string>): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file == null) {
      return;
    }

    const dataUrl = await new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = () => reject(reader.error ?? new Error('reading the file failed'));
      reader.readAsDataURL(file);
    });
    target.set(dataUrl);
  }
}

function cosineSimilarity(a: number[] | undefined, b: number[] | undefined): number | null {
  if (a === undefined || b === undefined || a.length === 0 || a.length !== b.length) {
    return null;
  }

  let dot = 0;
  let normA = 0;
  let normB = 0;
  for (let i = 0; i < a.length; i++) {
    dot += a[i] * b[i];
    normA += a[i] * a[i];
    normB += b[i] * b[i];
  }
  const norm = Math.sqrt(normA) * Math.sqrt(normB);
  return norm === 0 ? null : dot / norm;
}
