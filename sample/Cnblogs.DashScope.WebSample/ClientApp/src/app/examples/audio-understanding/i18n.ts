export const strings = {
  zh: {
    'audio-understanding.intro':
      '把音频和问题一起发给 qwen-omni 系列模型，得到纯文本回答。模型接口的语音输出参数保持关闭，本页只展示文本回答。',
    'audio-understanding.audioUrl': '音频 URL',
    'audio-understanding.urlHint':
      'URL 需公网可访问；本地音频文件（如仓库 sample/Cnblogs.DashScope.Sample/speech.wav）适合 base64 方式，见下方代码。',
    'audio-understanding.question': '问题',
    'audio-understanding.questionPlaceholder': '例如：这段音频里说了什么？',
    'audio-understanding.answer': '模型回答',
    'audio-understanding.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens（音频 {audio}）',
  },
  en: {
    'audio-understanding.intro':
      'Send an audio clip plus a question to a qwen-omni model and get a text answer. The speech output of the model stays disabled, this page shows the text answer only.',
    'audio-understanding.audioUrl': 'Audio URL',
    'audio-understanding.urlHint':
      'The URL must be publicly reachable; a local audio file (e.g. speech.wav of sample/Cnblogs.DashScope.Sample in the repo) fits the base64 way, see the code below.',
    'audio-understanding.question': 'Question',
    'audio-understanding.questionPlaceholder': 'e.g. what does this audio say?',
    'audio-understanding.answer': 'Answer',
    'audio-understanding.usageDetail': 'in {in} / out {out} / {total} tokens (audio {audio})',
  },
} as const;
