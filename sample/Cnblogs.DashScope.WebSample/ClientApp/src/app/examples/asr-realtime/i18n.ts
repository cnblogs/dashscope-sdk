export const strings = {
  zh: {
    'asr-realtime.intro':
      '通过 WebSocket 与 qwen-audio 实时识别模型保持长连接，麦克风采集的 PCM 分片推送到服务端，中间结果实时刷新，句子结束后转为最终结果。',
    'asr-realtime.start': '开始识别',
    'asr-realtime.stop': '结束识别',
    'asr-realtime.listening': '识别中…',
    'asr-realtime.duration': '已录制 {seconds}s',
    'asr-realtime.final': '识别结果',
    'asr-realtime.interim': '（正在识别）',
    'asr-realtime.micDenied': '麦克风权限被拒绝，请在浏览器地址栏恢复授权后重试。',
  },
  en: {
    'asr-realtime.intro':
      'A WebSocket connection to the qwen-audio realtime model stays open while PCM chunks from your microphone stream to the server; interim results update live and finalize per sentence.',
    'asr-realtime.start': 'Start recognition',
    'asr-realtime.stop': 'Stop recognition',
    'asr-realtime.listening': 'Listening…',
    'asr-realtime.duration': 'recorded {seconds}s',
    'asr-realtime.final': 'Transcript',
    'asr-realtime.interim': ' (recognizing)',
    'asr-realtime.micDenied':
      'Microphone permission denied, restore it in the address bar and retry.',
  },
} as const;
