import type { TranslationKey } from './zh';

// Must mirror zh.ts one to one, the type below fails the build on drift.
export const en: Record<TranslationKey, string> = {
  'app.title': 'DashScope SDK Interactive Samples',
  'app.subtitle': 'Run Cnblogs.DashScope.Sdk right in your browser',

  'header.apiKey': 'API Key',
  'header.github': 'GitHub',
  'header.language': '切换到中文',
  'header.theme': 'Toggle color theme',
  'header.menu': 'Menu',

  'theme.light': 'Light',
  'theme.dark': 'Dark',
  'theme.system': 'System',

  'apiKey.title': 'DashScope API Key',
  'apiKey.description':
    'The samples call the Bailian API straight from your browser. Enter your own API key; it stays in your browser and is only sent to dashscope.aliyuncs.com, never to any third party.',
  'apiKey.inputLabel': 'API key (starts with sk-)',
  'apiKey.inputPlaceholder': 'sk-xxxxxxxxxxxxxxxxxxxxxxxx',
  'apiKey.workspaceLabel': 'Workspace id (optional)',
  'apiKey.workspacePlaceholder': 'Leave empty for the default workspace',
  'apiKey.workspaceHint':
    'With a workspace id the requests go to the domain of that workspace, use an API key created in it.',
  'apiKey.remember': 'Remember key (localStorage)',
  'apiKey.save': 'Save',
  'apiKey.clear': 'Clear',
  'apiKey.temporary': 'Exchange temporary key',
  'apiKey.temporaryHint':
    'Exchange your permanent key for a 1-hour temporary one, better for demos',
  'apiKey.required': 'Configure an API key first',
  'apiKey.empty': 'Not configured',
  'apiKey.temporaryDone': 'Temporary key issued',

  'category.text': 'Text Generation & Visual Understanding',
  'category.vision': 'Vision',
  'category.speech': 'Speech',
  'category.embedding': 'Embedding & Rerank',
  'category.omni': 'Omni-Modal',
  'category.application': 'Applications',
  'category.management': 'Model Management',
  'category.more': 'More',

  'example.text-generation.title': 'Text generation',
  'example.text-generation.description':
    'Chat with the qwen models, with streaming output and reasoning display.',
  'example.image-understanding.title': 'Image understanding',
  'example.image-understanding.description':
    'Upload or link an image and let the qwen-vl model answer questions about it, with streaming output and reasoning.',
  'example.video-understanding.title': 'Video understanding',
  'example.video-understanding.description':
    'Link a public video, sample its frames and stream an answer about what happens in it.',
  'example.multi-turn-chat.title': 'Multi-turn chat',
  'example.multi-turn-chat.description':
    'Keep a conversation history across turns, with a system prompt, reasoning and per-turn usage.',
  'example.structured-output.title': 'Structured output',
  'example.structured-output.description':
    'Force JSON output through response_format and parse the answer in the page.',
  'example.prefix-completion.title': 'Prefix continuation',
  'example.prefix-completion.description':
    'Mark an assistant message as partial and let the model continue it.',
  'example.tool-calling.title': 'Tool calling',
  'example.tool-calling.description':
    'Function calling: offer mock tools (weather, calculator, time) to the model and watch the call trace and the final answer.',
  'example.web-search.title': 'Web search',
  'example.web-search.description':
    'Enable web search for the answer and list the sources the service returns.',
  'example.code-interpreter.title': 'Code interpreter',
  'example.code-interpreter.description':
    'Enable the code interpreter and let the model write and run code for questions that need exact computation.',
  'example.qwen-mt.title': 'Translation (Qwen-MT)',
  'example.qwen-mt.description':
    'Translate text with the qwen-mt models, with a domain hint, a glossary and streaming output.',
  'example.ocr.title': 'Text recognition (OCR)',
  'example.ocr.description':
    'Read the text of an image with the qwen3.5-ocr model: plain text, tables, formulas, documents and key information extraction.',

  'example.text-to-image.title': 'Text to image',
  'example.text-to-image.description':
    'Generate images in one synchronous call with the z-image, qwen-image and wan models.',
  'example.image-editing.title': 'Image editing',
  'example.image-editing.description':
    'Upload 1-3 images and edit them with one text instruction through the qwen-image models.',
  'example.image-generation.title': 'Image generation (async task)',
  'example.image-generation.description':
    'Generate images with qwen-image-3.0 or wan2.7-image through the async task API.',
  'example.video-generation.title': 'Video generation',
  'example.video-generation.description':
    'Generate a video through the async task API and play it.',

  'example.asr-realtime.title': 'Real-time speech recognition',
  'example.asr-realtime.description': 'Talk to your microphone and get live transcription.',
  'example.file-transcription.title': 'File transcription',
  'example.file-transcription.description':
    'Submit a recorded audio file to the async transcription task and poll for the transcript.',
  'example.tts.title': 'Speech synthesis',
  'example.tts.description': 'Turn text into speech and play it.',
  'example.tts-realtime.title': 'Real-time speech synthesis',
  'example.tts-realtime.description':
    'Synthesize speech from text over a websocket session, streaming audio while it synthesizes.',
  'example.audio-chat.title': 'Real-time voice conversation',
  'example.audio-chat.description':
    'Talk to the qwen-audio realtime models, the reply transcript and audio stream back live.',

  'example.embedding.title': 'Text embeddings',
  'example.embedding.description': 'Vectorize texts and compute similarities.',
  'example.multimodal-embedding.title': 'Multimodal embeddings',
  'example.multimodal-embedding.description':
    'Vectorize texts and images into one space and compute a similarity matrix.',
  'example.rerank.title': 'Text rerank',
  'example.rerank.description': 'Rerank candidate documents by relevance.',

  'example.voice-chat.title': 'Real-time omni chat',
  'example.voice-chat.description':
    'Have a voice conversation with the Qwen-Omni realtime models, the reply text and audio stream back live.',
  'example.omni.title': 'Omni understanding',
  'example.omni.description':
    'Send text plus an image and audio to a Qwen-Omni model and stream back the text answer and reasoning.',
  'example.audio-understanding.title': 'Audio understanding',
  'example.audio-understanding.description': 'Ask the model questions about an audio clip.',
  'example.live-translate.title': 'Real-time translation',
  'example.live-translate.description':
    'Talk into your microphone and the qwen-livetranslate realtime models translate into the target language live.',
  'example.livetranslate-file.title': 'File translation',
  'example.livetranslate-file.description':
    'Translate an audio or video file at once with qwen3-livetranslate-flash (it retires on 2027-03-01), the translation streams back.',
  'example.uni-translation.title': 'Universal translation',
  'example.uni-translation.description':
    'Translate several texts with qwen-mt-uni, or translate a document or image into a file of the same format.',

  'example.application.title': 'Application calling',
  'example.application.description':
    'Call your Bailian console application (agent or workflow) and stream the answer plus its execution trace.',

  'example.model-list.title': 'Model list',
  'example.model-list.description':
    'Query the Bailian model catalog: capabilities, context windows, token limits, paging.',

  'example.openai-compatible.title': 'OpenAI-compatible API',
  'example.openai-compatible.description':
    'Chat completions through the OpenAI-compatible endpoint; omni models can answer with voice.',
  'example.hosted-file.title': 'Hosted files',
  'example.hosted-file.description':
    'Upload a file to the Bailian hosted storage, then ask qwen-doc-turbo about its content.',
  'example.tokenizer.title': 'Tokenization',
  'example.tokenizer.description':
    'Split a text into tokens and return each token id plus the total count. The endpoint serves qwen-plus, qwen-max and qwen-turbo only, which retire on 2027-03-01.',
  'example.happyoyster.title': 'HappyOyster world model',
  'example.happyoyster.description':
    'Create an interactive world, get a travel credential and fetch the journey video.',

  'examplePage.demo': 'Demo',
  'examplePage.code': 'Code',
  'examplePage.run': 'Run',
  'examplePage.running': 'Running…',
  'examplePage.cancel': 'Cancel',
  'examplePage.copy': 'Copy',
  'examplePage.copied': 'Copied',
  'examplePage.apiKeyRequired': 'Configure an API key (top right) before running.',
  'examplePage.model': 'Model',
  'examplePage.error': 'Error',
  'examplePage.cancelled': 'Cancelled',
  'examplePage.usage': 'Usage',
  'examplePage.requestId': 'Request id',

  'home.hero': 'Try the Bailian API in your browser',
  'home.heroDescription':
    'Angular renders the pages, .NET WebAssembly runs Cnblogs.DashScope.Sdk, and every request goes straight from your browser to DashScope — no middleman server involved. Pick a category to start:',
  'home.securityNote':
    'Security note: this site is a static page without a backend. Your API key never leaves your browser; a temporary key (hourly expiry, capped quota) is recommended.',
  'home.categoryCount': 'samples',
  'home.framework': 'Tech stack',
  'home.frameworkDetail': 'Angular + TailwindCSS for the UI, .NET 10 WebAssembly for the SDK.',
  'home.openSource': 'Open source',
  'home.openSourceDetail': 'Sample code and the backend live in the cnblogs/DashScopeSDK repo.',
};
