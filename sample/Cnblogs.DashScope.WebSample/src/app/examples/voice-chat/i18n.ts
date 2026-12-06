export const strings = {
  zh: {
    'voice-chat.intro':
      '通过 WebSocket 与 qwen 实时全模态模型建立长连接：麦克风音频流经 WebAssembly 进入模型，服务端 VAD 自动断句，模型语音回复实时回传播放。开启摄像头后可以边聊边展示画面（视频输入）。',
    'voice-chat.start': '开始通话',
    'voice-chat.startVideo': '开始视频通话',
    'voice-chat.stop': '结束通话',
    'voice-chat.inCall': '通话中',
    'voice-chat.listening': '正在聆听',
    'voice-chat.answering': '回答中',
    'voice-chat.you': '你',
    'voice-chat.assistant': '助手',
    'voice-chat.voice': '音色',
    'voice-chat.enableCamera': '开启摄像头',
    'voice-chat.micDenied': '麦克风/摄像头权限被拒绝，请在浏览器地址栏恢复授权后重试。',
    'voice-chat.systemPrompt': '系统提示词（可选）',
    'voice-chat.instructionPlaceholder': '例如：用简短幽默的中文回答',
  },
  en: {
    'voice-chat.intro':
      'A WebSocket connection to the qwen realtime omni model: microphone audio streams through WebAssembly, the server VAD detects turns, and the spoken replies play back live. Turn the camera on to chat about what it sees (video input).',
    'voice-chat.start': 'Start voice chat',
    'voice-chat.startVideo': 'Start video chat',
    'voice-chat.stop': 'End chat',
    'voice-chat.inCall': 'in call',
    'voice-chat.listening': 'listening',
    'voice-chat.answering': 'answering',
    'voice-chat.you': 'You',
    'voice-chat.assistant': 'Assistant',
    'voice-chat.voice': 'Voice',
    'voice-chat.enableCamera': 'Enable camera',
    'voice-chat.micDenied':
      'Microphone/camera permission denied, restore it in the address bar and retry.',
    'voice-chat.systemPrompt': 'System prompt (optional)',
    'voice-chat.instructionPlaceholder': 'e.g. answer in short, humorous Chinese',
  },
} as const;
