export const strings = {
  zh: {
    'tokenizer.workspaceNote':
      '该接口只能从业务空间专属域名跨源调用（共享域名会拒绝 CORS 预检），请配置业务空间 ID 和在其中创建的 API Key。',
    'tokenizer.text': '文本',
    'tokenizer.textPlaceholder': '要分词的文本',
    'tokenizer.tokenCount': 'Token 数量',
    'tokenizer.token': 'Token',
    'tokenizer.tokenId': 'ID',
    'tokenizer.needText': '请输入要分词的文本。',
  },
  en: {
    'tokenizer.workspaceNote':
      'This api only answers cross origin requests on the workspace domain (the shared domain rejects the CORS preflight), configure a workspace id and an api key created inside it.',
    'tokenizer.text': 'Text',
    'tokenizer.textPlaceholder': 'The text to tokenize',
    'tokenizer.tokenCount': 'Token count',
    'tokenizer.token': 'Token',
    'tokenizer.tokenId': 'ID',
    'tokenizer.needText': 'Enter the text to tokenize.',
  },
} as const;
