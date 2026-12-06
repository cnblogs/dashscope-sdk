/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// A first frame turns the task into image-to-video: pass it as a media item (Media stays out for
// text-to-video). wan3.0-video starts at 480P, the wan2.7 models take 720P or 1080P only.
var response = await client.CreateVideoSynthesisTaskAsync(
    new ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters>()
    {
        Model = "wan3.0-video",
        Input = new VideoSynthesisInput()
        {
            Prompt = "一只猫在草地上奔跑",
            Media = [new VideoSynthesisMedia("first_frame", firstFrameImageUrl)]
        },
        Parameters = new VideoSynthesisParameters() { Resolution = "480P", Ratio = "16:9", Duration = 5 }
    });
var taskId = response.Output.TaskId;
Console.WriteLine($"Task Created: {taskId}");

// Video generation usually takes a few minutes, keep polling until it leaves PENDING/RUNNING.
var waited = 0;
var timeout = 600;
do
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    waited += 5;
    var task = await client.GetVideoSynthesisTaskAsync(taskId);
    if (task.Output.TaskStatus == DashScopeTaskStatus.Succeeded)
    {
        Console.WriteLine($"Video url: {task.Output.VideoUrl}");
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
