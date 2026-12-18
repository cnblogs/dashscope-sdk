// Typed mirror of the [JSExport] surface of Cnblogs.DashScope.WebSample.Bridge.
// Keep in sync with the C# side when adding example methods: the PascalCase members inside
// NamespaceExports must match the generated export names exactly.

/** One event pushed through a bridge stream callback. */
export type StreamEvent =
  | {
      type: 'delta';
      content?: string;
      reasoning?: string;
      usage?: Usage | null;
      requestId?: string;
    }
  | { type: 'started'; taskId?: string }
  | { type: 'asr'; event: string; text?: string; sentenceEnd?: boolean }
  | {
      type: 'audio';
      audioBase64: string;
      /** Whether the chunk carries speech (a duplex model streams silence while it listens). */
      speaking?: boolean;
    }
  | {
      type: 'event';
      eventType: string;
      delta?: string;
      transcript?: string;
      text?: string;
      /** Where the content starts on the session timeline, in ms (a live transcript delta). */
      startMs?: number | null;
      /** Where the content ends on the session timeline, in ms (a live transcript delta). */
      endMs?: number | null;
      /** The recognized speech is still being revised (a transcription delta). */
      interim?: boolean;
      /** The server VAD detected the user's speech (speech_started, speech_stopped). */
      listening?: boolean;
      /** A structured payload of the event (a tool call, a search reference, usage details). */
      data?: Record<string, unknown> | null;
    }
  | { type: 'done' }
  | { type: 'cancelled' }
  | { type: 'error'; message: string };

export interface Usage {
  inputTokens?: number;
  outputTokens?: number;
  totalTokens?: number;
  reasoningTokens?: number | null;
}

export interface ChatMessage {
  role: 'system' | 'user' | 'assistant';
  content: string;
}

export interface ChatCompletionRequest {
  model: string;
  messages: ChatMessage[];
  temperature?: number;
  maxTokens?: number;
  enableThinking?: boolean;
}

/**
 * The friendly (camelCase) facade over the bridge, built by `bridgeOf`.
 * Every async method returns JSON strings; failures reject the promise with the message.
 */
export interface BridgeApi {
  configure(apiKey: string, workspaceId: string | null): void;
  cancel(operationId: string): void;
  chatCompletionAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream a structured (JSON) completion with response_format json_object: request
   * { model, instruction, input, schema? } (schema appended to the instruction) -> delta
   * envelopes { type: 'delta', content, usage, requestId }, finally { type: 'done' }.
   */
  generateStructuredOutputAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream the continuation of an assistant prefix (partial = true, no thinking): request
   * { model, prompt, prefix, temperature? } -> delta envelopes { type: 'delta', content,
   * usage, requestId }, finally { type: 'done' }.
   */
  continuePrefixAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream an answer with web search enabled: request { model, question, strategy? } ->
   * { type: 'event', eventType: 'search', data: { results: [{ index, title, siteName, icon,
   * url }] } }, delta envelopes { type: 'delta', content, usage, requestId },
   * { type: 'event', eventType: 'searchUsage', data: { count } }, finally { type: 'done' }.
   */
  searchWebAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream an omni understanding (Qwen-Omni via the multimodal endpoint): request
   * { model, question, imageUrl|imageBase64, imageFormat?, audioUrl|audioBase64, audioFormat?,
   * enableThinking? } -> delta envelopes { type: 'delta', content, reasoning, usage, requestId }
   * (reasoning only for the thinking models), finally { type: 'done' }.
   */
  understandOmniAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream an OpenAI compatible chat completion: request { model, prompt, voice? } -> delta
   * envelopes { type: 'delta', content, reasoning, usage }, { type: 'audio', audioBase64 } for
   * every audio piece (base64 raw pcm, 24 kHz 16-bit mono, voice set for the omni models only),
   * { type: 'event', eventType: 'chunk', data } describing the first few raw chunks, finally
   * { type: 'done' }.
   */
  openAiChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Function calling with sample tools executed in the bridge: request { model, question,
   * tools: ('weather' | 'calculate' | 'time')[] }. Streams { type: 'event', eventType:
   * 'tool_call', data: { id, name, arguments } } for every call the model requested,
   * { type: 'event', eventType: 'tool_result', data: { name, result } } for every executed tool,
   * { type: 'delta', content, reasoning?, usage, requestId } for the streamed answer (at most two
   * round trips), finally { type: 'done' }.
   */
  runToolCallingAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Code interpreter: request { model, question, enableThinking? }. Streams { type: 'event',
   * eventType: 'code', data: { code } } whenever the executed code was reported,
   * { type: 'delta', content, reasoning?, requestId }, then { type: 'event', eventType: 'usage',
   * data: { inputTokens, outputTokens, reasoningTokens, totalTokens, codeInterpreterCalls } },
   * finally { type: 'done' }.
   */
  runCodeInterpreterAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  issueTemporaryApiKeyAsync(operationId: string, expireSeconds: number): Promise<string>;
  /** text embedding, request: { model, texts[] } -> { vectors: number[][], usage } */
  getEmbeddingsAsync(requestJson: string, operationId: string): Promise<string>;
  /** text rerank, request: { model, query, documents[] } -> { results: [{ index, relevanceScore }], usage } */
  rerankDocumentsAsync(requestJson: string, operationId: string): Promise<string>;
  /** image synthesis task, request: { model, prompt, size?, n? } -> { taskId } */
  createImageSynthesisTaskAsync(requestJson: string, operationId: string): Promise<string>;
  /** poll an image task -> { status, results?: { url }[], usage?, message? } */
  getImageSynthesisTaskAsync(taskId: string, operationId: string): Promise<string>;
  /**
   * text-to-image through the synchronous multimodal api, request: { model, prompt,
   * negativePrompt?, size?, n?, seed?, promptExtend?, watermark?, thinkingMode? } ->
   * { images: [{ url }], usage?, requestId }
   */
  generateImagesAsync(requestJson: string, operationId: string): Promise<string>;
  /**
   * image editing through the synchronous multimodal api, request: { model, prompt,
   * images: url|dataUri[], size?, n? } -> { images: [{ url }], usage?, requestId }
   */
  editImagesAsync(requestJson: string, operationId: string): Promise<string>;
  /** video synthesis task, request: { model, prompt, imageUrl? } -> { taskId } */
  createVideoSynthesisTaskAsync(requestJson: string, operationId: string): Promise<string>;
  /** poll a video task -> { status, videoUrl?, message? } */
  getVideoSynthesisTaskAsync(taskId: string, operationId: string): Promise<string>;
  /** speech synthesis, request: { model, text, voice?, format? } -> { audioBase64, usage } */
  getSpeechSynthesisAsync(requestJson: string, operationId: string): Promise<string>;
  /** multimodal (audio) understanding, request: { model, audioUrl|audioBase64, audioFormat?, question } -> { content, usage } */
  getMultimodalGenerationAsync(requestJson: string, operationId: string): Promise<string>;
  /**
   * File transcription task (long audio, async), request: { model, fileUrl? | (audioBase64 +
   * audioFormat) } -> { taskId }, poll with getFileTranscriptionTaskAsync.
   */
  createFileTranscriptionTaskAsync(requestJson: string, operationId: string): Promise<string>;
  /**
   * Poll a transcription task -> { status, text?, languages?, channels?, durationSeconds?,
   * requestId, message? }; on success the result file was downloaded and the transcript text
   * extracted.
   */
  getFileTranscriptionTaskAsync(taskId: string, operationId: string): Promise<string>;
  /**
   * Stream an image understanding answer (qwen-vl via the multimodal endpoint): request
   * { model, question, imageUrl | (imageBase64 + imageFormat), enableThinking? } -> delta
   * envelopes { type: 'delta', content, reasoning?, usage, requestId } (reasoning only when the
   * model thinks), finally { type: 'done' }.
   */
  understandImagesAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream a video understanding answer (public video, one frame every 1/fps seconds): request
   * { model, videoUrl, question, fps?, maxFrames? } -> delta envelopes as understandImagesAsync.
   */
  understandVideoAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Stream the text of an image (qwen3.5-ocr, optional built-in task text_recognition |
   * advanced_recognition | table_parsing | formula_recognition | document_parsing |
   * key_information_extraction): request { model, task?, imageUrl | (imageBase64 + imageFormat),
   * enableRotate? } -> delta envelopes as understandImagesAsync (structured word coordinates need
   * a non-streaming call).
   */
  recognizeTextAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Open a realtime ASR session and push events: { type: 'started', taskId }, { type: 'asr',
   * event, text, sentenceEnd }, finally { type: 'done' }. Feed mic chunks with
   * sendSpeechRecognitionAudioAsync, end with stopSpeechRecognitionAsync.
   */
  startSpeechRecognitionAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Send one base64 PCM chunk (16-bit LE mono) into the live session. */
  sendSpeechRecognitionAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  /** Finish the task and close the session. */
  stopSpeechRecognitionAsync(operationId: string): Promise<void>;
  /**
   * Open a realtime TTS session (qwen3-tts-flash-realtime), send the text and pump envelopes:
   * { type: 'started' }, { type: 'audio', audioBase64 } (16-bit LE mono pcm chunks),
   * { type: 'event', eventType: 'response.done', data: usage }, finally { type: 'done' } when
   * the server closed the session. Abort with stopTtsRealtimeAsync.
   */
  startTtsRealtimeAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Abort the live session, the stream ends with a cancelled event. */
  stopTtsRealtimeAsync(operationId: string): Promise<void>;
  /**
   * Open an omni realtime voice chat and pump envelopes: { type: 'started' } once the session
   * configuration was confirmed, { type: 'audio', audioBase64 } (pcm 24k mono), { type: 'event',
   * eventType, delta?|transcript?|text?, interim?, listening? }, finally { type: 'done' }. Feed
   * mic audio and camera frames with the send methods below.
   */
  startVoiceChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Send one base64 PCM chunk (16 kHz 16-bit mono) into the input audio buffer. */
  sendVoiceChatAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  /** Send one base64 jpeg frame (≤256 KB, ~1 fps, after the first audio of the turn). */
  sendVoiceChatImageAsync(operationId: string, imageBase64: string): Promise<void>;
  /** Close the session. */
  stopVoiceChatAsync(operationId: string): Promise<void>;
  /**
   * Open a realtime voice conversation (qwen-audio-3.x-realtime) and pump envelopes: { type:
   * 'started' } once the session configuration was confirmed, { type: 'audio', audioBase64 } (pcm
   * 24k mono), { type: 'event', eventType, delta?|transcript?|text?, interim?, listening? },
   * finally { type: 'done' }. Feed mic audio with sendAudioChatAudioAsync, close with
   * stopAudioChatAsync.
   */
  startAudioChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Send one base64 PCM chunk (16 kHz 16-bit mono) into the input audio buffer. */
  sendAudioChatAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  /** Close the session. */
  stopAudioChatAsync(operationId: string): Promise<void>;
  /**
   * Open a live voice agent session (qwen-audio-3.1-live, workspace domain) and pump envelopes:
   * { type: 'started' } once the session configuration was confirmed, { type: 'audio',
   * audioBase64, speaking } (pcm 24k mono), { type: 'event', eventType } for the transcripts
   * (session.input_transcript.delta / session.output_transcript.delta with delta), the
   * confirmations of the microphone switch (session.input_audio.muted / unmuted), the agent
   * activity (delegation, feedback, tool_call, tool_result, backend), the usage ({ seconds }),
   * the end (closed: { reason, seconds }) and the errors of the server ({ code, message }), the
   * delta envelopes of the backend model (responses delegation), finally { type: 'done' }. Feed
   * mic audio with sendAudioLiveAudioAsync, switch the microphone with setAudioLiveMutedAsync,
   * end with stopAudioLiveAsync.
   */
  startAudioLiveAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Send one base64 PCM chunk (16 kHz 16-bit mono) into the session, nothing goes out while muted. */
  sendAudioLiveAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  /** Mute or unmute the microphone, the session.input_audio.muted / unmuted event confirms it. */
  setAudioLiveMutedAsync(operationId: string, muted: boolean): Promise<void>;
  /** End the session with session.close, the stream ends with a done event. */
  stopAudioLiveAsync(operationId: string): Promise<void>;
  /**
   * Open a realtime translation session (qwen-livetranslate-realtime) and pump envelopes: {
   * type: 'started' } once the session configuration was confirmed, { type: 'audio',
   * audioBase64 } (the synthesized translation audio), { type: 'event', eventType,
   * delta?|transcript?|text?, interim?, listening? } for the source transcription and the
   * translation, finally { type: 'done' }. Feed mic audio with sendLiveTranslateAudioAsync, close
   * with stopLiveTranslateAsync.
   */
  startLiveTranslateAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** Send one base64 PCM chunk (16 kHz 16-bit mono) into the input audio buffer. */
  sendLiveTranslateAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  /** Close the session. */
  stopLiveTranslateAsync(operationId: string): Promise<void>;
  /** happyoyster: create an adventure world, request { prompt, firstFrameUrl } -> { encryptedWorldId, status } */
  happyOysterCreateWorldAsync(requestJson: string, operationId: string): Promise<string>;
  /** -> { status, name?, firstFrame? } */
  happyOysterGetWorldBuildStatusAsync(
    encryptedWorldId: string,
    operationId: string,
  ): Promise<string>;
  /** -> { items: [{ encryptedWorldId, status, name? }], pagination } */
  happyOysterListWorldsAsync(operationId: string): Promise<string>;
  /** -> { world: { encryptedWorldId, status, name?, sceneImage?, roleImage?, ... } } */
  happyOysterGetWorldDetailAsync(encryptedWorldId: string, operationId: string): Promise<string>;
  /** -> { data } */
  happyOysterDeleteWorldAsync(encryptedWorldId: string, operationId: string): Promise<string>;
  /** -> { ticket, expiresIn } */
  happyOysterGetTravelCredentialAsync(
    encryptedWorldId: string,
    operationId: string,
  ): Promise<string>;
  /** -> { items: [{ encryptedTravelId, status, durationSec? }], pagination } */
  happyOysterListTravelsAsync(operationId: string): Promise<string>;
  /** -> { composeStatus, videos: [{ url, status, durationSec? }] } */
  happyOysterGetTravelArtifactsAsync(
    encryptedTravelId: string,
    operationId: string,
  ): Promise<string>;
  /**
   * Stream a Bailian application call: { type: 'delta', content, thoughts?,
   * workflowMessage?, usage?, requestId } envelopes, finally { type: 'done' }. Request:
   * { appId, prompt, modelId?, enableThinking?, hasThoughts?, enableWebSearch?, flowStreamMode? }.
   */
  callApplicationAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** model catalog page, request { name?, capability?, pageNo, pageSize } -> { total, pageNo, pageSize, models: [{ model, name, capabilities, contextWindow, ... }] } */
  listModelsAsync(requestJson: string, operationId: string): Promise<string>;
  /** upload a hosted file, request { fileBase64, filename } -> { fileId, filename, bytes, status } */
  uploadHostedFileAsync(requestJson: string, operationId: string): Promise<string>;
  /** ask about a hosted file, request { model, fileId, question }, streams { type: 'delta', content, usage?, requestId } */
  hostedFileChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /** tokenize a text, request { model, text } -> { inputTokens, tokenIds: number[], tokens: string[] } */
  tokenizeTextAsync(requestJson: string, operationId: string): Promise<string>;
  /** multimodal embeddings, request { model, texts[], images[] } -> { items: [{ index, type, dimensions }], vectors, usage? } */
  getMultimodalEmbeddingsAsync(requestJson: string, operationId: string): Promise<string>;
  /**
   * Stream a qwen-mt text translation, request: { model, text, sourceLang, targetLang,
   * domains?, terms?: [{ source, target }] }, pushes { type: 'delta', content, usage?,
   * requestId? }, finally { type: 'done' }.
   */
  translateTextAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  /**
   * Translate texts or a file with qwen-mt-uni (synchronous), request: { sourceTexts? |
   * fileUrl?, sourceLang?, targetLang, domainHint?, formatHint?, glossary?: [{ source,
   * target }], imageSegment? } -> { fileType, translatedTexts?, translatedFileUrl?, usage?,
   * requestId }.
   */
  translateUniAsync(requestJson: string, operationId: string): Promise<string>;
  /** qwen-mt-uni file translation task, request: same as translateUniAsync with a fileUrl -> { taskId } */
  createUniTranslationTaskAsync(requestJson: string, operationId: string): Promise<string>;
  /** poll a uni translation task -> { status, success?, fileUrl?, fileType?, message?, usage?, requestId } */
  getUniTranslationTaskAsync(taskId: string, operationId: string): Promise<string>;
  /**
   * Stream a qwen3-livetranslate-flash audio / video file translation, request: { mediaUrl,
   * mediaType: 'audio' | 'video', audioFormat?, sourceLang?, targetLang, audioOutput?,
   * outputVoice? }, pushes { type: 'delta', content, usage? }, { type: 'audio', audioBase64 }
   * (when audioOutput), finally { type: 'done' }.
   */
  translateMediaAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
}

/** Raw export surface: [JSExport] members keep their .NET names on the JS object. */
export interface BridgeRawApi {
  Configure(apiKey: string, workspaceId: string | null): void;
  Cancel(operationId: string): void;
  ChatCompletionAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  GenerateStructuredOutputAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  ContinuePrefixAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SearchWebAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  UnderstandOmniAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  OpenAiChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  RunToolCallingAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  RunCodeInterpreterAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  IssueTemporaryApiKeyAsync(operationId: string, expireSeconds: number): Promise<string>;
  GetEmbeddingsAsync(requestJson: string, operationId: string): Promise<string>;
  RerankDocumentsAsync(requestJson: string, operationId: string): Promise<string>;
  CreateImageSynthesisTaskAsync(requestJson: string, operationId: string): Promise<string>;
  GetImageSynthesisTaskAsync(taskId: string, operationId: string): Promise<string>;
  GenerateImagesAsync(requestJson: string, operationId: string): Promise<string>;
  EditImagesAsync(requestJson: string, operationId: string): Promise<string>;
  CreateVideoSynthesisTaskAsync(requestJson: string, operationId: string): Promise<string>;
  GetVideoSynthesisTaskAsync(taskId: string, operationId: string): Promise<string>;
  GetSpeechSynthesisAsync(requestJson: string, operationId: string): Promise<string>;
  GetMultimodalGenerationAsync(requestJson: string, operationId: string): Promise<string>;
  CreateFileTranscriptionTaskAsync(requestJson: string, operationId: string): Promise<string>;
  GetFileTranscriptionTaskAsync(taskId: string, operationId: string): Promise<string>;
  UnderstandImagesAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  UnderstandVideoAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  RecognizeTextAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  StartSpeechRecognitionAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SendSpeechRecognitionAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  StopSpeechRecognitionAsync(operationId: string): Promise<void>;
  StartTtsRealtimeAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  StopTtsRealtimeAsync(operationId: string): Promise<void>;
  StartVoiceChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SendVoiceChatAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  SendVoiceChatImageAsync(operationId: string, imageBase64: string): Promise<void>;
  StopVoiceChatAsync(operationId: string): Promise<void>;
  StartAudioChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SendAudioChatAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  StopAudioChatAsync(operationId: string): Promise<void>;
  StartAudioLiveAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SendAudioLiveAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  SetAudioLiveMutedAsync(operationId: string, muted: boolean): Promise<void>;
  StopAudioLiveAsync(operationId: string): Promise<void>;
  StartLiveTranslateAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  SendLiveTranslateAudioAsync(operationId: string, audioBase64: string): Promise<void>;
  StopLiveTranslateAsync(operationId: string): Promise<void>;
  HappyOysterCreateWorldAsync(requestJson: string, operationId: string): Promise<string>;
  HappyOysterGetWorldBuildStatusAsync(
    encryptedWorldId: string,
    operationId: string,
  ): Promise<string>;
  HappyOysterListWorldsAsync(operationId: string): Promise<string>;
  HappyOysterGetWorldDetailAsync(encryptedWorldId: string, operationId: string): Promise<string>;
  HappyOysterDeleteWorldAsync(encryptedWorldId: string, operationId: string): Promise<string>;
  HappyOysterGetTravelCredentialAsync(
    encryptedWorldId: string,
    operationId: string,
  ): Promise<string>;
  HappyOysterListTravelsAsync(operationId: string): Promise<string>;
  HappyOysterGetTravelArtifactsAsync(
    encryptedTravelId: string,
    operationId: string,
  ): Promise<string>;
  CallApplicationAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  ListModelsAsync(requestJson: string, operationId: string): Promise<string>;
  UploadHostedFileAsync(requestJson: string, operationId: string): Promise<string>;
  HostedFileChatAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  TokenizeTextAsync(requestJson: string, operationId: string): Promise<string>;
  GetMultimodalEmbeddingsAsync(requestJson: string, operationId: string): Promise<string>;
  TranslateTextAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
  TranslateUniAsync(requestJson: string, operationId: string): Promise<string>;
  CreateUniTranslationTaskAsync(requestJson: string, operationId: string): Promise<string>;
  GetUniTranslationTaskAsync(taskId: string, operationId: string): Promise<string>;
  TranslateMediaAsync(
    requestJson: string,
    operationId: string,
    onChunk: (chunk: string) => void,
  ): Promise<void>;
}

export type NamespaceExports = {
  Cnblogs: {
    DashScope: {
      WebSample: {
        Bridge: BridgeRawApi;
      };
    };
  };
};

/** Parses one stream envelope, thrown strings from the bridge are already JSON. */
export function parseStreamEvent(chunk: string): StreamEvent {
  return JSON.parse(chunk) as StreamEvent;
}

/** Wraps the PascalCase JSExport surface into the camelCase facade. */
export function bridgeOf(exports: NamespaceExports): BridgeApi {
  const bridge = exports.Cnblogs.DashScope.WebSample.Bridge;
  return {
    configure: (apiKey, workspaceId) => bridge.Configure(apiKey, workspaceId),
    cancel: (operationId) => bridge.Cancel(operationId),
    chatCompletionAsync: (requestJson, operationId, onChunk) =>
      bridge.ChatCompletionAsync(requestJson, operationId, onChunk),
    understandOmniAsync: (requestJson, operationId, onChunk) =>
      bridge.UnderstandOmniAsync(requestJson, operationId, onChunk),
    openAiChatAsync: (requestJson, operationId, onChunk) =>
      bridge.OpenAiChatAsync(requestJson, operationId, onChunk),
    runToolCallingAsync: (requestJson, operationId, onChunk) =>
      bridge.RunToolCallingAsync(requestJson, operationId, onChunk),
    runCodeInterpreterAsync: (requestJson, operationId, onChunk) =>
      bridge.RunCodeInterpreterAsync(requestJson, operationId, onChunk),
    generateStructuredOutputAsync: (requestJson, operationId, onChunk) =>
      bridge.GenerateStructuredOutputAsync(requestJson, operationId, onChunk),
    continuePrefixAsync: (requestJson, operationId, onChunk) =>
      bridge.ContinuePrefixAsync(requestJson, operationId, onChunk),
    searchWebAsync: (requestJson, operationId, onChunk) =>
      bridge.SearchWebAsync(requestJson, operationId, onChunk),
    issueTemporaryApiKeyAsync: (operationId, expireSeconds) =>
      bridge.IssueTemporaryApiKeyAsync(operationId, expireSeconds),
    getEmbeddingsAsync: (requestJson, operationId) =>
      bridge.GetEmbeddingsAsync(requestJson, operationId),
    rerankDocumentsAsync: (requestJson, operationId) =>
      bridge.RerankDocumentsAsync(requestJson, operationId),
    createImageSynthesisTaskAsync: (requestJson, operationId) =>
      bridge.CreateImageSynthesisTaskAsync(requestJson, operationId),
    getImageSynthesisTaskAsync: (taskId, operationId) =>
      bridge.GetImageSynthesisTaskAsync(taskId, operationId),
    generateImagesAsync: (requestJson, operationId) =>
      bridge.GenerateImagesAsync(requestJson, operationId),
    editImagesAsync: (requestJson, operationId) => bridge.EditImagesAsync(requestJson, operationId),
    createVideoSynthesisTaskAsync: (requestJson, operationId) =>
      bridge.CreateVideoSynthesisTaskAsync(requestJson, operationId),
    getVideoSynthesisTaskAsync: (taskId, operationId) =>
      bridge.GetVideoSynthesisTaskAsync(taskId, operationId),
    getSpeechSynthesisAsync: (requestJson, operationId) =>
      bridge.GetSpeechSynthesisAsync(requestJson, operationId),
    getMultimodalGenerationAsync: (requestJson, operationId) =>
      bridge.GetMultimodalGenerationAsync(requestJson, operationId),
    createFileTranscriptionTaskAsync: (requestJson, operationId) =>
      bridge.CreateFileTranscriptionTaskAsync(requestJson, operationId),
    getFileTranscriptionTaskAsync: (taskId, operationId) =>
      bridge.GetFileTranscriptionTaskAsync(taskId, operationId),
    understandImagesAsync: (requestJson, operationId, onChunk) =>
      bridge.UnderstandImagesAsync(requestJson, operationId, onChunk),
    understandVideoAsync: (requestJson, operationId, onChunk) =>
      bridge.UnderstandVideoAsync(requestJson, operationId, onChunk),
    recognizeTextAsync: (requestJson, operationId, onChunk) =>
      bridge.RecognizeTextAsync(requestJson, operationId, onChunk),
    startSpeechRecognitionAsync: (requestJson, operationId, onChunk) =>
      bridge.StartSpeechRecognitionAsync(requestJson, operationId, onChunk),
    sendSpeechRecognitionAudioAsync: (operationId, audioBase64) =>
      bridge.SendSpeechRecognitionAudioAsync(operationId, audioBase64),
    stopSpeechRecognitionAsync: (operationId) => bridge.StopSpeechRecognitionAsync(operationId),
    startTtsRealtimeAsync: (requestJson, operationId, onChunk) =>
      bridge.StartTtsRealtimeAsync(requestJson, operationId, onChunk),
    stopTtsRealtimeAsync: (operationId) => bridge.StopTtsRealtimeAsync(operationId),
    startVoiceChatAsync: (requestJson, operationId, onChunk) =>
      bridge.StartVoiceChatAsync(requestJson, operationId, onChunk),
    sendVoiceChatAudioAsync: (operationId, audioBase64) =>
      bridge.SendVoiceChatAudioAsync(operationId, audioBase64),
    sendVoiceChatImageAsync: (operationId, imageBase64) =>
      bridge.SendVoiceChatImageAsync(operationId, imageBase64),
    stopVoiceChatAsync: (operationId) => bridge.StopVoiceChatAsync(operationId),
    startAudioChatAsync: (requestJson, operationId, onChunk) =>
      bridge.StartAudioChatAsync(requestJson, operationId, onChunk),
    sendAudioChatAudioAsync: (operationId, audioBase64) =>
      bridge.SendAudioChatAudioAsync(operationId, audioBase64),
    stopAudioChatAsync: (operationId) => bridge.StopAudioChatAsync(operationId),
    startAudioLiveAsync: (requestJson, operationId, onChunk) =>
      bridge.StartAudioLiveAsync(requestJson, operationId, onChunk),
    sendAudioLiveAudioAsync: (operationId, audioBase64) =>
      bridge.SendAudioLiveAudioAsync(operationId, audioBase64),
    setAudioLiveMutedAsync: (operationId, muted) =>
      bridge.SetAudioLiveMutedAsync(operationId, muted),
    stopAudioLiveAsync: (operationId) => bridge.StopAudioLiveAsync(operationId),
    startLiveTranslateAsync: (requestJson, operationId, onChunk) =>
      bridge.StartLiveTranslateAsync(requestJson, operationId, onChunk),
    sendLiveTranslateAudioAsync: (operationId, audioBase64) =>
      bridge.SendLiveTranslateAudioAsync(operationId, audioBase64),
    stopLiveTranslateAsync: (operationId) => bridge.StopLiveTranslateAsync(operationId),
    happyOysterCreateWorldAsync: (requestJson, operationId) =>
      bridge.HappyOysterCreateWorldAsync(requestJson, operationId),
    happyOysterGetWorldBuildStatusAsync: (encryptedWorldId, operationId) =>
      bridge.HappyOysterGetWorldBuildStatusAsync(encryptedWorldId, operationId),
    happyOysterListWorldsAsync: (operationId) => bridge.HappyOysterListWorldsAsync(operationId),
    happyOysterGetWorldDetailAsync: (encryptedWorldId, operationId) =>
      bridge.HappyOysterGetWorldDetailAsync(encryptedWorldId, operationId),
    happyOysterDeleteWorldAsync: (encryptedWorldId, operationId) =>
      bridge.HappyOysterDeleteWorldAsync(encryptedWorldId, operationId),
    happyOysterGetTravelCredentialAsync: (encryptedWorldId, operationId) =>
      bridge.HappyOysterGetTravelCredentialAsync(encryptedWorldId, operationId),
    happyOysterListTravelsAsync: (operationId) => bridge.HappyOysterListTravelsAsync(operationId),
    happyOysterGetTravelArtifactsAsync: (encryptedTravelId, operationId) =>
      bridge.HappyOysterGetTravelArtifactsAsync(encryptedTravelId, operationId),
    callApplicationAsync: (requestJson, operationId, onChunk) =>
      bridge.CallApplicationAsync(requestJson, operationId, onChunk),
    listModelsAsync: (requestJson, operationId) => bridge.ListModelsAsync(requestJson, operationId),
    uploadHostedFileAsync: (requestJson, operationId) =>
      bridge.UploadHostedFileAsync(requestJson, operationId),
    hostedFileChatAsync: (requestJson, operationId, onChunk) =>
      bridge.HostedFileChatAsync(requestJson, operationId, onChunk),
    tokenizeTextAsync: (requestJson, operationId) =>
      bridge.TokenizeTextAsync(requestJson, operationId),
    getMultimodalEmbeddingsAsync: (requestJson, operationId) =>
      bridge.GetMultimodalEmbeddingsAsync(requestJson, operationId),
    translateTextAsync: (requestJson, operationId, onChunk) =>
      bridge.TranslateTextAsync(requestJson, operationId, onChunk),
    translateUniAsync: (requestJson, operationId) =>
      bridge.TranslateUniAsync(requestJson, operationId),
    createUniTranslationTaskAsync: (requestJson, operationId) =>
      bridge.CreateUniTranslationTaskAsync(requestJson, operationId),
    getUniTranslationTaskAsync: (taskId, operationId) =>
      bridge.GetUniTranslationTaskAsync(taskId, operationId),
    translateMediaAsync: (requestJson, operationId, onChunk) =>
      bridge.TranslateMediaAsync(requestJson, operationId, onChunk),
  };
}

export function newOperationId(): string {
  return crypto.randomUUID();
}
