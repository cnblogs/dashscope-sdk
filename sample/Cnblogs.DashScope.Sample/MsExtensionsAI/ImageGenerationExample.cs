// The image generator of Microsoft.Extensions.AI is experimental (MEAI001).
#pragma warning disable MEAI001

using System.Drawing;
using Cnblogs.DashScope.AI;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class ImageGenerationExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Image generation and editing with the IImageGenerator";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        var imageGenerator = client.AsImageGenerator("qwen-image-3.0");

        // qwen-image has a synchronous API, the call answers the finished images as urls (valid for 24 hours).
        // The settings the options don't expose go into the raw parameters.
        var response = await imageGenerator.GenerateImagesAsync(
            "一只在月球上骑自行车的熊猫，水彩风格",
            new ImageGenerationOptions
            {
                ImageSize = new Size(1024, 1024),
                RawRepresentationFactory = _ => new MultimodalParameters { Watermark = false }
            });
        var panda = (UriContent)response.Contents[0];
        var usage = response.Usage!.AdditionalCounts!;
        Console.WriteLine($"{panda.MediaType}: {panda.Uri}");
        Console.WriteLine($"{usage["ImageCount"]} image, {usage["Width"]}x{usage["Height"]}, request {((ModelResponse<MultimodalOutput, MultimodalTokenUsage>)response.RawRepresentation!).RequestId}");

        // Edit the image by a prompt: the original images go first, the prompt last. With the Data
        // response format the images are downloaded into DataContents.
        var edited = await imageGenerator.EditImagesAsync(
            [panda],
            "给熊猫戴上一顶红色的帽子",
            new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Data });
        var editedImage = (DataContent)edited.Contents[0];
        var editedUsage = edited.Usage!.AdditionalCounts!;
        await File.WriteAllBytesAsync("panda-edited.png", editedImage.Data.ToArray());
        Console.WriteLine(
            $"{editedImage.MediaType}: {editedImage.Data.Length} bytes, {editedUsage["InputImageCount"]} input image"
            + $" and {editedUsage["ImageCount"]} output, saved to {Path.GetFullPath("panda-edited.png")}");

        // The asynchronous task API serves the models that have a synchronous API as well (wan2.7-image
        // here, pinned to the task endpoint) and the kling / vidu image models that have none: the
        // generator creates a task and queries it every 5 seconds until it ends.
        var drawn = await client
            .AsImageGenerator(
                "wan2.7-image",
                new DashScopeImageGeneratorOptions { Endpoint = DashScopeImageGenerationEndpoint.ImageGenerationTask })
            .GenerateImagesAsync(
                "一间有着精致窗户的花店，漂亮的木质门，摆放着花朵",
                new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
        Console.WriteLine($"{drawn.Usage!.AdditionalCounts!["ImageCount"]} image: {((UriContent)drawn.Contents[0]).Uri}");
    }
}

/*
image/png: https://dashscope-a717.oss-accelerate.aliyuncs.com/1d/03/20261203/4d8e5f57/a10cdd27-..._qwen_image3_serving_output_0.png?Expires=...
1 image, 1024x1024, request a10cdd27-9477-9073-982a-5a3cc7909fe8
image/png: 5540124 bytes, 1 input image and 1 output, saved to D:\github\dashscope-sdk\sample\Cnblogs.DashScope.Sample\panda-edited.png
1 image: https://dashscope-f4de.oss-accelerate.aliyuncs.com/1d/82/20261206/4cc8039e/....png?Expires=...

The edit names no size: qwen-image-3.0 picked 2048*2048 there, which is billed by the pixel area.
 */
