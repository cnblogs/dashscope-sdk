namespace Cnblogs.DashScope.Core;

/// <summary>
/// Parameters for thinking.
/// </summary>
public interface IThinkingParameter
{
    /// <summary>
    /// Thinking option. Valid for supported models.(e.g. qwen3)
    /// </summary>
    bool? EnableThinking { get; set; }

    /// <summary>
    /// Maximum length of thinking content. Valid for supported models.(e.g. qwen3)
    /// </summary>
    int? ThinkingBudget { get; set; }

    /// <summary>
    /// Make past reasoning content in the chat history visible to the LLM.
    /// </summary>
    bool? PreserveThinking { get; set; }

    /// <summary>
    /// Ignore reasoning content in the chat history when doing multi-turn conversation, the counterpart of <see cref="PreserveThinking"/>. Valid for GLM series models (glm-5.3/5.2/5.1/5).
    /// </summary>
    bool? ClearThinking { get; set; }

    /// <summary>
    /// Controls the reasoning effort. The values a model reads differ: qwen4-max and the qwen3.8
    /// series read <c>low</c>, <c>medium</c>, <c>high</c> and <c>xhigh</c> (and <c>max</c> as
    /// <c>xhigh</c>), glm-5.3 reads <c>low</c>, <c>high</c> and <c>max</c> and refuses the other
    /// values, the deepseek-v4 series, glm-5.2, kimi-k3 and the MiniMax series name their highest
    /// effort <c>max</c>. A value a model doesn't have is either refused or read as another level,
    /// e.g. deepseek-v4-pro-0813 reads <c>xhigh</c> as <c>high</c>. The other thinking models (the
    /// qwen3.7 series, qwen-plus, ...) ignore the parameter. Cannot be set together with
    /// <see cref="ThinkingBudget"/> on qwen4-max and the qwen3.8 series, see the documentation of
    /// the service for the values of a model.
    /// </summary>
    string? ReasoningEffort { get; set; }

    /// <summary>
    /// How the thinking is returned: <c>full</c> (the default) is the complete thinking in plain text, <c>summarized</c> is a summary
    /// in the reasoning content plus the complete thinking as ciphertext in the encrypted content of the message
    /// (<see cref="TextChatMessage.EncryptedContent"/> or <see cref="MultimodalMessage.EncryptedContent"/>), which is sent back with
    /// the assistant message of the history to restore the thinking. Valid for qwen4-max.
    /// </summary>
    string? ThinkingDisplay { get; set; }
}
