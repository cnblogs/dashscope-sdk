using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Models;

namespace Cnblogs.DashScope.WebSample;

// Tokenization (POST /api/v1/tokenizer). Only reachable from the workspace domain from a browser:
// the shared domain answers the CORS preflight of the route with 403.
internal static partial class Bridge
{
    /// <summary>
    /// Tokenize a text, returns <c>{ requestId, inputTokens, tokenIds: [int], tokens: [string] }</c>,
    /// throws on failure.
    /// </summary>
    /// <param name="requestJson"><c>{ model, text }</c>, e.g. model <c>qwen-plus</c>.</param>
    /// <param name="operationId">Cancellation handle of the call.</param>
    [JSExport]
    internal static async Task<string> TokenizeTextAsync(string requestJson, string operationId)
    {
        var request = Deserialize<TokenizationRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            // the tokenizer api retires on 2027-03-01, the page keeps demonstrating it until then
            // (QWenTokenizer is the local replacement)
#pragma warning disable CS0618
            var response = await Client.TokenizeAsync(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = request.Model,
                    Input = new TextGenerationInput
                    {
                        Messages = [new TextChatMessage("user", request.Text)]
                    }
                },
                cancellationToken);
#pragma warning restore CS0618
            return Serialize(new
            {
                requestId = response.RequestId,
                inputTokens = response.Usage?.InputTokens,
                tokenIds = response.Output.TokenIds,
                tokens = response.Output.Tokens
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }
}
