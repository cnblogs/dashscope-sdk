using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class PdfUnderstandingExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Ask about a PDF passed inline (bytes and url) with Microsoft.Extensions.AI";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // Only the models of the multimodal API read a PDF (qwen4-max, qwen3.8-max, qwen3.8-flash,
        // qwen3.8-27b, kimi-k3.1-pro), and only from a user message. Every page is parsed and billed.
        var chatClient = client.AsChatClient("qwen3.8-flash");

        // the bytes travel as a base64 data uri (a third larger than the file) with the name of the content
        var report = await DataContent.LoadFromAsync("report.pdf");
        var response = await chatClient.GetResponseAsync(
            new ChatMessage(
                ChatRole.User,
                [report, new TextContent("What is the release codename written in the document? Reply with the codename only.")]));
        Console.WriteLine($"Assistant > {response.Text}");
        Console.WriteLine($"Parsed pages: {response.Usage!.AdditionalCounts!.GetValueOrDefault("Plugins.PdfPageParser.Count")}");

        // a public url travels as it is, a large pdf (more than the request body allows) goes this way
        var paper = new UriContent(
            new Uri("https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260616/qmycjl/1506.02640v5.pdf"),
            "application/pdf");
        var stream = chatClient.GetStreamingResponseAsync(
            new ChatMessage(ChatRole.User, [paper, new TextContent("What is the title of this paper? One short sentence.")]));
        Console.Write("Assistant > ");
        await foreach (var update in stream)
        {
            Console.Write(update.Text);
        }
    }
}

/*
Assistant > PINEAPPLE-42
Parsed pages: 1
Assistant > The title of this paper is "You Only Look Once: Unified, Real-Time Object Detection."
 */
