using System.Net.Http.Json;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

public partial class DashScopeClientCore
{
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
            new
            {
                encryptedTravelId,
                failCode,
                userAgent
            });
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
        if (output is not { Code: 0 })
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
}
