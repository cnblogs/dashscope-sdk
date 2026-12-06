using System.Text;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.Text;

public class DocumentChatSample : TextSample
{
    /// <inheritdoc />
    public override string Description => "Ask qwen-doc-turbo about an uploaded file (file id in a system message)";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // qwen-doc-turbo reads one hosted file per request (qwen-long, which retired from this
        // sample, took several); the file is uploaded with the file-extract purpose by default.
        Console.WriteLine("Uploading file...");
        var file = await client.OpenAiCompatibleUploadFileAsync(File.OpenRead("1024-1.txt"), "file-1.txt");
        Console.WriteLine($"Uploaded, file id: {file.Id.ToUrl()}");
        await EnsureFileProcessedAsync(client, file);

        var messages = new List<TextChatMessage>
        {
            TextChatMessage.System("You are a helpful assistant"),
            TextChatMessage.File(file.Id),
            TextChatMessage.User("这篇文章讲了什么？")
        };

        messages.ForEach(m => Console.WriteLine($"{m.Role} > {m.Content}"));
        var completion = client.GetTextCompletionStreamAsync(
            new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
            {
                Model = "qwen-doc-turbo",
                Input = new TextGenerationInput() { Messages = messages },
                Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
            });
        var reply = new StringBuilder();
        TextGenerationTokenUsage? usage = null;
        await foreach (var chunk in completion)
        {
            var choice = chunk.Output.Choices![0];
            Console.Write(choice.Message.Content);
            reply.Append(choice.Message.Content);
            usage = chunk.Usage;
        }

        Console.WriteLine();
        if (usage != null)
        {
            Console.WriteLine(
                $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
        }

        // Deleting the file
        Console.Write("Deleting the file...");
        var result = await client.OpenAiCompatibleDeleteFileAsync(file.Id);
        Console.WriteLine(result.Deleted ? "Success" : "Failed");
    }

    private static async Task EnsureFileProcessedAsync(
        IDashScopeClient client,
        DashScopeFile file,
        int timeoutInSeconds = 5)
    {
        if (file.Status == "processed")
        {
            return;
        }

        var timeout = Task.Delay(TimeSpan.FromSeconds(timeoutInSeconds));
        while (timeout.IsCompleted == false)
        {
            var realtime = await client.OpenAiCompatibleGetFileAsync(file.Id);
            if (realtime.Status == "processed")
            {
                return;
            }

            await Task.Delay(1000);
        }

        throw new InvalidOperationException($"File not processed within timeout, fileId: {file.Id}");
    }
}
