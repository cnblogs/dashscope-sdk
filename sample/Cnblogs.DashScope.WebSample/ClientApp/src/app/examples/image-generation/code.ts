/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The image models that also answer synchronously take the same messages as an asynchronous task
// (wan2.7-image takes Size = "1K" or "2K" and a single image per task).
var response = await client.CreateImageGenerationTaskAsync(
    new ModelRequest<ImageGenerationInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new ImageGenerationInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User([MultimodalMessageContent.TextContent("一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。")])
            }
        },
        Parameters = new MultimodalParameters() { Size = "1024*1024", N = 1 }
    });
var taskId = response.Output.TaskId;
Console.WriteLine($"Task Created: {taskId}");

// Image tasks usually finish within 10-30 seconds, keep polling until it leaves PENDING/RUNNING.
var waited = 0;
var timeout = 300;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2));
    waited += 2;
    var task = await client.GetImageGenerationTaskAsync(taskId);
    if (task.Output.TaskStatus == DashScopeTaskStatus.Succeeded)
    {
        foreach (var content in task.Output.Choices?.SelectMany(choice => choice.Message.Content) ?? [])
        {
            Console.WriteLine($"Image URL: {content.Image}");
        }

        break;
    }

    if (task.Output.TaskStatus == DashScopeTaskStatus.Failed)
    {
        Console.WriteLine($"Task failed: {task.Output.Message}");
        break;
    }

    Console.WriteLine($"Task Status: {task.Output.TaskStatus}");
} while (waited < timeout);
`;
