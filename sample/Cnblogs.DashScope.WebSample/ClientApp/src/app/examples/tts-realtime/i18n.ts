export const strings = {
  zh: {
    'tts-realtime.intro':
      '实时语音合成走 WebSocket 会话（qwen3-tts-flash-realtime，该模型将于 2027-03-01 下线，它是这个接口唯一的模型）：文本一次发送，音频以 PCM 分片流式返回，页面边收边播，结束后把收到的分片合成完整 WAV 供回放与下载。',
    'tts-realtime.text': '合成文本',
    'tts-realtime.textPlaceholder': '输入要合成的文本',
    'tts-realtime.voice': '音色',
    'tts-realtime.rate': '采样率 (Hz)',
    'tts-realtime.start': '开始合成',
    'tts-realtime.stop': '停止',
    'tts-realtime.synthesizing': '合成中…',
    'tts-realtime.live': '实时播放（PCM 分片）',
    'tts-realtime.progress': '已收到 {chunks} 个分片 / {bytes} 字节',
    'tts-realtime.result': '完整音频',
    'tts-realtime.download': '下载 WAV',
    'tts-realtime.usageDetail': '字符 {characters} / 共 {total} tokens',
    'tts-realtime.voiceHint':
      '音色与模型版本绑定，完整音色列表见百炼文档；该会话在共享域名即可调用。',
  },
  en: {
    'tts-realtime.intro':
      'Realtime synthesis runs over a WebSocket session (qwen3-tts-flash-realtime, the only model of this api, it retires on 2027-03-01): the text is sent once, the audio streams back as pcm chunks, played live as they arrive; when the session ends the chunks are assembled into a wav for replay and download.',
    'tts-realtime.text': 'Text',
    'tts-realtime.textPlaceholder': 'Text to synthesize',
    'tts-realtime.voice': 'Voice',
    'tts-realtime.rate': 'Sample rate (Hz)',
    'tts-realtime.start': 'Start synthesis',
    'tts-realtime.stop': 'Stop',
    'tts-realtime.synthesizing': 'synthesizing…',
    'tts-realtime.live': 'Live playback (pcm chunks)',
    'tts-realtime.progress': '{chunks} chunks / {bytes} bytes received',
    'tts-realtime.result': 'Complete audio',
    'tts-realtime.download': 'Download wav',
    'tts-realtime.usageDetail': '{characters} chars / {total} tokens',
    'tts-realtime.voiceHint':
      'Voices are bound to the model version, see the voice list of the Bailian docs; the session works on the shared domain.',
  },
} as const;
