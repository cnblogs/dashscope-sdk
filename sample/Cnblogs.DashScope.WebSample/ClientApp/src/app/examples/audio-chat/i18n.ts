export const strings = {
  zh: {
    'audio-chat.intro':
      '与 qwen-audio 实时模型语音对话：麦克风音频流经 WebAssembly 进入模型，服务端流水线完成断句 / 识别 / 推理 / 合成，回复的转写与语音实时回传并在浏览器播放。',
    'audio-chat.start': '开始通话',
    'audio-chat.stop': '结束通话',
    'audio-chat.inCall': '通话中',
    'audio-chat.listening': '正在聆听',
    'audio-chat.answering': '回答中',
    'audio-chat.you': '你',
    'audio-chat.assistant': '助手',
    'audio-chat.voice': '音色',
    'audio-chat.micDenied': '麦克风权限被拒绝，请在浏览器地址栏恢复授权后重试。',
    'audio-chat.systemPrompt': '系统提示词（可选）',
    'audio-chat.instructionPlaceholder': '例如：用简短幽默的中文回答',
  },
  en: {
    'audio-chat.intro':
      'A voice conversation with the qwen-audio realtime models: microphone audio streams through WebAssembly, the server pipeline detects turns, transcribes, reasons and synthesizes, and the reply transcript and audio play back live in the browser.',
    'audio-chat.start': 'Start voice chat',
    'audio-chat.stop': 'End chat',
    'audio-chat.inCall': 'in call',
    'audio-chat.listening': 'listening',
    'audio-chat.answering': 'answering',
    'audio-chat.you': 'You',
    'audio-chat.assistant': 'Assistant',
    'audio-chat.voice': 'Voice',
    'audio-chat.micDenied':
      'Microphone permission denied, restore it in the address bar and retry.',
    'audio-chat.systemPrompt': 'System prompt (optional)',
    'audio-chat.instructionPlaceholder': 'e.g. answer in short, humorous Chinese',
  },
} as const;
