namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "prompt": "一个骑士骑着黑色雪地摩托驶向雪山",
//   "firstFrameUrl": "https://example.com/first-frame.png"
// }
internal sealed record HappyOysterCreateWorldRequestDto(string Prompt, string FirstFrameUrl);
