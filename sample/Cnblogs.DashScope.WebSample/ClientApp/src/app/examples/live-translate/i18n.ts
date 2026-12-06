export const strings = {
  zh: {
    'live-translate.intro':
      '用 qwen-livetranslate 实时模型做同声翻译：对着麦克风说话，原文转写与目标语言译文实时流式显示，译文语音同步回放。热词可以让指定词汇始终翻译为固定译法。',
    'live-translate.start': '开始翻译',
    'live-translate.stop': '结束翻译',
    'live-translate.translating': '翻译中',
    'live-translate.listening': '正在聆听',
    'live-translate.answering': '出译文中',
    'live-translate.source': '原文',
    'live-translate.translation': '译文',
    'live-translate.sourceLanguage': '源语种',
    'live-translate.targetLanguage': '目标语种',
    'live-translate.hotwords': '热词（可选，每行一条）',
    'live-translate.hotwordPlaceholder': '例如：\n博客园=Cnblogs',
    'live-translate.micDenied': '麦克风权限被拒绝，请在浏览器地址栏恢复授权后重试。',
  },
  en: {
    'live-translate.intro':
      'Simultaneous translation with the qwen-livetranslate realtime models: talk into your microphone, the source transcript and the translation stream in live, and the translated audio plays back. Hot words pin specific phrases to fixed translations.',
    'live-translate.start': 'Start translation',
    'live-translate.stop': 'Stop translation',
    'live-translate.translating': 'translating',
    'live-translate.listening': 'listening',
    'live-translate.answering': 'speaking',
    'live-translate.source': 'Source',
    'live-translate.translation': 'Translation',
    'live-translate.sourceLanguage': 'Source language',
    'live-translate.targetLanguage': 'Target language',
    'live-translate.hotwords': 'Hot words (optional, one per line)',
    'live-translate.hotwordPlaceholder': 'e.g.\n博客园=Cnblogs',
    'live-translate.micDenied':
      'Microphone permission denied, restore it in the address bar and retry.',
  },
} as const;
