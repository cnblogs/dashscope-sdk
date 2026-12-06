using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    // The sample only drives the adventure mode, which is served from every region.
    private const HappyOysterMode Mode = HappyOysterMode.Adventure;

    /// <summary>Start building an adventure world, returns <c>{ encryptedWorldId, status }</c>.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterCreateWorldAsync(
        string requestJson,
        string operationId)
    {
        var request = Deserialize<HappyOysterCreateWorldRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterCreateWorldAsync(
                Mode,
                new HappyOysterCreateWorldInput
                {
                    Async = true,
                    Perspective = "third_person",
                    Prompt = request.Prompt,
                    FirstFrameImage = new HappyOysterImage { Url = request.FirstFrameUrl }
                },
                cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                encryptedWorldId = response.Data.EncryptedWorldId,
                status = response.Data.Status,
                name = response.Data.Name
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>Poll the build status: <c>{ status, name, firstFrame? }</c>.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterGetWorldBuildStatusAsync(
        string encryptedWorldId,
        string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterGetWorldBuildStatusAsync(
                Mode,
                encryptedWorldId,
                cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                status = response.Data.Status,
                name = response.Data.Name,
                firstFrame = response.Data.FirstFrame
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>List the worlds of the account, most recent first.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterListWorldsAsync(string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterListWorldsAsync(
                Mode,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                items = response.Data.Items,
                pagination = response.Data.Pagination
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>Get the full world detail, including the scene and role images.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterGetWorldDetailAsync(
        string encryptedWorldId,
        string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterGetWorldDetailAsync(
                Mode,
                encryptedWorldId,
                cancellationToken);
            return Serialize(new { requestId = response.RequestId, world = response.Data });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>Delete a world.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterDeleteWorldAsync(
        string encryptedWorldId,
        string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterDeleteWorldAsync(
                Mode,
                encryptedWorldId,
                cancellationToken);
            return Serialize(new { requestId = response.RequestId, data = response.Data });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>Exchange the world for a travel ticket: <c>{ ticket, expiresIn }</c>.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterGetTravelCredentialAsync(
        string encryptedWorldId,
        string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterGetTravelCredentialAsync(
                Mode,
                encryptedWorldId,
                cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                ticket = response.Data.Ticket,
                expiresIn = response.Data.ExpiresIn
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>List the travels of the account.</summary>
    [JSExport]
    internal static async Task<string> HappyOysterListTravelsAsync(string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterListTravelsAsync(
                Mode,
                page: 1,
                pageSize: 10,
                cancellationToken: cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                items = response.Data.Items,
                pagination = response.Data.Pagination
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Fetch the artifacts of a travel: <c>{ composeStatus, videos: [{ url, status, durationSec }] }</c>.
    /// </summary>
    [JSExport]
    internal static async Task<string> HappyOysterGetTravelArtifactsAsync(
        string encryptedTravelId,
        string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.HappyOysterGetTravelArtifactsAsync(
                Mode,
                encryptedTravelId,
                cancellationToken);
            return Serialize(new
            {
                requestId = response.RequestId,
                composeStatus = response.Data.ComposeStatus,
                videos = new[]
                {
                    response.Data.Video.Original,
                    response.Data.Video.WithWatermark,
                    response.Data.Video.WithInstruction,
                    response.Data.Video.WithInstructionAndWatermark
                }.Where(video => video.Url is not null)
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }
}
