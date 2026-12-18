import { Type } from '@angular/core';
import { TranslationKey } from '../core/i18n/translations/zh';

export interface ExampleEntry {
  /** Route segment and directory name under src/app/examples. */
  id: string;
  titleKey: TranslationKey;
  descriptionKey: TranslationKey;
  load: () => Promise<Type<unknown>>;
}

export interface ExampleCategory {
  id: string;
  titleKey: TranslationKey;
  examples: ExampleEntry[];
}

/**
 * The examples of the site, grouped and ordered like the chapters of the Bailian docs that
 * describe the same model calls. Categories without any entry are skipped by the sidebar; add a
 * new example by adding an entry here plus a component under src/app/examples/<id>.
 */
export const EXAMPLE_CATEGORIES: ExampleCategory[] = [
  {
    id: 'text',
    titleKey: 'category.text',
    examples: [
      {
        id: 'text-generation',
        titleKey: 'example.text-generation.title',
        descriptionKey: 'example.text-generation.description',
        load: () => import('./text-generation/text-generation').then((m) => m.TextGeneration),
      },
      {
        id: 'image-understanding',
        titleKey: 'example.image-understanding.title',
        descriptionKey: 'example.image-understanding.description',
        load: () =>
          import('./image-understanding/image-understanding').then((m) => m.ImageUnderstanding),
      },
      {
        id: 'video-understanding',
        titleKey: 'example.video-understanding.title',
        descriptionKey: 'example.video-understanding.description',
        load: () =>
          import('./video-understanding/video-understanding').then((m) => m.VideoUnderstanding),
      },
      {
        id: 'multi-turn-chat',
        titleKey: 'example.multi-turn-chat.title',
        descriptionKey: 'example.multi-turn-chat.description',
        load: () => import('./multi-turn-chat/multi-turn-chat').then((m) => m.MultiTurnChat),
      },
      {
        id: 'structured-output',
        titleKey: 'example.structured-output.title',
        descriptionKey: 'example.structured-output.description',
        load: () => import('./structured-output/structured-output').then((m) => m.StructuredOutput),
      },
      {
        id: 'prefix-completion',
        titleKey: 'example.prefix-completion.title',
        descriptionKey: 'example.prefix-completion.description',
        load: () => import('./prefix-completion/prefix-completion').then((m) => m.PrefixCompletion),
      },
      {
        id: 'tool-calling',
        titleKey: 'example.tool-calling.title',
        descriptionKey: 'example.tool-calling.description',
        load: () => import('./tool-calling/tool-calling').then((m) => m.ToolCalling),
      },
      {
        id: 'web-search',
        titleKey: 'example.web-search.title',
        descriptionKey: 'example.web-search.description',
        load: () => import('./web-search/web-search').then((m) => m.WebSearch),
      },
      {
        id: 'code-interpreter',
        titleKey: 'example.code-interpreter.title',
        descriptionKey: 'example.code-interpreter.description',
        load: () => import('./code-interpreter/code-interpreter').then((m) => m.CodeInterpreter),
      },
      {
        id: 'qwen-mt',
        titleKey: 'example.qwen-mt.title',
        descriptionKey: 'example.qwen-mt.description',
        load: () => import('./qwen-mt/qwen-mt').then((m) => m.QwenMt),
      },
      {
        id: 'ocr',
        titleKey: 'example.ocr.title',
        descriptionKey: 'example.ocr.description',
        load: () => import('./ocr/ocr').then((m) => m.Ocr),
      },
    ],
  },
  {
    id: 'vision',
    titleKey: 'category.vision',
    examples: [
      {
        id: 'text-to-image',
        titleKey: 'example.text-to-image.title',
        descriptionKey: 'example.text-to-image.description',
        load: () => import('./text-to-image/text-to-image').then((m) => m.TextToImage),
      },
      {
        id: 'image-editing',
        titleKey: 'example.image-editing.title',
        descriptionKey: 'example.image-editing.description',
        load: () => import('./image-editing/image-editing').then((m) => m.ImageEditing),
      },
      {
        id: 'image-generation',
        titleKey: 'example.image-generation.title',
        descriptionKey: 'example.image-generation.description',
        load: () => import('./image-generation/image-generation').then((m) => m.ImageGeneration),
      },
      {
        id: 'video-generation',
        titleKey: 'example.video-generation.title',
        descriptionKey: 'example.video-generation.description',
        load: () => import('./video-generation/video-generation').then((m) => m.VideoGeneration),
      },
    ],
  },
  {
    id: 'speech',
    titleKey: 'category.speech',
    examples: [
      {
        id: 'asr-realtime',
        titleKey: 'example.asr-realtime.title',
        descriptionKey: 'example.asr-realtime.description',
        load: () => import('./asr-realtime/asr-realtime').then((m) => m.AsrRealtime),
      },
      {
        id: 'file-transcription',
        titleKey: 'example.file-transcription.title',
        descriptionKey: 'example.file-transcription.description',
        load: () =>
          import('./file-transcription/file-transcription').then((m) => m.FileTranscription),
      },
      {
        id: 'tts',
        titleKey: 'example.tts.title',
        descriptionKey: 'example.tts.description',
        load: () => import('./tts/tts').then((m) => m.Tts),
      },
      {
        id: 'tts-realtime',
        titleKey: 'example.tts-realtime.title',
        descriptionKey: 'example.tts-realtime.description',
        load: () => import('./tts-realtime/tts-realtime').then((m) => m.TtsRealtime),
      },
      {
        id: 'audio-chat',
        titleKey: 'example.audio-chat.title',
        descriptionKey: 'example.audio-chat.description',
        load: () => import('./audio-chat/audio-chat').then((m) => m.AudioChat),
      },
      {
        id: 'audio-live',
        titleKey: 'example.audio-live.title',
        descriptionKey: 'example.audio-live.description',
        load: () => import('./audio-live/audio-live').then((m) => m.AudioLive),
      },
    ],
  },
  {
    id: 'embedding',
    titleKey: 'category.embedding',
    examples: [
      {
        id: 'embedding',
        titleKey: 'example.embedding.title',
        descriptionKey: 'example.embedding.description',
        load: () => import('./embedding/embedding').then((m) => m.Embedding),
      },
      {
        id: 'multimodal-embedding',
        titleKey: 'example.multimodal-embedding.title',
        descriptionKey: 'example.multimodal-embedding.description',
        load: () =>
          import('./multimodal-embedding/multimodal-embedding').then((m) => m.MultimodalEmbedding),
      },
      {
        id: 'rerank',
        titleKey: 'example.rerank.title',
        descriptionKey: 'example.rerank.description',
        load: () => import('./rerank/rerank').then((m) => m.Rerank),
      },
    ],
  },
  {
    id: 'omni',
    titleKey: 'category.omni',
    examples: [
      {
        id: 'voice-chat',
        titleKey: 'example.voice-chat.title',
        descriptionKey: 'example.voice-chat.description',
        load: () => import('./voice-chat/voice-chat').then((m) => m.VoiceChat),
      },
      {
        id: 'omni',
        titleKey: 'example.omni.title',
        descriptionKey: 'example.omni.description',
        load: () => import('./omni/omni').then((m) => m.Omni),
      },
      {
        id: 'audio-understanding',
        titleKey: 'example.audio-understanding.title',
        descriptionKey: 'example.audio-understanding.description',
        load: () =>
          import('./audio-understanding/audio-understanding').then((m) => m.AudioUnderstanding),
      },
      {
        id: 'live-translate',
        titleKey: 'example.live-translate.title',
        descriptionKey: 'example.live-translate.description',
        load: () => import('./live-translate/live-translate').then((m) => m.LiveTranslate),
      },
      {
        id: 'livetranslate-file',
        titleKey: 'example.livetranslate-file.title',
        descriptionKey: 'example.livetranslate-file.description',
        load: () =>
          import('./livetranslate-file/livetranslate-file').then((m) => m.LivetranslateFile),
      },
      {
        id: 'uni-translation',
        titleKey: 'example.uni-translation.title',
        descriptionKey: 'example.uni-translation.description',
        load: () => import('./uni-translation/uni-translation').then((m) => m.UniTranslation),
      },
    ],
  },
  {
    id: 'application',
    titleKey: 'category.application',
    examples: [
      {
        id: 'application',
        titleKey: 'example.application.title',
        descriptionKey: 'example.application.description',
        load: () => import('./application/application').then((m) => m.Application),
      },
    ],
  },
  {
    id: 'management',
    titleKey: 'category.management',
    examples: [
      {
        id: 'model-list',
        titleKey: 'example.model-list.title',
        descriptionKey: 'example.model-list.description',
        load: () => import('./model-list/model-list').then((m) => m.ModelList),
      },
    ],
  },
  {
    id: 'more',
    titleKey: 'category.more',
    examples: [
      {
        id: 'openai-compatible',
        titleKey: 'example.openai-compatible.title',
        descriptionKey: 'example.openai-compatible.description',
        load: () => import('./openai-compatible/openai-compatible').then((m) => m.OpenAiCompatible),
      },
      {
        id: 'hosted-file',
        titleKey: 'example.hosted-file.title',
        descriptionKey: 'example.hosted-file.description',
        load: () => import('./hosted-file/hosted-file').then((m) => m.HostedFile),
      },
      {
        id: 'tokenizer',
        titleKey: 'example.tokenizer.title',
        descriptionKey: 'example.tokenizer.description',
        load: () => import('./tokenizer/tokenizer').then((m) => m.Tokenizer),
      },
      {
        id: 'happyoyster',
        titleKey: 'example.happyoyster.title',
        descriptionKey: 'example.happyoyster.description',
        load: () => import('./happyoyster/happyoyster').then((m) => m.HappyOyster),
      },
    ],
  },
];

export function allExamples(): ExampleEntry[] {
  return EXAMPLE_CATEGORIES.flatMap((category) => category.examples);
}
