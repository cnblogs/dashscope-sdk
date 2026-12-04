// The realtime client of Microsoft.Extensions.AI is experimental (MEAI001).
#pragma warning disable MEAI001

using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class RealtimeExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Real-time voice conversation with the IRealtimeClient";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // The function invocation runs the functions the model asks for and writes their results back.
        var realtimeClient = client
            .AsRealtimeClient("qwen3.8-omni-flash-realtime")
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
        await using var session = await realtimeClient.CreateSessionAsync(
            new RealtimeSessionOptions
            {
                Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题，始终以乐于助人的态度回应。",
                Voice = "Tina",
                InputAudioFormat = new RealtimeAudioFormat("audio/wav", 16000),
                Tools = [AIFunctionFactory.Create(() => DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm"), "get_current_time")],

                // the manual mode (push-to-talk): the client commits the audio and requests the
                // response, the server would detect the end of the speech and answer on its own otherwise
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
            });
        await using var answer = File.Create("realtime-answer.pcm"); // 24 kHz 16 bit mono pcm, the default output

        // Turn 1: the question in speech (16 kHz 16 bit mono wav), answered in speech and text.
        await using (var audio = File.OpenRead("speech.wav"))
        {
            var buffer = new byte[3200]; // 100 ms
            int read;
            while ((read = await audio.ReadAsync(buffer)) > 0)
            {
                await session.SendAsync(
                    new InputAudioBufferAppendRealtimeClientMessage(new DataContent(buffer.AsMemory(0, read), "audio/wav")));
            }
        }

        await session.SendAsync(new InputAudioBufferCommitRealtimeClientMessage());
        await session.SendAsync(new CreateResponseRealtimeClientMessage());
        await ReadAnswerAsync(session, answer, "speech");

        // Turn 2: the question in text. The model asks for the function here: the pipeline runs it,
        // writes the result back and requests the answer to it.
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem([new TextContent("现在几点了？")], role: ChatRole.User)));
        await session.SendAsync(new CreateResponseRealtimeClientMessage());
        await ReadAnswerAsync(session, answer, "text");
        Console.WriteLine($"Audio saved to {Path.GetFullPath("realtime-answer.pcm")}");
    }

    /// <summary>
    /// Reads the messages of a turn until its response is done: the recognized speech, the text of
    /// the answer (printed as it streams in) and its audio (written to the file).
    /// </summary>
    /// <param name="session">The session that streams the messages of the turn.</param>
    /// <param name="answer">The stream the audio of the answer is written to.</param>
    /// <param name="turn">The name of the turn, it labels what was heard in it.</param>
    /// <returns>The task that completes when the response of the turn is done, or the session reports an error.</returns>
    private static async Task ReadAnswerAsync(IRealtimeClientSession session, Stream answer, string turn)
    {
        await foreach (var message in session.GetStreamingResponseAsync())
        {
            switch (message)
            {
                case InputAudioTranscriptionRealtimeServerMessage heard
                    when heard.Type == RealtimeServerMessageType.InputAudioTranscriptionCompleted:
                    Console.WriteLine($"[{turn}] heard: {heard.Transcription}");
                    break;
                case OutputTextAudioRealtimeServerMessage said
                    when said.Type == RealtimeServerMessageType.OutputAudioTranscriptionDelta
                         || said.Type == RealtimeServerMessageType.OutputTextDelta:
                    Console.Write(said.Text);
                    break;
                case OutputTextAudioRealtimeServerMessage audio
                    when audio.Type == RealtimeServerMessageType.OutputAudioDelta:
                    await answer.WriteAsync(Convert.FromBase64String(audio.Audio!));
                    break;
                case ResponseCreatedRealtimeServerMessage done when done.Type == RealtimeServerMessageType.ResponseDone:
                    Console.WriteLine(
                        $"{Environment.NewLine}[{turn}] {done.Status}, {done.Usage?.InputTokenCount} tokens in, {done.Usage?.OutputTokenCount} out");
                    if (done.Items?.SelectMany(item => item.Contents).OfType<FunctionCallContent>().Any() != true)
                    {
                        // the answer of the turn; a response that asked for a function is followed by the answer to its result
                        return;
                    }

                    break;
                case ErrorRealtimeServerMessage error:
                    Console.WriteLine($"[{turn}] error: {error.Error?.Message}");
                    return;
            }
        }
    }
}

/*
[speech] heard: 博客园成立于二零零四年，代码改变世界。
园成立于2004年，确实是一个以“代码改变世界”为理念的知名技术社区。它主要面向开发者、程序员和技术爱好者，提供博客平台、技术交流、开源项目分享等功能，是中国互联网早期重要的技术内容聚集地之一。
[speech] completed, 1061 tokens in, 302 out
[text] completed, 1128 tokens in, 15 out
现在是2026年12月4日11点56分。
[text] completed, 1176 tokens in, 74 out
Audio saved to D:\github\dashscope-sdk\sample\Cnblogs.DashScope.Sample\realtime-answer.pcm
 */
