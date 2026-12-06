export const strings = {
  zh: {
    'livetranslate-file.mediaType': '媒体类型',
    'livetranslate-file.mediaType.audio': '音频',
    'livetranslate-file.mediaType.video': '视频',
    'livetranslate-file.mediaUrl': '媒体文件 URL（公网可访问）',
    'livetranslate-file.mediaUrlPlaceholder': 'https://example.com/speech.wav',
    'livetranslate-file.audioFormat': '音频格式',
    'livetranslate-file.sourceLang': '源语言',
    'livetranslate-file.sourceLang.auto': '自动识别',
    'livetranslate-file.targetLang': '目标语言',
    'livetranslate-file.audioOutput': '同时输出译文语音（Cherry 音色，wav）',
    'livetranslate-file.runHint':
      '模型（qwen3-livetranslate-flash，将于 2027-03-01 下线）一次性翻译整个文件，译文逐段流式返回，一般几十秒内完成。',
    'livetranslate-file.translated': '译文',
    'livetranslate-file.translatedAudio': '译文语音',
  },
  en: {
    'livetranslate-file.mediaType': 'Media type',
    'livetranslate-file.mediaType.audio': 'Audio',
    'livetranslate-file.mediaType.video': 'Video',
    'livetranslate-file.mediaUrl': 'Media file URL (publicly accessible)',
    'livetranslate-file.mediaUrlPlaceholder': 'https://example.com/speech.wav',
    'livetranslate-file.audioFormat': 'Audio format',
    'livetranslate-file.sourceLang': 'Source language',
    'livetranslate-file.sourceLang.auto': 'Detect automatically',
    'livetranslate-file.targetLang': 'Target language',
    'livetranslate-file.audioOutput': 'Also speak the translation (Cherry voice, wav)',
    'livetranslate-file.runHint':
      'The model (qwen3-livetranslate-flash, it retires on 2027-03-01) translates the whole file at once, the translation streams back section by section, usually within a minute.',
    'livetranslate-file.translated': 'Translation',
    'livetranslate-file.translatedAudio': 'Translated audio',
  },
} as const;
