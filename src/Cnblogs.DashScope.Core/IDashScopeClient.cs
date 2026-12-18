namespace Cnblogs.DashScope.Core;

/// <summary>
/// DashScope APIs.
/// </summary>
public interface IDashScopeClient
{
    /// <summary>
    /// Get the underlying api gateway address.
    /// </summary>
    Uri? BaseAddress { get; }

    /// <summary>
    /// Make a call to custom application.
    /// </summary>
    /// <param name="applicationId">Name of the application.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ApplicationResponse> GetApplicationResponseAsync(
        string applicationId,
        ApplicationRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Make a call to custom application.
    /// </summary>
    /// <param name="applicationId">Name of the application.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <typeparam name="TBizParams">Type of the biz_content.</typeparam>
    /// <returns></returns>
    Task<ApplicationResponse> GetApplicationResponseAsync<TBizParams>(
        string applicationId,
        ApplicationRequest<TBizParams> input,
        CancellationToken cancellationToken = default)
        where TBizParams : class;

    /// <summary>
    /// Make a call to custom application.
    /// </summary>
    /// <param name="applicationId">Name of the application.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    IAsyncEnumerable<ApplicationResponse> GetApplicationResponseStreamAsync(
        string applicationId,
        ApplicationRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Make a call to custom application.
    /// </summary>
    /// <param name="applicationId">Name of the application.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <typeparam name="TBizContent">Type of the biz_content.</typeparam>
    /// <returns></returns>
    IAsyncEnumerable<ApplicationResponse> GetApplicationResponseStreamAsync<TBizContent>(
        string applicationId,
        ApplicationRequest<TBizContent> input,
        CancellationToken cancellationToken = default)
        where TBizContent : class;

    /// <summary>
    /// Return textual completions as configured for a given prompt.
    /// </summary>
    /// <param name="input">The raw input payload for completion.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The completion result.</returns>
    Task<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> GetTextCompletionAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin a chat completions request and get an async enumerable of text output.
    /// </summary>
    /// <param name="input">The raw input payload for completion.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    IAsyncEnumerable<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> GetTextCompletionStreamAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Return textual completions as configured for a given input.
    /// </summary>
    /// <param name="input">The raw input payload for completion.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    Task<ModelResponse<MultimodalOutput, MultimodalTokenUsage>> GetMultimodalGenerationAsync(
        ModelRequest<MultimodalInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin a multimodal completions request and get an async enumerable of text output.
    /// </summary>
    /// <param name="input">The raw input payload for completion.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    IAsyncEnumerable<ModelResponse<MultimodalOutput, MultimodalTokenUsage>> GetMultimodalGenerationStreamAsync(
        ModelRequest<MultimodalInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an asynchronous speech transcription task for long audio files with
    /// qwen3-asr-flash-filetrans (or Paraformer file transcription models) and poll the result
    /// with <see cref="GetSpeechTranscriptionTaskAsync"/>. The task output carries a
    /// transcription url valid for 24 hours, download the JSON result file in time.
    /// </summary>
    /// <param name="input">The input of the transcription.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The created task with its id and status.</returns>
    Task<ModelResponse<SpeechTranscriptionOutput, SpeechTranscriptionUsage>> CreateSpeechTranscriptionTaskAsync(
        ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the status / result of a speech transcription task created by
    /// <see cref="CreateSpeechTranscriptionTaskAsync"/>.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task with its status and result.</returns>
    Task<DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>> GetSpeechTranscriptionTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Synthesize speech from text with qwen-audio-tts models (e.g. qwen-audio-3.0-tts-flash)
    /// and get the complete audio as a download url. This API is only served on the workspace
    /// domain, configure <see cref="DashScopeOptions.WorkspaceId"/> to route requests there.
    /// </summary>
    /// <param name="input">The input of the synthesis.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The synthesis result with the audio url.</returns>
    Task<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>> GetSpeechSynthesisAsync(
        ModelRequest<SpeechSynthesisInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin a speech synthesis request of qwen-audio-tts models and get an async enumerable
    /// of sentence events: sentence-begin / sentence-synthesis (base64 audio chunks, append
    /// them in order) / sentence-end frames, ending with a frame carrying the complete audio
    /// url. This API is only served on the workspace domain, configure
    /// <see cref="DashScopeOptions.WorkspaceId"/> to route requests there.
    /// </summary>
    /// <param name="input">The input of the synthesis.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The sentence events and the final audio url.</returns>
    IAsyncEnumerable<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>> GetSpeechSynthesisStreamAsync(
        ModelRequest<SpeechSynthesisInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clone a voice from a sample audio or design a voice from a text description, and
    /// manage the voices (list / query / update / delete), model <c>voice-enrollment</c>.
    /// The <see cref="VoiceCustomizationInput.Action"/> picks the operation. This API is
    /// only served on the workspace domain, configure <see cref="DashScopeOptions.WorkspaceId"/>
    /// to route requests there. MiniMax voices are cloned via
    /// <see cref="GetMultimodalGenerationAsync"/> with
    /// <see cref="MultimodalInput.Action"/> set to "voice_clone" instead.
    /// </summary>
    /// <param name="input">The input of the customization.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The customization result, which members are present depends on the action.</returns>
    Task<ModelResponse<VoiceCustomizationOutput, VoiceCustomizationUsage>> CustomizeVoiceAsync(
        ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Manage the custom hotword vocabularies of speech recognition (create / list /
    /// query / update / delete), model <c>speech-biasing</c>. The
    /// <see cref="VocabularyCustomizationInput.Action"/> picks the operation. This API is
    /// only served on the workspace domain, configure <see cref="DashScopeOptions.WorkspaceId"/>
    /// to route requests there.
    /// </summary>
    /// <param name="input">The input of the customization.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The customization result, which members are present depends on the action.</returns>
    Task<ModelResponse<VocabularyCustomizationOutput, VocabularyCustomizationUsage>> CustomizeVocabularyAsync(
        ModelRequest<VocabularyCustomizationInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Return the computed embeddings for a given prompt.
    /// </summary>
    /// <param name="input">The input texts.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage>> GetEmbeddingsAsync(
        ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a batch task of computing embeddings.
    /// </summary>
    /// <param name="input">The texts url.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<BatchGetEmbeddingsOutput, TextEmbeddingTokenUsage>>
        BatchGetEmbeddingsAsync(
            ModelRequest<BatchGetEmbeddingsInput, IBatchGetEmbeddingsParameters> input,
            CancellationToken cancellationToken = default);

    /// <summary>
    /// Compute the embeddings of texts, images and videos in one vector space, e.g. to search
    /// images by a text or to compare the contents across the modalities. Models:
    /// tongyi-embedding-vision-plus, tongyi-embedding-vision-flash and their 2026-03-06 snapshots,
    /// multimodal-embedding-v1, qwen3-vl-embedding and qwen2.5-vl-embedding.
    /// </summary>
    /// <param name="input">The contents to compute the embeddings from.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>One embedding per content, or the vector fused from all the contents, see <see cref="MultimodalEmbeddingInput"/>.</returns>
    Task<ModelResponse<MultimodalEmbeddingOutput, MultimodalEmbeddingUsage>> GetMultimodalEmbeddingsAsync(
        ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Rank the candidate documents by their relevance to the query, e.g. to refine the documents
    /// recalled by a vector search. Models: qwen3.7-text-rerank, qwen3-rerank, qwen3-vl-rerank
    /// (also ranks images and videos), gte-rerank-v2.
    /// </summary>
    /// <param name="input">The query and the documents to rank.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The documents ranked by the relevance score descending.</returns>
    Task<ModelResponse<TextRerankOutput, TextRerankUsage>> RerankDocumentsAsync(
        ModelRequest<TextRerankInput, TextRerankParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an image synthesis task.
    /// </summary>
    /// <param name="input">The input of image synthesis task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<ImageSynthesisOutput, ImageSynthesisUsage>> CreateImageSynthesisTaskAsync(
        ModelRequest<ImageSynthesisInput, IImageSynthesisParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an image-to-image synthesis task, shared by all models on this endpoint:
    /// image translation (qwen-mt-image, async), function-based editing (wanx2.1-imageedit)
    /// and instruction-based editing (e.g. wan2.5-i2i-preview).
    /// Query the result with <see cref="GetImage2ImageSynthesisTaskAsync"/>.
    /// </summary>
    /// <param name="input">The input of the image-to-image synthesis task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>> CreateImage2ImageSynthesisTaskAsync(
        ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Translate an image synchronously, only supported by qwen-mt-image-2.0.
    /// The call blocks until the translated image is ready.
    /// </summary>
    /// <param name="input">The input of the translation.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The translation result containing the translated image url.</returns>
    Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>> GetImage2ImageSynthesisAsync(
        ModelRequest<Image2ImageSynthesisInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Translate texts, documents (pdf, docx, pptx, xlsx, txt, html, md), images (png, jpg) or
    /// audio (mp3, wav) with the omni-modal translation model qwen-mt-uni, e.g. from Chinese to
    /// English. The call blocks until the result is ready, which takes minutes for large
    /// documents: submit them with <see cref="CreateUniTranslationTaskAsync"/> instead.
    /// </summary>
    /// <param name="input">The input of the translation.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The translation result with the translated texts or the url of the translated file.</returns>
    Task<ModelResponse<UniTranslationOutput, UniTranslationUsage>> GetUniTranslationAsync(
        ModelRequest<UniTranslationInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an asynchronous translation task with the omni-modal translation model qwen-mt-uni.
    /// The request is the same as <see cref="GetUniTranslationAsync"/>. Query the result with
    /// <see cref="GetUniTranslationTaskAsync"/>, the url of a translated file is valid for 24 hours.
    /// </summary>
    /// <param name="input">The input of the translation.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The created task with its id and status.</returns>
    Task<ModelResponse<UniTranslationOutput, UniTranslationUsage>> CreateUniTranslationTaskAsync(
        ModelRequest<UniTranslationInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the status / result of a translation task created by
    /// <see cref="CreateUniTranslationTaskAsync"/>. Unlike other tasks, a translation that fails
    /// still ends with the status Succeeded: check <see cref="UniTranslationOutput.Success"/> and
    /// read <see cref="UniTranslationOutput.Message"/> when it is false.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task with its status and result.</returns>
    Task<DashScopeTask<UniTranslationOutput, UniTranslationUsage>> GetUniTranslationTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a video synthesis task, shared by all models on the video synthesis endpoint:
    /// HappyHorse, wan2.7 and wan3.0 (text-to-video, image-to-video, reference-to-video and
    /// video editing), legacy wan2.1-2.6, wanx2.1-vace-plus, video-style-transform
    /// (video style transform), PixVerse models (text-to-video, image-to-video by first
    /// frame or keyframes, reference-to-video, lipsync, motion control and upscale),
    /// Kling models (text-to-video, image-to-video by first frame or keyframes,
    /// reference-to-video and video editing), Vidu models (text-to-video, image-to-video,
    /// keyframe-to-video and reference-to-video) and MiniMax-H3.
    /// Query the result with <see cref="GetVideoSynthesisTaskAsync"/>.
    /// </summary>
    /// <param name="input">The input of the video synthesis task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<VideoSynthesisOutput, VideoSynthesisUsage>> CreateVideoSynthesisTaskAsync(
        ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query the status of a video synthesis task (also covers keyframe video synthesis tasks).
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task status.</returns>
    Task<DashScopeTask<VideoSynthesisOutput, VideoSynthesisUsage>> GetVideoSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an image2video synthesis task (wan2.2-kf2v / wanx2.1-kf2v-plus image-to-video by
    /// first and last frames, wan2.2-animate-move image-to-motion, wan2.2-animate-mix subject
    /// replacement, wan2.2-s2v digital human and videoretalk lip sync).
    /// Query the result with <see cref="GetImage2VideoSynthesisTaskAsync"/>.
    /// </summary>
    /// <param name="input">The input of the image2video synthesis task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<Image2VideoSynthesisOutput, VideoSynthesisUsage>> CreateImage2VideoSynthesisTaskAsync(
        ModelRequest<Image2VideoSynthesisInput, IImage2VideoSynthesisParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query the status of an image2video synthesis task.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task status.</returns>
    Task<DashScopeTask<Image2VideoSynthesisOutput, VideoSynthesisUsage>> GetImage2VideoSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a Tripo 3D task, shared by all Tripo models on the 3d-generation endpoint:
    /// Tripo-H3.1 / Tripo-P1.0 (text-to-3d, image-to-3d and multi-image-to-3d),
    /// Tripo-ImageToSplat (Gaussian Splat from an image), post-processing models
    /// (Tripo-Texture, Tripo-Segmentation, Tripo-SmartSegmentation, Tripo-MeshCompletion,
    /// Tripo-Retopology, Tripo-ConvertFormat) and animation models (Tripo-RigCheck,
    /// Tripo-AutoRig, Tripo-AnimationRetarget). Which input and parameter members are
    /// supported depends on the model.
    /// Query the result with <see cref="GetTripo3DTaskAsync"/>.
    /// </summary>
    /// <param name="input">The input of the Tripo 3D task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<Tripo3DOutput, Tripo3DUsage>> CreateTripo3DTaskAsync(
        ModelRequest<Tripo3DInput, ITripo3DParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query the status of a Tripo 3D task created via <see cref="CreateTripo3DTaskAsync"/>.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task status.</returns>
    Task<DashScopeTask<Tripo3DOutput, Tripo3DUsage>> GetTripo3DTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Detect synchronously whether an image is suitable for wan2.2-s2v digital human generation
    /// (model wan2.2-s2v-detect). The call blocks until the detection is done and is billed
    /// per image even when the detection does not pass.
    /// </summary>
    /// <param name="input">The input of the detection.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The detection result.</returns>
    Task<ModelResponse<FaceDetectOutput, ImageSynthesisUsage>> GetFaceDetectAsync(
        ModelRequest<FaceDetectInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Detect synchronously whether images contain a usable face (model facechain-facedetect),
    /// typically used to validate images before FaceChain fine-tuning.
    /// </summary>
    /// <param name="input">The input of the detection.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The detection result of each image, in the same order as the input.</returns>
    Task<ModelResponse<FaceDetectionOutput, ImageSynthesisUsage>> DetectFacesAsync(
        ModelRequest<FaceDetectionInput> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the models that can be compressed and their compression templates via
    /// <c>GET /api/v1/fine-tunes/compress/templates</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/model-compression-api. The
    /// documentation lists the full parameter tuned models of the account only, the live API
    /// listed a LoRA model among them.
    /// </summary>
    /// <remarks>
    /// Compression lowers the memory footprint of a full parameter tuned model and raises its
    /// throughput. The API is served in the Beijing region (cn-beijing) only.
    ///
    /// The compression routes only answer the custom models of the workspace the
    /// <c>X-DashScope-WorkSpace</c> header names, even for the default business space of the key:
    /// configure <see cref="DashScopeOptions.WorkspaceId"/> (or pass <c>workspaceId</c> to
    /// <see cref="DashScopeClient"/>) so every request carries the header. Without it the
    /// templates list no custom model and a job is rejected with <c>InvalidParameter</c>
    /// (<c>Model &lt;model&gt; is not ready for compression. Only READY custom models can be
    /// compressed.</c>).
    /// </remarks>
    /// <param name="model">Only this custom model, or every custom model of the account that was
    /// tuned from it when it is a base model id. Every compressible model when it is null.</param>
    /// <param name="lang">The language of the names and the descriptions: <c>zh-CN</c> (the
    /// default) or <c>en-US</c>.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The compressible base models, and the custom models of the account with their
    /// templates.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails.</exception>
    /// <example>
    /// <code>
    /// var templates = await client.ListModelCompressionTemplatesAsync();
    /// var template = templates.Output.CustomModels[0].Templates[0].TemplateId;
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionTemplateList> ListModelCompressionTemplatesAsync(
        string? model = null,
        string? lang = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a model compression job via <c>POST /api/v1/fine-tunes/compress/jobs</c>. The job
    /// quantizes a full parameter tuned model in the background, poll
    /// <see cref="GetModelCompressionJobAsync"/> until it succeeds and deploy
    /// <see cref="DashScopeModelCompressionJobOutput.QuantizedOutput"/>.
    /// </summary>
    /// <remarks>
    /// Compressing a base model is rejected with <c>InvalidParameter</c> (<c>Base model
    /// quantization is not supported, only custom (fine-tuned) models are supported</c>), and so
    /// is a template the model does not support. The documentation rejects a LoRA model as well,
    /// the live API accepted one. The request needs the workspace header, see
    /// <see cref="ListModelCompressionTemplatesAsync"/>.
    /// </remarks>
    /// <param name="input">The job to create.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The created job.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the model cannot
    /// be compressed.</exception>
    /// <example>
    /// <code>
    /// var job = await client.CreateModelCompressionJobAsync(new DashScopeCreateModelCompressionJobRequest
    /// {
    ///     Model = "qwen3.5-flash-2026-02-23-ft-***",
    ///     TemplateId = "quant-flash-nvfp4-mlp-nomtp",
    ///     OutputModelSuffix = "test"
    /// });
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionJob> CreateModelCompressionJobAsync(
        DashScopeCreateModelCompressionJobRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the model compression jobs of the workspace via
    /// <c>GET /api/v1/fine-tunes/compress/jobs</c>, one page per call. The request needs the
    /// workspace header, see <see cref="ListModelCompressionTemplatesAsync"/>.
    /// Every parameter is optional and not sent when it is null: the service answers the first
    /// page of 10 jobs then, the newest first.
    /// </summary>
    /// <param name="status">Only the jobs in this status are listed, e.g. <c>RUNNING</c> or
    /// <c>SUCCEEDED</c>.</param>
    /// <param name="model">Only the jobs of this source model are listed.</param>
    /// <param name="templateId">Only the jobs of this compression template are listed.</param>
    /// <param name="quantSpec">Only the jobs of this quantization specification are listed, e.g.
    /// <c>w4a16</c>.</param>
    /// <param name="quantMethod">Only the jobs of this quantization algorithm are listed, e.g.
    /// <c>gptq</c>.</param>
    /// <param name="startTime">Only the jobs that started no earlier than this time are listed,
    /// e.g. <c>2026-04-01</c> or <c>2026-04-01 08:00:00</c>.</param>
    /// <param name="endTime">Only the jobs that ended no later than this time are listed, in the
    /// same formats as <paramref name="startTime"/>.</param>
    /// <param name="jobName">Only the jobs whose name contains this text are listed.</param>
    /// <param name="jobId">Only the jobs whose id contains this text are listed.</param>
    /// <param name="searchKey">The keyword to search for. Without <paramref name="selectKey"/> it
    /// matches the job id and the job name, with it the selected field only.</param>
    /// <param name="selectKey">The field <paramref name="searchKey"/> matches: <c>job_id</c> or
    /// <c>job_name</c>.</param>
    /// <param name="sortBy">The field to order by, <c>create_time</c> only.</param>
    /// <param name="sortOrder">The order direction: <c>asc</c> or <c>desc</c> (the default).</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of jobs per page, at most 100. Defaults to 10 when it is
    /// null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching jobs, the page index and the jobs.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a filter or a
    /// paging parameter is rejected.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListModelCompressionJobsAsync(status: "SUCCEEDED", pageSize: 20);
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionJobList> ListModelCompressionJobsAsync(
        string? status = null,
        string? model = null,
        string? templateId = null,
        string? quantSpec = null,
        string? quantMethod = null,
        string? startTime = null,
        string? endTime = null,
        string? jobName = null,
        string? jobId = null,
        string? searchKey = null,
        string? selectKey = null,
        string? sortBy = null,
        string? sortOrder = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a model compression job via <c>GET /api/v1/fine-tunes/compress/jobs/{jobId}</c>.
    /// The job is done once its status is <c>SUCCEEDED</c> (the compressed model is in
    /// <see cref="DashScopeModelCompressionJobOutput.QuantizedOutput"/>), <c>FAILED</c> (the
    /// reason is in <see cref="DashScopeModelCompressionJobOutput.Error"/>) or <c>CANCELED</c>.
    /// The request needs the workspace header, see <see cref="ListModelCompressionTemplatesAsync"/>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The compression job.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var job = await client.GetModelCompressionJobAsync(jobId);
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionJob> GetModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Read the log of a model compression job via
    /// <c>GET /api/v1/fine-tunes/compress/jobs/{jobId}/logs</c>. The paging is the one of the
    /// fine-tune job logs, see <see cref="GetFineTuneJobLogsAsync"/>. The log is empty while the
    /// job runs. The request needs the workspace header, see
    /// <see cref="ListModelCompressionTemplatesAsync"/>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="offset">The number of lines to skip, the read starts at line
    /// <c>offset + 1</c>. When it is null no line is skipped.</param>
    /// <param name="line">The number of lines to read, at most 1000. When it is null the service
    /// reads 100 lines.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The lines read and the total number of lines the log holds.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var log = await client.GetModelCompressionJobLogsAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJobLogs> GetModelCompressionJobLogsAsync(
        string jobId,
        int? offset = null,
        int? line = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a model compression job via
    /// <c>POST /api/v1/fine-tunes/compress/jobs/{jobId}/cancel</c>. Only a job that did not
    /// finish yet can be cancelled, it goes through the canceling state and ends up canceled.
    /// The request needs the workspace header, see <see cref="ListModelCompressionTemplatesAsync"/>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The outcome of the cancel, <c>success</c> when it was accepted.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound) or already finished (400 UnsupportedOperation).</exception>
    /// <example>
    /// <code>
    /// await client.CancelModelCompressionJobAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionJobActionResult> CancelModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a model compression job via
    /// <c>DELETE /api/v1/fine-tunes/compress/jobs/{jobId}</c>. Only a job that succeeded, failed
    /// or was canceled can be deleted. The compressed model is kept. The request needs the
    /// workspace header, see <see cref="ListModelCompressionTemplatesAsync"/>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The outcome of the deletion, <c>success</c> when it was accepted.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound) or did not finish yet.</exception>
    /// <example>
    /// <code>
    /// await client.DeleteModelCompressionJobAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeModelCompressionJobActionResult> DeleteModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a fine-tune job via <c>POST /api/v1/fine-tunes</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/create-fine-tuning-job-api.
    /// The endpoint serves the fine-tuning of text generation, image generation, video generation
    /// and speech synthesis models, and the facechain portrait model (which trains a personalized
    /// portrait model from 1~10 face images passed as
    /// <see cref="DashScopeCreateFineTuneJobRequest.TrainingFileIds"/>). Training is billed by
    /// the tokens it consumes. Poll <see cref="GetFineTuneJobAsync"/> until the job succeeds and
    /// use <see cref="DashScopeFineTuneJobOutput.FinetunedOutput"/> as the model of subsequent
    /// inference calls.
    /// </summary>
    /// <remarks>
    /// The text generation and speech synthesis models take their datasets as
    /// <see cref="DashScopeCreateFineTuneJobRequest.TrainingDatasets"/>, the image and video
    /// generation models and facechain take file ids or urls in
    /// <see cref="DashScopeCreateFineTuneJobRequest.TrainingFileIds"/>. The API is served in the
    /// Beijing region (cn-beijing) only.
    /// </remarks>
    /// <param name="input">The request describing the job.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The created job.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a dataset file
    /// does not exist (400 InvalidParameter).</exception>
    /// <example>
    /// <code>
    /// var job = await client.CreateFineTuneJobAsync(new DashScopeCreateFineTuneJobRequest
    /// {
    ///     Model = "qwen3-8b",
    ///     TrainingType = "sft",
    ///     TrainingDatasets = [new DashScopeFineTuneDataset("file_id", FileId: fileId)],
    ///     HyperParameters = new Dictionary&lt;string, object?&gt; { ["n_epochs"] = 1, ["batch_size"] = 32, ["max_length"] = 8192 }
    /// });
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJob> CreateFineTuneJobAsync(
        DashScopeCreateFineTuneJobRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a fine-tune job created via <see cref="CreateFineTuneJobAsync"/>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The job details.</returns>
    Task<DashScopeFineTuneJob> GetFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the fine-tune jobs of the account via <c>GET /api/v1/fine-tunes</c>, one page per
    /// call, see https://docs.bailian.console.aliyun.com/zh/model-studio/get-fine-tuning-job-api.
    /// Every parameter is optional and not sent when it is null: the service answers the first
    /// page of 10 jobs then.
    /// </summary>
    /// <param name="model">The id of the base model, only the jobs tuning this model are listed
    /// when it is set, e.g. <c>qwen3-8b</c>. The match is exact.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of jobs per page, at most 1000. Defaults to 10 when it
    /// is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching jobs, the page index and the jobs.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a paging parameter
    /// is rejected.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListFineTuneJobsAsync(model: "qwen3-8b");
    /// var job = page.Output.Jobs[0];
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJobList> ListFineTuneJobsAsync(
        string? model = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Read the training log of a fine-tune job via <c>GET /api/v1/fine-tunes/{jobId}/logs</c>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="offset">The number of lines to skip, the read starts at line
    /// <c>offset + 1</c>. When it is null no line is skipped.</param>
    /// <param name="line">The number of lines to read, at most 1000. When it is null the service
    /// reads 100 lines.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The lines read and the total number of lines the log holds, empty when the
    /// offset is beyond the end of the log.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var log = await client.GetFineTuneJobLogsAsync(job.Output.JobId);
    /// foreach (var line in log.Output.Logs)
    /// {
    ///     Console.WriteLine(line);
    /// }
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJobLogs> GetFineTuneJobLogsAsync(
        string jobId,
        int? offset = null,
        int? line = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a fine-tune job via <c>POST /api/v1/fine-tunes/{jobId}/cancel</c>. The job goes
    /// through the canceling state and ends up canceled, poll <see cref="GetFineTuneJobAsync"/> to
    /// see it. The tokens the training consumed before the cancel are still billed.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The outcome of the cancel.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound) or already finished (400 UnsupportedOperation).</exception>
    /// <example>
    /// <code>
    /// await client.CancelFineTuneJobAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJobActionResult> CancelFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete the record of a fine-tune job via <c>DELETE /api/v1/fine-tunes/{jobId}</c>.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The outcome of the deletion.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// await client.DeleteFineTuneJobAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeFineTuneJobActionResult> DeleteFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the checkpoints of a fine-tune job via
    /// <c>GET /api/v1/fine-tunes/{jobId}/checkpoints</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/list-checkpoints-api. A
    /// checkpoint is a snapshot of the model parameters saved while the job trained; the
    /// checkpoint the job published as its tuned model is one of them.
    /// </summary>
    /// <remarks>
    /// The list is ordered by step, the highest first. Unlike the job lookup, an unknown job is
    /// answered with status 200 and the <c>NotFound</c> code; it is thrown like the other
    /// failures.
    /// </remarks>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The checkpoints, empty while the job has not saved one yet.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist. The detail is in <see cref="DashScopeException.Error"/>.</exception>
    /// <example>
    /// <code>
    /// var checkpoints = await client.ListFineTuneJobCheckpointsAsync(job.Output.JobId);
    /// var deployable = checkpoints.Output.Where(c => c.Status == "SUCCEEDED").Select(c => c.ModelName);
    /// </code>
    /// </example>
    Task<DashScopeFineTuneCheckpointList> ListFineTuneJobCheckpointsAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Export a checkpoint of a fine-tune job as a deployable model via
    /// <c>GET /api/v1/fine-tunes/{jobId}/export/{checkpoint}</c>.
    /// </summary>
    /// <remarks>
    /// The export runs in the background: poll <see cref="ListFineTuneJobCheckpointsAsync"/>
    /// until the checkpoint is in the succeeded status, then deploy the
    /// <see cref="DashScopeFineTuneCheckpoint.ModelName"/> the list answers.
    /// <paramref name="modelName"/> only names the model in the console.
    /// </remarks>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="checkpoint">The name of the checkpoint, e.g. <c>checkpoint-160</c>, from
    /// <see cref="ListFineTuneJobCheckpointsAsync"/>.</param>
    /// <param name="modelName">The name of the exported model as the console shows it. It has
    /// to be unique.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>Whether the export request was accepted.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job or the
    /// checkpoint does not exist (answered with status 200 and the <c>NotFound</c> code).</exception>
    /// <example>
    /// <code>
    /// await client.ExportFineTuneJobCheckpointAsync(job.Output.JobId, "checkpoint-1", "my-tuned-model");
    /// </code>
    /// </example>
    Task<DashScopeFineTuneCheckpointExport> ExportFineTuneJobCheckpointAsync(
        string jobId,
        string checkpoint,
        string modelName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the checkpoints of an image or video generation job that produced a preview for
    /// the validation dataset via <c>GET /api/v1/fine-tunes/{jobId}/validation-results</c>.
    /// The checkpoints that failed the validation are left out.
    /// </summary>
    /// <remarks>
    /// The list is empty until the job finished. The text generation and speech synthesis
    /// models have no validation previews.
    /// </remarks>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The checkpoints that produced a preview.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var results = await client.ListFineTuneJobValidationResultsAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeFineTuneValidationResultList> ListFineTuneJobValidationResultsAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the previews a checkpoint of an image or video generation job generated for the
    /// validation dataset via
    /// <c>GET /api/v1/fine-tunes/{jobId}/validation-details/{checkpoint}</c>, one page per call.
    /// The urls of the previews expire 24 hours after they were generated.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="checkpoint">The name of the checkpoint, from
    /// <see cref="ListFineTuneJobValidationResultsAsync"/>.</param>
    /// <param name="pageNo">The page to return, starting from 1. When it is null the first page
    /// is returned.</param>
    /// <param name="pageSize">The number of validation data per page. When it is null the
    /// service returns 10.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the previews and the paging.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job or the
    /// checkpoint does not exist.</exception>
    /// <example>
    /// <code>
    /// var details = await client.GetFineTuneJobValidationDetailsAsync(job.Output.JobId, "checkpoint-160");
    /// </code>
    /// </example>
    Task<DashScopeFineTuneValidationDetails> GetFineTuneJobValidationDetailsAsync(
        string jobId,
        string checkpoint,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query the status of an image-to-image synthesis task.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task status.</returns>
    Task<DashScopeTask<Image2ImageSynthesisOutput, ImageSynthesisUsage>> GetImage2ImageSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query for task status of image synthesis task.
    /// </summary>
    /// <param name="taskId">The task id.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The task status.</returns>
    Task<DashScopeTask<ImageSynthesisOutput, ImageSynthesisUsage>> GetImageSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get image generation task detail.
    /// </summary>
    /// <param name="taskId">The task id to query.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<DashScopeTask<ImageGenerationOutput, MultimodalTokenUsage>>
        GetImageGenerationTaskAsync(
            string taskId,
            CancellationToken cancellationToken = default);

    /// <summary>
    /// Query background generation task status.
    /// </summary>
    /// <param name="taskId">The task id to query.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<DashScopeTask<BackgroundGenerationOutput, BackgroundGenerationUsage>>
        GetBackgroundGenerationTaskAsync(
            string taskId,
            CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the task status of given id.
    /// </summary>
    /// <param name="taskId">The task id.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <typeparam name="TOutput">The output type.</typeparam>
    /// <typeparam name="TUsage">The usage type.</typeparam>
    /// <returns></returns>
    Task<DashScopeTask<TOutput, TUsage>> GetTaskAsync<TOutput, TUsage>(
        string taskId,
        CancellationToken cancellationToken = default)
        where TUsage : class;

    /// <summary>
    /// List DashScope tasks.
    /// </summary>
    /// <param name="taskId">Filter task by task id.</param>
    /// <param name="startTime">Start time. If <paramref name="endTime"/> remains null, then <paramref name="endTime"/> will be set to 24hrs after this value.</param>
    /// <param name="endTime">End time. If <paramref name="startTime"/> remains null, then <paramref name="startTime"/> will be set to 24hrs before this value.</param>
    /// <param name="modelName">Filter task by model name.</param>
    /// <param name="status">Filter task by status.</param>
    /// <param name="pageNo">The page index.</param>
    /// <param name="pageSize">Item count per page.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <remarks>If start time and end time are both <c>null</c>, then tasks within recent 24hrs will be returned.</remarks>
    Task<DashScopeTaskList> ListTasksAsync(
        string? taskId = null,
        DateTime? startTime = null,
        DateTime? endTime = null,
        string? modelName = null,
        DashScopeTaskStatus? status = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel DashScope task.
    /// </summary>
    /// <param name="taskId">The id of task to be cancelled.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<DashScopeTaskOperationResponse> CancelTaskAsync(string taskId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get tokenization result of input texts.
    /// </summary>
    /// <param name="input">The input texts.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    /// <remarks>
    /// The tokenizer api only serves qwen-plus, qwen-max and qwen-turbo, and it retires on 2027-03-01.
    /// <see cref="QWenTokenizer"/> tokenizes locally instead.
    /// </remarks>
    [Obsolete("The DashScope tokenizer api retires on 2027-03-01, use the static QWenTokenizer instead.")]
    Task<ModelResponse<TokenizationOutput, TokenizationUsage>> TokenizeAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an image generation task, shared by the models on this endpoint:
    /// wan2.6+ text-to-image models (multimodal messages) and the legacy wanx style
    /// repaint model (image url plus style index).
    /// Query the result with <see cref="GetImageGenerationTaskAsync"/>.
    /// </summary>
    /// <param name="input">The input of task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>> CreateImageGenerationTaskAsync(
        ModelRequest<ImageGenerationInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a background image generation task.
    /// </summary>
    /// <param name="input">The input of the task.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<ModelResponse<BackgroundGenerationOutput, BackgroundGenerationUsage>>
        CreateBackgroundGenerationTaskAsync(
            ModelRequest<BackgroundGenerationInput, IBackgroundGenerationParameters> input,
            CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a batch job.
    /// </summary>
    /// <param name="input">The batch job creation request.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The created <see cref="DashScopeBatch"/> job.</returns>
    Task<DashScopeBatch> OpenAiCompatibleCreateBatchAsync(
        DashScopeCreateBatchRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a batch job with ID.
    /// </summary>
    /// <param name="id">The ID of the batch.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The batch.</returns>
    Task<DashScopeBatch> OpenAiCompatibleGetBatchAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// List batches with query filters.
    /// </summary>
    /// <param name="after">Batch ID used for paging.</param>
    /// <param name="limit">Page size, range from 1 to 100. Defaults to 20.</param>
    /// <param name="dsName">Search by <see cref="DashScopeBatchMetadata.DsName"/> with keyword.</param>
    /// <param name="inputFileIds">Filter with specific input file ids, use ',' as separator if there were multiple.</param>
    /// <param name="status">Filter with status, use ',' as separator if there were multiple.</param>
    /// <param name="createAfter">Filter batches created after given time, format: <c>yyyyMMddHHmmss</c>.</param>
    /// <param name="createBefore">Filter batches created before given time, format: <c>yyyyMMddHHmmss</c>.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The result batch list.</returns>
    Task<DashScopeBatchList> OpenAiCompatibleListBatchesAsync(
        string? after = null,
        int? limit = null,
        string? dsName = null,
        string? inputFileIds = null,
        string? status = null,
        string? createAfter = null,
        string? createBefore = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel batch by id.
    /// </summary>
    /// <param name="batchId">The ID of the batch.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns></returns>
    Task<DashScopeBatch> OpenAiCompatibleCancelBatchAsync(
        string batchId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a chat completion via the OpenAI compatible endpoint
    /// (<c>/compatible-mode/v1/chat/completions</c>). Only for models that cannot be called
    /// via the DashScope API (e.g. qwen3-livetranslate-flash, the audio / video file
    /// translation models); when a model supports both styles, prefer the DashScope methods
    /// or the Microsoft.Extensions.AI integration instead.
    /// </summary>
    /// <param name="input">The completion request, stream is always sent as false and the
    /// streaming options are left out.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The completion. A model with audio output (e.g. qwen3.5-omni-flash) answers
    /// with the text only, the audio is delivered by
    /// <see cref="OpenAiCompatibleGetChatCompletionStreamAsync"/> only.</returns>
    Task<OpenAiCompatibleChatCompletion> OpenAiCompatibleGetChatCompletionAsync(
        OpenAiCompatibleChatRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a streamed chat completion via the OpenAI compatible endpoint
    /// (<c>/compatible-mode/v1/chat/completions</c>). Only for models that cannot be called
    /// via the DashScope API - some of them (qwen3-livetranslate-flash) only work in the
    /// streaming mode, others (the qwen3.5-omni models, qwen3-omni-flash) only deliver their
    /// audio output in it; when a model supports both styles, prefer the DashScope methods
    /// or the Microsoft.Extensions.AI integration instead.
    /// </summary>
    /// <param name="input">The completion request, stream is always sent as true.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The completion chunks, terminated by the server [DONE] marker. A model with
    /// audio output streams the text part by part, the audio speaking a part right after it.</returns>
    IAsyncEnumerable<OpenAiCompatibleChatChunk> OpenAiCompatibleGetChatCompletionStreamAsync(
        OpenAiCompatibleChatRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a decision from the decision model (decision-model, decision-model-preview) via the
    /// System One endpoint (<c>/compatible-mode/v1/systemone</c>). A single forward pass answers
    /// every question of the request with a choice, a yes / no probability or a score, no text is
    /// generated. This API is only served on the workspace domain, configure
    /// <see cref="DashScopeOptions.WorkspaceId"/> to route requests there.
    /// </summary>
    /// <param name="input">The decision request.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The decision, the answer of every question keyed by its question id.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a question is
    /// invalid (Status is 400), or when the client is not bound to a workspace (Status is
    /// 404).</exception>
    Task<SystemOneDecision> OpenAiCompatibleGetSystemOneDecisionAsync(
        SystemOneDecisionInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// OpenAI compatible upload api, for model to reference.
    /// </summary>
    /// <param name="file">File data.</param>
    /// <param name="filename">Name of the file.</param>
    /// <param name="purpose">Purpose of the file, use "file-extract" to allow model access the file. Use "batch" for uploading batch operations .jsonl file.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<DashScopeFile> OpenAiCompatibleUploadFileAsync(
        Stream file,
        string filename,
        string purpose = "file-extract",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get DashScope file by id.
    /// </summary>
    /// <param name="id">ID of the file.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">Throws when file not exists, Status will be 404 in this case.</exception>
    Task<DashScopeFile> OpenAiCompatibleGetFileAsync(DashScopeFileId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Download DashScope file content by id.
    /// </summary>
    /// <param name="id">ID of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns></returns>
    Task<Stream> OpenAiCompatibleGetFileContentAsync(DashScopeFileId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// List DashScope files.
    /// </summary>
    /// <param name="after">Fetch items after given file id.</param>
    /// <param name="limit">Limit item count per page.</param>
    /// <param name="createAfter">Filter files that created after given time. e.g. 20250306123000</param>
    /// <param name="createBefore">Filter files that created before given time. e.g. 20250306123000</param>
    /// <param name="purpose">Filter files with given purpose. e.g. file-extract or batch.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    Task<DashScopeOpenAiCompatibleFileList> OpenAiCompatibleListFilesAsync(
        string? after = null,
        int? limit = null,
        string? createAfter = null,
        string? createBefore = null,
        string? purpose = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete DashScope file.
    /// </summary>
    /// <param name="id">The id of the file to delete.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">Throws when file not exists, Status would be 404.</exception>
    Task<DashScopeDeleteFileResult> OpenAiCompatibleDeleteFileAsync(
        DashScopeFileId id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a speech synthesizer session. Related models: cosyvoice, qwen-audio-3.1-tts,
    /// qwen-audio-3.0-tts and sambert (which uses the one-shot
    /// <see cref="SpeechSynthesizerSocketSession.SynthesizeAsync(SpeechSynthesizerParameters, string, CancellationToken)"/> calling mode)
    /// </summary>
    /// <param name="modelId">The model to use.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<SpeechSynthesizerSocketSession> CreateSpeechSynthesizerSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a TTS realtime session (qwen3-tts-*-realtime models), the connection is established
    /// and the session.created event is awaited before the session is returned. Configure the
    /// session with <see cref="TtsRealtimeSocketSession.UpdateSessionAsync"/>, append text with
    /// <see cref="TtsRealtimeSocketSession.AppendTextAsync"/> and end it with
    /// <see cref="TtsRealtimeSocketSession.FinishAsync"/>. Unlike the speech synthesizer session,
    /// a realtime session is closed by the server after finish and cannot be reused.
    /// </summary>
    /// <param name="modelId">The model to use, e.g. qwen3-tts-flash-realtime.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event. A retired model gets its session.created event still, the methods of the session
    /// waiting for the confirmation of its events throw the exception then.</exception>
    Task<TtsRealtimeSocketSession> CreateTtsRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a real-time speech recognition session. Related models: paraformer-realtime,
    /// fun-asr-realtime, qwen-audio-3.1-asr-flash-message and qwen-audio-asr-flash-streaming
    /// </summary>
    /// <param name="modelId">The model to use.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<SpeechRecognitionSocketSession> CreateSpeechRecognitionSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start an ASR realtime session (qwen3-asr-flash-realtime models), the connection is
    /// established and the session.created event is awaited before the session is returned.
    /// Configure the session (audio format, language, VAD / manual mode) with
    /// <see cref="AsrRealtimeSocketSession.UpdateSessionAsync"/>, append audio with
    /// <see cref="AsrRealtimeSocketSession.AppendAudioAsync(Stream, CancellationToken)"/>, submit
    /// it in the manual mode with <see cref="AsrRealtimeSocketSession.CommitAudioAsync"/> and end
    /// the session with <see cref="AsrRealtimeSocketSession.FinishAsync"/>. Unlike the speech
    /// recognition session, a realtime session is closed by the server after finish and cannot
    /// be reused.
    /// </summary>
    /// <param name="modelId">The model to use, e.g. qwen3-asr-flash-realtime.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event. A retired model gets its session.created event still, the methods of the session
    /// waiting for the confirmation of its events throw the exception then.</exception>
    Task<AsrRealtimeSocketSession> CreateAsrRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a realtime audio chat session (qwen-audio-3.x-realtime models) for voice
    /// conversations: append the user audio, the server detects the speech (or the client
    /// submits it in the push-to-talk mode), runs the inference and streams back the response
    /// text and audio. The session ends when it is disposed.
    /// </summary>
    /// <param name="modelId">The model to use, e.g. qwen-audio-3.1-realtime-plus.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event. A retired model gets its session.created event still, the methods of the session
    /// waiting for the confirmation of its events throw the exception then.</exception>
    Task<AudioChatSocketSession> CreateAudioChatSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a realtime live translation session (qwen3.5 / qwen3.8-livetranslate-flash-realtime):
    /// append the source audio (and video frames), the server recognizes and translates the
    /// speech and streams back the translation text and audio. Finish the session with
    /// <see cref="LiveTranslateSocketSession.FinishAsync"/> and dispose it afterwards.
    /// </summary>
    /// <param name="modelId">The model to use, e.g. qwen3.5-livetranslate-flash-realtime.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event. A retired model gets its session.created event still, the methods of the session
    /// waiting for the confirmation of its events throw the exception then.</exception>
    Task<LiveTranslateSocketSession> CreateLiveTranslateSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a realtime multimodal session (qwen3.8-omni-flash-realtime, qwen3.5-omni-plus-realtime,
    /// qwen3.5-omni-flash-realtime): append the user audio and video frames, the model understands
    /// text, images and speech and streams back the response text and audio, with optional function
    /// calling, MCP tools and web search. The session ends when it is disposed.
    /// qwen3.8-omni-flash-realtime is documented to require the workspace domain, configure
    /// <see cref="DashScopeOptions.WorkspaceId"/> to route the connection there.
    /// </summary>
    /// <param name="modelId">The model to use, e.g. qwen3.8-omni-flash-realtime.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event. A retired model gets its session.created event still, the methods of the session
    /// waiting for the confirmation of its events throw the exception then.</exception>
    Task<OmniRealtimeSocketSession> CreateOmniRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a Qwen-Audio-Live session (qwen-audio-3.1-live) for a live voice agent: talk with
    /// <see cref="AudioLiveSocketSession.AppendAudioAsync(ReadOnlyMemory{byte}, CancellationToken)"/>
    /// (16 kHz mono PCM16LE), the replies come back as 24 kHz audio and transcripts, tasks the
    /// frontend model delegates arrive as session.delegation.created events to drive with
    /// <see cref="AudioLiveSocketSession.AppendThinkingAsync"/>,
    /// <see cref="AudioLiveSocketSession.AppendInstructionAsync"/> and
    /// <see cref="AudioLiveSocketSession.AppendCommentaryAsync"/>, and frontend function calls
    /// arrive as session.event events to answer with
    /// <see cref="AudioLiveSocketSession.CreateItemAsync"/>. End the session with
    /// <see cref="AudioLiveSocketSession.CloseAsync"/>. The endpoint only exists on the
    /// workspace domain of cn-beijing: configure <see cref="DashScopeOptions.WorkspaceId"/> to
    /// route the connection there, with an api key of that workspace - in a browser
    /// (WebAssembly), whose handshake carries no workspace header, the responses delegation
    /// mode fails without one, see <see cref="AudioLiveDelegationResponses"/>.
    /// </summary>
    /// <param name="modelId">The entry model, qwen-audio-3.1-live: the frontend speech model is
    /// chosen by the session configuration, see <see cref="AudioLiveSession.Model"/>.</param>
    /// <param name="dataInspection">Data inspection configuration for the connection handshake,
    /// null to follow the client level configuration. See <see cref="DataInspectionOptions"/> for available values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The connected session, its session.created event received. Configure it with
    /// <see cref="AudioLiveSocketSession.UpdateSessionAsync"/> before the audio goes in.</returns>
    /// <exception cref="DashScopeException">The gateway does not serve the model, an unknown or a
    /// retired name: it answers "InvalidParameter: Model not exist." instead of the session.created
    /// event.</exception>
    Task<AudioLiveSocketSession> CreateAudioLiveSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a temporary upload grant for <paramref name="modelId"/> to access.
    /// </summary>
    /// <param name="modelId">The name of the model.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns></returns>
    Task<DashScopeTemporaryUploadPolicy?> GetTemporaryUploadPolicyAsync(
        string modelId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload file that granted.
    /// </summary>
    /// <remarks>
    /// The form is posted to the upload host of the grant, the file storage of DashScope, which
    /// authenticates it by the fields of the grant: the client that posts carries no api key.
    /// </remarks>
    /// <param name="modelId">The model's id that can access the file.</param>
    /// <param name="fileStream">The file data.</param>
    /// <param name="filename">The name of the file.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Oss url of the file.</returns>
    /// <exception cref="DashScopeException">Throws if response code is not 200.</exception>
    Task<string> UploadTemporaryFileAsync(
        string modelId,
        Stream fileStream,
        string filename,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload file that granted.
    /// </summary>
    /// <remarks>
    /// The form is posted to <see cref="DashScopeTemporaryUploadPolicyData.UploadHost"/>, the file
    /// storage of DashScope, which authenticates it by the fields of the grant: the client that
    /// posts carries no api key.
    /// </remarks>
    /// <param name="fileStream">The file data.</param>
    /// <param name="filename"></param>
    /// <param name="policy">The grant info.</param>
    /// <returns></returns>
    /// <exception cref="DashScopeException">Throws if response code is not 200.</exception>
    Task<string> UploadTemporaryFileAsync(
        Stream fileStream,
        string filename,
        DashScopeTemporaryUploadPolicy policy);

    /// <summary>
    /// Upload multiple files via the DashScope native file API <c>POST /api/v1/files</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/upload-file-api.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleUploadFileAsync"/>.
    /// Uploading several files in one call, and uploading the <c>.zip</c> training data of the
    /// image and video generation fine-tuning, are provided here only. The storage holds at most
    /// 10000 files and 100 GB in total, files that are not deleted count against both.
    /// </remarks>
    /// <param name="purpose">The purpose of the files: <c>file-extract</c> for content analysis
    /// (at most 150 MB a file), <c>batch</c> for batch jobs (at most 500 MB a file) or
    /// <c>fine-tune</c> for fine-tuning (at most 300 MB a file, or 1 GB for a <c>.zip</c>).</param>
    /// <param name="files">The files to upload.</param>
    /// <param name="leaveStreamOpen">Do not dispose streams after request sent.</param>
    /// <returns>The uploaded files with their ids, and the failed uploads with the reason. A failed
    /// upload does not fail the call.</returns>
    Task<DashScopeFileResponse<DashScopeUploadFileData>> UploadFilesAsync(
        string purpose,
        IEnumerable<DashScopeUploadFileInput> files,
        bool leaveStreamOpen = false);

    /// <summary>
    /// List uploaded files via the DashScope native file API <c>GET /api/v1/files</c>.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleListFilesAsync"/>.
    /// </remarks>
    /// <param name="pageNo">Page index.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>One page of the files.</returns>
    Task<DashScopeFileResponse<DashScopeListFilesData>> ListFilesAsync(
        int pageNo,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get uploaded file detail via the DashScope native file API <c>GET /api/v1/files/{file_id}</c>.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleGetFileAsync"/>.
    /// </remarks>
    /// <param name="fileId">The id of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The detail of the file.</returns>
    Task<DashScopeFileResponse<DashScopeFileDetail>> GetFileAsync(
        DashScopeFileId fileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get uploaded file detail via the DashScope native file API <c>GET /api/v1/files/{file_id}</c>.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleGetFileAsync"/>.
    /// </remarks>
    /// <param name="fileId">The ID of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The detail of the file.</returns>
    Task<DashScopeFileResponse<DashScopeFileDetail>> GetFileAsync(
        string fileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete uploaded file via the DashScope native file API <c>DELETE /api/v1/files/{file_id}</c>.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleDeleteFileAsync"/>.
    /// </remarks>
    /// <param name="fileId">The ID of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The response, it carries the request id only.</returns>
    Task<DashScopeFileResponse> DeleteFileAsync(
        DashScopeFileId fileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete uploaded file via the DashScope native file API <c>DELETE /api/v1/files/{file_id}</c>.
    /// </summary>
    /// <remarks>
    /// The service keeps this API mainly for historical scenarios and recommends the OpenAI
    /// compatible file API for new usages, see <see cref="OpenAiCompatibleDeleteFileAsync"/>.
    /// </remarks>
    /// <param name="fileId">The ID of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The response, it carries the request id only.</returns>
    Task<DashScopeFileResponse> DeleteFileAsync(string fileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Download the content of a stored file, whatever API uploaded it and whatever its purpose
    /// is. The result files of batch jobs (purpose <c>batch_output</c>) come from the content
    /// endpoint of the OpenAI compatible file API, which serves no other file; every other file
    /// is read from the download link of its detail
    /// (<see cref="GetFileAsync(DashScopeFileId, CancellationToken)"/>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The content endpoint answers any other file with 400 <c>file purpose must be batch_output</c>.
    /// The download link of the detail is a signed url of the file storage: it is requested over
    /// HTTPS whatever scheme the service writes it with, by a client of its own that carries no api
    /// key. The detail comes from the native file API, which the service offers in the Beijing
    /// region (cn-beijing) only, so downloading a file that is not a batch output fails elsewhere.
    /// A file read from such a link comes back as a <see cref="DashScopeDownloadStream"/>, which
    /// also tells the media type the storage named.
    /// </para>
    /// </remarks>
    /// <param name="id">The id of the file.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The content of the file, dispose it when it is not needed any more.</returns>
    /// <exception cref="DashScopeException">Throws when the file does not exist (Status is 404),
    /// when the download link is not valid any more (e.g. Status is 403), or when the detail cannot
    /// be read in the region of the client. Status is 0 when no response is received.</exception>
    /// <example>
    /// <code>
    /// await using var content = await client.DownloadFileAsync(file.Id);
    /// await content.CopyToAsync(File.Create("output.jsonl"));
    /// </code>
    /// </example>
    Task<Stream> DownloadFileAsync(DashScopeFileId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Download a resource by its url with the client that talks to the file storage of DashScope,
    /// which carries no api key: the urls the service answers are signed, e.g. the images of the
    /// text-to-image APIs (valid for 24 hours) and the download links of the file details.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An url written with <c>http</c> is requested over <c>https</c> instead: the links of the
    /// service answer over HTTPS whatever scheme it writes them with. The content is not read
    /// into memory at once, it flows from the response.
    /// </para>
    /// </remarks>
    /// <param name="url">The url of the resource.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The content of the resource, a stream that also tells the media type the response
    /// named (<see cref="DashScopeDownloadStream.MediaType"/>); dispose it when it is not needed any
    /// more.</returns>
    /// <exception cref="ArgumentException">Throws when <paramref name="url"/> is empty or whitespace.</exception>
    /// <exception cref="UriFormatException">Throws when <paramref name="url"/> is not an absolute
    /// http or https url.</exception>
    /// <exception cref="DashScopeException">Throws when the resource cannot be read (e.g. Status is
    /// 403 when the signature expired, 404 when it is gone). Status is 0 when no response is
    /// received.</exception>
    /// <example>
    /// <code>
    /// await using var image = await client.DownloadFromUrlAsync(response.Output.Choices[0].Message.Content[0].Image);
    /// Console.WriteLine(image.MediaType); // image/png
    /// await image.CopyToAsync(File.Create("image.png"));
    /// </code>
    /// </example>
    Task<DashScopeDownloadStream> DownloadFromUrlAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// List the models of Bailian via <c>GET /api/v1/models</c>, one page per call. Every model
    /// carries its capabilities (text generation, reasoning, visual understanding, ...), the input
    /// and output modalities, the features, the prices and the token limits, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/list-models.
    /// Every parameter is optional and not sent when it is null: the service answers the first
    /// page of 20 models then. A model is returned when it matches every filter.
    /// </summary>
    /// <param name="name">The model name to search for, e.g. <c>qwen</c>. The match is fuzzy.</param>
    /// <param name="model">The model id to look up, e.g. <c>qwen3.8-max</c>. The match is
    /// exact.</param>
    /// <param name="language">The language of the model names, descriptions and price names:
    /// <c>zh-CN</c> (default) or <c>en-US</c>.</param>
    /// <param name="providers">The model authors to return, e.g. <c>qwen</c>, <c>deepseek</c>,
    /// <c>moonshot-ai</c>.</param>
    /// <param name="inferenceProviders">The inference service providers to return, e.g.
    /// <c>aliyun-bailian</c> for the models hosted by Bailian, or the third party supplying a
    /// model directly (e.g. <c>zhipu-ai</c>).</param>
    /// <param name="capabilities">The capabilities to return, a model is returned when it supports
    /// any of them, e.g. <c>TG</c> (text generation), <c>Reasoning</c>, <c>VU</c> (visual
    /// understanding), <c>IG</c> (image generation).</param>
    /// <param name="features">The features to return, e.g. <c>function-calling</c>,
    /// <c>structured-outputs</c>, <c>web-search</c>.</param>
    /// <param name="contextWindow">Return the models whose context window is smaller than this
    /// value.</param>
    /// <param name="serviceSite">The service site to return, e.g. <c>global</c>,
    /// <c>international</c>, <c>asia-pacific-china</c>.</param>
    /// <param name="supports">The use cases the models must support: <c>inference</c> (the
    /// default) or <c>deploy</c>.</param>
    /// <param name="deploymentMethods">The deployment methods to return, e.g. <c>ptu</c>.</param>
    /// <param name="deploymentPtuServiceTiers">The PTU service tiers to return, requires
    /// <c>ptu</c> in <paramref name="deploymentMethods"/>.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of models per page, at most 200. Defaults to 20 when it
    /// is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching models, the page index and the models.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a paging parameter
    /// is rejected. The service answers with status 200 and <c>success</c> false in that case, the
    /// detail is in <see cref="DashScopeException.Error"/>.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListModelsAsync(model: "qwen3.8-max");
    /// var model = page.Output.Models[0];
    /// </code>
    /// </example>
    Task<DashScopeModelList> ListModelsAsync(
        string? name = null,
        string? model = null,
        string? language = null,
        IReadOnlyList<string>? providers = null,
        IReadOnlyList<string>? inferenceProviders = null,
        IReadOnlyList<string>? capabilities = null,
        IReadOnlyList<string>? features = null,
        int? contextWindow = null,
        string? serviceSite = null,
        IReadOnlyList<string>? supports = null,
        IReadOnlyList<string>? deploymentMethods = null,
        IReadOnlyList<string>? deploymentPtuServiceTiers = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a temporary API key that inherits all the permissions of the key signing the
    /// request, for calling the models from an untrusted environment (browser, mobile app)
    /// without exposing the permanent key, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/generate-temporary-api-key.
    /// A temporary key cannot be revoked, it stops working once it expired.
    /// </summary>
    /// <param name="expireInSeconds">The time to live of the key in seconds, between 1 and 1800.
    /// When it is null the service defaults to 60 seconds.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The temporary key and the Unix timestamp (in seconds) of its expiration.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. an out of
    /// range time to live or an invalid API key.</exception>
    /// <example>
    /// <code>
    /// var temporaryApiKey = await client.CreateTemporaryApiKeyAsync(1800);
    /// // hand the token to the untrusted client, it stops working after 30 minutes
    /// var token = temporaryApiKey.Token;
    /// </code>
    /// </example>
    Task<DashScopeTemporaryApiKey> CreateTemporaryApiKeyAsync(
        int? expireInSeconds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Import a model stored in OSS via <c>POST /api/v1/custom_models/import</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/custom-models-api. The structure
    /// and the safety of the model files are validated; once the job succeeded the imported
    /// model can be deployed like a fine-tuned one. The API is served in the Beijing region
    /// (cn-beijing) only.
    /// </summary>
    /// <remarks>
    /// The bucket has to be tagged <c>bailian-datahub-access=read</c> and the Bailian service
    /// linked role has to be authorized for OSS, both is done in the console. The service
    /// checks the access when the job is created: a bucket it cannot read is rejected with
    /// status 500 <c>InternalError</c> (<c>Failed to access source OSS</c>) and no job is created.
    /// The request is validated on the same call: a base model that cannot be imported, a
    /// source other than <c>oss</c>, a weight type other than <c>lora</c>/<c>full</c> or a path
    /// without the trailing slash answers 400 <c>InvalidParameter</c>, and <c>full</c> answers
    /// 403 <c>AccessDenied</c>. The model files themselves are validated afterwards: a path
    /// that holds no model files gets a job that fails with <see cref="DashScopeModelImportJobOutput.ErrorCode"/>.
    /// </remarks>
    /// <param name="input">The job to create.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The created job, in the pending status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the bucket cannot
    /// be accessed, the base model does not support imports or a parameter is invalid.</exception>
    /// <example>
    /// <code>
    /// var job = await client.CreateModelImportJobAsync(new DashScopeCreateModelImportJobRequest
    /// {
    ///     ModelName = "qwen3-32b",
    ///     WeightType = "lora",
    ///     StorageInfo = new DashScopeModelImportStorage("my-model-bucket", "models/qwen3-32b-lora/")
    /// });
    /// </code>
    /// </example>
    Task<DashScopeModelImportJob> CreateModelImportJobAsync(
        DashScopeCreateModelImportJobRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a model import job via <c>GET /api/v1/custom_models/import/{jobId}</c>. Poll it
    /// until its status is <c>SUCCESSED</c> (the model can be deployed now) or <c>FAILED</c> (the
    /// reason is in <see cref="DashScopeModelImportJobOutput.ErrorCode"/>).
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The import job.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var job = await client.GetModelImportJobAsync(jobId);
    /// </code>
    /// </example>
    Task<DashScopeModelImportJob> GetModelImportJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the model import jobs of the workspace via <c>GET /api/v1/custom_models/import</c>,
    /// one page per call. Every parameter is optional and not sent when it is null: the service
    /// answers the first page of 10 jobs then.
    /// </summary>
    /// <param name="status">Only the jobs in this status are listed, e.g. <c>SUCCESSED</c> (the
    /// service spells it this way, <c>SUCCEEDED</c> matches no job). A value the service does not
    /// know is not rejected, it matches no job.</param>
    /// <param name="modelName">Only the job of this model is listed. It is the exact, system
    /// generated model id of the response (<see cref="DashScopeModelImportJobOutput.ModelName"/>),
    /// not the display name.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is null, a
    /// smaller page number is answered with the first page.</param>
    /// <param name="pageSize">The number of jobs per page, at most 100 (a larger one is rejected).
    /// Defaults to 10 when it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching jobs, the page index and the jobs.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a filter or a
    /// paging parameter is rejected.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListModelImportJobsAsync(status: "SUCCESSED");
    /// </code>
    /// </example>
    Task<DashScopeModelImportJobList> ListModelImportJobsAsync(
        string? status = null,
        string? modelName = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a model import job and its model files via <c>DELETE /api/v1/custom_models/import/{jobId}</c>.
    /// Only a job that succeeded or failed can be deleted, the deleted job is returned.
    /// </summary>
    /// <param name="jobId">The id of the job.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deleted job, a failed one with its
    /// <see cref="DashScopeModelImportJobOutput.ErrorCode"/>.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the job does not
    /// exist (404 NotFound) or did not finish yet (400 OperationDenied).</exception>
    /// <example>
    /// <code>
    /// await client.DeleteModelImportJobAsync(job.Output.JobId);
    /// </code>
    /// </example>
    Task<DashScopeModelImportJob> DeleteModelImportJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the rate limit quotas of the models via <c>GET /api/v1/models/limits</c>, one page per
    /// call. Every row carries the account level limit of the model (<c>model_limit</c>, the upper
    /// bound shared by every workspace of the account) and its workspace level limit
    /// (<c>workspace_limit</c>, null when none was set), see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/list-quotas. Every parameter is
    /// optional and not sent when it is null: the service answers the first page of 20 quotas
    /// then.
    /// </summary>
    /// <remarks>
    /// The quotas are the ones of the workspace the API key belongs to. Neither the workspace
    /// domain (<see cref="DashScopeOptions.WorkspaceId"/>) nor the <c>X-DashScope-WorkSpace</c>
    /// header switches the workspace for this API, use a key that was created in the workspace
    /// to read its quotas.
    /// </remarks>
    /// <param name="name">The model name to search for, e.g. <c>qwen</c>. The match is fuzzy.</param>
    /// <param name="model">The model id to look up, e.g. <c>qwen3.8-max</c>. The match is
    /// exact.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of models per page. Defaults to 20 when it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching models, the page index and the quotas.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a paging parameter
    /// is rejected. The service answers with status 200 and <c>success</c> false in that case, the
    /// detail is in <see cref="DashScopeException.Error"/>.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListModelLimitsAsync(model: "qwen-plus");
    /// var quota = page.Output.Quotas[0];
    /// </code>
    /// </example>
    Task<DashScopeModelLimitList> ListModelLimitsAsync(
        string? name = null,
        string? model = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Update the workspace level rate limits (QPM/TPM) of the models via
    /// <c>POST /api/v1/models/limits</c>, up to 200 models per call, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/update-model-rate-limits.
    /// The workspace limits of every model may not exceed its account level limit
    /// (<see cref="DashScopeModelQuota.ModelLimit"/>) in total.
    /// </summary>
    /// <remarks>
    /// An overlay (the default operation) only changes the given members, the others keep their
    /// current values; setting a usage limit for a model without a request limit is rejected, set
    /// both in one overlay or delete the limits first. A deletion clears every workspace level
    /// limit of the model and requires every limit member of the item to be unset. The limits of
    /// the workspace the API key belongs to are updated, neither the workspace domain
    /// (<see cref="DashScopeOptions.WorkspaceId"/>) nor the <c>X-DashScope-WorkSpace</c> header
    /// switches the workspace for this API, use a key that was created in the workspace to
    /// update. An update with a key of the default workspace is rejected currently, the service
    /// answers 200 and <c>Invalid request parameter: workspaceId</c> for it.
    /// </remarks>
    /// <param name="limits">The per model updates, 1 to 200 items.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The request id, query <see cref="ListModelLimitsAsync"/> for the new limits.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a limit exceeds
    /// the account level one. The service answers with status 200 and <c>success</c> false in that
    /// case, the detail is in <see cref="DashScopeException.Error"/>.</exception>
    /// <example>
    /// <code>
    /// await client.UpdateModelLimitsAsync(
    ///     [new DashScopeUpdateModelLimit("qwen-plus", RequestLimit: 60, UsageLimit: 100000)]);
    /// var limits = await client.ListModelLimitsAsync(model: "qwen-plus");
    /// </code>
    /// </example>
    Task<DashScopeModelLimitsUpdateResult> UpdateModelLimitsAsync(
        IReadOnlyList<DashScopeUpdateModelLimit> limits,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the model authorizations of the workspace via <c>GET /api/v1/models/permissions</c>,
    /// one page per call, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/list-model-permissions. Every
    /// parameter is optional and not sent when it is null: the service answers the first page of
    /// 20 authorizable models then.
    /// </summary>
    /// <remarks>
    /// The workspace is the one the API key belongs to, and it has to be a sub workspace: the
    /// default workspace of an API key is rejected (status 200 and
    /// <c>Invalid request parameter: workspaceId</c>). Neither the workspace domain
    /// (<see cref="DashScopeOptions.WorkspaceId"/>) nor the <c>X-DashScope-WorkSpace</c> header
    /// switches the workspace for this API.
    /// </remarks>
    /// <param name="name">The text to search for in the model names and ids, e.g. <c>qwen</c>.
    /// The match is fuzzy.</param>
    /// <param name="model">The model id to look up, e.g. <c>qwen-plus</c>. The match is
    /// exact.</param>
    /// <param name="authorizationScope">The scope of the list: <c>AUTHORIZABLE</c> (the default)
    /// lists every model the workspace may authorize, <c>AUTHORIZED</c> only the ones it is
    /// authorized for.</param>
    /// <param name="action">The permission the authorized scope filters by, <c>INFERENCE</c> (the
    /// only supported value) is the default. It is only used together with the authorized
    /// scope.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of models per page, at most 200. Defaults to 20 when it
    /// is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching models, the page index and the authorizations.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a filter value is
    /// rejected or the API key belongs to the default workspace. The service answers with status
    /// 200 and <c>success</c> false in that case, the detail is in
    /// <see cref="DashScopeException.Error"/>.</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListModelPermissionsAsync(authorizationScope: "AUTHORIZED");
    /// var authorized = page.Output.Permissions.Select(p => p.Model);
    /// </code>
    /// </example>
    Task<DashScopeModelPermissionList> ListModelPermissionsAsync(
        string? name = null,
        string? model = null,
        string? authorizationScope = null,
        string? action = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Update the model authorizations (inference / fine tuning / deployment) of the workspace
    /// via <c>POST /api/v1/models/permissions</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/update-model-permissions.
    /// </summary>
    /// <remarks>
    /// Per model (the default): up to 20 <paramref name="models"/> items, a member left null
    /// keeps the current authorization. One click: <paramref name="accessAllEntities"/> set to
    /// <c>OPEN</c> authorizes the workspace for every inference model (including the ones added
    /// later), <c>CLOSE</c> turns it off and clears every inference authorization of the
    /// workspace, <c>KEEP</c> keeps the per model behavior. While the one click authorization
    /// is on, the per model <see cref="DashScopeUpdateModelPermission.Inference"/> changes are
    /// accepted but have no effect, turn it off first. The workspace is the one the API key
    /// belongs to and has to be a sub workspace, like <see cref="ListModelPermissionsAsync"/>.
    /// </remarks>
    /// <param name="models">The per model updates, 1 to 20 items. Required unless
    /// <paramref name="accessAllEntities"/> is <c>OPEN</c> or <c>CLOSE</c>.</param>
    /// <param name="accessAllEntities">The one click authorization switch: <c>OPEN</c>,
    /// <c>CLOSE</c> or <c>KEEP</c>. Not sent when it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The request id, query <see cref="ListModelPermissionsAsync"/> for the new authorizations.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a model is
    /// unknown or both parameters are empty. The service answers with status 200 and
    /// <c>success</c> false in that case, the detail is in <see cref="DashScopeException.Error"/>.
    /// The route is rate limited as well, a series of updates within a short time is answered
    /// with status 429 (<c>Throttling.RateQuota</c>), wait and retry.</exception>
    /// <example>
    /// <code>
    /// // authorize qwen-plus for inference and fine tuning
    /// await client.UpdateModelPermissionsAsync(
    ///     [new DashScopeUpdateModelPermission("qwen-plus", Inference: true, FineTune: true)]);
    ///
    /// // turn the one click authorization on
    /// await client.UpdateModelPermissionsAsync(accessAllEntities: "OPEN");
    /// </code>
    /// </example>
    Task<DashScopeModelPermissionsUpdateResult> UpdateModelPermissionsAsync(
        IReadOnlyList<DashScopeUpdateModelPermission>? models = null,
        string? accessAllEntities = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the models a deployment can be created from via
    /// <c>GET /api/v1/deployments/models</c>, one page per call, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/model-deployment-api-reference.
    /// Every parameter is optional and not sent when it is null: the service answers the first
    /// page of 50 base models without their plans then.
    /// </summary>
    /// <remarks>
    /// Ask for version <c>v1.0</c> to get the plans of every model with their deployment
    /// templates. The catalog changes over time. With <c>plan=dtu</c> the DTU purchase templates
    /// of the models are answered instead of the catalog.
    /// </remarks>
    /// <param name="modelSource"><c>base</c> (the default) for the system models, <c>custom</c>
    /// for the fine-tuned models.</param>
    /// <param name="version"><c>v1.0</c> answers every plan of a model with its deployment
    /// templates and model unit types, they are left out when it is null.</param>
    /// <param name="plan"><c>dtu</c> answers the DTU purchase templates of the models instead of
    /// the catalog, <paramref name="version"/> is of no use then.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of models per page, at most 100. Defaults to 50 when it
    /// is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the models with their plans and templates, and the paging.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a parameter is
    /// rejected.</exception>
    /// <example>
    /// <code>
    /// var catalog = await client.ListDeployableModelsAsync(modelSource: "custom", version: "v1.0");
    /// var deploySpec = catalog.Output.Models[0].Plans![0].Templates![0].DeploySpec;
    /// </code>
    /// </example>
    Task<DashScopeDeployableModelList> ListDeployableModelsAsync(
        string? modelSource = null,
        string? version = null,
        string? plan = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a deployment via <c>POST /api/v1/deployments</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/create-deployment-api. The plan
    /// decides what is created and how it is billed: a model unit deployment is billed by the
    /// hour it runs, a LoRA deployment is free, and a throughput reservation (<c>plan</c>
    /// <c>ptu</c>) buys input and output throughput under its own model code. A model routing
    /// service (<c>plan</c> <c>mr</c>) is created from its
    /// <see cref="DashScopeCreateDeploymentRequest.RoutingConfig"/> alone and runs at once.
    /// </summary>
    /// <remarks>
    /// A deployment is created asynchronously: poll <see cref="GetDeploymentAsync"/> until the
    /// status is <c>RUNNING</c>. Only the Beijing region (cn-beijing) serves the model unit and
    /// the DTU plans. A DTU deployment needs the workspace domain of its workspace instead of the
    /// shared domain, and its request has to be signed with a key of that workspace.
    ///
    /// The model unit plan needs the model unit commodity of the account to be activated (status
    /// 403 <c>AccessDenied</c>, <c>Commodity not opened</c>, before) and its
    /// <see cref="DashScopeCreateDeploymentRequest.DeploySpec"/>: the creation was refused with
    /// <c>No access to model ... under plan 'mu'</c> as long as it carried the
    /// <see cref="DashScopeCreateDeploymentRequest.TemplateId"/> the documentation recommends.
    /// </remarks>
    /// <param name="input">The deployment to create.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment in its initial status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the model cannot
    /// be deployed, the commodity is not activated or the suffix is taken (409 Conflict).</exception>
    /// <example>
    /// <code>
    /// var deployment = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
    /// {
    ///     ModelName = "text-embedding-v4",
    ///     Plan = "mu",
    ///     DeploySpec = "MU5",
    ///     Capacity = 1
    /// });
    /// </code>
    /// </example>
    Task<DashScopeDeployment> CreateDeploymentAsync(
        DashScopeCreateDeploymentRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a deployment via <c>GET /api/v1/deployments/{deployedModel}</c>. It is ready to be
    /// called once its status is <c>RUNNING</c>, which takes about 5 to 10 minutes after it was
    /// created.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the deployment
    /// does not exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// var deployment = await client.GetDeploymentAsync(deployment.Output.DeployedModel);
    /// </code>
    /// </example>
    Task<DashScopeDeployment> GetDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the deployments via <c>GET /api/v1/deployments</c>, one page per call. Every
    /// parameter is optional and not sent when it is null: the service answers the first page of
    /// 10 deployments then.
    /// </summary>
    /// <param name="plan">Only the deployments of this plan, e.g. <c>dtu</c>, <c>ptu</c> or
    /// <c>mr</c> (the model routing services). Every deployment when it is null. The throughput
    /// reservations are filtered by <c>ptu</c>, the tier is not a value of it.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of deployments per page, at most 100. Defaults to 10 when
    /// it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of matching deployments, the page index and the
    /// deployments.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a parameter is
    /// rejected.</exception>
    /// <example>
    /// <code>
    /// // the throughput reservations only
    /// var page = await client.ListDeploymentsAsync(plan: "ptu");
    /// </code>
    /// </example>
    Task<DashScopeDeploymentList> ListDeploymentsAsync(
        string? plan = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the routing model versions of the model routing service via
    /// <c>GET /api/v1/deployments/model-routing/versions</c>, one page per call. The routing
    /// model version, its strategies and its candidate models are the values a model routing
    /// deployment (the <c>mr</c> plan) is created and updated with, see
    /// <see cref="DashScopeCreateDeploymentRequest.RoutingConfig"/>.
    /// </summary>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of versions per page, at most 1000. Defaults to 50 when
    /// it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page: the total number of versions, the paging and the versions with their
    /// strategies and candidate models.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails.</exception>
    /// <example>
    /// <code>
    /// var versions = await client.ListRoutingModelVersionsAsync();
    /// var version = versions.Output.RouteModelVersions[0];
    /// var config = new DashScopeRoutingConfig
    /// {
    ///     RouteModelVersion = version.RouteModelVersion,
    ///     Strategy = version.SupportedStrategies[0],
    ///     CandidateModelIds = version.SupportedCandidateModelIds
    /// };
    /// </code>
    /// </example>
    Task<DashScopeRoutingModelVersionList> ListRoutingModelVersionsAsync(
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Scale a deployment via <c>PUT /api/v1/deployments/{deployedModel}/scale</c>. The capacity
    /// is the value after the change. A model unit deployment may only be scaled while it is
    /// running or scaling, a throughput reservation scales one of its capacity instances. The
    /// change is asynchronous, poll <see cref="GetDeploymentAsync"/> to see it finish.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="input">The capacity after the change.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment, in the scaling status for a model unit deployment. For a
    /// throughput reservation the id of the capacity operation is in
    /// <see cref="DashScopeDeploymentOutput.OperationId"/>.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the deployment is
    /// not in a scalable status (<c>UnsupportedOperation</c>), the capacity is not a multiple of
    /// the base capacity, or the region holds no spare unit (<c>StockLimit</c>, status
    /// 429).</exception>
    /// <example>
    /// <code>
    /// await client.ScaleDeploymentAsync(model, new DashScopeScaleDeploymentRequest { Capacity = 2 });
    /// </code>
    /// </example>
    Task<DashScopeDeployment> ScaleDeploymentAsync(
        string deployedModel,
        DashScopeScaleDeploymentRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Update a deployment via <c>PUT /api/v1/deployments/{deployedModel}/update</c>. A model
    /// unit deployment changes its rate limits; a DTU deployment switches to another fine-tuned
    /// model of the same base model, which publishes the new model without a pause; a model
    /// routing deployment replaces its
    /// <see cref="DashScopeUpdateDeploymentRequest.RoutingConfig"/> as a whole.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="input">The changes: the rate limits, or the model of a DTU deployment.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the deployment
    /// does not support the change or the plan does not allow it.</exception>
    /// <example>
    /// <code>
    /// await client.UpdateDeploymentAsync(model, new DashScopeUpdateDeploymentRequest { RpmLimit = 1000, TpmLimit = 200 });
    /// </code>
    /// </example>
    Task<DashScopeDeployment> UpdateDeploymentAsync(
        string deployedModel,
        DashScopeUpdateDeploymentRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Change the rate limits of a deployment via
    /// <c>PUT /api/v1/deployments/{deployedModel}/config</c>. The documentation reserves it for
    /// the DTU plan, a running model unit deployment accepted it as well. The deployment has to
    /// be running and idle. Both limits are required; the bought throughput is not changed.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="input">The new rate limits.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the plan does not
    /// support it (a LoRA deployment answered an internal error).</exception>
    /// <example>
    /// <code>
    /// await client.UpdateDeploymentConfigAsync(model, new DashScopeUpdateDeploymentConfigRequest
    /// {
    ///     QpmLimit = 600,
    ///     TpmLimit = 100000
    /// });
    /// </code>
    /// </example>
    Task<DashScopeDeployment> UpdateDeploymentConfigAsync(
        string deployedModel,
        DashScopeUpdateDeploymentConfigRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stop a model unit deployment via <c>POST /api/v1/deployments/{deployedModel}/stop</c>.
    /// The model cannot be called and is not billed any more once it stopped; start it again with
    /// <see cref="StartDeploymentAsync"/>. Only the model unit plan supports it.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment, in the stopping status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the deployment is
    /// of another plan (<c>UnsupportedOperation</c>) or not running (<c>OperationDenied</c>).</exception>
    /// <example>
    /// <code>
    /// await client.StopDeploymentAsync(model);
    /// </code>
    /// </example>
    Task<DashScopeDeployment> StopDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a stopped model unit deployment via
    /// <c>POST /api/v1/deployments/{deployedModel}/start</c>. It is billed again once it runs.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment, in the starting status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the deployment is
    /// not stopped.</exception>
    /// <example>
    /// <code>
    /// await client.StartDeploymentAsync(model);
    /// </code>
    /// </example>
    Task<DashScopeDeployment> StartDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a deployment via <c>DELETE /api/v1/deployments/{deployedModel}</c>. The model code
    /// cannot be called any more, the change cannot be undone. The documentation wants a model
    /// unit deployment stopped first, the live API accepted the deletion of a running one; a
    /// throughput reservation has to have released every capacity instance.
    /// </summary>
    /// <param name="deployedModel">The model code of the deployment.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment, in the deleting status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a throughput
    /// reservation still holds a capacity instance (<c>OperationDenied</c>) or the deployment
    /// does not exist (404 NotFound).</exception>
    /// <example>
    /// <code>
    /// await client.DeleteDeploymentAsync(model);
    /// </code>
    /// </example>
    Task<DashScopeDeployment> DeleteDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Add a capacity instance to a throughput reservation via
    /// <c>POST /api/v1/deployments/{deployedModel}/capacity-instances</c>, see
    /// https://docs.bailian.console.aliyun.com/zh/model-studio/throughput-reservation-api. The
    /// model code keeps serving the traffic, the new capacity is added to it. The purchase is
    /// billed from the moment it succeeds.
    /// </summary>
    /// <remarks>
    /// A model code holds one undeleted post-paid instance at the most; a second one is answered
    /// with <c>POSTPAID_INSTANCE_ALREADY_EXISTS</c>. Poll the returned operation with
    /// <see cref="GetCapacityOperationAsync"/>.
    /// </remarks>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="input">How the instance is paid and the throughput it buys.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity operation.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the account is
    /// not ready to buy (403 <c>BILLING_ACCOUNT_NOT_READY</c>).</exception>
    /// <example>
    /// <code>
    /// var operation = await client.AddCapacityInstanceAsync(model, new DashScopeAddCapacityInstanceRequest
    /// {
    ///     BillingMethod = "POST_PAY",
    ///     PtuCapacity = new DashScopePtuCapacity(200000, 20000)
    /// });
    /// </code>
    /// </example>
    Task<DashScopeCapacityOperation> AddCapacityInstanceAsync(
        string deployedModel,
        DashScopeAddCapacityInstanceRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the capacity instances of a throughput reservation via
    /// <c>GET /api/v1/deployments/{deployedModel}/capacity-instances</c>, one page per call. The
    /// deleted instances are listed too.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="includeDeleted">Whether the deleted instances are listed too. The service
    /// lists them by default, it leaves them out when it is false.</param>
    /// <param name="statuses">Only the instances in one of these statuses, e.g. <c>RUNNING</c> or
    /// <c>STOPPED</c>.</param>
    /// <param name="chargeTypes">Only the instances paid one of these ways, <c>pre_paid</c> or
    /// <c>post_paid</c>.</param>
    /// <param name="pageNo">The page to return, starting from 1. Defaults to 1 when it is
    /// null.</param>
    /// <param name="pageSize">The number of instances per page, at most 100. Defaults to 20 when
    /// it is null.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the model code
    /// does not exist (404 <c>MODEL_CODE_NOT_FOUND</c>).</exception>
    /// <example>
    /// <code>
    /// var page = await client.ListCapacityInstancesAsync(model, includeDeleted: false);
    /// </code>
    /// </example>
    Task<DashScopeCapacityInstanceList> ListCapacityInstancesAsync(
        string deployedModel,
        bool? includeDeleted = null,
        IReadOnlyList<string>? statuses = null,
        IReadOnlyList<string>? chargeTypes = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a capacity instance of a throughput reservation via
    /// <c>GET /api/v1/deployments/{deployedModel}/capacity-instances/{instanceId}</c>. A released
    /// instance is answered too. Read the <c>Can...</c> members before an operation to learn
    /// whether the instance allows it.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="instanceId">The id of the capacity instance.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity instance.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the model code or
    /// the instance does not exist (404).</exception>
    /// <example>
    /// <code>
    /// var instance = await client.GetCapacityInstanceAsync(model, instanceId);
    /// </code>
    /// </example>
    Task<DashScopeCapacityInstance> GetCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Scale a capacity instance of a throughput reservation via
    /// <c>PUT /api/v1/deployments/{deployedModel}/capacity-instances/{instanceId}/scale</c>. The
    /// capacity is the value after the change, not a delta and not the total of the model code.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="instanceId">The id of the capacity instance.</param>
    /// <param name="input">The throughput after the change.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity operation.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the instance
    /// cannot be scaled in its status (<c>CAPACITY_INSTANCE_OPERATION_UNSUPPORTED</c>) or another
    /// operation is running (409 <c>CAPACITY_INSTANCE_OPERATION_CONFLICT</c>).</exception>
    /// <example>
    /// <code>
    /// var operation = await client.ScaleCapacityInstanceAsync(model, instanceId, new DashScopeScaleCapacityInstanceRequest
    /// {
    ///     PtuCapacity = new DashScopePtuCapacity(210000, 21000)
    /// });
    /// </code>
    /// </example>
    Task<DashScopeCapacityOperation> ScaleCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        DashScopeScaleCapacityInstanceRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renew a pre-paid capacity instance of a throughput reservation via
    /// <c>PUT /api/v1/deployments/{deployedModel}/capacity-instances/{instanceId}/renew</c>. The
    /// throughput may change with the renewal.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="instanceId">The id of the capacity instance.</param>
    /// <param name="input">The renewal settings and the optional new throughput.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity operation.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a post-paid
    /// instance cannot be renewed (<c>CAPACITY_INSTANCE_OPERATION_UNSUPPORTED</c>).</exception>
    /// <example>
    /// <code>
    /// var operation = await client.RenewCapacityInstanceAsync(model, instanceId, new DashScopeRenewCapacityInstanceRequest
    /// {
    ///     PrePaidInfo = new DashScopePrePaidInfo { Duration = 30, AutoRenewal = false }
    /// });
    /// </code>
    /// </example>
    Task<DashScopeCapacityOperation> RenewCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        DashScopeRenewCapacityInstanceRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Release a capacity instance of a throughput reservation via
    /// <c>DELETE /api/v1/deployments/{deployedModel}/capacity-instances/{instanceId}</c>. A
    /// post-paid instance stops being billed once it is released. A pre-paid instance has to be
    /// unsubscribed through the billing flow first, the release is answered with
    /// <c>PREPAID_UNSUBSCRIBE_REQUIRED</c> until then.
    /// </summary>
    /// <remarks>
    /// The release is asynchronous: it may queue behind the other operations of the model code.
    /// It is done once the operation succeeded and the instance answers <c>deleted</c>.
    /// </remarks>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="instanceId">The id of the capacity instance.</param>
    /// <param name="reason">Why the instance is released, optional.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity operation.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the instance is
    /// not allowed to be released.</exception>
    /// <example>
    /// <code>
    /// var operation = await client.DeleteCapacityInstanceAsync(model, instanceId);
    /// </code>
    /// </example>
    Task<DashScopeCapacityOperation> DeleteCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        string? reason = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Query a capacity operation of a throughput reservation via
    /// <c>GET /api/v1/deployments/{deployedModel}/capacity-operations/{operationId}</c>. Poll it
    /// until its status is <c>SUCCEEDED</c> or <c>FAILED</c>.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation the operation was
    /// started on.</param>
    /// <param name="operationId">The id of the operation, as a write answered it.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The capacity operation.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the operation is
    /// unknown (404 <c>CAPACITY_OPERATION_NOT_FOUND</c>). An id with letters in it may be answered
    /// with status 500 <c>InternalError</c> instead.</exception>
    /// <example>
    /// <code>
    /// var operation = await client.GetCapacityOperationAsync(model, operationId);
    /// </code>
    /// </example>
    Task<DashScopeCapacityOperation> GetCapacityOperationAsync(
        string deployedModel,
        string operationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renew a throughput reservation via <c>PUT /api/v1/deployments/{deployedModel}/renew</c>.
    /// This is the older route: it scales or renews through the model code, an instance id is
    /// needed once the reservation holds several undeleted instances. Prefer
    /// <see cref="RenewCapacityInstanceAsync"/>.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="input">The instance to renew when it is not unique, and the renewal
    /// settings.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment, the id of the capacity operation is in
    /// <see cref="DashScopeDeploymentOutput.OperationId"/>.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. several instances
    /// exist and none was specified (<c>CAPACITY_INSTANCE_REQUIRED</c>).</exception>
    /// <example>
    /// <code>
    /// await client.RenewThroughputReservationAsync(model, new DashScopeRenewCapacityInstanceRequest
    /// {
    ///     PrePaidInfo = new DashScopePrePaidInfo { Duration = 30, AutoRenewal = false }
    /// });
    /// </code>
    /// </example>
    Task<DashScopeDeployment> RenewThroughputReservationAsync(
        string deployedModel,
        DashScopeRenewCapacityInstanceRequest input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Change the overflow strategy of a throughput reservation via
    /// <c>PUT /api/v1/deployments/{deployedModel}/update-overflowstrategy</c>.
    /// </summary>
    /// <param name="deployedModel">The model code of the throughput reservation.</param>
    /// <param name="overflowStrategy"><c>enable</c> lets the traffic beyond the reserved
    /// throughput overflow into the pay per token billing, <c>disable</c> answers it with 429.
    /// Lower case only.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The deployment.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the model code
    /// does not exist.</exception>
    /// <example>
    /// <code>
    /// await client.UpdateOverflowStrategyAsync(model, "disable");
    /// </code>
    /// </example>
    Task<DashScopeDeployment> UpdateOverflowStrategyAsync(
        string deployedModel,
        string overflowStrategy,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a HappyOyster world via <c>POST /api/v2/apps/happyoyster-1.0-{mode}/openapi/v1/worlds</c>,
    /// see https://docs.bailian.console.aliyun.com/zh/model-studio/happyoyster-overview.
    /// HappyOyster is the interactive world model of Bailian: a prompt and a first frame make a
    /// digital world that is experienced as a real-time video stream. The HappyOyster methods
    /// manage the worlds and the travels from a server; the real-time experience itself is up to
    /// the client SDKs of Alibaba (Android, iOS, Web), which start a travel with a ticket from
    /// <see cref="HappyOysterGetTravelCredentialAsync"/> and a temporary API key from
    /// <see cref="CreateTemporaryApiKeyAsync"/>.
    /// </summary>
    /// <remarks>
    /// The API is only served on the workspace domain: the client has to be created with a
    /// <c>WorkspaceId</c>, the shared domain answers 400 UnsupportedDomain. The calls need the
    /// main API key, a temporary API key is rejected by the gateway with 401 InvalidApiToken.
    /// A business failure comes with status 200 and throws a <see cref="DashScopeException"/>
    /// whose <see cref="DashScopeException.Error"/> carries the business code (400000 for an
    /// invalid parameter, 403001 for an unknown world, 404000 for an unknown travel, ...).
    /// </remarks>
    /// <param name="mode">The experience mode, which decides the endpoint and the required members
    /// of <paramref name="input"/>. Adventure is served in cn-beijing, ap-southeast-1 and
    /// us-east-1, Directing and Acting in ap-southeast-1 and us-east-1 only.</param>
    /// <param name="input">The definition of the world. It is built in the background by default
    /// and is returned in the generating status, poll it with
    /// <see cref="HappyOysterGetWorldBuildStatusAsync"/> every 3 to 5 seconds until it is ready.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The encrypted id of the new world and its build status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. a required member
    /// of the input is missing (400000), the content safety or the copyright check rejected the
    /// prompt or the image (403004 / 403005) or the mode is not enabled for the account (403007).</exception>
    /// <example>
    /// <code>
    /// var client = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");
    /// var world = await client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, new HappyOysterCreateWorldInput
    /// {
    ///     Perspective = "third_person",
    ///     Prompt = "A rider on a black snowmobile heading for snowy mountains",
    ///     FirstFrameImage = new HappyOysterImage { Url = "https://example.com/first-frame.png" }
    /// });
    /// </code>
    /// </example>
    Task<HappyOysterResponse<HappyOysterWorldBuildStatus>> HappyOysterCreateWorldAsync(
        HappyOysterMode mode,
        HappyOysterCreateWorldInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the build status of a HappyOyster world via <c>GET .../worlds/build-status</c>. Poll
    /// it every 3 to 5 seconds until the status is ready or failed; only a ready world can be
    /// experienced. The response carries the first frame once the world is ready.
    /// </summary>
    /// <param name="mode">The experience mode the world belongs to.</param>
    /// <param name="encryptedWorldId">The encrypted id of the world.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The encrypted id of the world and its build status.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted world id (400000).</exception>
    Task<HappyOysterResponse<HappyOysterWorldBuildStatus>> HappyOysterGetWorldBuildStatusAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Exchange a ready HappyOyster world for a one-time ticket via
    /// <c>POST .../worlds/get-travel-credential</c>. Hand the ticket and a temporary API key
    /// (<see cref="CreateTemporaryApiKeyAsync"/>) to the client, which starts the travel with
    /// them; the server does not learn the travel this way, find it with
    /// <see cref="HappyOysterListTravelsAsync"/>. The ticket is valid for 30 minutes and for a
    /// single travel. The call itself does not create the travel.
    /// </summary>
    /// <param name="mode">The experience mode the world belongs to.</param>
    /// <param name="encryptedWorldId">The encrypted id of the world.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The ticket, its lifetime and the id of the world.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the world is not
    /// ready (403002), unknown or deleted (403001), its service tier is not enabled (403007) or
    /// no capacity is available (403008).</exception>
    Task<HappyOysterResponse<HappyOysterTravelCredential>> HappyOysterGetTravelCredentialAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the complete definition of a HappyOyster world via <c>GET .../worlds/detail</c>, with
    /// the parameters it was created with. Poll the build progress with
    /// <see cref="HappyOysterGetWorldBuildStatusAsync"/> instead.
    /// </summary>
    /// <param name="mode">The experience mode the world belongs to.</param>
    /// <param name="encryptedWorldId">The encrypted id of the world.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The definition of the world.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted world id (400000) or the world does not exist (anymore) (403001).</exception>
    Task<HappyOysterResponse<HappyOysterWorldDetail>> HappyOysterGetWorldDetailAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the HappyOyster worlds of the account via <c>GET .../worlds</c>, one page per call,
    /// filtered by the build status when it is given. The items are lightweight snapshots without
    /// the images, the prompt and the script, see <see cref="HappyOysterGetWorldDetailAsync"/>.
    /// </summary>
    /// <param name="mode">The experience mode to list the worlds of.</param>
    /// <param name="page">The page, counted from 1. Null or a value below 1 means the first page.</param>
    /// <param name="pageSize">The page size, 20 by default and at most 100, the service clamps the value.</param>
    /// <param name="status">The build status to filter by: generating, ready or failed. An unknown
    /// value is ignored, null lists every status.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page and the total number of worlds.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails.</exception>
    Task<HappyOysterResponse<HappyOysterWorldList>> HappyOysterListWorldsAsync(
        HappyOysterMode mode,
        int? page = null,
        int? pageSize = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a HappyOyster world via <c>POST .../worlds/delete</c>. Deleting a world that does
    /// not exist (anymore) is not an error, the response reports it with a false
    /// <see cref="HappyOysterWorldDeletion.Deleted"/>.
    /// </summary>
    /// <param name="mode">The experience mode the world belongs to.</param>
    /// <param name="encryptedWorldId">The encrypted id of the world.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The id of the world and whether it was deleted.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted world id (400000).</exception>
    Task<HappyOysterResponse<HappyOysterWorldDeletion>> HappyOysterDeleteWorldAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the status of a HappyOyster travel via <c>GET .../travels/status</c>: its lifecycle
    /// status, the pushing status of the server side stream, the text instructions sent so far
    /// and the chapters. The travel of an Adventure world also carries the actions its character
    /// and its scene offer. Poll it every 2 to 5 seconds.
    /// </summary>
    /// <param name="mode">The experience mode the travel belongs to.</param>
    /// <param name="encryptedTravelId">The encrypted id of the travel.</param>
    /// <param name="clientStreamStatus">The playing status a client reports along with the query:
    /// DISCONNECTED, CONNECTING, CONNECTED, PLAYING, BUFFERING, PAUSED or RECONNECTING, case
    /// insensitive; an unknown value is ignored. It is not the server side pause. Null reports
    /// nothing.</param>
    /// <param name="clientStreamStatusTimeMs">The time the playing status changed, in milliseconds
    /// since the epoch. It belongs to <paramref name="clientStreamStatus"/>.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The status of the travel and the data that comes with it.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted travel id (400000).</exception>
    Task<HappyOysterResponse<HappyOysterTravelStatus>> HappyOysterGetTravelStatusAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        string? clientStreamStatus = null,
        long? clientStreamStatusTimeMs = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// End a HappyOyster travel via <c>POST .../travels/end</c>. A normal end completes the
    /// travel and its videos get composed, poll them with
    /// <see cref="HappyOysterGetTravelArtifactsAsync"/>. Ending a travel that already ended
    /// returns its final state again.
    /// </summary>
    /// <param name="mode">The experience mode the travel belongs to.</param>
    /// <param name="encryptedTravelId">The encrypted id of the travel.</param>
    /// <param name="failCode">The reason of a failed end. The only supported value is
    /// TRAVEL_NO_STREAM_AUTO_END, for a travel that did not start pushing within the
    /// noStreamAutoEndTimeoutSec of the enter call: the travel fails and no video is produced.
    /// Null ends the travel normally.</param>
    /// <param name="userAgent">The version of the SDK or the client, for the statistics of the
    /// service. It takes precedence over the HTTP User-Agent. Null sends none.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The final status of the travel, its end time and the duration of its video.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted travel id (400000).</exception>
    Task<HappyOysterResponse<HappyOysterTravelEndResult>> HappyOysterEndTravelAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        string? failCode = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// List the HappyOyster travels of the account via <c>GET .../travels</c>, one page per
    /// call, filtered by the lifecycle status and by the world when they are given.
    /// </summary>
    /// <param name="mode">The experience mode to list the travels of.</param>
    /// <param name="page">The page, counted from 1. Null or a value below 1 means the first page.</param>
    /// <param name="pageSize">The page size, 20 by default and at most 100, the service clamps the value.</param>
    /// <param name="status">The lifecycle status to filter by: init, pending, running, paused,
    /// failed or completed. An unknown value is ignored, null lists every status.</param>
    /// <param name="encryptedWorldId">Only the travels of this world when it is given. A world of
    /// another account or mode is rejected (403001).</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The page and the total number of travels.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails.</exception>
    Task<HappyOysterResponse<HappyOysterTravelList>> HappyOysterListTravelsAsync(
        HappyOysterMode mode,
        int? page = null,
        int? pageSize = null,
        string? status = null,
        string? encryptedWorldId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the videos of a completed HappyOyster travel via <c>GET .../travels/artifacts</c>: the
    /// raw recording and three composed variants, of which
    /// <see cref="HappyOysterArtifactVideos.WithInstructionAndWatermark"/> is the one recommended
    /// for delivery. The composition may still run after the travel completed, poll until
    /// <see cref="HappyOysterTravelArtifacts.ComposeStatus"/> is ready.
    /// </summary>
    /// <param name="mode">The experience mode the travel belongs to.</param>
    /// <param name="encryptedTravelId">The encrypted id of the travel.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to use.</param>
    /// <returns>The status of the composition and the four variants of the video.</returns>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the id is not a
    /// valid encrypted travel id (400000), or the travel does not exist, is still running or
    /// failed (404000).</exception>
    Task<HappyOysterResponse<HappyOysterTravelArtifacts>> HappyOysterGetTravelArtifactsAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        CancellationToken cancellationToken = default);
}
