using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class MicrosoftExtensionsAi
    {
        public static readonly AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>
            SingleChatClientMessage = new(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input =
                        new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage> { TextChatMessage.User("请问 1+1 是多少？") }
                        },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "message",
                        Seed = 1234,
                        MaxTokens = 1500,
                        TopP = 0.8f,
                        TopK = 100,
                        RepetitionPenalty = 1.1f,
                        Temperature = 0.85f,
                        ToolChoice = ToolChoice.AutoChoice
                    }
                },
                new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                {
                    Output = new TextGenerationOutput
                    {
                        Choices =
                            new List<TextGenerationChoice>
                            {
                                new()
                                {
                                    FinishReason = "stop",
                                    Message = TextChatMessage.Assistant(
                                        "1+1 等于 2。这是最基本的数学加法之一，在十进制计数体系中，任何两个相同的数字相加都等于该数字的二倍。")
                                }
                            }
                    },
                    RequestId = "e764bfe3-c0b7-97a0-ae57-cd99e1580960",
                    Usage = new TextGenerationTokenUsage
                    {
                        TotalTokens = 47,
                        OutputTokens = 39,
                        InputTokens = 8
                    }
                });

        public static readonly AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>
            SingleMessageChatClientIncremental = new(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input =
                        new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage> { TextChatMessage.User("请问 1+1 是多少？") }
                        },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "message",
                        Seed = 1234,
                        MaxTokens = 1500,
                        TopP = 0.8f,
                        TopK = 100,
                        RepetitionPenalty = 1.1f,
                        Temperature = 0.85f,
                        Stop = new[] { "你好" },
                        IncrementalOutput = true,
                        ToolChoice = ToolChoice.AutoChoice
                    }
                },
                new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                {
                    Output = new TextGenerationOutput
                    {
                        Choices =
                            new List<TextGenerationChoice>
                            {
                                new()
                                {
                                    FinishReason = "stop",
                                    Message = TextChatMessage.Assistant(
                                        "1+1 等于 2。这是最基本的数学加法之一，在十进制计数体系中，任何情况下 1 加上另一个 1 的结果都是 2。")
                                }
                            }
                    },
                    RequestId = "d272255f-82d7-9cc7-93c5-17ff77024349",
                    Usage = new TextGenerationTokenUsage
                    {
                        TotalTokens = 48,
                        OutputTokens = 40,
                        InputTokens = 8
                    }
                });

        public static readonly AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>
            SingleChatClientMessageWithToolChoiceNone = new(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input =
                        new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage> { TextChatMessage.User("杭州现在的天气如何？") }
                        },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "message",
                        Tools = new List<ToolDefinition>
                        {
                            new(
                                "function",
                                new FunctionDefinition(
                                    "GetWeather",
                                    string.Empty,
                                    GetCurrentWeatherParametersSchema))
                        },
                        ToolChoice = ToolChoice.NoneChoice
                    }
                },
                new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                {
                    Output = new TextGenerationOutput
                    {
                        Choices =
                            new List<TextGenerationChoice>
                            {
                                new()
                                {
                                    FinishReason = "stop",
                                    Message = TextChatMessage.Assistant("今天杭州大部多云，气温 18 摄氏度，适合外出活动。")
                                }
                            }
                    },
                    RequestId = "a3f4e0f1-c0f5-97a1-b211-0dcba4a4b405",
                    Usage = new TextGenerationTokenUsage
                    {
                        TotalTokens = 66,
                        OutputTokens = 14,
                        InputTokens = 52
                    }
                });

        public static readonly
            SdkMessageSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> ToolCallFirstRound =
                new(
                    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
                    {
                        Model = "qwen-plus",
                        Input = new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage>() { TextChatMessage.User("杭州上海现在的天气如何？"), }
                        },
                        Parameters = new TextGenerationParameters
                        {
                            ResultFormat = "message",
                            Seed = 6999,
                            IncrementalOutput = true,
                            Tools = new List<ToolDefinition>
                            {
                                new(
                                    "function",
                                    new FunctionDefinition(
                                        "GetWeather",
                                        string.Empty,
                                        GetCurrentWeatherParametersSchema))
                            },
                            ParallelToolCalls = true,
                            ToolChoice = ToolChoice.AutoChoice
                        }
                    },
                    new List<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>()
                    {
                        new()
                        {
                            Output = new TextGenerationOutput()
                            {
                                Choices = new List<TextGenerationChoice>()
                                {
                                    new()
                                    {
                                        Message = new TextChatMessage(
                                            "assistant",
                                            string.Empty,
                                            toolCalls: new List<ToolCall>()
                                            {
                                                new(
                                                    "call_29a870e7106f45deb8add3",
                                                    "function",
                                                    0,
                                                    new FunctionCall(
                                                        "GetWeather",
                                                        "{\"location\": \""))
                                            })
                                    }
                                }
                            },
                            RequestId = "98b76af4-4c9f-9397-af42-500425556f95",
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 250,
                                OutputTokens = 16,
                                TotalTokens = 266,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(0)
                            }
                        },
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new()
                                    {
                                        Message = new TextChatMessage(
                                            "assistant",
                                            string.Empty,
                                            toolCalls: new List<ToolCall>
                                            {
                                                new(
                                                    string.Empty,
                                                    "function",
                                                    0,
                                                    new FunctionCall { Arguments = "浙江省杭州市\"}" })
                                            })
                                    }
                                }
                            },
                            RequestId = "98b76af4-4c9f-9397-af42-500425556f95",
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 250,
                                OutputTokens = 22,
                                TotalTokens = 272,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(0)
                            }
                        },
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new()
                                    {
                                        Message = new TextChatMessage(
                                            "assistant",
                                            string.Empty,
                                            toolCalls: new List<ToolCall>
                                            {
                                                new(
                                                    "call_026e44bb31a74266949a20",
                                                    "function",
                                                    1,
                                                    new FunctionCall(
                                                        "GetWeather",
                                                        "{\"location\":"))
                                            })
                                    }
                                }
                            },
                            RequestId = "98b76af4-4c9f-9397-af42-500425556f95",
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 250,
                                OutputTokens = 34,
                                TotalTokens = 284,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(0)
                            }
                        },
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new()
                                    {
                                        FinishReason = "tool_calls",
                                        Message = new TextChatMessage(
                                            "assistant",
                                            string.Empty,
                                            toolCalls: new List<ToolCall>
                                            {
                                                new(
                                                    string.Empty,
                                                    "function",
                                                    1,
                                                    new FunctionCall { Arguments = " \"上海市\"}" })
                                            })
                                    }
                                }
                            },
                            RequestId = "98b76af4-4c9f-9397-af42-500425556f95",
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 250,
                                OutputTokens = 37,
                                TotalTokens = 287,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(0)
                            }
                        },
                    });

        public static readonly
            SdkMessageSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> ToolCallSecondRound =
                new(
                    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                    {
                        Model = "qwen-plus",
                        Input = new TextGenerationInput
                        {
                            Messages =
                                new List<TextChatMessage>
                                {
                                    TextChatMessage.User("杭州上海现在的天气如何？"),
                                    TextChatMessage.Assistant(
                                        string.Empty,
                                        toolCalls: new List<ToolCall>()
                                        {
                                            new(
                                                "call_29a870e7106f45deb8add3",
                                                "function",
                                                0,
                                                new FunctionCall(
                                                    "GetWeather",
                                                    "{\"location\":\"浙江省杭州市\"}")),
                                            new(
                                                "call_026e44bb31a74266949a20",
                                                "function",
                                                1,
                                                new FunctionCall(
                                                    "GetWeather",
                                                    "{\"location\":\"上海市\"}")),
                                        }),
                                    TextChatMessage.Tool("\"大部多云\"", "call_29a870e7106f45deb8add3"),
                                    TextChatMessage.Tool("\"大部多云\"", "call_026e44bb31a74266949a20")
                                }
                        },
                        Parameters = new TextGenerationParameters
                        {
                            ResultFormat = "message",
                            Seed = 6999,
                            IncrementalOutput = true,
                            Tools = new List<ToolDefinition>
                            {
                                new(
                                    "function",
                                    new FunctionDefinition(
                                        "GetWeather",
                                        string.Empty,
                                        GetCurrentWeatherParametersSchema))
                            },
                            ParallelToolCalls = true,
                            ToolChoice = ToolChoice.AutoChoice
                        }
                    },
                    new List<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>()
                    {
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices =
                                    new List<TextGenerationChoice>
                                    {
                                        new()
                                        {
                                            FinishReason = "stop",
                                            Message =
                                                TextChatMessage.Assistant(
                                                    "目前杭州和上海的天气情况如下：\n\n- **杭州**：大部多云，气温为18℃。\n- **上海**：多云转小雨，气温为19℃。\n\n请注意天气变化，出门携带雨具以防下雨。")
                                        }
                                    }
                            },
                            RequestId = "dd51401b-146e-42a0-96d9-4067a5fac75a",
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 283,
                                OutputTokens = 53,
                                TotalTokens = 336,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(0)
                            }
                        }
                    });

        public static readonly
            SdkMessageSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
                ModelResponse<MultimodalOutput, MultimodalTokenUsage>> MultimodalToolCallFirstRound =
                new(
                    new ModelRequest<MultimodalInput, IMultimodalParameters>()
                    {
                        Model = "qwen3.6-plus",
                        Input = new MultimodalInput
                        {
                            Messages = new List<MultimodalMessage>()
                            {
                                MultimodalMessage.User(
                                    new List<MultimodalMessageContent>()
                                    {
                                        MultimodalMessageContent.TextContent("杭州上海现在的天气如何")
                                    })
                            }
                        },
                        Parameters = new MultimodalParameters()
                        {
                            IncrementalOutput = true,
                            Tools = new List<ToolDefinition>
                            {
                                new(
                                    "function",
                                    new FunctionDefinition(
                                        "GetWeather",
                                        string.Empty,
                                        GetCurrentWeatherParametersSchema))
                            },
                            ParallelToolCalls = true,
                            ToolChoice = ToolChoice.AutoChoice
                        }
                    },
                    new List<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>
                    {
                        new()
                        {
                            Output =
                                MultimodalAssistantReply(
                                    "用户现在需要先获取杭州和上海现在的天气，才能基于天气编故事。所以第一步要调用get_current_weather工具，分别获取杭州和上海的天气。先处理杭州的，参数location设为“浙江省杭州市”。"),
                            RequestId = "0d95e615-418d-97a1-9302-ff622a7ceead",
                            Usage = new MultimodalTokenUsage()
                            {
                                InputTokensDetails =
                                    new MultimodalInputTokenDetails(ImageTokens: 2503, TextTokens: 304),
                                ImageTokens = 2503,
                                InputTokens = 2807,
                                OutputTokens = 50,
                                TotalTokens = 2857,
                                OutputTokensDetails = new MultimodalOutputTokenDetails(38, 12),
                                PromptTokensDetails = new MultimodalPromptTokenDetails()
                            }
                        },
                        new()
                        {
                            Output = MultimodalAssistantReply(
                                toolCalls: new List<ToolCall>
                                {
                                    new(
                                        "call_aa99ad078f294a3d81da41d7",
                                        "function",
                                        0,
                                        new FunctionCall(
                                            "GetWeather",
                                            "{\"location\": \"浙江省杭州市\"}")),
                                    new(
                                        "call_aa8b6311567847e197e6ca7f",
                                        "function",
                                        1,
                                        new FunctionCall(
                                            "GetWeather",
                                            "{\"location\": \"上海市\"}"))
                                },
                                finishReason: "tool_calls"),
                            RequestId = "0d95e615-418d-97a1-9302-ff622a7ceead",
                            Usage = new MultimodalTokenUsage()
                            {
                                InputTokensDetails =
                                    new MultimodalInputTokenDetails(ImageTokens: 2503, TextTokens: 304),
                                PromptTokensDetails = new(),
                                OutputTokensDetails =
                                    new MultimodalOutputTokenDetails(ReasoningTokens: 38, TextTokens: 65),
                                ImageTokens = 2503,
                                TotalTokens = 2910,
                                InputTokens = 2807,
                                OutputTokens = 103
                            }
                        },
                    });

        public static readonly
            SdkMessageSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
                ModelResponse<MultimodalOutput, MultimodalTokenUsage>> MultimodalToolCallSecondRound =
                new(
                    new ModelRequest<MultimodalInput, IMultimodalParameters>()
                    {
                        Model = "qwen3.6-plus",
                        Input = new MultimodalInput
                        {
                            Messages = new List<MultimodalMessage>()
                            {
                                MultimodalMessage.User(
                                    new List<MultimodalMessageContent>()
                                    {
                                        MultimodalMessageContent.TextContent("杭州上海现在的天气如何")
                                    }),
                                MultimodalMessage.Assistant(
                                    new List<MultimodalMessageContent>(),
                                    // the thinking of the first round goes back with the tool calls
                                    "用户现在需要先获取杭州和上海现在的天气，才能基于天气编故事。所以第一步要调用get_current_weather工具，分别获取杭州和上海的天气。先处理杭州的，参数location设为“浙江省杭州市”。",
                                    new List<ToolCall>
                                    {
                                        new(
                                            "call_aa99ad078f294a3d81da41d7",
                                            "function",
                                            0,
                                            new FunctionCall(
                                                "GetWeather",
                                                "{\"location\":\"浙江省杭州市\"}")),
                                        new(
                                            "call_aa8b6311567847e197e6ca7f",
                                            "function",
                                            1,
                                            new FunctionCall(
                                                "GetWeather",
                                                "{\"location\":\"上海市\"}"))
                                    }),
                                MultimodalMessage.Tool(
                                    new List<MultimodalMessageContent>
                                    {
                                        MultimodalMessageContent.TextContent("\"大部多云\"")
                                    },
                                    "call_aa99ad078f294a3d81da41d7"),
                                MultimodalMessage.Tool(
                                    new List<MultimodalMessageContent> { MultimodalMessageContent.TextContent("\"大部多云\"") },
                                    "call_aa8b6311567847e197e6ca7f")
                            }
                        },
                        Parameters = new MultimodalParameters()
                        {
                            IncrementalOutput = true,
                            Tools = new List<ToolDefinition>
                            {
                                new(
                                    "function",
                                    new FunctionDefinition(
                                        "GetWeather",
                                        string.Empty,
                                        GetCurrentWeatherParametersSchema))
                            },
                            ParallelToolCalls = true,
                            ToolChoice = ToolChoice.AutoChoice
                        }
                    },
                    new List<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>
                    {
                        new()
                        {
                            Output = MultimodalAssistantReply(
                                "用户需要编写一个基于图片的小故事，参考杭州和上海的天气，并且字数限制在 100 字以内。\n\n1.  **整合信息**：\n    *   **图片内容**：海边、沙滩、夕阳（或清晨的阳光）、金毛犬、年轻女性、握手动作、轻松愉快。\n    *   **天气信息**：杭州是“大部多云”，上海是“晴”。\n    *   **关联逻辑**：图片中的场景明显是海边（沙滩），而上海离海比较近（虽然图片不一定是在上海拍的，但在地理认知上上海和海边关联性更强，且上海是晴天，与图片中阳光明媚的氛围更吻合）。杭州是多云，可以作为故事的背景对比，比如“逃离”多云的杭州去上海看海。\n\n2.  **构思情节**：\n    *   主角：图中的女孩和金毛。\n    *   起因：杭州天气多云，有些沉闷，或者只是想去海边玩。\n    *   经过：带着金毛去了上海（或者在上海的海边），因为上海是晴天。\n    *   高潮/结局：在上海的金色沙滩上，享受阳光，和金毛握手互动，非常开心。\n\n3.  **草拟文本 (Draft 1)**：\n    杭州的大部多云让人有些慵懒，我们便驱车前往上海，去追逐那里的晴朗。当双脚踩上上海温热的沙滩，金色的阳光正好洒下。金毛犬兴奋地举起爪子和我握手，海风轻拂，这惬意的午后，是属于我们最好的时光。\n\n4.  **修改与润色 (Draft 2 - 更加精炼，强调天气对比)**：\n    告别杭州的多云，我们一路向东，奔赴上海的晴朗。金色的阳光洒满上海的海滩，海风温暖。我坐在沙滩上，看着金毛兴奋地举起爪子与我“握手”。此刻没有城市的喧嚣，只有我们和这治愈的阳光，这就是最完美的周末。\n\n5.  **字数检查**：\n    “告别杭州的多云，我们一路向东，奔赴上海的晴朗。金色的阳光洒满上海的海滩，海风温暖。我坐在沙滩上，看着金毛兴奋地举起爪子与我“握手”。此刻没有城市的喧嚣，只有我们和这治愈的阳光，这就是最完美的周末。” -> 大约 85 字。\n\n6.  **最终定稿**：\n    告别杭州的多云，我们驱车奔赴上海的晴朗。金色的夕阳洒满海滩，海风微暖。我坐在沙滩上，看着金毛兴奋地举起爪子与我“握手”击掌。此刻远离喧嚣，只有我们和治愈的阳光，这就是"),
                            RequestId = "87e6587a-71a3-98ba-89a3-23151746e292",
                            Usage = new MultimodalTokenUsage()
                            {
                                InputTokensDetails =
                                    new MultimodalInputTokenDetails(ImageTokens: 2503, TextTokens: 388),
                                ImageTokens = 2503,
                                InputTokens = 2891,
                                OutputTokens = 556,
                                TotalTokens = 3447,
                                OutputTokensDetails = new MultimodalOutputTokenDetails(556, 0),
                                PromptTokensDetails = new MultimodalPromptTokenDetails()
                            }
                        },
                        new()
                        {
                            Output = MultimodalAssistantReply("最完美的周末。", "告别杭州"),
                            RequestId = "87e6587a-71a3-98ba-89a3-23151746e292",
                            Usage = new MultimodalTokenUsage()
                            {
                                InputTokensDetails =
                                    new MultimodalInputTokenDetails(ImageTokens: 2503, TextTokens: 388),
                                ImageTokens = 2503,
                                InputTokens = 2891,
                                OutputTokens = 565,
                                TotalTokens = 3456,
                                OutputTokensDetails = new MultimodalOutputTokenDetails(556, 9),
                                PromptTokensDetails = new MultimodalPromptTokenDetails()
                            }
                        },
                        new()
                        {
                            Output = MultimodalAssistantReply(text: "的多云，我们驱车奔赴上海的晴朗。金色的阳光洒满海滩，海风微暖。我坐在沙滩上，看着金毛兴奋地举起爪子与我“握手”击掌。此刻远离喧嚣，只有我们和治愈的暖阳，这就是最完美的周末。"),
                            RequestId = "87e6587a-71a3-98ba-89a3-23151746e292",
                            Usage = new MultimodalTokenUsage()
                            {
                                InputTokensDetails =
                                    new MultimodalInputTokenDetails(ImageTokens: 2503, TextTokens: 388),
                                PromptTokensDetails = new(),
                                OutputTokensDetails =
                                    new MultimodalOutputTokenDetails(ReasoningTokens: 556, TextTokens: 64),
                                ImageTokens = 2503,
                                TotalTokens = 3511,
                                InputTokens = 2891,
                                OutputTokens = 620
                            }
                        },
                    });

        public static readonly
            AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> TextMessageWithFullTokenUsage =
                new(
                    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                    {
                        Model = "qwen-plus",
                        Input = new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage> { TextChatMessage.User("hi") }
                        },
                        Parameters = new TextGenerationParameters { ResultFormat = "message" }
                    },
                    new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                    {
                        Output = new TextGenerationOutput
                        {
                            Choices = new List<TextGenerationChoice>
                            {
                                new() { FinishReason = "stop", Message = TextChatMessage.Assistant("ok") }
                            }
                        },
                        Usage = new TextGenerationTokenUsage
                        {
                            InputTokens = 10,
                            OutputTokens = 5,
                            TotalTokens = 15,
                            PromptTokensDetails = new TextGenerationPromptTokenDetails(CachedTokens: 3),
                            OutputTokensDetails = new TextGenerationOutputTokenDetails(ReasoningTokens: 2, TextTokens: 5),
                            Plugins = new DashScopePluginUsages(new DashScopeSearchPluginUsage(1, "standard"))
                        }
                    });

        public static readonly
            AiClientSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
                ModelResponse<MultimodalOutput, MultimodalTokenUsage>> MultimodalMessageWithFullTokenUsage =
                new(
                    new ModelRequest<MultimodalInput, IMultimodalParameters>
                    {
                        Model = "qwen3.8-flash",
                        Input = new MultimodalInput
                        {
                            Messages = new List<MultimodalMessage>
                            {
                                MultimodalMessage.User(
                                    new List<MultimodalMessageContent> { MultimodalMessageContent.TextContent("hi") })
                            }
                        },
                        Parameters = new MultimodalParameters()
                    },
                    new ModelResponse<MultimodalOutput, MultimodalTokenUsage>
                    {
                        Output = MultimodalAssistantReply(text: "ok", finishReason: "stop"),
                        Usage = new MultimodalTokenUsage
                        {
                            InputTokens = 10,
                            ImageTokens = 4,
                            OutputTokens = 5,
                            TotalTokens = 15,
                            PromptTokensDetails = new MultimodalPromptTokenDetails(CachedTokens: 3),
                            OutputTokensDetails = new MultimodalOutputTokenDetails(ReasoningTokens: 2, TextTokens: 3),
                            InputTokensDetails = new MultimodalInputTokenDetails(ImageTokens: 4, TextTokens: 6)
                        }
                    });

        public static readonly
            SdkMessageSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> TextMessageIncrementalWithCumulativeUsage =
                new(
                    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                    {
                        Model = "qwen-plus",
                        Input = new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage> { TextChatMessage.User("1+1") }
                        },
                        Parameters = new TextGenerationParameters
                        {
                            ResultFormat = "message",
                            IncrementalOutput = true
                        }
                    },
                    new List<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>
                    {
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new() { FinishReason = "null", Message = TextChatMessage.Assistant("1") }
                                }
                            },
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 8,
                                OutputTokens = 1,
                                TotalTokens = 9
                            }
                        },
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new() { FinishReason = "null", Message = TextChatMessage.Assistant("2") }
                                }
                            },
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 8,
                                OutputTokens = 2,
                                TotalTokens = 10,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(CachedTokens: 0)
                            }
                        },
                        new()
                        {
                            Output = new TextGenerationOutput
                            {
                                Choices = new List<TextGenerationChoice>
                                {
                                    new() { FinishReason = "stop", Message = TextChatMessage.Assistant("=") }
                                }
                            },
                            Usage = new TextGenerationTokenUsage
                            {
                                InputTokens = 8,
                                OutputTokens = 3,
                                TotalTokens = 11,
                                PromptTokensDetails = new TextGenerationPromptTokenDetails(CachedTokens: 0),
                                OutputTokensDetails = new TextGenerationOutputTokenDetails(ReasoningTokens: 1)
                            }
                        }
                    });

        public static readonly
            SdkMessageSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
                ModelResponse<MultimodalOutput, MultimodalTokenUsage>> MultimodalMessageIncrementalWithCumulativeUsage =
                new(
                    new ModelRequest<MultimodalInput, IMultimodalParameters>
                    {
                        Model = "qwen3.8-flash",
                        Input = new MultimodalInput
                        {
                            Messages = new List<MultimodalMessage>
                            {
                                MultimodalMessage.User(
                                    new List<MultimodalMessageContent> { MultimodalMessageContent.TextContent("1+1") })
                            }
                        },
                        Parameters = new MultimodalParameters { IncrementalOutput = true }
                    },
                    new List<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>
                    {
                        new()
                        {
                            Output = MultimodalAssistantReply(text: "1"),
                            Usage = new MultimodalTokenUsage
                            {
                                InputTokens = 8,
                                OutputTokens = 1,
                                TotalTokens = 9
                            }
                        },
                        new()
                        {
                            Output = MultimodalAssistantReply(finishReason: "stop"),
                            Usage = new MultimodalTokenUsage
                            {
                                InputTokens = 8,
                                OutputTokens = 2,
                                TotalTokens = 10,
                                PromptTokensDetails = new MultimodalPromptTokenDetails(CachedTokens: 0),
                                OutputTokensDetails = new MultimodalOutputTokenDetails(ReasoningTokens: 1, TextTokens: 1)
                            }
                        }
                    });

        public static readonly
            AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> TextMessageWithInstructions =
                new(
                    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                    {
                        Model = "qwen-plus",
                        Input = new TextGenerationInput
                        {
                            Messages = new List<TextChatMessage>
                            {
                                TextChatMessage.System("你是一个专业翻译助手"),
                                TextChatMessage.User("hello")
                            }
                        },
                        Parameters = new TextGenerationParameters { ResultFormat = "message" }
                    },
                    new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                    {
                        Output = new TextGenerationOutput
                        {
                            Choices = new List<TextGenerationChoice>
                            {
                                new() { FinishReason = "stop", Message = TextChatMessage.Assistant("你好") }
                            }
                        }
                    });

        public static readonly
            AiClientSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
                ModelResponse<MultimodalOutput, MultimodalTokenUsage>> MultimodalMessageWithInstructions =
                new(
                    new ModelRequest<MultimodalInput, IMultimodalParameters>
                    {
                        Model = "qwen3.8-flash",
                        Input = new MultimodalInput
                        {
                            Messages = new List<MultimodalMessage>
                            {
                                MultimodalMessage.System(
                                    new List<MultimodalMessageContent>
                                    {
                                        MultimodalMessageContent.TextContent("你是一个专业翻译助手")
                                    }),
                                MultimodalMessage.User(
                                    new List<MultimodalMessageContent> { MultimodalMessageContent.TextContent("hello") })
                            }
                        },
                        Parameters = new MultimodalParameters()
                    },
                    new ModelResponse<MultimodalOutput, MultimodalTokenUsage>
                    {
                        Output = MultimodalAssistantReply(text: "你好", finishReason: "stop")
                    });

        public static readonly
            AiClientSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
                ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> TextMessageWithHostedFile = new(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-long",
                    Input = new TextGenerationInput
                    {
                        Messages = new List<TextChatMessage>
                        {
                            TextChatMessage.File(new[] { new DashScopeFileId("file-fe-5d5eb068893f4b5e8551ada4") }),
                            TextChatMessage.User("这篇文章讲了什么？")
                        }
                    },
                    Parameters = new TextGenerationParameters { ResultFormat = "message" }
                },
                new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
                {
                    Output = new TextGenerationOutput
                    {
                        Choices = new List<TextGenerationChoice>
                        {
                            new() { FinishReason = "stop", Message = TextChatMessage.Assistant("这是一篇关于程序员节的文章。") }
                        }
                    }
                });

        /// <summary>
        /// The audio the fake socket answers to the text to speech client: 9000 bytes, so a frame
        /// of 8000 of them is longer than what the socket reads at once (4096 bytes) and comes as
        /// several chunks. It starts with zeros, so it reads as the default format (pcm).
        /// </summary>
        public static readonly byte[] TextToSpeechAudio =
            Enumerable.Range(0, 9000).Select(i => (byte)i).ToArray();

        public static readonly
            AiClientSnapshot<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>,
                DashScopeWebSocketResponse<SpeechSynthesizerOutput>> TextToSpeechMappedOptions =
                new(
                    new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
                    {
                        Header = new DashScopeWebSocketRequestHeader
                        {
                            Action = "run-task",
                            Streaming = "duplex",
                            TaskId = "6d5c4b3a-0000-4000-8000-000000000001"
                        },
                        Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
                        {
                            TaskGroup = "audio",
                            Task = "tts",
                            Function = "SpeechSynthesizer",
                            Model = "cosyvoice-v2",
                            Input = new SpeechSynthesizerInput(),
                            // VoiceId, AudioFormat "audio/mpeg", Speed, Pitch, Volume 0.8 and Language "en-US" of the options
                            Parameters = new SpeechSynthesizerParameters
                            {
                                Voice = "longxiaochun_v2",
                                Format = "mp3",
                                Rate = 1.5f,
                                Pitch = 1.2f,
                                Volume = 80,
                                LanguageHints = new List<string> { "en" }
                            }
                        }
                    },
                    // the task-finished event, the usage of the cosyvoice models is the character count
                    new DashScopeWebSocketResponse<SpeechSynthesizerOutput>(
                        new DashScopeWebSocketResponseHeader(
                            "6d5c4b3a-0000-4000-8000-000000000001",
                            "task-finished",
                            null,
                            null,
                            new DashScopeWebSocketResponseHeaderAttributes(null)),
                        new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(
                            new SpeechSynthesizerOutput(null),
                            new DashScopeWebSocketResponseUsage(34))));

        public static readonly
            AiClientSnapshot<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>,
                DashScopeWebSocketResponse<SpeechSynthesizerOutput>> TextToSpeechTokenUsage =
                new(
                    new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
                    {
                        Header = new DashScopeWebSocketRequestHeader
                        {
                            Action = "run-task",
                            Streaming = "duplex",
                            TaskId = "6d5c4b3a-0000-4000-8000-000000000001"
                        },
                        Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
                        {
                            TaskGroup = "audio",
                            Task = "tts",
                            Function = "SpeechSynthesizer",
                            Model = "qwen-audio-3.1-tts-flash",
                            Input = new SpeechSynthesizerInput(),
                            Parameters = new SpeechSynthesizerParameters { Voice = "longanhuan_v3.1" }
                        }
                    },
                    // the qwen-audio-tts models report tokens alongside the character count
                    new DashScopeWebSocketResponse<SpeechSynthesizerOutput>(
                        new DashScopeWebSocketResponseHeader(
                            "6d5c4b3a-0000-4000-8000-000000000001",
                            "task-finished",
                            null,
                            null,
                            new DashScopeWebSocketResponseHeaderAttributes(null)),
                        new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(
                            new SpeechSynthesizerOutput(null),
                            new DashScopeWebSocketResponseUsage(Characters: 34, InputTokens: 18, OutputTokens: 38, TotalTokens: 56))));

        public static readonly
            AiClientSnapshot<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>,
                DashScopeWebSocketResponse<SpeechRecognitionOutput>> SpeechToTextMappedOptions =
                new(
                    new DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>
                    {
                        Header = new DashScopeWebSocketRequestHeader
                        {
                            Action = "run-task",
                            Streaming = "duplex",
                            TaskId = "3f1a2a5c-0000-4000-8000-000000000002"
                        },
                        Payload = new DashScopeWebSocketRequestPayload<SpeechRecognitionInput, SpeechRecognitionParameters>
                        {
                            TaskGroup = "audio",
                            Task = "asr",
                            Function = "recognition",
                            Model = "paraformer-realtime-8k-v2",
                            // the context of the SpeechRecognitionInput passed as the "input" additional property
                            Input = new SpeechRecognitionInput
                            {
                                Context = new List<SpeechRecognitionContext>
                                {
                                    new("user", new[] { new SpeechRecognitionContextContent("input_text", "博客园是什么时候成立的") })
                                }
                            },
                            // SpeechSampleRate 8000 and SpeechLanguage "zh-CN" of the options, the rest from the raw parameters
                            Parameters = new SpeechRecognitionParameters
                            {
                                SampleRate = 8000,
                                LanguageHints = new List<string> { "zh" },
                                MaxSentenceSilence = 600,
                                PunctuationPredictionEnabled = false
                            }
                        }
                    },
                    new DashScopeWebSocketResponse<SpeechRecognitionOutput>(
                        new DashScopeWebSocketResponseHeader(
                            "3f1a2a5c-0000-4000-8000-000000000002",
                            "task-finished",
                            null,
                            null,
                            new DashScopeWebSocketResponseHeaderAttributes(null)),
                        new DashScopeWebSocketResponsePayload<SpeechRecognitionOutput>(
                            new SpeechRecognitionOutput(null),
                            null)));

        private static MultimodalOutput MultimodalAssistantReply(
            string? reasoning = null,
            string? text = null,
            List<ToolCall>? toolCalls = null,
            string finishReason = "null")
        {
            var contents = new List<MultimodalMessageContent>();
            if (text != null)
            {
                contents.Add(MultimodalMessageContent.TextContent(text));
            }

            return new MultimodalOutput(
                new List<MultimodalChoice>
                {
                    new(finishReason, MultimodalMessage.Assistant(contents, reasoning, toolCalls))
                });
        }
    }
}
