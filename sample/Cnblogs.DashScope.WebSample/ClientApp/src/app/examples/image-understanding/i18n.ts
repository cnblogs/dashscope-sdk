export const strings = {
  zh: {
    'image-understanding.source': '图片来源',
    'image-understanding.byUrl': '图片 URL',
    'image-understanding.byUpload': '上传图片',
    'image-understanding.urlHint': 'URL 需公网可访问，模型从服务端拉取。',
    'image-understanding.uploadHint':
      '图片以 base64 内联发送，超过 1.5 MB 会先在浏览器里缩小（最长边 1536px）再上传。',
    'image-understanding.pickFile': '选择图片文件',
    'image-understanding.fileSelected': '已选择：{name}',
    'image-understanding.question': '问题',
    'image-understanding.questionPlaceholder': '例如：这张图片里有什么？',
    'image-understanding.enableThinking': '开启思考模式（回答前输出思维链）',
    'image-understanding.thinking': '思维链',
    'image-understanding.answer': '模型回答',
    'image-understanding.usageDetail':
      '输入 {in} / 输出 {out} / 图像 {image} / 共 {total} tokens（思考 {reasoning}）',
    'image-understanding.needImage': '请先填写图片 URL 或选择要上传的图片。',
  },
  en: {
    'image-understanding.source': 'Image source',
    'image-understanding.byUrl': 'Image URL',
    'image-understanding.byUpload': 'Upload image',
    'image-understanding.urlHint': 'The URL must be publicly reachable, the service fetches it.',
    'image-understanding.uploadHint':
      'The image is sent inline as base64; above 1.5 MB it is shrunk in the browser first (long edge 1536px).',
    'image-understanding.pickFile': 'Pick an image file',
    'image-understanding.fileSelected': 'Selected: {name}',
    'image-understanding.question': 'Question',
    'image-understanding.questionPlaceholder': 'e.g. what is in this image?',
    'image-understanding.enableThinking': 'Enable thinking (reasoning before the answer)',
    'image-understanding.thinking': 'Reasoning',
    'image-understanding.answer': 'Answer',
    'image-understanding.usageDetail':
      'in {in} / out {out} / image {image} / {total} tokens (reasoning {reasoning})',
    'image-understanding.needImage': 'Fill in an image url or pick an image file first.',
  },
} as const;
