using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Synthesize speech and return <c>{ audioBase64, mimeType, usage }</c>, throws on failure.
    /// The synthesis is received as SSE frames and joined into one audio blob: the non-streaming
    /// answer of the API only carries a download url, which the browser could not fetch
    /// cross-origin, while the stream carries the audio bytes themselves.
    /// </summary>
    [JSExport]
    internal static async Task<string> GetSpeechSynthesisAsync(string requestJson, string operationId)
    {
        var request = Deserialize<SpeechSynthesisRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            using var audio = new MemoryStream();
            SpeechSynthesisUsage? usage = null;
            var frames = Client.GetSpeechSynthesisStreamAsync(
                new ModelRequest<SpeechSynthesisInput>
                {
                    Model = request.Model,
                    Input = new SpeechSynthesisInput
                    {
                        Text = request.Text,
                        Voice = request.Voice,
                        Format = request.Format
                    }
                },
                cancellationToken);
            await foreach (var frame in frames.WithCancellation(cancellationToken))
            {
                // every frame carries a base64 chunk of its own: decode before joining, the padding
                // of a chunk is only valid at the end of a base64 string
                if (frame.Output.Audio?.Data is { Length: > 0 } data)
                {
                    audio.Write(Convert.FromBase64String(data));
                }

                usage = frame.Usage ?? usage;
            }

            return Serialize(new
            {
                audioBase64 = Convert.ToBase64String(audio.ToArray()),
                mimeType = AudioMimeType(request.Format),
                usage = usage is null
                    ? null
                    : new
                    {
                        characters = usage.Characters,
                        inputTokens = usage.InputTokens,
                        outputTokens = usage.OutputTokens,
                        totalTokens = usage.TotalTokens
                    }
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Ask a question about an audio clip and return <c>{ content, usage }</c>, throws on
    /// failure. The qwen-omni speech output stays disabled: the model answers with text only.
    /// </summary>
    [JSExport]
    internal static async Task<string> GetMultimodalGenerationAsync(string requestJson, string operationId)
    {
        var request = Deserialize<AudioUnderstandingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.GetMultimodalGenerationAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = request.Model,
                    Input = new MultimodalInput
                    {
                        Messages = [MultimodalMessage.User([AudioContent(request), MultimodalMessageContent.TextContent(request.Question)])]
                    }
                },
                cancellationToken);
            var usage = response.Usage;
            return Serialize(new
            {
                content = response.Output.Choices is { Count: > 0 } choices
                    ? choices[0].Message.Content.FirstOrDefault()?.Text
                    : null,
                usage = usage is null
                    ? null
                    : new
                    {
                        inputTokens = usage.InputTokens,
                        outputTokens = usage.OutputTokens,
                        totalTokens = usage.TotalTokens,
                        audioTokens = usage.AudioTokens
                    }
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static MultimodalMessageContent AudioContent(AudioUnderstandingRequestDto request)
    {
        if (request.AudioBase64 is { Length: > 0 } base64)
        {
            return MultimodalMessageContent.AudioContent(
                Convert.FromBase64String(base64),
                AudioMimeType(request.AudioFormat));
        }

        return MultimodalMessageContent.AudioContent(
            request.AudioUrl ?? throw new ArgumentException("An audio url or an audio base64 is required.", nameof(request)));
    }

    private static string AudioMimeType(string? format) => format?.Trim().ToLowerInvariant() switch
    {
        "wav" or "audio/wav" or "audio/x-wav" => "audio/wav",
        "opus" or "audio/opus" or "audio/ogg" => "audio/ogg",
        "pcm" or "audio/pcm" => "audio/pcm",
        "m4a" or "audio/m4a" => "audio/mp4",
        _ => "audio/mpeg" // mp3 is the default format of the synthesis api
    };
}
