using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public partial class Snapshots
{
    // The Qwen-Audio-Live capture groups: the session talks to /api-ws/v1/live, the
    // input audio of the audio groups flows out at real time pace (the server drops a
    // burst), the repeated delta streams and the five second usage updates were trimmed
    // to their first and last occurrences by the capture.
    public static class AudioLive
    {
        private const string GroupName = "qwen-audio-live";

        // Client events. The SDK generates the event_id, tests replace it with the fixture
        // value before comparing the sent json.
        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot SessionClose = new(GroupName, "session-close");

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioLiveServerEvent(
                    EventId: "event_G1ByS1TlZoJsWTNaFMORi",
                    Type: "session.created",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_TWSHFbWsZ5kzx11QUbwGd",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-live",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        InputAudioFormat = "pcm16",
                        OutputAudioFormat = "pcm16",
                        Modalities = new List<string> { "text", "audio" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioLiveServerEvent(
                    EventId: "event_5929afd9485e4134842a2cc6a0e3c97e",
                    Type: "session.updated",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_TWSHFbWsZ5kzx11QUbwGd",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        Instructions = string.Empty,
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        Tools = new List<AudioLiveTool>(),
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Transport = new AudioLiveTransport { Type = "websocket" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            InputTranscriptDelta = new(
                GroupName,
                "session.input_transcript.delta",
                new AudioLiveServerEvent(
                    EventId: "event_76d35c8a508c4bfca68eea73ba6ab31f",
                    Type: "session.input_transcript.delta",
                    Delta: "博客园成立于2004年，代码改变世界。",
                    StartMs: 4980,
                    EndMs: 4980));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            OutputTranscriptDelta = new(
                GroupName,
                "session.output_transcript.delta",
                new AudioLiveServerEvent(
                    EventId: "event_b944eade25c9416a91f9e4f93da831e1",
                    Type: "session.output_transcript.delta",
                    Delta: "对对对，这个口号挺经典的，“代码改变世界”嘛。不过我记得博客园好像比2004年还要早一点？嗯，让我确认一下具体年份，免得记岔了。",
                    StartMs: 0,
                    EndMs: 3360));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            UsageUpdated = new(
                GroupName,
                "session.usage.updated",
                new AudioLiveServerEvent(
                    EventId: "event_811f2e1ed755434fa94cffa33f986eb9",
                    Type: "session.usage.updated",
                    Usage: new AudioLiveUsage { Seconds = 3.0 }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            UsageUpdatedLast = new(
                GroupName,
                "session.usage.updated-2",
                new AudioLiveServerEvent(
                    EventId: "event_6a3692bb2ec8499e9d947d1653d8190a",
                    Type: "session.usage.updated",
                    Usage: new AudioLiveUsage { Seconds = 15.0 }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionClosed = new(
                GroupName,
                "session.closed",
                new AudioLiveServerEvent(
                    EventId: "event_cc328a3fcaca46e8b384433f257e72b9",
                    Type: "session.closed",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_TWSHFbWsZ5kzx11QUbwGd",
                        Object = "realtime.session",
                        Status = "active",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "server_vad" },
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Tools = new List<AudioLiveTool>()
                    },
                    ClientEventId: "evt_live_close",
                    Reason: "close_requested",
                    Usage: new AudioLiveUsage { Seconds = 16.111 }));
    }

    public static class AudioLiveDuplex
    {
        private const string GroupName = "qwen-audio-live-duplex";

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioLiveServerEvent(
                    EventId: "event_HTT49ILZq5zT3F93Z8qI7",
                    Type: "session.created",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PHvXAZq2gUqnEtWHamyiY",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-live",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        InputAudioFormat = "pcm16",
                        OutputAudioFormat = "pcm16",
                        Modalities = new List<string> { "text", "audio" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioLiveServerEvent(
                    EventId: "event_0b92c78bb3e24314a882458b1ee9a2b0",
                    Type: "session.updated",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PHvXAZq2gUqnEtWHamyiY",
                        Object = "realtime.session",
                        Model = "qwen-audio-4.0-realtime-preview",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        Instructions = string.Empty,
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        Tools = new List<AudioLiveTool>(),
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Transport = new AudioLiveTransport { Type = "websocket" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            InputTranscriptDelta = new(
                GroupName,
                "session.input_transcript.delta",
                new AudioLiveServerEvent(
                    EventId: "event_65003baacddc4e48b9febddba1a8f54d",
                    Type: "session.input_transcript.delta",
                    Delta: "博客园成立于2004年，代码改变世界。",
                    StartMs: 160,
                    EndMs: 3800));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            OutputAudioDelta = new(
                GroupName,
                "session.output_audio.delta",
                new AudioLiveServerEvent(
                    EventId: "event_85bd7e277a14496c9c6392721741bb07",
                    Type: "session.output_audio.delta",
                    Delta: "<base64>",
                    StartMs: 0,
                    EndMs: 80));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionClosed = new(
                GroupName,
                "session.closed",
                new AudioLiveServerEvent(
                    EventId: "event_bff1984e72664145bf99ff2a3ee1c1bf",
                    Type: "session.closed",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PHvXAZq2gUqnEtWHamyiY",
                        Object = "realtime.session",
                        Status = "active",
                        Model = "qwen-audio-4.0-realtime-preview",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Tools = new List<AudioLiveTool>()
                    },
                    ClientEventId: "evt_live_close",
                    Reason: "close_requested",
                    Usage: new AudioLiveUsage { Seconds = 16.703 }));
    }

    public static class AudioLiveMute
    {
        private const string GroupName = "qwen-audio-live-mute";

        // Client events. The SDK generates the event_id of the mute / unmute pair, the
        // acknowledgements echo it in the ClientEventId of the received events.
        public static readonly SocketMessageSnapshot MuteUnmute = new(GroupName, "mute-unmute");

        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot SessionClose = new(GroupName, "session-close");

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioLiveServerEvent(
                    EventId: "event_LfXnaHYLXxP1fvkNXZVSu",
                    Type: "session.created",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PWgEX8uRuyBUlSq9YbGrI",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-live",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        InputAudioFormat = "pcm16",
                        OutputAudioFormat = "pcm16",
                        Modalities = new List<string> { "text", "audio" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioLiveServerEvent(
                    EventId: "event_aeb02b908e3a461bb6d4210e624af3f9",
                    Type: "session.updated",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PWgEX8uRuyBUlSq9YbGrI",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        Instructions = string.Empty,
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        Tools = new List<AudioLiveTool>(),
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Transport = new AudioLiveTransport { Type = "websocket" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            Muted = new(
                GroupName,
                "session.input_audio.muted",
                new AudioLiveServerEvent(
                    EventId: "event_f69d1fb1d5de42c98bb9021dfeb28f6e",
                    Type: "session.input_audio.muted",
                    // the acknowledgement echoes the event_id of the mute the SDK sent,
                    // which the test compares against the fixture value
                    ClientEventId: "evt_live_mute"));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            Unmuted = new(
                GroupName,
                "session.input_audio.unmuted",
                new AudioLiveServerEvent(
                    EventId: "event_c06be47c7ea949c2939dbeb2ab87d3b9",
                    Type: "session.input_audio.unmuted",
                    ClientEventId: "evt_live_unmute"));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionClosed = new(
                GroupName,
                "session.closed",
                new AudioLiveServerEvent(
                    EventId: "event_812ad77685de4a449dfb174fc3be385f",
                    Type: "session.closed",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_PWgEX8uRuyBUlSq9YbGrI",
                        Object = "realtime.session",
                        Status = "active",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "server_vad" },
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Tools = new List<AudioLiveTool>()
                    },
                    ClientEventId: "evt_live_close",
                    Reason: "close_requested",
                    Usage: new AudioLiveUsage { Seconds = 10.239 }));
    }

    public static class AudioLiveText
    {
        private const string GroupName = "qwen-audio-live-text";

        // Client events. The SDK generates the event_id, tests replace it with the fixture
        // value before comparing the sent json.
        public static readonly SocketMessageSnapshot ItemCreate = new(GroupName, "item-create");

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioLiveServerEvent(
                    EventId: "event_IofSo3VAHCMPUN9pV8rtu",
                    Type: "session.created",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_XiOrEoUFndnnC62Y7AEMV",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-live",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        InputAudioFormat = "pcm16",
                        OutputAudioFormat = "pcm16",
                        Modalities = new List<string> { "text", "audio" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioLiveServerEvent(
                    EventId: "event_a413d8e2d1a8438ea38e298812bad465",
                    Type: "session.updated",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_XiOrEoUFndnnC62Y7AEMV",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        Instructions = string.Empty,
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        Tools = new List<AudioLiveTool>(),
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Transport = new AudioLiveTransport { Type = "websocket" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            OutputTranscriptDelta = new(
                GroupName,
                "session.output_transcript.delta",
                new AudioLiveServerEvent(
                    EventId: "event_eff2658eacc342d9872c7afba3243b86",
                    Type: "session.output_transcript.delta",
                    Delta: "嘿，我是你的幽默又务实的AI搭档，专门负责把复杂问题捋顺、陪你聊天解闷儿。",
                    StartMs: 0,
                    EndMs: 1280));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionClosed = new(
                GroupName,
                "session.closed",
                new AudioLiveServerEvent(
                    EventId: "event_5c82d200069f40bb8cb56b3a8d448efa",
                    Type: "session.closed",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_XiOrEoUFndnnC62Y7AEMV",
                        Object = "realtime.session",
                        Status = "active",
                        Model = "qwen-audio-3.1-realtime-flash",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "server_vad" },
                        Delegation = new AudioLiveDelegation { Type = "client" },
                        Modalities = new List<string> { "text", "audio" },
                        InputAudioFormat = "pcm",
                        OutputAudioFormat = "pcm",
                        Tools = new List<AudioLiveTool>()
                    },
                    ClientEventId: "evt_live_close",
                    Reason: "close_requested",
                    Usage: new AudioLiveUsage { Seconds = 10.131 }));
    }

    public static class AudioLiveError
    {
        private const string GroupName = "qwen-audio-live-error";

        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioLiveServerEvent(
                    EventId: "event_QxrUKW2BWwrkbpHf5gH74",
                    Type: "session.created",
                    Session: new AudioLiveSession
                    {
                        Id = "sess_Fg3F9d74mMJ15pl9SOOE7",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-live",
                        Voice = "yunshu",
                        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                        InputAudioFormat = "pcm16",
                        OutputAudioFormat = "pcm16",
                        Modalities = new List<string> { "text", "audio" }
                    }));

        public static readonly SocketMessageSnapshot<AudioLiveServerEvent>
            Error = new(
                GroupName,
                "error",
                new AudioLiveServerEvent(
                    EventId: "event_3af6e093dec649a5b740ce179d99f56d",
                    Type: "error",
                    Error: new Cnblogs.DashScope.Core.AudioLiveError
                    {
                        Type = "invalid_request_error",
                        Code = "invalid_value",
                        Message = "The request parameter is invalid, please check the request parameter.",
                        EventId = "evt_live_error_update"
                    }));
    }
}
