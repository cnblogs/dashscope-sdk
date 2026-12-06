// The canonical dictionary: every key here must exist in en.ts too (enforced by its type).
// Holds the strings of the shell and the title / description of every example, in the order of
// the registry; the UI strings of an example live next to it (examples/<id>/i18n.ts).
export const zh = {
  'app.title': 'DashScope SDK 交互示例',
  'app.subtitle': '在浏览器里直接运行 Cnblogs.DashScope.Sdk',

  'header.apiKey': 'API Key',
  'header.github': 'GitHub',
  'header.language': '切换到 English',
  'header.theme': '切换配色',
  'header.menu': '目录',

  'theme.light': '浅色',
  'theme.dark': '深色',
  'theme.system': '跟随系统',

  'apiKey.title': 'DashScope API Key',
  'apiKey.description':
    '示例代码直接在浏览器里调用百炼 API。请填入你自己的 API Key，它只保存在你的浏览器里，仅用于请求 dashscope.aliyuncs.com，不会被上传到任何第三方。',
  'apiKey.inputLabel': 'API Key（sk- 开头）',
  'apiKey.inputPlaceholder': 'sk-xxxxxxxxxxxxxxxxxxxxxxxx',
  'apiKey.workspaceLabel': '业务空间 ID（可选）',
  'apiKey.workspacePlaceholder': '默认业务空间留空即可',
  'apiKey.workspaceHint':
    '填写后请求会发往该业务空间的专属域名，请使用在这个业务空间里创建的 API Key。',
  'apiKey.remember': '记住 Key（保存在 localStorage）',
  'apiKey.save': '保存',
  'apiKey.clear': '清除',
  'apiKey.temporary': '换发临时 Key',
  'apiKey.temporaryHint': '用永久 Key 换取 1 小时有效的临时 Key，更适合演示场景',
  'apiKey.required': '请先配置 API Key',
  'apiKey.empty': '未配置',
  'apiKey.temporaryDone': '已换发临时 Key',

  'category.text': '文本生成与视觉理解',
  'category.vision': '视觉',
  'category.speech': '语音',
  'category.embedding': '向量与重排',
  'category.omni': '全模态',
  'category.application': '应用调用',
  'category.management': '模型管理',
  'category.more': '更多能力',

  'example.text-generation.title': '文本生成',
  'example.text-generation.description': '调用 qwen 系列模型进行对话，支持流式输出与思维链展示。',
  'example.image-understanding.title': '图像理解',
  'example.image-understanding.description':
    '上传或输入图片 URL，让 qwen-vl 模型回答关于图片的问题，支持流式输出与思维链。',
  'example.video-understanding.title': '视频理解',
  'example.video-understanding.description':
    '输入公网视频 URL，按抽帧间隔读取视频并流式回答关于内容的问题。',
  'example.multi-turn-chat.title': '多轮对话',
  'example.multi-turn-chat.description':
    '维护对话历史进行多轮交流，支持系统提示、思维链与按轮次统计的用量。',
  'example.structured-output.title': '结构化输出',
  'example.structured-output.description':
    '通过 response_format 强制模型输出 JSON，并在线解析结果。',
  'example.prefix-completion.title': '前缀续写',
  'example.prefix-completion.description':
    '把 assistant 前缀消息标记为 partial，让模型接着写下去。',
  'example.tool-calling.title': '工具调用',
  'example.tool-calling.description':
    'Function Calling：向模型提供模拟工具（天气、计算器、时间），展示调用轨迹与最终回答。',
  'example.web-search.title': '联网搜索',
  'example.web-search.description': '开启 enable_search 让模型联网检索，回答附带搜索来源列表。',
  'example.code-interpreter.title': '代码解释器',
  'example.code-interpreter.description':
    '开启代码解释器，让模型编写并运行代码来解决需要精确计算的问题。',
  'example.qwen-mt.title': '翻译（Qwen-MT）',
  'example.qwen-mt.description': '用 qwen-mt 系列模型翻译文本，支持领域提示、术语表与流式输出。',
  'example.ocr.title': '文字提取',
  'example.ocr.description':
    '用 qwen3.5-ocr 模型识别图片中的文字，支持通用识别、表格、公式、文档与信息抽取任务。',

  'example.text-to-image.title': '文生图',
  'example.text-to-image.description':
    '同步接口一次生成图像，支持 z-image / qwen-image / 万相多个模型。',
  'example.image-editing.title': '图像编辑',
  'example.image-editing.description':
    '上传 1~3 张图片，用一条文字指令通过 qwen-image 模型编辑它们。',
  'example.image-generation.title': '图像生成（异步任务）',
  'example.image-generation.description': '通过异步任务生成 qwen-image-3.0 / wan2.7-image 的图像。',
  'example.video-generation.title': '视频生成',
  'example.video-generation.description': '通过异步任务生成视频并在线播放。',

  'example.asr-realtime.title': '实时语音识别',
  'example.asr-realtime.description': '对着麦克风说话，实时转写为文字。',
  'example.file-transcription.title': '录音文件识别',
  'example.file-transcription.description': '提交录音文件的异步转写任务，轮询后得到转写文本。',
  'example.tts.title': '语音合成',
  'example.tts.description': '把文本合成为语音并播放。',
  'example.tts-realtime.title': '实时语音合成',
  'example.tts-realtime.description': '文本经 WebSocket 会话实时合成为音频，边合成边播放。',
  'example.audio-chat.title': '实时语音对话',
  'example.audio-chat.description': '与 qwen-audio 实时模型语音对话，回复转写与语音实时回放。',

  'example.embedding.title': '文本向量化',
  'example.embedding.description': '把文本转换为向量并计算相似度。',
  'example.multimodal-embedding.title': '多模态向量',
  'example.multimodal-embedding.description': '把文本和图片向量化到同一空间并计算相似度矩阵。',
  'example.rerank.title': '文本重排',
  'example.rerank.description': '按相关性对候选文档重新排序。',

  'example.voice-chat.title': '实时多模态对话',
  'example.voice-chat.description': '与 Qwen-Omni 实时模型进行语音对话，回复的文字与音频实时返回。',
  'example.omni.title': '全模态理解',
  'example.omni.description':
    '把文字与图片、音频一起发给 Qwen-Omni 模型，流式获取文本回答与思考过程。',
  'example.audio-understanding.title': '音频理解',
  'example.audio-understanding.description': '上传或选择音频，让模型回答关于它的问题。',
  'example.live-translate.title': '实时音视频翻译',
  'example.live-translate.description':
    '对着麦克风说话，qwen-livetranslate 实时模型同步译出目标语种。',
  'example.livetranslate-file.title': '非实时翻译',
  'example.livetranslate-file.description':
    '用 qwen3-livetranslate-flash 一次性翻译音视频文件（该模型将于 2027-03-01 下线），译文流式返回。',
  'example.uni-translation.title': '全模态翻译',
  'example.uni-translation.description':
    '用 qwen-mt-uni 翻译多条文本，或把文档、图片等文件译出同格式译文。',

  'example.application.title': '应用调用',
  'example.application.description':
    '调用你在百炼控制台创建的智能体或工作流应用，流式返回答案与执行过程。',

  'example.model-list.title': '模型列表',
  'example.model-list.description': '查询百炼模型目录：能力、上下文窗口、Token 上限与分页。',

  'example.openai-compatible.title': 'OpenAI 兼容接口',
  'example.openai-compatible.description': '用 OpenAI 兼容端点流式对话，omni 模型可选语音回答。',
  'example.hosted-file.title': '托管文件',
  'example.hosted-file.description': '上传文件到百炼托管存储，再用 qwen-doc-turbo 就文件内容提问。',
  'example.tokenizer.title': '文本分词',
  'example.tokenizer.description':
    '把文本切成 token 并返回每个 token 的 id 与总数。分词接口目前只支持 qwen-plus / qwen-max / qwen-turbo，这三个模型将于 2027-03-01 下线。',
  'example.happyoyster.title': 'HappyOyster 世界模型',
  'example.happyoyster.description': '创建一个交互式世界，领取旅行凭证并生成旅程视频。',

  'examplePage.demo': '演示',
  'examplePage.code': '代码',
  'examplePage.run': '运行',
  'examplePage.running': '运行中…',
  'examplePage.cancel': '取消',
  'examplePage.copy': '复制',
  'examplePage.copied': '已复制',
  'examplePage.apiKeyRequired': '运行前请在右上角配置 API Key。',
  'examplePage.model': '模型',
  'examplePage.error': '出错了',
  'examplePage.cancelled': '已取消',
  'examplePage.usage': '用量',
  'examplePage.requestId': '请求 ID',

  'home.hero': '在浏览器里体验百炼 API',
  'home.heroDescription':
    '这个站点由 Angular 负责界面，.NET WebAssembly 负责调用 Cnblogs.DashScope.Sdk，所有请求都从你的浏览器直接发往 DashScope，没有任何中间服务器。选择一个分类开始体验：',
  'home.securityNote':
    '安全提示：本站为静态站点，没有后端。你的 API Key 只保存在本地浏览器，建议用临时 Key（额度可控、1 小时过期）。',
  'home.categoryCount': '个示例',
  'home.framework': '技术栈',
  'home.frameworkDetail': 'Angular + TailwindCSS 渲染界面，.NET 10 WebAssembly 运行 SDK。',
  'home.openSource': '开源',
  'home.openSourceDetail': '示例代码与后端实现都在 cnblogs/DashScopeSDK 仓库里。',
} as const;

export type TranslationKey = keyof typeof zh;
