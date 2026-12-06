/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The answer streams. An agent application takes the model and the switches here (they win over
// the configuration of the console), a workflow application reports its nodes through
// Output.WorkflowMessage when FlowStreamMode asks for it.
var request = new ApplicationRequest
{
    Input = new ApplicationInput() { Prompt = "用一句话介绍你自己" },
    Parameters = new ApplicationParameters
    {
        ModelId = "qwen3.7-plus",      // agent applications
        HasThoughts = true,              // return the thinking process
        EnableWebSearch = false,
        FlowStreamMode = ApplicationFlowStreamModes.MessageFormatPlus, // workflow applications
        IncrementalOutput = true,
    }
};

await foreach (var chunk in client.GetApplicationResponseStreamAsync("your-application-id", request))
{
    Console.Write(chunk.Output.Text);
    var message = chunk.Output.WorkflowMessage;
    if (message != null)
    {
        Console.WriteLine($"[{message.NodeName} ({message.NodeType}) {message.NodeStatus}] {message.Message.Content}");
    }

    foreach (var thought in chunk.Output.Thoughts ?? [])
    {
        Console.WriteLine($"[thought] {thought.Thought}");
    }
}
`;
