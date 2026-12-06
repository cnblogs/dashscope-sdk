// The hosted file client of Microsoft.Extensions.AI is experimental (MEAI001).
#pragma warning disable MEAI001

using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class HostedFileExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Upload a document with the hosted file client and ask the model about it";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        var fileClient = client.AsHostedFileClient();
        var file = new FileInfo("1024-1.txt");
        var hostedFile = await fileClient.UploadAsync(file.OpenRead(), "text/plain", file.Name);
        Console.WriteLine($"Uploaded {hostedFile.Name} ({hostedFile.SizeInBytes} bytes, purpose: {hostedFile.Purpose}) as {hostedFile.FileId}");

        // Only qwen-long (retires on 2027-03-01) and qwen-doc-turbo read a hosted file, qwen-doc-turbo
        // takes one file per request. The chat client sends the file ids
        // as a system message right before the message that carries them. A leading system message
        // keeps the model from taking the file for its instructions.
        var chatClient = client.AsChatClient("qwen-doc-turbo");
        var response = await chatClient.GetResponseAsync(
            new ChatMessage(ChatRole.User, [new HostedFileContent(hostedFile.FileId), new TextContent("这篇文章讲了什么？")]),
            new ChatOptions { Instructions = "You are a helpful assistant." });
        Console.WriteLine($"Assistant > {response.Text}");

        Console.WriteLine("The files of the account, the newest first:");
        await foreach (var item in fileClient.ListFilesAsync(new HostedFileClientOptions { Limit = 3 }))
        {
            Console.WriteLine($"  {item.FileId}  {item.Name}  {item.Purpose}");
        }

        // The content endpoint serves batch outputs only, the file is read from the link of its detail.
        await using var download = await fileClient.DownloadAsync(hostedFile.FileId);
        Console.WriteLine($"Downloaded the file again: {(await download.ToDataContentAsync()).Data.Length} bytes, media type {download.MediaType}");

        Console.WriteLine("Deleting the file...");
        await fileClient.DeleteAsync(hostedFile.FileId);
    }
}

/*
Uploaded 1024-1.txt (1314 bytes, purpose: file-extract) as file-fe-6aa347000d4144538385b233
Assistant > 这篇文章讨论了设立“中国程序员节”的提议。作者提到，受俄罗斯将每年第256天（通常为9月12日）定为程序员节的启发，国内网友也开始倡议设立属于中国程序员的节日。起初有人建议将10月10日定为程序员节（因“10.10”象征二进制的0和1），但考虑到该日期紧接中秋和国庆假期，不利于庆祝，因此提出改为10月24日。
The files of the account, the newest first:
  file-fe-6aa347000d4144538385b233  1024-1.txt  file-extract
  7a0e86ae-a534-48a3-b7e0-4235d52ca54e  t2i-valid.zip
  7ed05ae9-fd84-40bb-9e8f-a62bf8a5d09e  t2i-training.zip
Downloaded the file again: 1314 bytes, media type text/plain
Deleting the file...
 */
