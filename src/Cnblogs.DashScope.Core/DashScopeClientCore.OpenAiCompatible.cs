using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

public partial class DashScopeClientCore
{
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
}
