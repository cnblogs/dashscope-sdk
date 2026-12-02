using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class Error
    {
        public static readonly
            RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>, DashScopeError>
            AuthError = new(
                "auth-error",
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input = new TextGenerationInput { Prompt = "请问 1+1 是多少？" },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "text",
                        Seed = 1234,
                        MaxTokens = 1500,
                        TopP = 0.8f,
                        TopK = 100,
                        RepetitionPenalty = 1.1f,
                        Temperature = 0.85f,
                        Stop = new[] { new[] { 37763, 367 } },
                        EnableSearch = false,
                        IncrementalOutput = false
                    }
                },
                new DashScopeError
                {
                    Code = "InvalidApiKey",
                    Message = "Invalid API-key provided.",
                    RequestId = "a1c0561c-1dfe-98a6-a62f-983577b8bc5e"
                });

        public static readonly
            RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>, DashScopeError>
            ParameterError = new(
                "parameter-error",
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input = new TextGenerationInput
                    {
                        Prompt = "请问 1+1 是多少？", Messages =
                        new List<TextChatMessage>().AsReadOnly()
                    },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "text",
                        Seed = 1234,
                        MaxTokens = 1500,
                        TopP = 0.8f,
                        TopK = 100,
                        RepetitionPenalty = 1.1f,
                        Temperature = 0.85f,
                        Stop = new[] { new[] { 37763, 367 } },
                        EnableSearch = false,
                        IncrementalOutput = false
                    }
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Role must be user or assistant and Content length must be greater than 0",
                    RequestId = "a5898c04-d210-901b-965f-e4bd90478805"
                });

        public static readonly
            RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>, DashScopeError>
            ParameterErrorSse = new(
                "parameter-error",
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-max",
                    Input = new TextGenerationInput
                    {
                        Prompt = "请问 1+1 是多少？", Messages =
                        new List<TextChatMessage>().AsReadOnly()
                    },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "text",
                        Seed = 1234,
                        MaxTokens = 1500,
                        TopP = 0.8f,
                        TopK = 100,
                        RepetitionPenalty = 1.1f,
                        Temperature = 0.85f,
                        Stop = new[] { new[] { 37763, 367 } },
                        EnableSearch = false,
                        IncrementalOutput = true
                    }
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Role must be user or assistant and Content length must be greater than 0",
                    RequestId = "7671ecd8-93cc-9ee9-bc89-739f0fd8b809"
                });

        /// <summary>
        /// A stream that fails before it starts: the service answers with the status code of the
        /// error and puts the error into an SSE frame instead of a JSON document.
        /// </summary>
        public static readonly
            RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>, DashScopeError>
            ModelNotExistErrorSse = new(
                "model-not-exist-error",
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-not-exist",
                    Input = new TextGenerationInput
                    {
                        Messages = new List<TextChatMessage> { TextChatMessage.User("请问 1+1 是多少？") }
                    },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "message",
                        IncrementalOutput = true
                    }
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Model not exist.",
                    RequestId = "d2858503-019e-9575-89af-e8c784d6528a"
                });

        /// <summary>
        /// Neither endpoint knows the developer role: the chat client sends a developer message
        /// as a system message instead.
        /// </summary>
        public static readonly
            RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>, DashScopeError>
            DeveloperRoleError = new(
                "single-generation-message-developer-role",
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = "qwen-plus",
                    Input = new TextGenerationInput
                    {
                        Messages = new List<TextChatMessage>
                        {
                            new("developer", "你是一个专业翻译助手，把用户的话翻译成英文。"),
                            TextChatMessage.User("早上好")
                        }
                    },
                    Parameters = new TextGenerationParameters { ResultFormat = "message" }
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message =
                        "<400> InternalError.Algo.InvalidParameter: Role must be in [\"user\", \"assistant\", \"system\", \"function\", \"plugin\", \"tool\"] and the role in last message must be in [\"user\", \"function\", \"tool\"]",
                    RequestId = "25e06129-1d7a-920b-ab43-c99860983bb8"
                });

        /// <summary>
        /// The developer role on the multimodal generation endpoint, refused like
        /// <see cref="DeveloperRoleError" />.
        /// </summary>
        public static readonly RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>, DashScopeError>
            MultimodalDeveloperRoleError = new(
                "multimodal-generation-developer-role",
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = "qwen3.6-plus",
                    Input = new MultimodalInput
                    {
                        Messages = new List<MultimodalMessage>
                        {
                            new(
                                "developer",
                                new List<MultimodalMessageContent>
                                {
                                    MultimodalMessageContent.TextContent("你是一个专业翻译助手，把用户的话翻译成英文。")
                                }),
                            MultimodalMessage.User(
                                new List<MultimodalMessageContent> { MultimodalMessageContent.TextContent("早上好") })
                        }
                    },
                    Parameters = new MultimodalParameters { IncrementalOutput = false }
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message =
                        "<400> InternalError.Algo.InvalidParameter: Role must be in [\"user\", \"assistant\", \"system\", \"function\", \"plugin\", \"tool\"] and the role in last message must be in [\"user\", \"function\", \"tool\"]",
                    RequestId = "800b178f-367b-94db-a266-98ddb9b5ad5f"
                });

        public static readonly RequestSnapshot<DashScopeError> UploadErrorNoSse = new(
            "upload-file-error",
            new DashScopeError
            {
                Code = "invalid_request_error",
                Message = "'purpose' must be 'file-extract'",
                RequestId = string.Empty
            });
    }
}
