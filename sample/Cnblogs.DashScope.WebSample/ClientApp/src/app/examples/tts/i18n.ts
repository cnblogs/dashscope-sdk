export const strings = {
  zh: {
    'tts.intro':
      '调用语音合成 HTTP API（工作空间域名）把文本合成为音频：流式返回的 base64 音频块在 .NET 桥里拼成完整音频，页面直接播放和下载。',
    'tts.text': '合成文本',
    'tts.textPlaceholder': '输入要合成的文本',
    'tts.voice': '音色',
    'tts.format': '音频格式',
    'tts.voiceHint': '音色需与模型匹配，完整音色列表见百炼文档。',
    'tts.workspaceHint': '语音合成 API 仅在业务空间域名提供，请先在右上角填写业务空间 ID。',
    'tts.result': '合成结果',
    'tts.download': '下载音频',
    'tts.usageDetail': '字符 {characters} / 输入 {in} / 输出 {out} / 共 {total} tokens',
  },
  en: {
    'tts.intro':
      'The speech synthesis HTTP API (workspace domain) turns text into audio: the base64 chunks of the SSE stream are joined in the .NET bridge and the page plays and downloads the result.',
    'tts.text': 'Text',
    'tts.textPlaceholder': 'Text to synthesize',
    'tts.voice': 'Voice',
    'tts.format': 'Audio format',
    'tts.voiceHint': 'The voice must match the model, see the voice list of the Bailian docs.',
    'tts.workspaceHint':
      'The speech synthesis API is only served on the workspace domain, fill in a workspace id (top right) first.',
    'tts.result': 'Result',
    'tts.download': 'Download audio',
    'tts.usageDetail': '{characters} chars / in {in} / out {out} / {total} tokens',
  },
} as const;
