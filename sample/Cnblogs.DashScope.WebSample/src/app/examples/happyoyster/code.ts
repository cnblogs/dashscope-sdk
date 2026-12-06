/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

// the HappyOyster api is only served on the workspace domain
var client = new DashScopeClient(apiKey, workspaceId: workspaceId);

// 1. Create an adventure world (the build runs in the background), the first frame is required.
var created = await client.HappyOysterCreateWorldAsync(
    HappyOysterMode.Adventure,
    new HappyOysterCreateWorldInput
    {
        Async = true,
        Perspective = "third_person",
        Prompt = "一个骑士骑着黑色雪地摩托驶向雪山",
        FirstFrameImage = new HappyOysterImage { Url = firstFrameImageUrl }
    });
var worldId = created.Data.EncryptedWorldId;

// 2. Poll until the world is ready.
string status;
do
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    var build = await client.HappyOysterGetWorldBuildStatusAsync(HappyOysterMode.Adventure, worldId);
    status = build.Data.Status;
} while (status is "generating" or "pending");

// 3. Issue a travel ticket; a journey video shows up under travels once a travel finished.
//    For live playback hand the ticket to @happy-oyster/js-sdk in the browser, together with
//    a temporary api key (POST /api/v1/tokens): engine.createTravel({ ticket, videoElement }).
var ticket = await client.HappyOysterGetTravelCredentialAsync(HappyOysterMode.Adventure, worldId);
Console.WriteLine(ticket.Data.Ticket);

var travels = await client.HappyOysterListTravelsAsync(HappyOysterMode.Adventure);
foreach (var travel in travels.Data.Items)
{
    var artifacts = await client.HappyOysterGetTravelArtifactsAsync(
        HappyOysterMode.Adventure,
        travel.EncryptedTravelId);
    Console.WriteLine(artifacts.Data.Video.Original.Url);
}
`;
