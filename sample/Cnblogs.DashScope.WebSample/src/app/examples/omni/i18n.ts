export const strings = {
  zh: {
    'omni.intro':
      '一次请求把文字与图片、音频一起交给 Qwen-Omni 模型，流式返回文本回答；qwen3.8-omni-flash 的思考过程会一并展示。语音输出由 OpenAI 兼容接口提供，见「OpenAI 兼容接口」示例。',
    'omni.capability.qwen3.8-omni-flash':
      '输入：文本 + 图片 + 音频（+视频）；输出：文本，默认思考，展示推理过程。',
    'omni.capability.qwen3.5-omni-flash':
      '输入：文本 + 图片 + 音频（+视频）；输出：文本（音频需走 OpenAI 兼容接口）。',
    'omni.capability.qwen3.5-omni-plus':
      '输入：文本 + 图片 + 音频（+视频）；输出：文本（音频需走 OpenAI 兼容接口）。',
    'omni.question': '提问',
    'omni.questionPlaceholder': '例如：图片里有什么？音频里说了什么？',
    'omni.includeImage': '附带图片',
    'omni.includeAudio': '附带音频',
    'omni.imageUrl': '图片 URL',
    'omni.imageUpload': '上传图片',
    'omni.audioUrl': '音频 URL',
    'omni.audioUpload': '上传音频',
    'omni.uploaded': '已选择文件',
    'omni.enableThinking': '展示思考过程（仅 qwen3.8-omni-flash）',
    'omni.answer': '模型回答',
    'omni.thinking': '思考过程',
    'omni.usageDetail': '输入 {in} / 输出 {out} / 共 {total} tokens',
  },
  en: {
    'omni.intro':
      'One request hands text plus an image and an audio clip to a Qwen-Omni model and streams the text answer back; the reasoning of qwen3.8-omni-flash is shown as it arrives. Speech output comes from the OpenAI-compatible endpoint, see the OpenAI-compatible API example.',
    'omni.capability.qwen3.8-omni-flash':
      'Input: text + image + audio (+ video); output: text, thinks by default, reasoning shown.',
    'omni.capability.qwen3.5-omni-flash':
      'Input: text + image + audio (+ video); output: text (audio needs the OpenAI-compatible endpoint).',
    'omni.capability.qwen3.5-omni-plus':
      'Input: text + image + audio (+ video); output: text (audio needs the OpenAI-compatible endpoint).',
    'omni.question': 'Question',
    'omni.questionPlaceholder': 'e.g. what is in the image? what does the audio say?',
    'omni.includeImage': 'Include an image',
    'omni.includeAudio': 'Include audio',
    'omni.imageUrl': 'Image URL',
    'omni.imageUpload': 'Upload an image',
    'omni.audioUrl': 'Audio URL',
    'omni.audioUpload': 'Upload audio',
    'omni.uploaded': 'File selected',
    'omni.enableThinking': 'Show the reasoning (qwen3.8-omni-flash only)',
    'omni.answer': 'Answer',
    'omni.thinking': 'Reasoning',
    'omni.usageDetail': 'in {in} / out {out} / {total} tokens',
  },
} as const;
