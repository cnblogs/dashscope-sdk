using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Core implementations for <see cref="IDashScopeClient"/>, should only been created by DI container.
/// </summary>
public partial class DashScopeClientCore : IDashScopeClient
{
    private readonly HttpClient _httpClient;
    private readonly HttpClient _fileStorageClient;
    private readonly DashScopeClientWebSocketPool _socketPool;

    /// <summary>
    /// For DI container to inject pre-configured httpclient.
    /// </summary>
    /// <param name="httpClient">Pre-configured httpclient.</param>
    /// <param name="pool">Websocket pool.</param>
    /// <param name="fileStorageClient">The client that talks to the file storage of DashScope on
    /// its own: it downloads the signed urls (<see cref="DownloadFromUrlAsync"/>, e.g. the download
    /// links of the file details behind <see cref="DownloadFileAsync"/>) and posts the temporary
    /// uploads. It must carry no api key: the storage authenticates a request by its signed link
    /// or by its policy fields, not by the key of DashScope.</param>
    public DashScopeClientCore(HttpClient httpClient, DashScopeClientWebSocketPool pool, HttpClient fileStorageClient)
    {
        _httpClient = httpClient;
        _socketPool = pool;
        _fileStorageClient = fileStorageClient;
    }

    /// <inheritdoc />
    public Uri? BaseAddress => _httpClient.BaseAddress;

    /// <summary>
    /// Maximum upload speed in byte/s, -1 means no limit.
    /// </summary>
    protected int MaximumUploadSpeed { get; set; } = -1;

    /// <summary>
    /// Default content inspection configuration for all requests, can be overridden
    /// or disabled by request level configuration. Defaults to no inspection.
    /// </summary>
    public DataInspectionOptions? DataInspection { get; set; }

    /// <inheritdoc />
    public Task<ApplicationResponse> GetApplicationResponseAsync(
        string applicationId,
        ApplicationRequest input,
        CancellationToken cancellationToken = default)
    {
        return GetApplicationResponseAsync<Dictionary<string, object?>>(applicationId, input, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApplicationResponse> GetApplicationResponseAsync<TBizContent>(
        string applicationId,
        ApplicationRequest<TBizContent> input,
        CancellationToken cancellationToken = default)
        where TBizContent : class
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Application(applicationId), input);
        return (await SendAsync<ApplicationResponse>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<ApplicationResponse> GetApplicationResponseStreamAsync(
        string applicationId,
        ApplicationRequest input,
        CancellationToken cancellationToken = default)
    {
        return GetApplicationResponseStreamAsync<Dictionary<string, object?>>(applicationId, input, cancellationToken);
    }

    /// <inheritdoc />
    public IAsyncEnumerable<ApplicationResponse> GetApplicationResponseStreamAsync<TBizContent>(
        string applicationId,
        ApplicationRequest<TBizContent> input,
        CancellationToken cancellationToken = default)
        where TBizContent : class
    {
        var request = BuildSseRequest(HttpMethod.Post, ApiLinks.Application(applicationId), input);
        return StreamAsync<ApplicationResponse>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> GetTextCompletionAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.TextGeneration, input);
        return (await SendAsync<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> GetTextCompletionStreamAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildSseRequest(HttpMethod.Post, ApiLinks.TextGeneration, input);
        return StreamAsync<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<MultimodalOutput, MultimodalTokenUsage>> GetMultimodalGenerationAsync(
        ModelRequest<MultimodalInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.MultimodalGeneration, input);
        return (await SendAsync<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<ModelResponse<MultimodalOutput, MultimodalTokenUsage>> GetMultimodalGenerationStreamAsync(
        ModelRequest<MultimodalInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildSseRequest(HttpMethod.Post, ApiLinks.MultimodalGeneration, input);
        return StreamAsync<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<SpeechTranscriptionOutput, SpeechTranscriptionUsage>>
        CreateSpeechTranscriptionTaskAsync(
            ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.AsrTranscription, input, isTask: true);
        return (await SendAsync<ModelResponse<SpeechTranscriptionOutput, SpeechTranscriptionUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>> GetSpeechTranscriptionTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<SpeechTranscriptionOutput, SpeechTranscriptionUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>> GetSpeechSynthesisAsync(
        ModelRequest<SpeechSynthesisInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.SpeechSynthesizer, input);
        return (await SendAsync<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>> GetSpeechSynthesisStreamAsync(
        ModelRequest<SpeechSynthesisInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildSseRequest(HttpMethod.Post, ApiLinks.SpeechSynthesizer, input);
        return StreamAsync<ModelResponse<SpeechSynthesisOutput, SpeechSynthesisUsage>>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<VoiceCustomizationOutput, VoiceCustomizationUsage>> CustomizeVoiceAsync(
        ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.VoiceCustomization, input);
        return (await SendAsync<ModelResponse<VoiceCustomizationOutput, VoiceCustomizationUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<VocabularyCustomizationOutput, VocabularyCustomizationUsage>>
        CustomizeVocabularyAsync(
            ModelRequest<VocabularyCustomizationInput> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.VocabularyCustomization, input);
        return (await SendAsync<ModelResponse<VocabularyCustomizationOutput, VocabularyCustomizationUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage>> GetEmbeddingsAsync(
        ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.TextEmbedding, input);
        return (await SendAsync<ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async
        Task<ModelResponse<BatchGetEmbeddingsOutput, TextEmbeddingTokenUsage>> BatchGetEmbeddingsAsync(
            ModelRequest<BatchGetEmbeddingsInput, IBatchGetEmbeddingsParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.TextEmbedding, input, isTask: true);
        return (await SendAsync<ModelResponse<BatchGetEmbeddingsOutput, TextEmbeddingTokenUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<MultimodalEmbeddingOutput, MultimodalEmbeddingUsage>>
        GetMultimodalEmbeddingsAsync(
            ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.MultimodalEmbedding, input);
        return (await SendAsync<ModelResponse<MultimodalEmbeddingOutput, MultimodalEmbeddingUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<TextRerankOutput, TextRerankUsage>> RerankDocumentsAsync(
        ModelRequest<TextRerankInput, TextRerankParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.TextRerank, input);
        return (await SendAsync<ModelResponse<TextRerankOutput, TextRerankUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<ImageSynthesisOutput, ImageSynthesisUsage>> CreateImageSynthesisTaskAsync(
        ModelRequest<ImageSynthesisInput, IImageSynthesisParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Text2ImageSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<ImageSynthesisOutput, ImageSynthesisUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>>
        CreateImage2ImageSynthesisTaskAsync(
            ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2ImageSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>> GetImage2ImageSynthesisAsync(
        ModelRequest<Image2ImageSynthesisInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2ImageSynthesis, input);
        return (await SendAsync<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<UniTranslationOutput, UniTranslationUsage>> GetUniTranslationAsync(
        ModelRequest<UniTranslationInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.MultimodalGeneration, input);
        return (await SendAsync<ModelResponse<UniTranslationOutput, UniTranslationUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<UniTranslationOutput, UniTranslationUsage>> CreateUniTranslationTaskAsync(
        ModelRequest<UniTranslationInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.MultimodalGeneration, input, isTask: true);
        return (await SendAsync<ModelResponse<UniTranslationOutput, UniTranslationUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<UniTranslationOutput, UniTranslationUsage>> GetUniTranslationTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<UniTranslationOutput, UniTranslationUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<DashScopeTask<Image2ImageSynthesisOutput, ImageSynthesisUsage>> GetImage2ImageSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<Image2ImageSynthesisOutput, ImageSynthesisUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<DashScopeTask<ImageSynthesisOutput, ImageSynthesisUsage>> GetImageSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<ImageSynthesisOutput, ImageSynthesisUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<VideoSynthesisOutput, VideoSynthesisUsage>> CreateVideoSynthesisTaskAsync(
        ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.VideoSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<VideoSynthesisOutput, VideoSynthesisUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<VideoSynthesisOutput, VideoSynthesisUsage>> GetVideoSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<VideoSynthesisOutput, VideoSynthesisUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<Image2VideoSynthesisOutput, VideoSynthesisUsage>>
        CreateImage2VideoSynthesisTaskAsync(
            ModelRequest<Image2VideoSynthesisInput, IImage2VideoSynthesisParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2VideoSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<Image2VideoSynthesisOutput, VideoSynthesisUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<Image2VideoSynthesisOutput, VideoSynthesisUsage>> GetImage2VideoSynthesisTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<Image2VideoSynthesisOutput, VideoSynthesisUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<Tripo3DOutput, Tripo3DUsage>> CreateTripo3DTaskAsync(
        ModelRequest<Tripo3DInput, ITripo3DParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.ThreeDGeneration, input, isTask: true);
        return (await SendAsync<ModelResponse<Tripo3DOutput, Tripo3DUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<Tripo3DOutput, Tripo3DUsage>> GetTripo3DTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<Tripo3DOutput, Tripo3DUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ModelResponse<FaceDetectOutput, ImageSynthesisUsage>> GetFaceDetectAsync(
        ModelRequest<FaceDetectInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.FaceDetect, input);
        return (await SendAsync<ModelResponse<FaceDetectOutput, ImageSynthesisUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<FaceDetectionOutput, ImageSynthesisUsage>> DetectFacesAsync(
        ModelRequest<FaceDetectionInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.FaceDetection, input);
        return (await SendAsync<ModelResponse<FaceDetectionOutput, ImageSynthesisUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionTemplateList> ListModelCompressionTemplatesAsync(
        string? model = null,
        string? lang = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(model).Add(lang).Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.ModelCompression + "/templates" + queryString);
        return (await SendAsync<DashScopeModelCompressionTemplateList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionJob> CreateModelCompressionJobAsync(
        DashScopeCreateModelCompressionJobRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.ModelCompression + "/jobs", input);
        return (await SendAsync<DashScopeModelCompressionJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionJobList> ListModelCompressionJobsAsync(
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
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(status)
            .Add(model)
            .Add(templateId, "template_id")
            .Add(quantSpec, "quant_spec")
            .Add(quantMethod, "quant_method")
            .Add(startTime, "start_time")
            .Add(endTime, "end_time")
            .Add(jobName, "job_name")
            .Add(jobId, "job_id")
            .Add(searchKey, "search_key")
            .Add(selectKey, "select_key")
            .Add(sortBy, "sort_by")
            .Add(sortOrder, "sort_order")
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.ModelCompression + "/jobs" + queryString);
        return (await SendAsync<DashScopeModelCompressionJobList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionJob> GetModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.ModelCompression}/jobs/{jobId}");
        return (await SendAsync<DashScopeModelCompressionJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJobLogs> GetModelCompressionJobLogsAsync(
        string jobId,
        int? offset = null,
        int? line = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(offset).Add(line).Build();
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.ModelCompression}/jobs/{jobId}/logs{queryString}");
        return (await SendAsync<DashScopeFineTuneJobLogs>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionJobActionResult> CancelModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.ModelCompression}/jobs/{jobId}/cancel");
        return (await SendAsync<DashScopeModelCompressionJobActionResult>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelCompressionJobActionResult> DeleteModelCompressionJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, $"{ApiLinks.ModelCompression}/jobs/{jobId}");
        return (await SendAsync<DashScopeModelCompressionJobActionResult>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJob> CreateFineTuneJobAsync(
        DashScopeCreateFineTuneJobRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.FineTunes, input);
        return (await SendAsync<DashScopeFineTuneJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJob> GetFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.FineTunes}/{jobId}");
        return (await SendAsync<DashScopeFineTuneJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJobList> ListFineTuneJobsAsync(
        string? model = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(model)
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.FineTunes + queryString);
        return (await SendAsync<DashScopeFineTuneJobList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJobLogs> GetFineTuneJobLogsAsync(
        string jobId,
        int? offset = null,
        int? line = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(offset).Add(line).Build();
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.FineTunes}/{jobId}/logs{queryString}");
        return (await SendAsync<DashScopeFineTuneJobLogs>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJobActionResult> CancelFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.FineTunes}/{jobId}/cancel");
        return (await SendAsync<DashScopeFineTuneJobActionResult>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneJobActionResult> DeleteFineTuneJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, $"{ApiLinks.FineTunes}/{jobId}");
        return (await SendAsync<DashScopeFineTuneJobActionResult>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneCheckpointList> ListFineTuneJobCheckpointsAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.FineTunes}/{jobId}/checkpoints");
        // an unknown job is answered with status 200 and a code, like a model management failure
        var envelope = await SendModelManagementAsync<List<DashScopeFineTuneCheckpoint>>(
            request,
            "Failed to list the checkpoints of the fine-tune job.",
            requiresOutput: true,
            cancellationToken);
        return new DashScopeFineTuneCheckpointList(envelope.RequestId ?? string.Empty, envelope.Output!);
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneCheckpointExport> ExportFineTuneJobCheckpointAsync(
        string jobId,
        string checkpoint,
        string modelName,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(modelName, "model_name").Build();
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.FineTunes}/{jobId}/export/{checkpoint}{queryString}");
        // an unknown job or checkpoint is answered with status 200 and a code as well
        var envelope = await SendModelManagementAsync<bool?>(
            request,
            "Failed to export the checkpoint.",
            requiresOutput: true,
            cancellationToken);
        return new DashScopeFineTuneCheckpointExport(envelope.RequestId ?? string.Empty, envelope.Output ?? false);
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneValidationResultList> ListFineTuneJobValidationResultsAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.FineTunes}/{jobId}/validation-results");
        return (await SendAsync<DashScopeFineTuneValidationResultList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFineTuneValidationDetails> GetFineTuneJobValidationDetailsAsync(
        string jobId,
        string checkpoint,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(pageNo, "page_no").Add(pageSize, "page_size").Build();
        var request = BuildRequest(
            HttpMethod.Get,
            $"{ApiLinks.FineTunes}/{jobId}/validation-details/{checkpoint}{queryString}");
        return (await SendAsync<DashScopeFineTuneValidationDetails>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<DashScopeTask<ImageGenerationOutput, MultimodalTokenUsage>> GetImageGenerationTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<ImageGenerationOutput, MultimodalTokenUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<DashScopeTask<BackgroundGenerationOutput, BackgroundGenerationUsage>> GetBackgroundGenerationTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        return GetTaskAsync<BackgroundGenerationOutput, BackgroundGenerationUsage>(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DashScopeTask<TOutput, TUsage>> GetTaskAsync<TOutput, TUsage>(
        string taskId,
        CancellationToken cancellationToken = default)
        where TUsage : class
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.Tasks}{taskId}");
        return (await SendAsync<DashScopeTask<TOutput, TUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeTaskList> ListTasksAsync(
        string? taskId = null,
        DateTime? startTime = null,
        DateTime? endTime = null,
        string? modelName = null,
        DashScopeTaskStatus? status = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new StringBuilder();
        if (string.IsNullOrEmpty(taskId) == false)
        {
            queryString.Append($"task_id={taskId}");
        }

        if (startTime.HasValue)
        {
            queryString.Append(CultureInfo.InvariantCulture, $"&start_time={startTime:yyyyMMddHHmmss}");
        }

        if (endTime.HasValue)
        {
            // the doc format YYYYMMDDhhmmss means a 24-hour clock, e.g. 20230420193058 for 19:30:58
            queryString.Append(CultureInfo.InvariantCulture, $"&end_time={endTime:yyyyMMddHHmmss}");
        }

        if (string.IsNullOrEmpty(modelName) == false)
        {
            queryString.Append($"&model_name={modelName}");
        }

        if (status.HasValue)
        {
            // the wire format is upper case (PENDING / RUNNING / ...) and the filter is case-sensitive
            queryString.Append($"&status={status.Value.ToString().ToUpperInvariant()}");
        }

        if (pageNo.HasValue)
        {
            queryString.Append($"&page_no={pageNo}");
        }

        if (pageSize.HasValue)
        {
            queryString.Append($"&page_size={pageSize}");
        }

        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.Tasks}?{queryString}");
        return (await SendAsync<DashScopeTaskList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeTaskOperationResponse> CancelTaskAsync(
        string taskId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.Tasks}{taskId}/cancel");
        return (await SendAsync<DashScopeTaskOperationResponse>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    [Obsolete("The DashScope tokenizer api retires on 2027-03-01, use the static QWenTokenizer instead.")]
    public async Task<ModelResponse<TokenizationOutput, TokenizationUsage>> TokenizeAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Tokenizer, input);
        return (await SendAsync<ModelResponse<TokenizationOutput, TokenizationUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>> CreateImageGenerationTaskAsync(
        ModelRequest<ImageGenerationInput, IMultimodalParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.ImageGeneration, input, isTask: true);
        return (await SendAsync<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(request, cancellationToken))
            !;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<BackgroundGenerationOutput, BackgroundGenerationUsage>>
        CreateBackgroundGenerationTaskAsync(
            ModelRequest<BackgroundGenerationInput, IBackgroundGenerationParameters> input,
            CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.BackgroundGeneration, input, isTask: true);
        return (await SendAsync<ModelResponse<BackgroundGenerationOutput, BackgroundGenerationUsage>>(
            request,
            cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<SpeechSynthesizerSocketSession> CreateSpeechSynthesizerSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.RentSocketAsync(dataInspection, cancellationToken);
        return new SpeechSynthesizerSocketSession(socket, modelId);
    }

    /// <inheritdoc />
    public async Task<TtsRealtimeSocketSession> CreateTtsRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "realtime", dataInspection, cancellationToken);
        var session = new TtsRealtimeSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SpeechRecognitionSocketSession> CreateSpeechRecognitionSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.RentSocketAsync(dataInspection, cancellationToken);
        return new SpeechRecognitionSocketSession(socket, modelId);
    }

    /// <inheritdoc />
    public async Task<AsrRealtimeSocketSession> CreateAsrRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "realtime", dataInspection, cancellationToken);
        var session = new AsrRealtimeSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AudioChatSocketSession> CreateAudioChatSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "realtime", dataInspection, cancellationToken);
        var session = new AudioChatSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LiveTranslateSocketSession> CreateLiveTranslateSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "realtime", dataInspection, cancellationToken);
        var session = new LiveTranslateSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OmniRealtimeSocketSession> CreateOmniRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "realtime", dataInspection, cancellationToken);
        var session = new OmniRealtimeSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AudioLiveSocketSession> CreateAudioLiveSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, "live", dataInspection, cancellationToken);
        var session = new AudioLiveSocketSession(socket);
        return await StartSessionAsync(session, session.StartAsync, cancellationToken);
    }

    /// <summary>
    /// Starts a session of the realtime api and hands it out. A session that does not start is
    /// disposed: the caller never gets it, its connection would stay behind undisposed.
    /// </summary>
    private static async Task<TSession> StartSessionAsync<TSession>(
        TSession session,
        Func<CancellationToken, Task> start,
        CancellationToken cancellationToken)
        where TSession : IDisposable
    {
        try
        {
            await start(cancellationToken);
            return session;
        }
        catch
        {
            session.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public Task<DashScopeTemporaryUploadPolicy?> GetTemporaryUploadPolicyAsync(
        string modelId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, ApiLinks.Uploads + $"?action=getPolicy&model={modelId}");
        return SendAsync<DashScopeTemporaryUploadPolicy>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DashScopeTemporaryApiKey> CreateTemporaryApiKeyAsync(
        int? expireInSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(expireInSeconds, "expire_in_seconds");
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Tokens + queryString.Build());
        return (await SendAsync<DashScopeTemporaryApiKey>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelImportJob> CreateModelImportJobAsync(
        DashScopeCreateModelImportJobRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.CustomModelImports, input);
        return (await SendAsync<DashScopeModelImportJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelImportJob> GetModelImportJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.CustomModelImports}/{jobId}");
        return (await SendAsync<DashScopeModelImportJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelImportJobList> ListModelImportJobsAsync(
        string? status = null,
        string? modelName = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Add(status)
            .Add(modelName, "model_name")
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.CustomModelImports + queryString);
        return (await SendAsync<DashScopeModelImportJobList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelImportJob> DeleteModelImportJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, $"{ApiLinks.CustomModelImports}/{jobId}");
        return (await SendAsync<DashScopeModelImportJob>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeModelLimitList> ListModelLimitsAsync(
        string? name = null,
        string? model = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(name)
            .Add(model)
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.ModelLimits + queryString);
        var envelope = await SendModelManagementAsync<DashScopeModelQuotaPage>(
            request,
            "Failed to list the model limits.",
            requiresOutput: true,
            cancellationToken);
        return new DashScopeModelLimitList(envelope.RequestId ?? string.Empty, envelope.Output!);
    }

    /// <inheritdoc />
    public async Task<DashScopeModelLimitsUpdateResult> UpdateModelLimitsAsync(
        IReadOnlyList<DashScopeUpdateModelLimit> limits,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.ModelLimits, new UpdateModelLimitsRequest(limits));
        var envelope = await SendModelManagementAsync<object>(
            request,
            "Failed to update the model limits.",
            requiresOutput: false,
            cancellationToken);
        return new DashScopeModelLimitsUpdateResult(envelope.RequestId ?? string.Empty);
    }

    /// <inheritdoc />
    public async Task<DashScopeModelPermissionList> ListModelPermissionsAsync(
        string? name = null,
        string? model = null,
        string? authorizationScope = null,
        string? action = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(name)
            .Add(model)
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Add(authorizationScope, "authorization_scope")
            .Add(action)
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.ModelPermissions + queryString);
        var envelope = await SendModelManagementAsync<DashScopeModelPermissionPage>(
            request,
            "Failed to list the model permissions.",
            requiresOutput: true,
            cancellationToken);
        return new DashScopeModelPermissionList(envelope.RequestId ?? string.Empty, envelope.Output!);
    }

    /// <inheritdoc />
    public async Task<DashScopeModelPermissionsUpdateResult> UpdateModelPermissionsAsync(
        IReadOnlyList<DashScopeUpdateModelPermission>? models = null,
        string? accessAllEntities = null,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Post,
            ApiLinks.ModelPermissions,
            new UpdateModelPermissionsRequest(models, accessAllEntities));
        var envelope = await SendModelManagementAsync<object>(
            request,
            "Failed to update the model permissions.",
            requiresOutput: false,
            cancellationToken);
        return new DashScopeModelPermissionsUpdateResult(envelope.RequestId ?? string.Empty);
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployableModelList> ListDeployableModelsAsync(
        string? modelSource = null,
        string? version = null,
        string? plan = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Add(modelSource, "model_source")
            .Add(version)
            .Add(plan)
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.Deployments + "/models" + queryString);
        return (await SendAsync<DashScopeDeployableModelList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> CreateDeploymentAsync(
        DashScopeCreateDeploymentRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Deployments, input);
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> GetDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, $"{ApiLinks.Deployments}/{deployedModel}");
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeploymentList> ListDeploymentsAsync(
        string? plan = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Add(plan)
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.Deployments + queryString);
        return (await SendAsync<DashScopeDeploymentList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeRoutingModelVersionList> ListRoutingModelVersionsAsync(
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.Deployments + "/model-routing/versions" + queryString);
        return (await SendAsync<DashScopeRoutingModelVersionList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> ScaleDeploymentAsync(
        string deployedModel,
        DashScopeScaleDeploymentRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Put, $"{ApiLinks.Deployments}/{deployedModel}/scale", input);
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> UpdateDeploymentAsync(
        string deployedModel,
        DashScopeUpdateDeploymentRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Put, $"{ApiLinks.Deployments}/{deployedModel}/update", input);
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> UpdateDeploymentConfigAsync(
        string deployedModel,
        DashScopeUpdateDeploymentConfigRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Put, $"{ApiLinks.Deployments}/{deployedModel}/config", input);
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> StopDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.Deployments}/{deployedModel}/stop");
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> StartDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.Deployments}/{deployedModel}/start");
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> DeleteDeploymentAsync(
        string deployedModel,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, $"{ApiLinks.Deployments}/{deployedModel}");
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityOperation> AddCapacityInstanceAsync(
        string deployedModel,
        DashScopeAddCapacityInstanceRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Post,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances",
            input);
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityInstanceList> ListCapacityInstancesAsync(
        string deployedModel,
        bool? includeDeleted = null,
        IReadOnlyList<string>? statuses = null,
        IReadOnlyList<string>? chargeTypes = null,
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        // the status and the charge type filters are comma separated lists
        var queryString = new QueryStringBuilder()
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .Add(includeDeleted, "include_deleted")
            .Add(statuses == null ? null : string.Join(",", statuses), "statuses")
            .Add(chargeTypes == null ? null : string.Join(",", chargeTypes), "charge_types")
            .Build();

        var request = BuildRequest(
            HttpMethod.Get,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances{queryString}");
        return (await SendAsync<DashScopeCapacityInstanceList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityInstance> GetCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Get,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances/{instanceId}");
        return (await SendAsync<DashScopeCapacityInstance>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityOperation> ScaleCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        DashScopeScaleCapacityInstanceRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Put,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances/{instanceId}/scale",
            input);
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityOperation> RenewCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        DashScopeRenewCapacityInstanceRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Put,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances/{instanceId}/renew",
            input);
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityOperation> DeleteCapacityInstanceAsync(
        string deployedModel,
        string instanceId,
        string? reason = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder().Add(reason).Build();
        var request = BuildRequest(
            HttpMethod.Delete,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances/{instanceId}{queryString}");
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityOperation> GetCapacityOperationAsync(
        string deployedModel,
        string operationId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Get,
            $"{ApiLinks.Deployments}/{deployedModel}/capacity-operations/{operationId}");
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> RenewThroughputReservationAsync(
        string deployedModel,
        DashScopeRenewCapacityInstanceRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Put, $"{ApiLinks.Deployments}/{deployedModel}/renew", input);
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeployment> UpdateOverflowStrategyAsync(
        string deployedModel,
        string overflowStrategy,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(
            HttpMethod.Put,
            $"{ApiLinks.Deployments}/{deployedModel}/update-overflowstrategy",
            new UpdateOverflowStrategyRequest(overflowStrategy));
        return (await SendAsync<DashScopeDeployment>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<string> UploadTemporaryFileAsync(
        string modelId,
        Stream fileStream,
        string filename,
        CancellationToken cancellationToken = default)
    {
        var policy = await GetTemporaryUploadPolicyAsync(modelId, cancellationToken);
        if (policy is null)
        {
            throw new DashScopeException(
                "/api/v1/upload",
                200,
                null,
                "GET /api/v1/upload returns empty response, check your connection");
        }

        return await UploadTemporaryFileAsync(fileStream, filename, policy);
    }

    /// <inheritdoc />
    public async Task<string> UploadTemporaryFileAsync(
        Stream fileStream,
        string filename,
        DashScopeTemporaryUploadPolicy policy)
    {
        var key = $"{policy.Data.UploadDir}/{filename}";
        var form = DashScopeMultipartContent.Create();
        form.Add(GetFormDataStringContent(policy.Data.OssAccessKeyId, "OSSAccessKeyId"));
        form.Add(GetFormDataStringContent(policy.Data.Policy, "policy"));
        form.Add(GetFormDataStringContent(policy.Data.Signature, "Signature"));
        form.Add(GetFormDataStringContent(key, "key"));
        form.Add(GetFormDataStringContent(policy.Data.XOssObjectAcl, "x-oss-object-acl"));
        form.Add(GetFormDataStringContent(policy.Data.XOssForbidOverwrite, "x-oss-forbid-overwrite"));
        var file = new StreamContent(fileStream);
        file.Headers.ContentType = null;
        file.Headers.TryAddWithoutValidation(
            "Content-Disposition",
            $"form-data; name=\"file\"; filename=\"{filename}\"");
        file.Headers.TryAddWithoutValidation("Content-Type", "application/octet-stream");
        form.Add(file);
        var content = new ThrottledContent(form, MaximumUploadSpeed);
        // the form goes to the file storage, which authenticates it by its policy fields: the
        // client that posts it carries no api key
        var response = await _fileStorageClient.PostAsync(policy.Data.UploadHost, content);
        if (response.IsSuccessStatusCode)
        {
            return $"oss://{key}";
        }

        throw new DashScopeException(
            policy.Data.UploadHost,
            (int)response.StatusCode,
            null,
            await response.Content.ReadAsStringAsync());
    }

    /// <inheritdoc />
    public async Task<DashScopeFileResponse<DashScopeUploadFileData>> UploadFilesAsync(
        string purpose,
        IEnumerable<DashScopeUploadFileInput> files,
        bool leaveStreamOpen = false)
    {
        var form = DashScopeMultipartContent.Create();
        form.Add(GetFormDataStringContent(purpose, nameof(purpose)));

        List<Stream>? toClose = null;
        foreach (var fileData in files)
        {
            var file = new StreamContent(fileData.FileStream);
            file.Headers.ContentType = null;
            file.Headers.TryAddWithoutValidation(
                "Content-Disposition",
                $"form-data; name=\"file\"; filename=\"{fileData.FileName}\"");
            form.Add(file);
            if (string.IsNullOrWhiteSpace(fileData.Description) == false)
            {
                form.Add(GetFormDataStringContent(fileData.Description, "description"));
            }

            if (!leaveStreamOpen)
            {
                toClose ??= new List<Stream>();
                toClose.Add(fileData.FileStream);
            }
        }

        var content = new ThrottledContent(form, MaximumUploadSpeed);
        var response = await _httpClient.PostAsync(ApiLinks.Files(), content);
        if (toClose?.Count > 0)
        {
            toClose.ForEach(x => x.Dispose());
        }

        return (await response.Content.ReadFromJsonAsync<DashScopeFileResponse<DashScopeUploadFileData>>(
            DashScopeDefaults.SerializationOptions))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFileResponse<DashScopeListFilesData>> ListFilesAsync(
        int pageNo,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder().Add(pageNo, "page_no").Add(pageSize, "page_size");
        var request = BuildRequest(HttpMethod.Get, ApiLinks.Files() + query.Build());
        var response = await SendAsync<DashScopeFileResponse<DashScopeListFilesData>>(request, cancellationToken);
        return response!;
    }

    /// <inheritdoc />
    public Task<DashScopeFileResponse<DashScopeFileDetail>> GetFileAsync(
        DashScopeFileId fileId,
        CancellationToken cancellationToken = default)
    {
        return GetFileAsync(fileId.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DashScopeFileResponse<DashScopeFileDetail>> GetFileAsync(
        string fileId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, ApiLinks.Files(fileId));
        var response = await SendAsync<DashScopeFileResponse<DashScopeFileDetail>>(request, cancellationToken);
        return response!;
    }

    /// <inheritdoc />
    public Task<DashScopeFileResponse> DeleteFileAsync(
        DashScopeFileId fileId,
        CancellationToken cancellationToken = default)
    {
        return DeleteFileAsync(fileId.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DashScopeFileResponse> DeleteFileAsync(
        string fileId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, ApiLinks.Files(fileId));
        var response = await SendAsync<DashScopeFileResponse>(request, cancellationToken);
        return response!;
    }

    /// <inheritdoc />
    public async Task<Stream> DownloadFileAsync(DashScopeFileId id, CancellationToken cancellationToken = default)
    {
        // the content endpoint serves the result files of batch jobs only and refuses every other
        // file with "file purpose must be batch_output", whatever API uploaded it
        try
        {
            return await OpenAiCompatibleGetFileContentAsync(id, cancellationToken);
        }
        catch (DashScopeException e) when (e.Status == 400)
        {
            var detail = await GetFileAsync(id, cancellationToken);
            if (string.IsNullOrWhiteSpace(detail.Data.Url))
            {
                throw new InvalidOperationException($"The detail of the file {id} carries no download link.");
            }

            return await DownloadFromUrlAsync(detail.Data.Url, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task<DashScopeDownloadStream> DownloadFromUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        // the Core targets net6.0 as well, which has no ArgumentException.ThrowIfNullOrWhiteSpace
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("The url of the resource is empty.", nameof(url));
        }

        // only the links of the service are read: an UriBuilder takes about anything for a host otherwise
        if (Uri.TryCreate(url, UriKind.Absolute, out var absolute) == false
            || (absolute.Scheme != Uri.UriSchemeHttp && absolute.Scheme != Uri.UriSchemeHttps))
        {
            throw new UriFormatException($"'{url}' is not an absolute http or https url.");
        }

        // the links of the service are signed for a GET and answer over HTTPS whatever scheme it writes them with
        var builder = new UriBuilder(url);
        if (absolute.Scheme == Uri.UriSchemeHttp)
        {
            builder.Scheme = Uri.UriSchemeHttps;
            if (builder.Port == 80)
            {
                builder.Port = 443;
            }
        }

        var uri = builder.Uri;

        // the url is signed, so the request goes to the client that carries no api key
        HttpResponseMessage response;
        try
        {
            response = await _fileStorageClient.GetAsync(
                uri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
        }
        catch (HttpRequestException e)
        {
            throw new DashScopeException(uri.ToString(), 0, null, e.Message);
        }

        if (response.IsSuccessStatusCode)
        {
            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            // the stream carries the response: disposing it is what releases the response
            return new DashScopeDownloadStream(stream, response.Content.Headers.ContentType?.MediaType);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        response.Dispose();
        throw new DashScopeException(uri.GetLeftPart(UriPartial.Path), (int)response.StatusCode, null, content);
    }

    /// <inheritdoc />
    public async Task<DashScopeModelList> ListModelsAsync(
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
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(name)
            .Add(model)
            .Add(language)
            .Add(pageNo, "page_no")
            .Add(pageSize, "page_size")
            .AddValues("providers", providers)
            .AddValues("inference_providers", inferenceProviders)
            .AddValues("capabilities", capabilities)
            .AddValues("features", features)
            .Add(contextWindow, "context_window")
            .Add(serviceSite, "service_site")
            .AddValues("supports", supports)
            .AddValues("deployment_methods", deploymentMethods)
            .AddValues("deployment_ptu_service_tiers", deploymentPtuServiceTiers)
            .Build();

        var request = BuildRequest(HttpMethod.Get, ApiLinks.Models + queryString);
        var response = await SendAsync<ModelListEnvelope>(request, cancellationToken);
        if (response == null || response.Success == false || response.Output == null)
        {
            // the service rejects an invalid parameter with status 200 and success false,
            // surface it like every other failure to keep the error detail
            var error = new DashScopeError
            {
                Code = response?.Code ?? string.Empty,
                Message = response?.Message ?? string.Empty,
                RequestId = response?.RequestId ?? string.Empty
            };
            throw new DashScopeException(
                request.RequestUri?.ToString(),
                (int)HttpStatusCode.OK,
                error,
                string.IsNullOrEmpty(error.Message) ? "Failed to list the models." : error.Message);
        }

        return new DashScopeModelList(response.RequestId ?? string.Empty, response.Output);
    }

    private static StringContent GetFormDataStringContent(string value, string key)
    {
        var content = new StringContent(value);
        content.Headers.ContentType = null;
        content.Headers.TryAddWithoutValidation("Content-Disposition", $"form-data; name=\"{key}\"");
        return content;
    }

    private static HttpRequestMessage BuildSseRequest<TPayload>(HttpMethod method, string url, TPayload payload)
        where TPayload : class
    {
        return BuildRequest(method, url, payload, true);
    }

    private static HttpRequestMessage BuildRequest(HttpMethod method, string url)
    {
        return BuildRequest(method, url, (string?)null);
    }

    private static HttpRequestMessage BuildRequest<TPayload>(
        HttpMethod method,
        string url,
        TPayload? payload = null,
        bool sse = false,
        bool isTask = false,
        JsonSerializerOptions? serializationOptions = null)
        where TPayload : class
    {
        var message = new HttpRequestMessage(method, url)
        {
            Content = payload != null
                ? JsonContent.Create(payload, options: serializationOptions ?? DashScopeDefaults.SerializationOptions)
                : null
        };

        if (sse)
        {
            message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
            // some model requires this header to enable incremental output.
            message.Headers.Add("X-DashScope-SSE", "enable");
        }

        if (isTask)
        {
            message.Headers.Add("X-DashScope-Async", "enable");
        }

        if (payload is IDashScopeWorkspaceConfig config && string.IsNullOrWhiteSpace(config.WorkspaceId) == false)
        {
            message.Headers.Add("X-DashScope-WorkSpace", config.WorkspaceId);
        }

        if (payload is IDashScopeOssUploadConfig ossConfig && ossConfig.EnableOssResolve())
        {
            message.Headers.Add("X-DashScope-OssResourceResolve", "enable");
        }

        if (payload is IDataInspectionConfig { DataInspection: not null } inspectionConfig)
        {
            // pass the request level decision to the send pipeline, where it takes precedence over client level configuration.
            message.Options.Set(DataInspectionOptions.RequestOptionKey, inspectionConfig.DataInspection);
        }

        return message;
    }

    private void ApplyDataInspection(HttpRequestMessage message)
    {
        const string headerName = "X-DashScope-DataInspection";
        if (message.Options.TryGetValue(DataInspectionOptions.RequestOptionKey, out var requestOptions))
        {
            // request level configuration exists, a null header value means inspection is explicitly disabled.
            if (requestOptions.ToHeaderValue() is { } requestValue)
            {
                message.Headers.Add(headerName, requestValue);
            }
        }
        else if (DataInspection?.ToHeaderValue() is { } clientValue)
        {
            message.Headers.Add(headerName, clientValue);
        }
    }

    private async Task<TResponse?> SendAsync<TResponse>(HttpRequestMessage message, CancellationToken cancellationToken)
        where TResponse : class
    {
        var response = await GetSuccessResponseAsync(
            message,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken);
        return await response.Content.ReadFromJsonAsync<TResponse>(
            DashScopeDefaults.SerializationOptions,
            cancellationToken);
    }

    /// <summary>
    /// Send a model management request (<c>models/limits</c>, <c>models/permissions</c>) and read
    /// its envelope. The service answers a business failure (an invalid parameter, an unknown
    /// model, ...) with status 200 and <c>success</c> false, it is thrown like the gateway
    /// failures to keep the error detail. The fine-tune checkpoint routes answer an unknown job
    /// with status 200 and a <c>code</c> in the same envelope, without the <c>success</c> member.
    /// </summary>
    private async Task<ModelManagementEnvelope<TOutput>> SendModelManagementAsync<TOutput>(
        HttpRequestMessage message,
        string failureMessage,
        bool requiresOutput,
        CancellationToken cancellationToken)
    {
        var envelope = await SendAsync<ModelManagementEnvelope<TOutput>>(message, cancellationToken);
        if (envelope == null || envelope.Success == false || (requiresOutput && envelope.Output == null))
        {
            var error = new DashScopeError
            {
                Code = envelope?.Code ?? string.Empty,
                Message = envelope?.Message ?? string.Empty,
                RequestId = envelope?.RequestId ?? string.Empty
            };
            throw new DashScopeException(
                message.RequestUri?.ToString(),
                (int)HttpStatusCode.OK,
                error,
                string.IsNullOrEmpty(error.Message) ? failureMessage : error.Message);
        }

        return envelope;
    }

    /// <summary>
    /// Read a Server-Sent-Events stream of the OpenAI compatible endpoints: every data line
    /// carries a json payload, the stream terminates at the [DONE] marker and errors take the
    /// OpenAI error shape (mapped by <see cref="SendCompatibleAsync{TResponse}"/>).
    /// </summary>
    private async IAsyncEnumerable<TResponse> StreamCompatibleAsync<TResponse>(
        HttpRequestMessage message,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var response = await GetSuccessResponseAsync<OpenAiErrorResponse>(
            message,
            r => new DashScopeError
            {
                Code = r.Error.Type,
                Message = r.Error.Message,
                RequestId = string.Empty
            },
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        using StreamReader reader = new(await response.Content.ReadAsStreamAsync(cancellationToken), Encoding.UTF8);
        while (await reader.ReadLineAsync() is { } line)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                throw new TaskCanceledException();
            }

            if (line.StartsWith("data:") == false)
            {
                continue;
            }

            var data = line["data:".Length..].Trim();
            if (data == "[DONE]")
            {
                yield break;
            }

            yield return JsonSerializer.Deserialize<TResponse>(data, DashScopeDefaults.SerializationOptions)!;
        }
    }

    private async IAsyncEnumerable<TResponse> StreamAsync<TResponse>(
        HttpRequestMessage message,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var response = await GetSuccessResponseAsync(
            message,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        using StreamReader reader = new(await response.Content.ReadAsStreamAsync(cancellationToken), Encoding.UTF8);
        while (await reader.ReadLineAsync() is { } line)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                throw new TaskCanceledException();
            }

            if (line.StartsWith("data:") == false)
            {
                continue;
            }

            var data = line["data:".Length..];
            if (data.StartsWith("{\"code\":"))
            {
                var error =
                    JsonSerializer.Deserialize<DashScopeError>(data, DashScopeDefaults.SerializationOptions)!;
                throw new DashScopeException(
                    message.RequestUri?.ToString(),
                    (int)response.StatusCode,
                    error,
                    error.Message);
            }

            yield return JsonSerializer.Deserialize<TResponse>(data, DashScopeDefaults.SerializationOptions)!;
        }
    }

    private async Task<HttpResponseMessage> GetSuccessResponseAsync(
        HttpRequestMessage message,
        HttpCompletionOption completeOption = HttpCompletionOption.ResponseContentRead,
        CancellationToken cancellationToken = default)
    {
        return await GetSuccessResponseAsync<DashScopeError>(message, f => f, completeOption, cancellationToken);
    }

    private async Task<HttpResponseMessage> GetSuccessResponseAsync<TError>(
        HttpRequestMessage message,
        Func<TError, DashScopeError> errorMapper,
        HttpCompletionOption completeOption = HttpCompletionOption.ResponseContentRead,
        CancellationToken cancellationToken = default)
    {
        HttpResponseMessage response;
        ApplyDataInspection(message);
        try
        {
            response = await _httpClient.SendAsync(message, completeOption, cancellationToken);
        }
        catch (Exception e)
        {
            throw new DashScopeException(message.RequestUri?.ToString(), 0, null, e.Message);
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        // The content of a streamed response can be read once only, so it is read as a string and
        // the error is parsed from it. A stream that fails before it starts gets the error inside
        // an SSE frame ("data:{...}") although the status code already says it failed.
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var error = ParseError(content) ?? ParseSseError(content);
        throw new DashScopeException(
            message.RequestUri?.ToString(),
            (int)response.StatusCode,
            error,
            error?.Message ?? content);

        DashScopeError? ParseError(string json)
        {
            try
            {
                var body = JsonSerializer.Deserialize<TError>(json, DashScopeDefaults.SerializationOptions);
                return body == null ? null : errorMapper.Invoke(body);
            }
            catch (Exception)
            {
                // the content is not an error of the expected shape
                return null;
            }
        }

        DashScopeError? ParseSseError(string sse)
            => sse.Split('\n')
                .Where(line => line.StartsWith("data:", StringComparison.Ordinal))
                .Select(line => ParseError(line["data:".Length..].Trim()))
                .FirstOrDefault(parsed => parsed != null);
    }
}
