using System.Net;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public record RequestSnapshot(string Name)
{
    public string? Boundary { get; set; }

    protected string GetSnapshotCaseName(bool sse) => $"{Name}-{(sse ? "sse" : "nosse")}";

    public string GetRequestJson(bool sse)
    {
        return GetRequestBody(sse, "json");
    }

    public List<HttpContent> GetRequestForm(bool sse)
    {
        var body = GetRequestBody(sse);
        if (body.Contains("\r\n") == false)
        {
            // update CRLF
            body = body.Replace("\n", "\r\n");
        }

        var blocks = body
            .Split($"--{Boundary}", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .SkipLast(1)
            .Select(HttpContent (x) =>
            {
                var lines = x.Split("\r\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var data = new StringBuilder();
                var headers = new Dictionary<string, string>();
                foreach (var line in lines)
                {
                    var colonIndex = line.IndexOf(':');
                    if (colonIndex < 0)
                    {
                        data.Append(line);
                    }
                    else
                    {
                        headers.Add(line[..colonIndex].Trim(), line[(colonIndex + 1)..].Trim());
                    }
                }

                var content = new StringContent(data.ToString());
                foreach (var keyValuePair in headers)
                {
                    content.Headers.TryAddWithoutValidation(keyValuePair.Key, keyValuePair.Value);
                }

                return content;
            })
            .ToList();
        return blocks;
    }

    public string GetRequestBody(bool sse, string ext = "txt")
    {
        return File.ReadAllText(Path.Combine("RawHttpData", $"{GetSnapshotCaseName(sse)}.request.body.{ext}"));
    }

    public HttpMethod GetRequestMethod(bool sse)
    {
        var firstLine =
            File.ReadAllLines(Path.Combine("RawHttpData", $"{GetSnapshotCaseName(sse)}.request.header.txt"))[0];
        return new HttpMethod(firstLine.Split(' ')[0]);
    }

    public string GetRequestPathAndQuery(bool sse)
    {
        var firstLine =
            File.ReadAllLines(Path.Combine("RawHttpData", $"{GetSnapshotCaseName(sse)}.request.header.txt"))[0];
        var url = firstLine.Split(' ')[1];
        if (url.StartsWith('/'))
        {
            return url;
        }

        // the request line of a workspace domain case keeps the {WorkspaceId} placeholder,
        // which is not a valid host name
        return new Uri(url.Replace("{WorkspaceId}", "workspace")).PathAndQuery;
    }
}

public record RequestSnapshot<TResponse>(string Name, TResponse ResponseModel) : RequestSnapshot(Name)
{
    public async Task<HttpResponseMessage> ToResponseMessageAsync(bool sse)
    {
        var responseHeader =
            await File.ReadAllLinesAsync(
                Path.Combine("RawHttpData", $"{GetSnapshotCaseName(sse)}.response.header.txt"));
        var statusCode = int.Parse(responseHeader[0].Split(' ')[1]);
        var message = new HttpResponseMessage
        {
            StatusCode = (HttpStatusCode)statusCode,
            Content = new StringContent(
                await File.ReadAllTextAsync(
                    Path.Combine("RawHttpData", $"{GetSnapshotCaseName(sse)}.response.body.txt")),
                Encoding.UTF8,
                sse ? "text/event-stream" : "application/json")
        };

        return message;
    }

    /// <summary>
    /// The frames of the streaming capture of the case, read the way the SDK reads a stream: the
    /// <c>data</c> lines of the response body as <typeparamref name="TResponse" />. Lets the mapping
    /// tests of <c>Cnblogs.DashScope.AI</c> answer with the real frames of a case.
    /// </summary>
    public async Task<List<TResponse>> ReadStreamFramesAsync()
    {
        var frames = new List<TResponse>();
        var lines = await File.ReadAllLinesAsync(
            Path.Combine("RawHttpData", $"{GetSnapshotCaseName(true)}.response.body.txt"));
        foreach (var line in lines)
        {
            if (line.StartsWith("data:") == false)
            {
                continue;
            }

            frames.Add(
                JsonSerializer.Deserialize<TResponse>(line["data:".Length..], DashScopeDefaults.SerializationOptions)!);
        }

        return frames;
    }
}

public record RequestSnapshot<TRequest, TResponse>(
    string Name,
    TRequest RequestModel,
    TResponse ResponseModel)
    : RequestSnapshot<TResponse>(Name, ResponseModel);
