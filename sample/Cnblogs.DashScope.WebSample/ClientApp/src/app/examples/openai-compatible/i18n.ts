export const strings = {
  zh: {
    'openai-compatible.intro':
      '通过 /compatible-mode/v1/chat/completions 调用模型，流式返回增量文本；qwen3.5-omni-flash 可以勾选「语音回答」，模型按分段返回文本并在每段之后紧跟读出它的音频（modalities: ["text", "audio"]）。音频增量是裸 PCM（24 kHz、16 位、单声道），页面把解码后的字节拼起来加上 44 字节 WAV 头播放。',
    'openai-compatible.prompt': '提问',
    'openai-compatible.promptPlaceholder': '例如：用一句话介绍博客园。',
    'openai-compatible.voiceOutput': '语音回答（modalities: ["text", "audio"]）',
    'openai-compatible.voice': '音色',
    'openai-compatible.voiceHint':
      '语音输出只有 omni 模型支持（此列表里的 qwen3.5-omni-flash），音色因模型而异（Qwen3.5-Omni 用 Tina）。',
    'openai-compatible.answer': '模型回答',
    'openai-compatible.thinking': '思考过程',
    'openai-compatible.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens',
    'openai-compatible.audio': '语音回答',
    'openai-compatible.audioSeconds': '时长约 {seconds} 秒（PCM 24 kHz / 16 bit / 单声道）',
    'openai-compatible.rawChunks': '原始流 chunk（前 4 个，音频载荷替换为占位符）',
    'openai-compatible.rawChunksHint':
      '展开查看服务端发来的 chunk 形状：choices[].delta 里的增量文本、audio 与最后的 usage。',
  },
  en: {
    'openai-compatible.intro':
      'Call the models through /compatible-mode/v1/chat/completions and stream the incremental text; qwen3.5-omni-flash can answer with voice ("answer with voice", modalities: ["text", "audio"]): the model returns the answer part by part, each part of text followed by the audio speaking it. The audio deltas are bare PCM (24 kHz, 16 bit, mono); the page joins the decoded bytes and adds the 44 byte WAV header to play them.',
    'openai-compatible.prompt': 'Prompt',
    'openai-compatible.promptPlaceholder': 'e.g. introduce cnblogs in one sentence.',
    'openai-compatible.voiceOutput': 'Answer with voice (modalities: ["text", "audio"])',
    'openai-compatible.voice': 'Voice',
    'openai-compatible.voiceHint':
      'Only the omni models answer with voice (qwen3.5-omni-flash in this list); the voices differ per model (Qwen3.5-Omni uses Tina).',
    'openai-compatible.answer': 'Answer',
    'openai-compatible.thinking': 'Reasoning',
    'openai-compatible.usageDetail': 'in {in} / out {out} / {total} tokens',
    'openai-compatible.audio': 'Voice answer',
    'openai-compatible.audioSeconds': 'about {seconds} s (PCM 24 kHz / 16 bit / mono)',
    'openai-compatible.rawChunks':
      'Raw stream chunks (first 4, audio payloads replaced by a placeholder)',
    'openai-compatible.rawChunksHint':
      'Expand to see the shape of the chunks the server sends: the incremental text, audio and the final usage inside choices[].delta.',
  },
} as const;
