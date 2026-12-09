using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class AudioChat
    {
        private const string GroupName = "qwen-audio-realtime";

        // Client events. The SDK generates the event_id, tests replace it with the fixture value
        // before comparing the sent json.
        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");
        // The answer of the gateway to the first event of a session whose model it does not serve:
        // the error body of the HTTP api without an event type, the session delivers it as an
        // error event. The capture of the omni group: the gateway answers every realtime model
        // the same way.
        public static readonly SocketMessageSnapshot<AudioChatServerEvent> GatewayError = new(
            "qwen-omni-realtime-unknown-model",
            "gateway-error",
            new AudioChatServerEvent(
                Code: "InvalidParameter",
                Message: "Model not exist.",
                RequestId: "0f402766-938f-93b6-8151-49e416510f0e"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated = new(
                "qwen-audio-realtime",
                "conversation.item.created",
                new AudioChatServerEvent(
                    EventId: "event_XQIAQjaBbNmqR1pYDlkwg",
                    Type: "conversation.item.created",
                    Item: new AudioChatItem
                    {
                        Id = "item_XQIAQLGzyIiIw7G21nEHW",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "user",
                        Content = new List<AudioChatItemContent> { new(Type: "input_audio") }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated2 = new(
                "qwen-audio-realtime",
                "conversation.item.created-2",
                new AudioChatServerEvent(
                    EventId: "event_SQbQq3tOpsK1oB4Xh8jtE",
                    Type: "conversation.item.created",
                    PreviousItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    Item: new AudioChatItem
                    {
                        Id = "item_XQIAT2GwQfKnNDVTNSzmJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionCompleted = new(
                "qwen-audio-realtime",
                "conversation.item.input_audio_transcription.completed",
                new AudioChatServerEvent(
                    EventId: "event_F971PRx59nx7ZWQlhu2XH",
                    Type: "conversation.item.input_audio_transcription.completed",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    ContentIndex: 0,
                    Transcript: "博客园成立于2004年，代码改变世界。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta = new(
                "qwen-audio-realtime",
                "conversation.item.input_audio_transcription.delta",
                new AudioChatServerEvent(
                    EventId: "event_CotI7zQoiTIpguQFYv8Ir",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "驳",
                    Obfuscation: "R5xSi6YaJKsTFS"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta2 = new(
                "qwen-audio-realtime",
                "conversation.item.input_audio_transcription.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_JuKleTayUdmBiFsstkT11",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "博客园成立于2004年，代码改编世界",
                    Obfuscation: "SzooiwWE3MTzTY"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferCommitted = new(
                "qwen-audio-realtime",
                "input_audio_buffer.committed",
                new AudioChatServerEvent(
                    EventId: "event_AXmhUm5QFRdmDE6m7tyJg",
                    Type: "input_audio_buffer.committed",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStarted = new(
                "qwen-audio-realtime",
                "input_audio_buffer.speech_started",
                new AudioChatServerEvent(
                    EventId: "event_L7yf49rdTlj1zJdru688M",
                    Type: "input_audio_buffer.speech_started",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    AudioStartMs: 0));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStopped = new(
                "qwen-audio-realtime",
                "input_audio_buffer.speech_stopped",
                new AudioChatServerEvent(
                    EventId: "event_UAh6839l3Do84SArVDTJ7",
                    Type: "input_audio_buffer.speech_stopped",
                    ItemId: "item_XQIAQLGzyIiIw7G21nEHW",
                    AudioEndMs: 3620));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta = new(
                "qwen-audio-realtime",
                "response.audio.delta",
                new AudioChatServerEvent(
                    EventId: "event_QI9NbVoSix6M2UPDRcNrm",
                    Type: "response.audio.delta",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta2 = new(
                "qwen-audio-realtime",
                "response.audio.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_St4s7RtpAmtuRKpKljEGz",
                    Type: "response.audio.delta",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDone = new(
                "qwen-audio-realtime",
                "response.audio.done",
                new AudioChatServerEvent(
                    EventId: "event_MxT9jZDZWYXIAdrzhd1mf",
                    Type: "response.audio.done",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta = new(
                "qwen-audio-realtime",
                "response.audio_transcript.delta",
                new AudioChatServerEvent(
                    EventId: "event_EPql1eZ6PnkFMrniPFlPE",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Delta: "哇"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta2 = new(
                "qwen-audio-realtime",
                "response.audio_transcript.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_MMFKMDsTZ3dfoadlP8MWH",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Delta: "？"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDone = new(
                "qwen-audio-realtime",
                "response.audio_transcript.done",
                new AudioChatServerEvent(
                    EventId: "event_M2Qox2Tfj5tydWscQNT45",
                    Type: "response.audio_transcript.done",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Transcript: "哇，2004年就成立啦，真的很有历史感呢！“代码改变世界”这句口号也特别有力量，感觉他们一直都很专注于用技术创造价值。看来你对这家企业很关注呀，是打算了解他们的最新动态，还是对某个具体项目感兴趣？"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartAdded = new(
                "qwen-audio-realtime",
                "response.content_part.added",
                new AudioChatServerEvent(
                    EventId: "event_NWlzjDAHrFXbLY8vwSxU7",
                    Type: "response.content_part.added",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Part: new AudioChatItemContent(Type: "audio", Text: string.Empty)));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartDone = new(
                "qwen-audio-realtime",
                "response.content_part.done",
                new AudioChatServerEvent(
                    EventId: "event_RpeE3NchkkpqwTnjFD6mv",
                    Type: "response.content_part.done",
                    ItemId: "item_XQIAT2GwQfKnNDVTNSzmJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Part: new AudioChatItemContent(
                        Type: "audio",
                        Text: "哇，2004年就成立啦，真的很有历史感呢！“代码改变世界”这句口号也特别有力量，感觉他们一直都很专注于用技术创造价值。看来你对这家企业很关注呀，是打算了解他们的最新动态，还是对某个具体项目感兴趣？")));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseCreated = new(
                "qwen-audio-realtime",
                "response.created",
                new AudioChatServerEvent(
                    EventId: "event_SMmhnTBKcjx4jjJTX3iVZ",
                    Type: "response.created",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_XQIAWhjAMHUYuuFRRLeCp",
                        Object = "realtime.response",
                        Status = "in_progress",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseDone = new(
                "qwen-audio-realtime",
                "response.done",
                new AudioChatServerEvent(
                    EventId: "event_JxzDNG2SzpEcoXVdl2Wgs",
                    Type: "response.done",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_XQIAWhjAMHUYuuFRRLeCp",
                        Object = "realtime.response",
                        Status = "completed",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>
                        {
                            new()
                            {
                                Id = "item_XQIAT2GwQfKnNDVTNSzmJ",
                                Object = "realtime.item",
                                Type = "message",
                                Status = "completed",
                                Role = "assistant",
                                Content = new List<AudioChatItemContent>
                                {
                                    new(
                                        Type: "audio",
                                        Transcript: "哇，2004年就成立啦，真的很有历史感呢！“代码改变世界”这句口号也特别有力量，感觉他们一直都很专注于用技术创造价值。看来你对这家企业很关注呀，是打算了解他们的最新动态，还是对某个具体项目感兴趣？")
                                }
                            }
                        },
                        Usage = new AudioChatUsage
                        {
                            TotalTokens = 591,
                            InputTokens = 304,
                            OutputTokens = 287,
                            InputTokensDetails = new AudioChatTokenDetails { TextTokens = 258, AudioTokens = 46 },
                            OutputTokensDetails = new AudioChatTokenDetails { TextTokens = 58, AudioTokens = 229 }
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemAdded = new(
                "qwen-audio-realtime",
                "response.output_item.added",
                new AudioChatServerEvent(
                    EventId: "event_EiWXala1KVWYmOWyh2Lwq",
                    Type: "response.output_item.added",
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Item: new AudioChatItem
                    {
                        Id = "item_XQIAT2GwQfKnNDVTNSzmJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemDone = new(
                "qwen-audio-realtime",
                "response.output_item.done",
                new AudioChatServerEvent(
                    EventId: "event_MCMyRvWS3az6zt8Qe4Ox4",
                    Type: "response.output_item.done",
                    OutputIndex: 0,
                    ResponseId: "resp_XQIAWhjAMHUYuuFRRLeCp",
                    Item: new AudioChatItem
                    {
                        Id = "item_XQIAT2GwQfKnNDVTNSzmJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>
                        {
                            new(
                                Type: "audio",
                                Text: "哇，2004年就成立啦，真的很有历史感呢！“代码改变世界”这句口号也特别有力量，感觉他们一直都很专注于用技术创造价值。看来你对这家企业很关注呀，是打算了解他们的最新动态，还是对某个具体项目感兴趣？")
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionCreated = new(
                "qwen-audio-realtime",
                "session.created",
                new AudioChatServerEvent(
                    EventId: "event_H5KKmVAbBoWgf1aYXTvNI",
                    Type: "session.created",
                    Session: new AudioChatSession
                    {
                        Id = "sess_XQIA4wVOAUEdv1CemANCh",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 800
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionUpdated = new(
                "qwen-audio-realtime",
                "session.updated",
                new AudioChatServerEvent(
                    EventId: "event_Ykm2rahCqk8FJn962Q9J7",
                    Type: "session.updated",
                    Session: new AudioChatSession
                    {
                        Id = "sess_XQIA4wVOAUEdv1CemANCh",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 500
                        }
                    }));
    }

    public static class AudioChatParams
    {
        private const string GroupName = "qwen-audio-realtime-params";

        // Client events. The SDK generates the event_id, tests replace it with the fixture value
        // before comparing the sent json.
        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioChatServerEvent(
                    EventId: "event_NdEXcKSJzsw6azfHE59n3",
                    Type: "session.created",
                    Session: new AudioChatSession
                    {
                        Id = "sess_CRtuda4gSkOQHA4OrdfTY",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 800
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioChatServerEvent(
                    EventId: "event_HrE6VEvBNnxDTaQ1YQJnx",
                    Type: "session.updated",
                    Session: new AudioChatSession
                    {
                        Id = "sess_CRtuda4gSkOQHA4OrdfTY",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        SpeechRate = 1.2f,
                        InputAudioTranscription = new AudioChatTranscription(
                            Model: "fun-asr",
                            Corpus: new AudioChatTranscriptionCorpus
                            {
                                Vocabulary = new Dictionary<string, int>
                                {
                                    ["博客园"] = 5,
                                    ["代码改变世界"] = 50
                                }
                            }),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 500
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStarted = new(
                GroupName,
                "input_audio_buffer.speech_started",
                new AudioChatServerEvent(
                    EventId: "event_JAOP5j3Tdl6JSXUl9IPLH",
                    Type: "input_audio_buffer.speech_started",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    AudioStartMs: 0));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStopped = new(
                GroupName,
                "input_audio_buffer.speech_stopped",
                new AudioChatServerEvent(
                    EventId: "event_QM83ix1NgBVCf3xsacUNO",
                    Type: "input_audio_buffer.speech_stopped",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    AudioEndMs: 3620));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferCommitted = new(
                GroupName,
                "input_audio_buffer.committed",
                new AudioChatServerEvent(
                    EventId: "event_REyqBiAjgJYQRQfQuicNJ",
                    Type: "input_audio_buffer.committed",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated = new(
                GroupName,
                "conversation.item.created",
                new AudioChatServerEvent(
                    EventId: "event_CRtuKh2B8mr69uiLxFUqD",
                    Type: "conversation.item.created",
                    Item: new AudioChatItem
                    {
                        Id = "item_CRtuSJ6cj94QIAkoQqcDY",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "user",
                        Content = new List<AudioChatItemContent> { new(Type: "input_audio") }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated2 = new(
                GroupName,
                "conversation.item.created-2",
                new AudioChatServerEvent(
                    EventId: "event_VnUSDFcjmACRGwK3EnO23",
                    Type: "conversation.item.created",
                    PreviousItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    Item: new AudioChatItem
                    {
                        Id = "item_CRtuXOPq3u9fdbxF75dTY",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta = new(
                GroupName,
                "conversation.item.input_audio_transcription.delta",
                new AudioChatServerEvent(
                    EventId: "event_W4zQ3bxVPjtRBbPTQq25D",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "驳",
                    Obfuscation: "PdXqf7GfiIIlcZ"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta2 = new(
                GroupName,
                "conversation.item.input_audio_transcription.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_Cz61xVC5DVRNKspT9sfpu",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "博客园成立于2004年，代码改编世界",
                    Obfuscation: "PXf7VXyf4iPiCc"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionCompleted = new(
                GroupName,
                "conversation.item.input_audio_transcription.completed",
                new AudioChatServerEvent(
                    EventId: "event_U1r2fgZgewIEjzLssRk17",
                    Type: "conversation.item.input_audio_transcription.completed",
                    ItemId: "item_CRtuSJ6cj94QIAkoQqcDY",
                    ContentIndex: 0,
                    Transcript: "博客园成立于2004年，代码改变世界。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseCreated = new(
                GroupName,
                "response.created",
                new AudioChatServerEvent(
                    EventId: "event_Fe82jBsawhfT7kLGbJGQp",
                    Type: "response.created",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_CRtuVNaJCHRQDNZsiIB8g",
                        Object = "realtime.response",
                        Status = "in_progress",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemAdded = new(
                GroupName,
                "response.output_item.added",
                new AudioChatServerEvent(
                    EventId: "event_IhXFJ6Vh9peV66yBxBb6K",
                    Type: "response.output_item.added",
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Item: new AudioChatItem
                    {
                        Id = "item_CRtuXOPq3u9fdbxF75dTY",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartAdded = new(
                GroupName,
                "response.content_part.added",
                new AudioChatServerEvent(
                    EventId: "event_NL351HrvEnj7wlUbPqgAW",
                    Type: "response.content_part.added",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Part: new AudioChatItemContent(Type: "audio", Text: string.Empty)));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta = new(
                GroupName,
                "response.audio_transcript.delta",
                new AudioChatServerEvent(
                    EventId: "event_QhXzZ5gLcvwnpLwMYMvNW",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Delta: "哇"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta2 = new(
                GroupName,
                "response.audio_transcript.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_VjQHhodYBMedyhrksgcJR",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Delta: "。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta = new(
                GroupName,
                "response.audio.delta",
                new AudioChatServerEvent(
                    EventId: "event_Te1wyTsf15Lz3xZxCBJuS",
                    Type: "response.audio.delta",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta2 = new(
                GroupName,
                "response.audio.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_HwbUwGRsL6W6XJwEOGQqQ",
                    Type: "response.audio.delta",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDone = new(
                GroupName,
                "response.audio_transcript.done",
                new AudioChatServerEvent(
                    EventId: "event_BU7cB3H7UKJNXCrwZEndw",
                    Type: "response.audio_transcript.done",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Transcript: "哇，2004 年呀，那时候博客园刚起步，真是见证了中国程序员成长的一段历史呢。代码确实能改变世界，看着大家从写代码到用代码改变生活，特别有成就感。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDone = new(
                GroupName,
                "response.audio.done",
                new AudioChatServerEvent(
                    EventId: "event_P3LDM4sEsKRRUagF7UAJZ",
                    Type: "response.audio.done",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartDone = new(
                GroupName,
                "response.content_part.done",
                new AudioChatServerEvent(
                    EventId: "event_L69ijjm22cnJZTcKjqG64",
                    Type: "response.content_part.done",
                    ItemId: "item_CRtuXOPq3u9fdbxF75dTY",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Part: new AudioChatItemContent(
                        Type: "audio",
                        Text: "哇，2004 年呀，那时候博客园刚起步，真是见证了中国程序员成长的一段历史呢。代码确实能改变世界，看着大家从写代码到用代码改变生活，特别有成就感。")));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemDone = new(
                GroupName,
                "response.output_item.done",
                new AudioChatServerEvent(
                    EventId: "event_SjeBAj57ca6pNeB4ZnwL9",
                    Type: "response.output_item.done",
                    OutputIndex: 0,
                    ResponseId: "resp_CRtuVNaJCHRQDNZsiIB8g",
                    Item: new AudioChatItem
                    {
                        Id = "item_CRtuXOPq3u9fdbxF75dTY",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>
                        {
                            new(
                                Type: "audio",
                                Text: "哇，2004 年呀，那时候博客园刚起步，真是见证了中国程序员成长的一段历史呢。代码确实能改变世界，看着大家从写代码到用代码改变生活，特别有成就感。")
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseDone = new(
                GroupName,
                "response.done",
                new AudioChatServerEvent(
                    EventId: "event_TtmBXTIJqBqvVSRuMpD6b",
                    Type: "response.done",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_CRtuVNaJCHRQDNZsiIB8g",
                        Object = "realtime.response",
                        Status = "completed",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>
                        {
                            new()
                            {
                                Id = "item_CRtuXOPq3u9fdbxF75dTY",
                                Object = "realtime.item",
                                Type = "message",
                                Status = "completed",
                                Role = "assistant",
                                Content = new List<AudioChatItemContent>
                                {
                                    new(
                                        Type: "audio",
                                        Transcript: "哇，2004 年呀，那时候博客园刚起步，真是见证了中国程序员成长的一段历史呢。代码确实能改变世界，看着大家从写代码到用代码改变生活，特别有成就感。")
                                }
                            }
                        },
                        Usage = new AudioChatUsage
                        {
                            TotalTokens = 525,
                            InputTokens = 304,
                            OutputTokens = 221,
                            InputTokensDetails = new AudioChatTokenDetails { TextTokens = 258, AudioTokens = 46 },
                            OutputTokensDetails = new AudioChatTokenDetails { TextTokens = 46, AudioTokens = 175 }
                        }
                    }));
    }

    public static class AudioChatSmartTurnV2
    {
        private const string GroupName = "qwen-audio-realtime-smart-turn-v2";

        // The public url of a 16kHz pcm wav: the session registers it as the voiceprint, the input
        // audio is the same recording followed by 4 seconds of silence
        public const string VoiceprintAudioUrl =
            "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav";

        // Client events. The SDK generates the event_id, tests replace it with the fixture value
        // before comparing the sent json.
        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioChatServerEvent(
                    EventId: "event_ItA4FDIb9ttHjcKv6fyuG",
                    Type: "session.created",
                    Session: new AudioChatSession
                    {
                        Id = "sess_UduugbsK98pGwu4wSDrna",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-realtime-plus",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian_v3.1",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 800
                        }
                    }));

        // the registration of the voiceprint answers the session.update first, the session.updated
        // follows; the registration completes once the audio is streaming
        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            VoiceprintAudioListInProgress = new(
                GroupName,
                "voiceprint_audio_list.in_progress",
                new AudioChatServerEvent(
                    EventId: "event_CywA49yAkWD2f7dLKjfow",
                    Type: "voiceprint_audio_list.in_progress",
                    ItemId: "vp_UduuYqbN6nwzFsOO7k9Y3"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionUpdated = new(
                GroupName,
                "session.updated",
                new AudioChatServerEvent(
                    EventId: "event_GsjxTBHSyKl6RcMXPVHNG",
                    Type: "session.updated",
                    Session: new AudioChatSession
                    {
                        Id = "sess_UduugbsK98pGwu4wSDrna",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.1-realtime-plus",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian_v3.1",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "smart_turn_v2",
                            Threshold = 0.5f,
                            SilenceDurationMs = 3000,
                            VoiceprintAudioUrls = new List<string> { VoiceprintAudioUrl }
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            VoiceprintAudioListCompleted = new(
                GroupName,
                "voiceprint_audio_list.completed",
                new AudioChatServerEvent(
                    EventId: "event_WAfl64GUcwnyEhEhZKr8t",
                    Type: "voiceprint_audio_list.completed",
                    ItemId: "vp_UduuYqbN6nwzFsOO7k9Y3"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStarted = new(
                GroupName,
                "input_audio_buffer.speech_started",
                new AudioChatServerEvent(
                    EventId: "event_JLqC7XHHnPuXWWRomuJv7",
                    Type: "input_audio_buffer.speech_started",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    AudioStartMs: 0));

        // the end of the speech lies at the end of the whole appended audio: the turn ends once
        // the server receives silence after the speech, the fixture audio carries 4 seconds of it
        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferSpeechStopped = new(
                GroupName,
                "input_audio_buffer.speech_stopped",
                new AudioChatServerEvent(
                    EventId: "event_Bkwx11zkaVbCFKLR7rg7C",
                    Type: "input_audio_buffer.speech_stopped",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    AudioEndMs: 10228));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferCommitted = new(
                GroupName,
                "input_audio_buffer.committed",
                new AudioChatServerEvent(
                    EventId: "event_G6Wmb2suQr7YxNbHm5cEk",
                    Type: "input_audio_buffer.committed",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated = new(
                GroupName,
                "conversation.item.created",
                new AudioChatServerEvent(
                    EventId: "event_UduuWYS66uZVi6Y2vm1kF",
                    Type: "conversation.item.created",
                    Item: new AudioChatItem
                    {
                        Id = "item_UduuJpWdpJ1uvMerWjnJE",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "user",
                        Content = new List<AudioChatItemContent> { new(Type: "input_audio") }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated2 = new(
                GroupName,
                "conversation.item.created-2",
                new AudioChatServerEvent(
                    EventId: "event_MWfy8PgkKa8L8RCzqLSUN",
                    Type: "conversation.item.created",
                    PreviousItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    Item: new AudioChatItem
                    {
                        Id = "item_UduuBkUetrDwxpGwEWUKT",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta = new(
                GroupName,
                "conversation.item.input_audio_transcription.delta",
                new AudioChatServerEvent(
                    EventId: "event_NdCbHtb1prvNSyxJWxsra",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "情",
                    Obfuscation: "KOAuTLXDoLwWEk"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta2 = new(
                GroupName,
                "conversation.item.input_audio_transcription.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_Ov8EXjLL2jzxlGW75y1GQ",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "请把7元项目的报告发给罗科，下周我们要上线悬殊系",
                    Obfuscation: "Eq6AAdT4ev8P3r"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionCompleted = new(
                GroupName,
                "conversation.item.input_audio_transcription.completed",
                new AudioChatServerEvent(
                    EventId: "event_RC6GknLtCulWSqLoXR1uj",
                    Type: "conversation.item.input_audio_transcription.completed",
                    ItemId: "item_UduuJpWdpJ1uvMerWjnJE",
                    ContentIndex: 0,
                    Transcript: "请把7元项目的报告发给罗科，下周我们要上线悬枢系统。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseCreated = new(
                GroupName,
                "response.created",
                new AudioChatServerEvent(
                    EventId: "event_QxF2y4KwMhXJxeT9PUloX",
                    Type: "response.created",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_HpupvTjlsrpAxYdgBRLCD",
                        Object = "realtime.response",
                        Status = "in_progress",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian_v3.1",
                        Output = new List<AudioChatItem>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemAdded = new(
                GroupName,
                "response.output_item.added",
                new AudioChatServerEvent(
                    EventId: "event_HpDXWmiMiBqSxgM1idSxe",
                    Type: "response.output_item.added",
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Item: new AudioChatItem
                    {
                        Id = "item_UduuBkUetrDwxpGwEWUKT",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartAdded = new(
                GroupName,
                "response.content_part.added",
                new AudioChatServerEvent(
                    EventId: "event_C2jCgRzsBk2zzVsVqMZ9F",
                    Type: "response.content_part.added",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Part: new AudioChatItemContent(Type: "audio", Text: string.Empty)));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta = new(
                GroupName,
                "response.audio_transcript.delta",
                new AudioChatServerEvent(
                    EventId: "event_VDOU43zS1STyNPp8PHA4Q",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Delta: "好的"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta2 = new(
                GroupName,
                "response.audio_transcript.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_BDBlNzbjXjYV82CvE6xRZ",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Delta: "？"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta = new(
                GroupName,
                "response.audio.delta",
                new AudioChatServerEvent(
                    EventId: "event_JdA1732SOQzfACoqkuUcY",
                    Type: "response.audio.delta",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta2 = new(
                GroupName,
                "response.audio.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_DqdT6nAjUC8d6nWjUyQoT",
                    Type: "response.audio.delta",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDone = new(
                GroupName,
                "response.audio_transcript.done",
                new AudioChatServerEvent(
                    EventId: "event_J2NgLLj2BOx5Sz658ii4g",
                    Type: "response.audio_transcript.done",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Transcript: "好的，我会把七元项目的报告发给罗科。不过，我暂时无法直接发送邮件或文件，需要你提供具体的发送方式（如邮箱地址、文件路径等）。另外，关于“下周上线悬殊系统”的安排，请确认是否需要我协助整理相关文档或提醒事项？"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDone = new(
                GroupName,
                "response.audio.done",
                new AudioChatServerEvent(
                    EventId: "event_InrEtZY8cpNZFAozEsiJW",
                    Type: "response.audio.done",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartDone = new(
                GroupName,
                "response.content_part.done",
                new AudioChatServerEvent(
                    EventId: "event_CtZnkN7rg8u84sEKnsIGG",
                    Type: "response.content_part.done",
                    ItemId: "item_UduuBkUetrDwxpGwEWUKT",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Part: new AudioChatItemContent(Type: "audio", Text: "好的，我会把七元项目的报告发给罗科。不过，我暂时无法直接发送邮件或文件，需要你提供具体的发送方式（如邮箱地址、文件路径等）。另外，关于“下周上线悬殊系统”的安排，请确认是否需要我协助整理相关文档或提醒事项？")));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemDone = new(
                GroupName,
                "response.output_item.done",
                new AudioChatServerEvent(
                    EventId: "event_NbpaxpvJBrSyJhrQUOpP6",
                    Type: "response.output_item.done",
                    OutputIndex: 0,
                    ResponseId: "resp_HpupvTjlsrpAxYdgBRLCD",
                    Item: new AudioChatItem
                    {
                        Id = "item_UduuBkUetrDwxpGwEWUKT",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>
                        {
                            new(
                                Type: "audio",
                                Text: "好的，我会把七元项目的报告发给罗科。不过，我暂时无法直接发送邮件或文件，需要你提供具体的发送方式（如邮箱地址、文件路径等）。另外，关于“下周上线悬殊系统”的安排，请确认是否需要我协助整理相关文档或提醒事项？")
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseDone = new(
                GroupName,
                "response.done",
                new AudioChatServerEvent(
                    EventId: "event_LUaKjZCY17m4rKfgx8dGB",
                    Type: "response.done",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_HpupvTjlsrpAxYdgBRLCD",
                        Object = "realtime.response",
                        Status = "completed",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian_v3.1",
                        Output = new List<AudioChatItem>
                        {
                            new()
                            {
                                Id = "item_UduuBkUetrDwxpGwEWUKT",
                                Object = "realtime.item",
                                Type = "message",
                                Status = "completed",
                                Role = "assistant",
                                Content = new List<AudioChatItemContent>
                                {
                                    new(
                                        Type: "audio",
                                        Transcript: "好的，我会把七元项目的报告发给罗科。不过，我暂时无法直接发送邮件或文件，需要你提供具体的发送方式（如邮箱地址、文件路径等）。另外，关于“下周上线悬殊系统”的安排，请确认是否需要我协助整理相关文档或提醒事项？")
                                }
                            }
                        },
                        Usage = new AudioChatUsage
                        {
                            TotalTokens = 651,
                            InputTokens = 351,
                            OutputTokens = 300,
                            InputTokensDetails = new AudioChatTokenDetails { TextTokens = 257, AudioTokens = 94 },
                            OutputTokensDetails = new AudioChatTokenDetails { TextTokens = 60, AudioTokens = 240 }
                        }
                    }));
    }

    // The session.update is rejected: speech_rate out of range. The input pcm of the group is a
    // placeholder the replay script requires, the session never reaches the audio.
    public static class AudioChatInvalidSpeechRate
    {
        private const string GroupName = "qwen-audio-realtime-invalid-speech-rate";

        // Client events. The SDK generates the event_id, tests replace it with the fixture value
        // before comparing the sent json.
        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionCreated = new(
                GroupName,
                "session.created",
                new AudioChatServerEvent(
                    EventId: "event_GJvO75fu8XRGFQ2aoUCQV",
                    Type: "session.created",
                    Session: new AudioChatSession
                    {
                        Id = "sess_Og7fY1Nu81MDz5tNZnoiY",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 800
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ServerError = new(
                GroupName,
                "error",
                new AudioChatServerEvent(
                    EventId: "event_DDGTOpxisg1Zb8WqEGgWZ",
                    Type: "error",
                    Error: new AudioChatError
                    {
                        Type = "invalid_request_error",
                        Code = "invalid_value",
                        Message = "speech_rate must be between 0.5 and 2.0, got 2.5.",
                        Param = "session.update"
                    }));
    }

    public static class AudioChatManual
    {
        private const string GroupName = "qwen-audio-realtime-manual";

        public static readonly SocketMessageSnapshot SessionUpdate = new(GroupName, "session-update");

        public static readonly SocketMessageSnapshot CommitAudio = new(GroupName, "commit-audio");

        public static readonly SocketMessageSnapshot ResponseCreate = new(GroupName, "response-create");

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated = new(
                "qwen-audio-realtime-manual",
                "conversation.item.created",
                new AudioChatServerEvent(
                    EventId: "event_BTciJ61pIyNZhbB23OT6r",
                    Type: "conversation.item.created",
                    Item: new AudioChatItem
                    {
                        Id = "item_BTciV4aTVORfmQSXuogNm",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "user",
                        Content = new List<AudioChatItemContent> { new(Type: "input_audio") }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemCreated2 = new(
                "qwen-audio-realtime-manual",
                "conversation.item.created-2",
                new AudioChatServerEvent(
                    EventId: "event_C8L9H7VDgavmOTWpnwtn3",
                    Type: "conversation.item.created",
                    PreviousItemId: "item_BTciV4aTVORfmQSXuogNm",
                    Item: new AudioChatItem
                    {
                        Id = "item_BTciU9CfDIRXyf6BjSZOJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionCompleted = new(
                "qwen-audio-realtime-manual",
                "conversation.item.input_audio_transcription.completed",
                new AudioChatServerEvent(
                    EventId: "event_RB6SuOM8e251Dp8KWRvTA",
                    Type: "conversation.item.input_audio_transcription.completed",
                    ItemId: "item_BTciV4aTVORfmQSXuogNm",
                    ContentIndex: 0,
                    Transcript: "博客园成立于2004年，代码改变世界。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta = new(
                "qwen-audio-realtime-manual",
                "conversation.item.input_audio_transcription.delta",
                new AudioChatServerEvent(
                    EventId: "event_IXfk7Y8fwmBGa6p4wPMhi",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_BTciV4aTVORfmQSXuogNm",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "驳",
                    Obfuscation: "EjPgAfu4fed4sm"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ConversationItemInputAudioTranscriptionDelta2 = new(
                "qwen-audio-realtime-manual",
                "conversation.item.input_audio_transcription.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_Py8LZ11xHEzABHjtGjuR1",
                    Type: "conversation.item.input_audio_transcription.delta",
                    ItemId: "item_BTciV4aTVORfmQSXuogNm",
                    ContentIndex: 0,
                    Text: string.Empty,
                    Stash: "博客园成立于2004年，代码改编世界",
                    Obfuscation: "X6YGWcVxuNidZn"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            InputAudioBufferCommitted = new(
                "qwen-audio-realtime-manual",
                "input_audio_buffer.committed",
                new AudioChatServerEvent(
                    EventId: "event_YnDG9xTCePf2QnBTUSXPG",
                    Type: "input_audio_buffer.committed",
                    ItemId: "item_BTciV4aTVORfmQSXuogNm"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta = new(
                "qwen-audio-realtime-manual",
                "response.audio.delta",
                new AudioChatServerEvent(
                    EventId: "event_QNVRKtDtU6ijl2BE3KoHW",
                    Type: "response.audio.delta",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDelta2 = new(
                "qwen-audio-realtime-manual",
                "response.audio.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_K3trXKTQLb8ZXRSizRUAo",
                    Type: "response.audio.delta",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Delta: "<base64>"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioDone = new(
                "qwen-audio-realtime-manual",
                "response.audio.done",
                new AudioChatServerEvent(
                    EventId: "event_NulXo8HjDBv5wjZyo7Wtp",
                    Type: "response.audio.done",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta = new(
                "qwen-audio-realtime-manual",
                "response.audio_transcript.delta",
                new AudioChatServerEvent(
                    EventId: "event_ZfPJ5S3dEpVCgqzdAPBBj",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Delta: "哇"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDelta2 = new(
                "qwen-audio-realtime-manual",
                "response.audio_transcript.delta-2",
                new AudioChatServerEvent(
                    EventId: "event_RuhXuuHdqEtV9YPJ8UkoU",
                    Type: "response.audio_transcript.delta",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Delta: "。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseAudioTranscriptDone = new(
                "qwen-audio-realtime-manual",
                "response.audio_transcript.done",
                new AudioChatServerEvent(
                    EventId: "event_PgsK5o9JG7p12QSLqO4C9",
                    Type: "response.audio_transcript.done",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Transcript: "哇，2004年就开始啦，那时候互联网刚火起来没多久呢。博客园确实是个老牌的开发者社区，很多程序员都在这里分享代码心得，互相学习，氛围一直挺好的。"));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartAdded = new(
                "qwen-audio-realtime-manual",
                "response.content_part.added",
                new AudioChatServerEvent(
                    EventId: "event_VckyNJ2hTFOHipNtYqwav",
                    Type: "response.content_part.added",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Part: new AudioChatItemContent(Type: "audio", Text: string.Empty)));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseContentPartDone = new(
                "qwen-audio-realtime-manual",
                "response.content_part.done",
                new AudioChatServerEvent(
                    EventId: "event_Jvk64Rq19d6I8O3xPCNWj",
                    Type: "response.content_part.done",
                    ItemId: "item_BTciU9CfDIRXyf6BjSZOJ",
                    ContentIndex: 0,
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Part: new AudioChatItemContent(
                        Type: "audio",
                        Text: "哇，2004年就开始啦，那时候互联网刚火起来没多久呢。博客园确实是个老牌的开发者社区，很多程序员都在这里分享代码心得，互相学习，氛围一直挺好的。")));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseCreated = new(
                "qwen-audio-realtime-manual",
                "response.created",
                new AudioChatServerEvent(
                    EventId: "event_De1FDhZXbFvWEvOxpXn4I",
                    Type: "response.created",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_BTciYRb4grCEdXTEt4O7n",
                        Object = "realtime.response",
                        Status = "in_progress",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseDone = new(
                "qwen-audio-realtime-manual",
                "response.done",
                new AudioChatServerEvent(
                    EventId: "event_MkbmfbWzgFPSKCpAvzuBk",
                    Type: "response.done",
                    Response: new AudioChatResponse
                    {
                        Id = "resp_BTciYRb4grCEdXTEt4O7n",
                        Object = "realtime.response",
                        Status = "completed",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        Output = new List<AudioChatItem>
                        {
                            new()
                            {
                                Id = "item_BTciU9CfDIRXyf6BjSZOJ",
                                Object = "realtime.item",
                                Type = "message",
                                Status = "completed",
                                Role = "assistant",
                                Content = new List<AudioChatItemContent>
                                {
                                    new(
                                        Type: "audio",
                                        Transcript: "哇，2004年就开始啦，那时候互联网刚火起来没多久呢。博客园确实是个老牌的开发者社区，很多程序员都在这里分享代码心得，互相学习，氛围一直挺好的。")
                                }
                            }
                        },
                        Usage = new AudioChatUsage
                        {
                            TotalTokens = 526,
                            InputTokens = 307,
                            OutputTokens = 219,
                            InputTokensDetails = new AudioChatTokenDetails { TextTokens = 258, AudioTokens = 49 },
                            OutputTokensDetails = new AudioChatTokenDetails { TextTokens = 41, AudioTokens = 178 }
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemAdded = new(
                "qwen-audio-realtime-manual",
                "response.output_item.added",
                new AudioChatServerEvent(
                    EventId: "event_Ml1bjPEHRgqvdGzUB23eu",
                    Type: "response.output_item.added",
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Item: new AudioChatItem
                    {
                        Id = "item_BTciU9CfDIRXyf6BjSZOJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "in_progress",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>()
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            ResponseOutputItemDone = new(
                "qwen-audio-realtime-manual",
                "response.output_item.done",
                new AudioChatServerEvent(
                    EventId: "event_ZuvgbpY6bvRErerstRFdb",
                    Type: "response.output_item.done",
                    OutputIndex: 0,
                    ResponseId: "resp_BTciYRb4grCEdXTEt4O7n",
                    Item: new AudioChatItem
                    {
                        Id = "item_BTciU9CfDIRXyf6BjSZOJ",
                        Object = "realtime.item",
                        Type = "message",
                        Status = "completed",
                        Role = "assistant",
                        Content = new List<AudioChatItemContent>
                        {
                            new(
                                Type: "audio",
                                Text: "哇，2004年就开始啦，那时候互联网刚火起来没多久呢。博客园确实是个老牌的开发者社区，很多程序员都在这里分享代码心得，互相学习，氛围一直挺好的。")
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionCreated = new(
                "qwen-audio-realtime-manual",
                "session.created",
                new AudioChatServerEvent(
                    EventId: "event_HFeDyCaDZEmpfGVJWC2Pg",
                    Type: "session.created",
                    Session: new AudioChatSession
                    {
                        Id = "sess_BTci2RPSOjcVPRThOjA3w",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = new AudioChatTurnDetection
                        {
                            Type = "server_vad",
                            Threshold = 0.5f,
                            SilenceDurationMs = 800
                        }
                    }));

        public static readonly SocketMessageSnapshot<AudioChatServerEvent>
            SessionUpdated = new(
                "qwen-audio-realtime-manual",
                "session.updated",
                new AudioChatServerEvent(
                    EventId: "event_YOYbzPVH54WGxiZ4Siek4",
                    Type: "session.updated",
                    Session: new AudioChatSession
                    {
                        Id = "sess_BTci2RPSOjcVPRThOjA3w",
                        Object = "realtime.session",
                        Model = "qwen-audio-3.0-realtime-flash",
                        Modalities = new List<string> { "text", "audio" },
                        Voice = "longanqian",
                        InputAudioTranscription = new AudioChatTranscription(Model: "fun-asr"),
                        TurnDetection = null // the push-to-talk mode is acknowledged without the member
                    }));
    }
}
