using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Core implementations for <see cref="IDashScopeClient"/>, should only been created by DI container.
/// </summary>
public class DashScopeClientCore : IDashScopeClient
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
    /// its own: it reads the download links of the file details (see <see cref="DownloadFileAsync"/>)
    /// and posts the temporary uploads. It must carry no api key: the storage authenticates a
    /// request by its signed link or by its policy fields, not by the key of DashScope.</param>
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
    public int MaximumUploadSpeed { get; set; } = -1;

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
    public async Task<ModelResponse<SpeechTranscriptionOutput, SpeechTranscriptionUsage>> CreateSpeechTranscriptionTaskAsync(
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
    public async Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>> CreateImage2ImageSynthesisTaskAsync(
        ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2ImageSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>> GetImage2ImageSynthesisAsync(
        ModelRequest<Image2ImageSynthesisInput> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2ImageSynthesis, input);
        return (await SendAsync<ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage>>(request, cancellationToken))!;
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
    public async Task<ModelResponse<Image2VideoSynthesisOutput, VideoSynthesisUsage>> CreateImage2VideoSynthesisTaskAsync(
        ModelRequest<Image2VideoSynthesisInput, IImage2VideoSynthesisParameters> input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.Image2VideoSynthesis, input, isTask: true);
        return (await SendAsync<ModelResponse<Image2VideoSynthesisOutput, VideoSynthesisUsage>>(request, cancellationToken))!;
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
        ModelCompressionJobsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.Status, "status")
                .Add(query.Model, "model")
                .Add(query.TemplateId, "template_id")
                .Add(query.QuantSpec, "quant_spec")
                .Add(query.QuantMethod, "quant_method")
                .Add(query.StartTime, "start_time")
                .Add(query.EndTime, "end_time")
                .Add(query.JobName, "job_name")
                .Add(query.JobId, "job_id")
                .Add(query.SearchKey, "search_key")
                .Add(query.SelectKey, "select_key")
                .Add(query.SortBy, "sort_by")
                .Add(query.SortOrder, "sort_order")
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Build();
        }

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
        FineTuneJobsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.Model, "model")
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Build();
        }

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
            queryString.Append($"&start_time={startTime:yyyyMMddHHmmss}");
        }

        if (endTime.HasValue)
        {
            // the doc format YYYYMMDDhhmmss means a 24-hour clock, e.g. 20230420193058 for 19:30:58
            queryString.Append($"&end_time={endTime:yyyyMMddHHmmss}");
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
        return (await SendAsync<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(request, cancellationToken))!;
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
    public async Task<DashScopeBatch> OpenAiCompatibleCreateBatchAsync(
        DashScopeCreateBatchRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.BatchesCompatible, input);
        return (await SendCompatibleAsync<DashScopeBatch>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeBatch> OpenAiCompatibleGetBatchAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, ApiLinks.BatchesCompatible + $"/{id}");
        return (await SendCompatibleAsync<DashScopeBatch>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeBatchList> OpenAiCompatibleListBatchesAsync(
        string? after = null,
        int? limit = null,
        string? dsName = null,
        string? inputFileIds = null,
        string? status = null,
        string? createAfter = null,
        string? createBefore = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(after)
            .Add(limit)
            .Add(status)
            .Add(dsName, "ds_name")
            .Add(createAfter, "create_after")
            .Add(createBefore, "create_before")
            .Add(inputFileIds, "input_file_ids");
        var request = BuildRequest(HttpMethod.Get, ApiLinks.BatchesCompatible + queryString.Build());
        return (await SendCompatibleAsync<DashScopeBatchList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<OpenAiCompatibleChatCompletion> OpenAiCompatibleGetChatCompletionAsync(
        OpenAiCompatibleChatRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildCompatibleChatRequest(input, stream: false);
        return (await SendCompatibleAsync<OpenAiCompatibleChatCompletion>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public IAsyncEnumerable<OpenAiCompatibleChatChunk> OpenAiCompatibleGetChatCompletionStreamAsync(
        OpenAiCompatibleChatRequest input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildCompatibleChatRequest(input, stream: true);
        return StreamCompatibleAsync<OpenAiCompatibleChatChunk>(request, cancellationToken);
    }

    /// <summary>
    /// Build the request against the OpenAI compatible chat completions endpoint. The stream
    /// flag lives in the body for this endpoint, so it is written onto the serialized payload
    /// instead of the request type.
    /// </summary>
    private static HttpRequestMessage BuildCompatibleChatRequest(OpenAiCompatibleChatRequest input, bool stream)
    {
        var payload = JsonSerializer.SerializeToNode(input, DashScopeDefaults.SerializationOptions)!;
        payload["stream"] = stream;
        if (stream == false)
        {
            // the service rejects a non-streaming request that carries stream_options
            ((IDictionary<string, JsonNode?>)payload).Remove("stream_options");
        }

        var message = new HttpRequestMessage(HttpMethod.Post, ApiLinks.ChatCompletionsCompatible)
        {
            Content = JsonContent.Create(payload, options: DashScopeDefaults.SerializationOptions)
        };
        if (stream)
        {
            // the OpenAI compatible endpoint switches on the body stream flag, the standard
            // Accept header is all it takes (no X-DashScope-SSE)
            message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
        }

        return message;
    }

    /// <inheritdoc />
    public async Task<SystemOneDecision> OpenAiCompatibleGetSystemOneDecisionAsync(
        SystemOneDecisionInput input,
        CancellationToken cancellationToken = default)
    {
        // the path is under /compatible-mode, but the errors of this endpoint take the DashScope
        // shape (code / message / request_id) instead of the OpenAI one, so it goes the standard
        // send pipeline to keep the error detail
        var request = BuildRequest(HttpMethod.Post, ApiLinks.SystemOneCompatible, input);
        return (await SendAsync<SystemOneDecision>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeBatch> OpenAiCompatibleCancelBatchAsync(
        string batchId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Post, ApiLinks.BatchesCompatible + $"/{batchId}/cancel");
        return (await SendCompatibleAsync<DashScopeBatch>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFile> OpenAiCompatibleUploadFileAsync(
        Stream file,
        string filename,
        string purpose = "file-extract",
        CancellationToken cancellationToken = default)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StreamContent(file), "file", filename);
        form.Add(new StringContent(purpose), nameof(purpose));
        var content = new ThrottledContent(form, MaximumUploadSpeed);
        var request = new HttpRequestMessage(HttpMethod.Post, ApiLinks.FilesCompatible) { Content = content };
        return (await SendCompatibleAsync<DashScopeFile>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeFile> OpenAiCompatibleGetFileAsync(
        DashScopeFileId id,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, ApiLinks.FilesCompatible + $"/{id}");
        return (await SendCompatibleAsync<DashScopeFile>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public Task<Stream> OpenAiCompatibleGetFileContentAsync(
        DashScopeFileId id,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Get, ApiLinks.FilesCompatible + $"/{id}/content");
        return SendCompatibleStreamAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DashScopeOpenAiCompatibleFileList> OpenAiCompatibleListFilesAsync(
        string? after = null,
        int? limit = null,
        string? createAfter = null,
        string? createBefore = null,
        string? purpose = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = new QueryStringBuilder()
            .Add(after)
            .Add(limit)
            .Add(createAfter, "create_after")
            .Add(createBefore, "create_before")
            .Add(purpose);
        var request = BuildRequest(HttpMethod.Get, ApiLinks.FilesCompatible + queryString.Build());
        return (await SendCompatibleAsync<DashScopeOpenAiCompatibleFileList>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeDeleteFileResult> OpenAiCompatibleDeleteFileAsync(
        DashScopeFileId id,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(HttpMethod.Delete, ApiLinks.FilesCompatible + $"/{id}");
        return (await SendCompatibleAsync<DashScopeDeleteFileResult>(request, cancellationToken))!;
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
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, dataInspection, cancellationToken);
        var session = new TtsRealtimeSocketSession(socket);
        await session.StartAsync(cancellationToken);
        return session;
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
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, dataInspection, cancellationToken);
        var session = new AsrRealtimeSocketSession(socket);
        await session.StartAsync(cancellationToken);
        return session;
    }

    /// <inheritdoc />
    public async Task<AudioChatSocketSession> CreateAudioChatSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, dataInspection, cancellationToken);
        var session = new AudioChatSocketSession(socket);
        await session.StartAsync(cancellationToken);
        return session;
    }

    /// <inheritdoc />
    public async Task<LiveTranslateSocketSession> CreateLiveTranslateSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, dataInspection, cancellationToken);
        var session = new LiveTranslateSocketSession(socket);
        await session.StartAsync(cancellationToken);
        return session;
    }

    /// <inheritdoc />
    public async Task<OmniRealtimeSocketSession> CreateOmniRealtimeSocketSessionAsync(
        string modelId,
        DataInspectionOptions? dataInspection = null,
        CancellationToken cancellationToken = default)
    {
        var socket = await _socketPool.CreateRealtimeSocketAsync(modelId, dataInspection, cancellationToken);
        var session = new OmniRealtimeSocketSession(socket);
        await session.StartAsync(cancellationToken);
        return session;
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
        ModelImportJobsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Add(query.Status, "status")
                .Add(query.ModelName, "model_name")
                .Build();
        }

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
        ModelLimitsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.Name, "name")
                .Add(query.Model, "model")
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Build();
        }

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
        ModelPermissionsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.Name, "name")
                .Add(query.Model, "model")
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Add(query.AuthorizationScope, "authorization_scope")
                .Add(query.Action, "action")
                .Build();
        }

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
        DeployableModelsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Add(query.ModelSource, "model_source")
                .Add(query.Version, "version")
                .Add(query.Plan, "plan")
                .Build();
        }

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
        DeploymentsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Add(query.Plan, "plan")
                .Build();
        }

        var request = BuildRequest(HttpMethod.Get, ApiLinks.Deployments + queryString);
        return (await SendAsync<DashScopeDeploymentList>(request, cancellationToken))!;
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
        var request = BuildRequest(HttpMethod.Post, $"{ApiLinks.Deployments}/{deployedModel}/capacity-instances", input);
        return (await SendAsync<DashScopeCapacityOperation>(request, cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task<DashScopeCapacityInstanceList> ListCapacityInstancesAsync(
        string deployedModel,
        CapacityInstancesQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            // the status and the charge type filters are comma separated lists
            queryString = new QueryStringBuilder()
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .Add(query.IncludeDeleted, "include_deleted")
                .Add(query.Statuses == null ? null : string.Join(",", query.Statuses), "statuses")
                .Add(query.ChargeTypes == null ? null : string.Join(",", query.ChargeTypes), "charge_types")
                .Build();
        }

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
    public async Task<HappyOysterResponse<HappyOysterWorldBuildStatus>> HappyOysterCreateWorldAsync(
        HappyOysterMode mode,
        HappyOysterCreateWorldInput input,
        CancellationToken cancellationToken = default)
    {
        var request = BuildHappyOysterRequest(HttpMethod.Post, mode, "worlds", input);
        return await SendHappyOysterAsync<HappyOysterWorldBuildStatus>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterWorldBuildStatus>> HappyOysterGetWorldBuildStatusAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder().Add(encryptedWorldId).Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"worlds/build-status{query}"));
        return await SendHappyOysterAsync<HappyOysterWorldBuildStatus>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterTravelCredential>> HappyOysterGetTravelCredentialAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildHappyOysterRequest(
            HttpMethod.Post,
            mode,
            "worlds/get-travel-credential",
            new { encryptedWorldId });
        return await SendHappyOysterAsync<HappyOysterTravelCredential>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterWorldDetail>> HappyOysterGetWorldDetailAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder().Add(encryptedWorldId).Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"worlds/detail{query}"));
        return await SendHappyOysterAsync<HappyOysterWorldDetail>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterWorldList>> HappyOysterListWorldsAsync(
        HappyOysterMode mode,
        int? page = null,
        int? pageSize = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder().Add(page).Add(pageSize).Add(status).Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"worlds{query}"));
        return await SendHappyOysterAsync<HappyOysterWorldList>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterWorldDeletion>> HappyOysterDeleteWorldAsync(
        HappyOysterMode mode,
        string encryptedWorldId,
        CancellationToken cancellationToken = default)
    {
        var request = BuildHappyOysterRequest(HttpMethod.Post, mode, "worlds/delete", new { encryptedWorldId });
        return await SendHappyOysterAsync<HappyOysterWorldDeletion>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterTravelStatus>> HappyOysterGetTravelStatusAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        string? clientStreamStatus = null,
        long? clientStreamStatusTimeMs = null,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder()
            .Add(encryptedTravelId)
            .Add(clientStreamStatus)
            .Add(clientStreamStatusTimeMs)
            .Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"travels/status{query}"));
        return await SendHappyOysterAsync<HappyOysterTravelStatus>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterTravelEndResult>> HappyOysterEndTravelAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        string? failCode = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        var request = BuildHappyOysterRequest(
            HttpMethod.Post,
            mode,
            "travels/end",
            new { encryptedTravelId, failCode, userAgent });
        return await SendHappyOysterAsync<HappyOysterTravelEndResult>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterTravelList>> HappyOysterListTravelsAsync(
        HappyOysterMode mode,
        int? page = null,
        int? pageSize = null,
        string? status = null,
        string? encryptedWorldId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder()
            .Add(page)
            .Add(pageSize)
            .Add(status)
            .Add(encryptedWorldId)
            .Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"travels{query}"));
        return await SendHappyOysterAsync<HappyOysterTravelList>(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HappyOysterResponse<HappyOysterTravelArtifacts>> HappyOysterGetTravelArtifactsAsync(
        HappyOysterMode mode,
        string encryptedTravelId,
        CancellationToken cancellationToken = default)
    {
        var query = new QueryStringBuilder().Add(encryptedTravelId).Build();
        var request = BuildRequest(HttpMethod.Get, ApiLinks.HappyOyster(mode, $"travels/artifacts{query}"));
        return await SendHappyOysterAsync<HappyOysterTravelArtifacts>(request, cancellationToken);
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
            return await DownloadFromLinkAsync(id, detail.Data.Url, cancellationToken);
        }
    }

    /// <summary>
    /// Reads a stored file from the download link of its detail. The link is signed for a GET and
    /// answers over HTTPS whatever scheme the service writes it with; it belongs to the file
    /// storage, so it is requested by the file storage client, which carries no api key.
    /// </summary>
    private async Task<Stream> DownloadFromLinkAsync(
        DashScopeFileId id,
        string link,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(link))
        {
            throw new InvalidOperationException($"The detail of the file {id} carries no download link.");
        }

        var uri = new UriBuilder(link) { Scheme = "https", Port = 443 }.Uri;
        HttpResponseMessage response;
        try
        {
            response = await _fileStorageClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (HttpRequestException e)
        {
            throw new DashScopeException(uri.ToString(), 0, null, e.Message);
        }

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStreamAsync(cancellationToken);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        response.Dispose();
        throw new DashScopeException(uri.GetLeftPart(UriPartial.Path), (int)response.StatusCode, null, content);
    }

    /// <inheritdoc />
    public async Task<DashScopeModelList> ListModelsAsync(
        ModelListQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        string? queryString;
        if (query == null)
        {
            queryString = string.Empty;
        }
        else
        {
            queryString = new QueryStringBuilder()
                .Add(query.Name, "name")
                .Add(query.Model, "model")
                .Add(query.Language, "language")
                .Add(query.PageNo, "page_no")
                .Add(query.PageSize, "page_size")
                .AddValues("providers", query.Providers)
                .AddValues("inference_providers", query.InferenceProviders)
                .AddValues("capabilities", query.Capabilities)
                .AddValues("features", query.Features)
                .Add(query.ContextWindow, "context_window")
                .Add(query.ServiceSite, "service_site")
                .AddValues("supports", query.Supports)
                .AddValues("deployment_methods", query.DeploymentMethods)
                .AddValues("deployment_ptu_service_tiers", query.DeploymentPtuServiceTiers)
                .Build();
        }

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

        if (payload is IDataInspectionConfig inspectionConfig && inspectionConfig.DataInspection is not null)
        {
            // pass the request level decision to the send pipeline, where it takes precedence over client level configuration.
            message.Options.Set(DataInspectionOptions.RequestOptionKey, inspectionConfig.DataInspection);
        }

        return message;
    }

    private static HttpRequestMessage BuildHappyOysterRequest<TPayload>(
        HttpMethod method,
        HappyOysterMode mode,
        string resource,
        TPayload payload)
        where TPayload : class
        => BuildRequest(
            method,
            ApiLinks.HappyOyster(mode, resource),
            payload,
            serializationOptions: DashScopeDefaults.HappyOysterSerializationOptions);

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

    private async Task<Stream> SendCompatibleStreamAsync(
        HttpRequestMessage message,
        CancellationToken cancellationToken)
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

        return await response.Content.ReadAsStreamAsync(cancellationToken);
    }

    private async Task<TResponse?> SendCompatibleAsync<TResponse>(
        HttpRequestMessage message,
        CancellationToken cancellationToken)
        where TResponse : class
    {
        var response = await GetSuccessResponseAsync<OpenAiErrorResponse>(
            message,
            r => new DashScopeError
            {
                Code = r.Error.Type,
                Message = r.Error.Message,
                RequestId = string.Empty
            },
            HttpCompletionOption.ResponseContentRead,
            cancellationToken);
        return await response.Content.ReadFromJsonAsync<TResponse>(
            DashScopeDefaults.SerializationOptions,
            cancellationToken);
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
    /// Send a HappyOyster Open API request and unwrap its envelope. The service answers business
    /// failures (an invalid parameter, an unknown world, ...) with status 200 and a non-zero
    /// business code; they are thrown like the gateway failures, with the business code as the
    /// error code.
    /// </summary>
    private async Task<HappyOysterResponse<TData>> SendHappyOysterAsync<TData>(
        HttpRequestMessage message,
        CancellationToken cancellationToken)
        where TData : class
    {
        var response = await GetSuccessResponseAsync(
            message,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken);
        var envelope = await response.Content.ReadFromJsonAsync<HappyOysterEnvelope<TData>>(
            DashScopeDefaults.HappyOysterSerializationOptions,
            cancellationToken);
        var output = envelope?.Output;
        if (output == null || output.Code != 0)
        {
            var error = new DashScopeError
            {
                Code = output?.Code.ToString() ?? string.Empty,
                Message = output?.Message ?? string.Empty,
                RequestId = envelope?.RequestId ?? string.Empty
            };
            throw new DashScopeException(
                message.RequestUri?.ToString(),
                (int)response.StatusCode,
                error,
                string.IsNullOrEmpty(error.Message) ? "Failed to call the HappyOyster Open API." : error.Message);
        }

        return new HappyOysterResponse<TData>(envelope!.RequestId ?? string.Empty, output.Data!);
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
