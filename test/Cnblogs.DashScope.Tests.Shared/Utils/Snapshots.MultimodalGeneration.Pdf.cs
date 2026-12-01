using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static partial class MultimodalGeneration
    {
        /// <summary>
        /// A pdf passed by a public url, read by the pdf page parser of qwen3.8-flash: the parsed
        /// text and images count as input tokens, and every parsed page is billed (10 here).
        /// </summary>
        public static readonly RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
            ModelResponse<MultimodalOutput, MultimodalTokenUsage>> PdfUrlSse =
            new(
                "multimodal-generation-pdf-url",
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = "qwen3.8-flash",
                    Input = new MultimodalInput
                    {
                        Messages = new List<MultimodalMessage>
                        {
                            MultimodalMessage.User(
                                new List<MultimodalMessageContent>
                                {
                                    MultimodalMessageContent.FileContent(
                                        "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260616/qmycjl/1506.02640v5.pdf"),
                                    MultimodalMessageContent.TextContent("What is the title of this paper? Answer in one short sentence.")
                                })
                        }
                    },
                    Parameters = new MultimodalParameters { IncrementalOutput = true, EnableThinking = false }
                },
                new ModelResponse<MultimodalOutput, MultimodalTokenUsage>
                {
                    Output = new MultimodalOutput(
                        new List<MultimodalChoice>
                        {
                            new(
                                "stop",
                                MultimodalMessage.Assistant(
                                    new List<MultimodalMessageContent>
                                    {
                                        MultimodalMessageContent.TextContent("You Only Look Once: Unified, Real-Time Object Detection")
                                    }))
                        }),
                    RequestId = "9b048bea-0025-9f6d-b078-0e46d5ebf55b",
                    Usage = new MultimodalTokenUsage
                    {
                        InputTokens = 38671,
                        ImageTokens = 20820,
                        InputTokensDetails = new MultimodalInputTokenDetails(ImageTokens: 20820, TextTokens: 17851),
                        OutputTokens = 12,
                        OutputTokensDetails = new MultimodalOutputTokenDetails(TextTokens: 12),
                        Plugins = new DashScopePluginUsages(pdfPageParser: new DashScopePdfPageParserPluginUsage(10, "normal")),
                        PromptTokensDetails = new MultimodalPromptTokenDetails(CachedTokens: 2560),
                        TotalTokens = 38683
                    }
                });

        /// <summary>
        /// A pdf passed as a base64 data uri with its name. The bytes are the one page document of
        /// multimodal-generation-pdf-base64-sse.input.pdf.
        /// </summary>
        public static readonly RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
            ModelResponse<MultimodalOutput, MultimodalTokenUsage>> PdfBase64Sse =
            new(
                "multimodal-generation-pdf-base64",
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = "qwen3.8-flash",
                    Input = new MultimodalInput
                    {
                        Messages = new List<MultimodalMessage>
                        {
                            MultimodalMessage.User(
                                new List<MultimodalMessageContent>
                                {
                                    MultimodalMessageContent.FileContent(
                                        System.IO.File.ReadAllBytes(
                                            Path.Combine("RawHttpData", "multimodal-generation-pdf-base64-sse.input.pdf")),
                                        "report.pdf"),
                                    MultimodalMessageContent.TextContent(
                                        "What is the release codename written in the document? Reply with the codename only.")
                                })
                        }
                    },
                    Parameters = new MultimodalParameters { IncrementalOutput = true, EnableThinking = false }
                },
                new ModelResponse<MultimodalOutput, MultimodalTokenUsage>
                {
                    Output = new MultimodalOutput(
                        new List<MultimodalChoice>
                        {
                            new(
                                "stop",
                                MultimodalMessage.Assistant(
                                    new List<MultimodalMessageContent>
                                    {
                                        MultimodalMessageContent.TextContent("PINEAPPLE-42")
                                    }))
                        }),
                    RequestId = "55d0e42b-c39c-96a8-a168-888418ecf526",
                    Usage = new MultimodalTokenUsage
                    {
                        InputTokens = 468,
                        ImageTokens = 353,
                        InputTokensDetails = new MultimodalInputTokenDetails(ImageTokens: 353, TextTokens: 115),
                        OutputTokens = 7,
                        OutputTokensDetails = new MultimodalOutputTokenDetails(TextTokens: 7),
                        Plugins = new DashScopePluginUsages(pdfPageParser: new DashScopePdfPageParserPluginUsage(1, "normal")),
                        PromptTokensDetails = new MultimodalPromptTokenDetails(CachedTokens: 256),
                        TotalTokens = 475
                    }
                });
    }
}
