using System.ComponentModel;
using System.Diagnostics;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;

// ReSharper disable AccessToDisposedClosure
namespace Cnblogs.DashScope.AI.UnitTests;

/// <summary>
/// The realtime sessions in the flows of the qwen3.8-omni-flash-realtime model that need the
/// client to act while the events come in: function calling, MCP approvals, and the life of a session.
/// </summary>
public partial class RealtimeClientTests
{
    [Fact]
    public async Task GetStreamingResponseAsync_WithFunctionCall_FunctionInvocationWritesTheResultBackAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeFunctionCall.SessionCreated);
        Acknowledge(server, Snapshots.OmniRealtimeFunctionCall.SessionUpdated);

        // the first response asks for the function
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseCreated.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseOutputItemAdded.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ConversationItemCreated2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseFunctionCallArgumentsDelta.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseFunctionCallArgumentsDelta2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseFunctionCallArgumentsDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseOutputItemDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseDone.GetMessageJson());
            });

        // the result is confirmed, the follow-up response answers in text
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ConversationItemCreated3.GetMessageJson()));
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseCreated2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseOutputItemAdded2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ConversationItemCreated4.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseContentPartAdded.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseTextDelta.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseTextDelta2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseTextDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseContentPartDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseOutputItemDone2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeFunctionCall.ResponseDone2.GetMessageJson());
                await s.WriteServerCloseAsync();
            });
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather("北京").Returns("北京今天天气为霾转晴，气温4/-4℃，微风");
        var function = AIFunctionFactory.Create(
            ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
            "get_current_weather");
        IRealtimeClient client = dashScopeClient
            .AsRealtimeClient(ModelId)
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();

        // Act
        await using var session = await client.CreateSessionAsync(
            new RealtimeSessionOptions
            {
                Tools = new List<AITool> { function },
                OutputModalities = new List<string> { "text" },
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
            });
        await session.SendAsync(new CreateResponseRealtimeClientMessage());
        var messages = await session.GetStreamingResponseAsync().ToListAsync();

        // Assert
        _ = weatherReporter.Received(1).GetWeather("北京");

        // session.update, response.create, the function result (a string goes out as a JSON string), response.create
        Assert.Equal(4, server.ServerReceivedMessages.Count);
        var sentSession = Checkers.GetSentMessage(server, 0)["session"]!;
        Assert.Equal("function", (string?)sentSession["tools"]![0]!["type"]);
        Assert.Equal("get_current_weather", (string?)sentSession["tools"]![0]!["function"]!["name"]);
        AssertSent(
            server,
            2,
            """{"type":"conversation.item.create","item":{"type":"function_call_output","call_id":"call_b673370472b141f992d989c0","output":"\"北京今天天气为霾转晴，气温4/-4℃，微风\""}}""");
        Assert.Equal("response.create", (string?)Checkers.GetSentMessage(server, 3)["type"]);

        // the call is announced while its arguments stream in, and complete once its item is done
        var outputItems = messages.OfType<ResponseOutputItemRealtimeServerMessage>().ToList();
        var announcedCall = Assert.Single(
            outputItems,
            m => m.Type == RealtimeServerMessageType.ResponseOutputItemAdded
                 && m.Item!.Contents.OfType<FunctionCallContent>().Any());
        // the arguments are still streaming in, so the call carries none yet
        Assert.Null(Assert.Single(announcedCall.Item!.Contents.OfType<FunctionCallContent>()).Arguments);
        var doneCall = Assert.Single(
            outputItems,
            m => m.Type == RealtimeServerMessageType.ResponseOutputItemDone
                 && m.Item!.Contents.OfType<FunctionCallContent>().Any());
        Assert.Equal(Snapshots.OmniRealtimeFunctionCall.ResponseOutputItemDone.Message.EventId, doneCall.MessageId);
        Assert.Equal("resp_ZIkMoJbS4q5xHIj4agnKJ", doneCall.ResponseId);
        Assert.Equal("item_XXvrKWGCNOc6BNW8xLslY", doneCall.Item!.Id);
        var call = Assert.Single(doneCall.Item.Contents.OfType<FunctionCallContent>());
        Assert.Equal("call_b673370472b141f992d989c0", call.CallId);
        Assert.Equal("get_current_weather", call.Name);
        Assert.Equal("北京", call.Arguments!["location"]?.ToString());
        Assert.Null(call.Exception);

        // the argument deltas have no message of their own, the item carries the complete call
        Assert.Equal(
            2,
            messages.Count(m => m.Type == RealtimeServerMessageType.RawContentOnly
                                && m.RawRepresentation is OmniRealtimeServerEvent { Type: "response.function_call_arguments.delta" }));

        // the follow-up response answers in text
        Assert.Equal(
            new[] { "北京", "。" },
            messages.Where(m => m.Type == RealtimeServerMessageType.OutputTextDelta).Select(m => ((OutputTextAudioRealtimeServerMessage)m).Text));
        var answer = messages.OfType<ResponseCreatedRealtimeServerMessage>().Last(m => m.Type == RealtimeServerMessageType.ResponseDone);
        Assert.Equal("resp_GWgnMz5XdyWpaaC7KQvyz", answer.ResponseId);
        Assert.Equal(RealtimeResponseStatus.Completed, answer.Status);
        var text = Assert.IsType<TextContent>(Assert.Single(Assert.Single(answer.Items!).Contents));
        Assert.Equal(Snapshots.OmniRealtimeFunctionCall.ResponseTextDone.Message.Text, text.Text);
        Assert.Equivalent(
            new UsageDetails
            {
                InputTokenCount = 391,
                OutputTokenCount = 33,
                TotalTokenCount = 424,
                InputTextTokenCount = 377,
                InputAudioTokenCount = 14,
                OutputTextTokenCount = 33,
                AdditionalCounts = []
            },
            answer.Usage);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithMcpApproval_ApprovedTheCallIsExecutedAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeMcp.SessionCreated);

        // the tool discovery may report before the session is confirmed
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.McpListToolsInProgress.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.SessionUpdated.GetMessageJson());
            });

        // the response stops at the approval request until the client answers it
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ConversationItemCreated.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ConversationItemCreated2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.McpListToolsCompleted.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseCreated.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseOutputItemAdded.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ConversationItemCreated3.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseMcpCallArgumentsDelta.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseMcpCallArgumentsDelta2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseMcpCallArgumentsDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ConversationItemCreated4.GetMessageJson());
            });

        // the approval lets the server execute the tool
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseMcpCallInProgress.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseMcpCallCompleted.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseOutputItemDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseDone.GetMessageJson());
            });

        // the model answers based on the tool result once it is asked to
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseCreated2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseOutputItemAdded2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ConversationItemCreated5.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseAudioTranscriptDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.ResponseDone2.GetMessageJson());
                await s.WriteServerCloseAsync();
            });
        var mcp = new HostedMcpServerTool("deepwiki", "https://mcp.deepwiki.com/mcp");

        // Act
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync(
            new RealtimeSessionOptions
            {
                Tools = new List<AITool> { mcp },
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
            });
        await session.SendAsync(new CreateResponseRealtimeClientMessage());
        var messages = new List<RealtimeServerMessage>();
        var enumerator = session.GetStreamingResponseAsync().GetAsyncEnumerator();
        ToolApprovalRequestContent? request = null;
        while (await enumerator.MoveNextAsync())
        {
            messages.Add(enumerator.Current);
            if (enumerator.Current is ResponseOutputItemRealtimeServerMessage { Item: { } item }
                && item.Contents.OfType<ToolApprovalRequestContent>().Any())
            {
                request = Assert.Single(item.Contents.OfType<ToolApprovalRequestContent>());
                break;
            }
        }

        Assert.NotNull(request);
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([request.CreateResponse(true)])));
        var followUpRequested = false;
        while (await enumerator.MoveNextAsync())
        {
            messages.Add(enumerator.Current);
            if (followUpRequested == false
                && enumerator.Current is ResponseCreatedRealtimeServerMessage finished
                && finished.Type == RealtimeServerMessageType.ResponseDone)
            {
                followUpRequested = true;
                await session.SendAsync(new CreateResponseRealtimeClientMessage());
            }
        }

        await enumerator.DisposeAsync();

        // Assert
        // the approval request names the call it wants approved
        Assert.Equal("mcpr_446150f407094202a6d6efa319a7b154", request.RequestId);
        var call = Assert.IsType<McpServerToolCallContent>(request.ToolCall);
        Assert.Equal("call_9e56d95d8b9a4736a4f2b952", call.CallId);
        Assert.Equal("read_wiki_structure", call.Name);
        Assert.Equal("deepwiki", call.ServerName);
        Assert.Equal("facebook/react", call.Arguments!["repoName"]?.ToString());

        // session.update, response.create, the approval, response.create
        Assert.Equal(4, server.ServerReceivedMessages.Count);
        AssertSent(
            server,
            2,
            """{"type":"conversation.item.create","item":{"type":"mcp_approval_response","approval_request_id":"mcpr_446150f407094202a6d6efa319a7b154","approve":true}}""");

        // the tool list and the call report their progress the way the OpenAI client names it
        Assert.Equal(
            new[] { "McpListToolsInProgress", "McpListToolsCompleted", "McpCallInProgress", "McpCallCompleted" },
            messages.Select(m => m.Type.Value).Where(type => type.StartsWith("Mcp", StringComparison.Ordinal)));
        var listed = Assert.Single(messages, m => m.Type == new RealtimeServerMessageType("McpListToolsCompleted"));
        Assert.Equal("item_61e410ba3314422d9942bc40785a8e22", ((ResponseOutputItemRealtimeServerMessage)listed).Item!.Id);
        Assert.Equal(Snapshots.OmniRealtimeMcp.McpListToolsCompleted.Message.EventId, listed.MessageId);

        // the executed call carries its result
        var done = Assert.Single(
            messages.OfType<ResponseOutputItemRealtimeServerMessage>(),
            m => m.Type == RealtimeServerMessageType.ResponseOutputItemDone);
        Assert.Equal("resp_PcX1StpGBwurYelHANGoP", done.ResponseId);
        var toolCall = Assert.Single(done.Item!.Contents.OfType<McpServerToolCallContent>());
        Assert.Equal("call_9e56d95d8b9a4736a4f2b952", toolCall.CallId);
        Assert.Equal("facebook/react", toolCall.Arguments!["repoName"]?.ToString());
        var result = Assert.Single(done.Item.Contents.OfType<McpServerToolResultContent>());
        Assert.Equal("call_9e56d95d8b9a4736a4f2b952", result.CallId);
        Assert.Contains(
            "Available pages for facebook/react",
            Assert.IsType<TextContent>(Assert.Single(result.Outputs!)).Text);

        // the response that ran the tool holds the final state of the call, the follow-up the answer
        var responses = messages.OfType<ResponseCreatedRealtimeServerMessage>()
            .Where(m => m.Type == RealtimeServerMessageType.ResponseDone)
            .ToList();
        Assert.Equal(
            new[] { "resp_PcX1StpGBwurYelHANGoP", "resp_A7sBZYdWSAh1DqhrCNyxQ" },
            responses.Select(r => r.ResponseId));
        var executed = Assert.Single(responses[0].Items!.SelectMany(i => i.Contents).OfType<McpServerToolResultContent>());
        Assert.Contains("Available pages for facebook/react", Assert.IsType<TextContent>(Assert.Single(executed.Outputs!)).Text);
        Assert.Equal(
            Snapshots.OmniRealtimeMcp.ResponseDone2.Message.Response!.Output![0].Content![0].Transcript,
            Assert.IsType<TextContent>(Assert.Single(Assert.Single(responses[1].Items!).Contents)).Text);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithMcpApproval_RejectedTheCallFailsAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeMcpRejected.SessionCreated);
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.McpListToolsInProgress.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.SessionUpdated.GetMessageJson());
            });

        // the response stops at the approval request until the client answers it
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ConversationItemCreated.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.InputAudioBufferCommitted.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ConversationItemCreated2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.McpListToolsCompleted.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseCreated.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseOutputItemAdded.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ConversationItemCreated3.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseMcpCallArgumentsDelta.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseMcpCallArgumentsDelta2.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseMcpCallArgumentsDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ConversationItemCreated4.GetMessageJson());
            });

        // the rejection fails the call without executing it
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseMcpCallFailed.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseOutputItemDone.GetMessageJson());
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeMcpRejected.ResponseDone.GetMessageJson());
                await s.WriteServerCloseAsync();
            });

        // Act
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync(
            new RealtimeSessionOptions
            {
                Tools = new List<AITool> { new HostedMcpServerTool("deepwiki", "https://mcp.deepwiki.com/mcp") },
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
            });
        await session.SendAsync(new CreateResponseRealtimeClientMessage());
        var messages = new List<RealtimeServerMessage>();
        var enumerator = session.GetStreamingResponseAsync().GetAsyncEnumerator();
        ToolApprovalRequestContent? request = null;
        while (await enumerator.MoveNextAsync())
        {
            messages.Add(enumerator.Current);
            if (enumerator.Current is ResponseOutputItemRealtimeServerMessage { Item: { } item }
                && item.Contents.OfType<ToolApprovalRequestContent>().Any())
            {
                request = Assert.Single(item.Contents.OfType<ToolApprovalRequestContent>());
                break;
            }
        }

        Assert.NotNull(request);
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([request.CreateResponse(false)])));
        while (await enumerator.MoveNextAsync())
        {
            messages.Add(enumerator.Current);
        }

        await enumerator.DisposeAsync();

        // Assert
        // session.update, response.create, the rejection
        Assert.Equal(3, server.ServerReceivedMessages.Count);
        AssertSent(
            server,
            2,
            """{"type":"conversation.item.create","item":{"type":"mcp_approval_response","approval_request_id":"mcpr_cadf0c074dca45fcb73609a2a4bef549","approve":false}}""");
        Assert.Equal(
            new[] { "McpListToolsInProgress", "McpListToolsCompleted", "McpCallFailed" },
            messages.Select(m => m.Type.Value).Where(type => type.StartsWith("Mcp", StringComparison.Ordinal)));

        // the item of the call carries the error of the tool
        var done = Assert.Single(
            messages.OfType<ResponseOutputItemRealtimeServerMessage>(),
            m => m.Type == RealtimeServerMessageType.ResponseOutputItemDone);
        var error = Assert.IsType<ErrorContent>(
            Assert.Single(Assert.Single(done.Item!.Contents.OfType<McpServerToolResultContent>()).Outputs!));
        Assert.Equal("MCP tool call failed (approval_rejected).", error.Message);
        Assert.Equal("tool_execution_error", error.ErrorCode);

        // the response itself completed, it is the tool call in it that failed
        var response = Assert.Single(
            messages.OfType<ResponseCreatedRealtimeServerMessage>(),
            m => m.Type == RealtimeServerMessageType.ResponseDone);
        Assert.Equal(RealtimeResponseStatus.Completed, response.Status);
        Assert.Null(response.Error);
        var failedCall = Assert.Single(response.Items!.SelectMany(i => i.Contents).OfType<McpServerToolResultContent>());
        Assert.IsType<ErrorContent>(Assert.Single(failedCall.Outputs!));
    }

    [Fact]
    public async Task GetStreamingResponseAsync_TwiceAtOnce_ThrowsInvalidOperationExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        var first = session.GetStreamingResponseAsync().GetAsyncEnumerator();
        Assert.True(await first.MoveNextAsync()); // session.created

        // Act
        var second = async () => await session.GetStreamingResponseAsync().ToListAsync();

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(second);

        // once the first enumeration is over, the next one reads the events that follow
        await first.DisposeAsync();
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtime.ResponseCreated);
        Assert.Equal(Snapshots.OmniRealtime.ResponseCreated.Message.EventId, Assert.Single(messages).MessageId);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithCancellation_StopsWithoutEndingTheSessionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        using var cancellation = new CancellationTokenSource();
        var enumerator = session.GetStreamingResponseAsync(cancellation.Token).GetAsyncEnumerator();
        Assert.True(await enumerator.MoveNextAsync()); // session.created

        // Act
        await cancellation.CancelAsync();
        var next = () => enumerator.MoveNextAsync().AsTask();

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(next);
        await enumerator.DisposeAsync();
        Assert.False(server.DisposeCalled);

        // the session goes on: the events that follow can still be read
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtime.ResponseCreated);
        Assert.Equal(Snapshots.OmniRealtime.ResponseCreated.Message.EventId, Assert.Single(messages).MessageId);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_AfterDispose_ReadsTheEventsThatArrivedBeforeAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.DisposeAsync();
        var messages = await session.GetStreamingResponseAsync().ToListAsync();

        // Assert
        Assert.True(server.DisposeCalled);
        Assert.Equivalent(Snapshots.OmniRealtimeManual.SessionCreated.Message, Assert.Single(messages).RawRepresentation);
    }

    [Fact]
    public async Task GetService_ReturnsMetadataTheSessionAndTheSessionOfTheSdkAsync()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var (dashScopeClient, socketSession, _) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        await using (session)
        {
            IRealtimeClientSession realtimeSession = session;

            // Act
            var metadata = realtimeSession.GetService<ChatClientMetadata>();
            var self = realtimeSession.GetService<IRealtimeClientSession>();
            var inner = realtimeSession.GetService<OmniRealtimeSocketSession>();
            var withKey = realtimeSession.GetService(typeof(ChatClientMetadata), "key");

            // Assert
            Assert.Equal("dashscope", metadata?.ProviderName);
            Assert.Equal(baseAddress, metadata?.ProviderUri);
            Assert.Equal(ModelId, metadata?.DefaultModelId);
            Assert.Same(session, self);
            Assert.Same(socketSession, inner);
            Assert.Null(withKey);
        }
    }

    [Fact]
    public async Task UseOpenTelemetry_ReportsProviderModelAndUsageInActivityAsync()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        dashScopeClient.BaseAddress.Returns(baseAddress);
        IRealtimeClient client = dashScopeClient
            .AsRealtimeClient(ModelId)
            .AsBuilder()
            .UseOpenTelemetry(sourceName: TelemetrySourceName)
            .Build();
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetrySourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded;
        listener.ActivityStarted = activities.Add;
        ActivitySource.AddActivityListener(listener);

        // Act
        await using var session = await client.CreateSessionAsync();
        _ = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtime.ResponseCreated, Snapshots.OmniRealtime.ResponseDone);

        // Assert
        // one activity per response, closed by its response.done
        var activity = Assert.Single(activities);
        Assert.Equal($"realtime {ModelId}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(ModelId, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal("resp_Cji2pDtIdPEtHWCNdT7eH", activity.GetTagItem("gen_ai.response.id"));
        Assert.Equal(742, activity.GetTagItem("gen_ai.usage.input_tokens"));
        Assert.Equal(67, activity.GetTagItem("gen_ai.usage.output_tokens"));
    }
}
