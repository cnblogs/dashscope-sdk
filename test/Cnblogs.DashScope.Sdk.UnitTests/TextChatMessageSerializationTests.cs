using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class TextChatMessageSerializationTests
{
    // No model of the text generation endpoint answers an encrypted_content today: qwen4-max, the model
    // behind it, is served by the multimodal endpoint (multimodal-generation-thinking-display-*). The
    // member follows the response shape documented for the DashScope protocol and captured there.
    private const string AssistantWithEncryptedContentJson =
        "{\"role\":\"assistant\",\"content\":\"391\",\"reasoning_content\":\"summary\",\"encrypted_content\":\"ciphertext\"}";

    [Fact]
    public void Serialize_AssistantWithEncryptedContent_WritesEncryptedContent()
    {
        // Arrange
        var message = TextChatMessage.Assistant("391", reasoningContent: "summary", encryptedContent: "ciphertext");

        // Act
        var json = JsonSerializer.Serialize(message, DashScopeDefaults.SerializationOptions);

        // Assert
        Assert.Equal(AssistantWithEncryptedContentJson, json);
    }

    [Fact]
    public void Deserialize_AssistantWithEncryptedContent_ReadsEncryptedContent()
    {
        // Act
        var message = JsonSerializer.Deserialize<TextChatMessage>(
            AssistantWithEncryptedContentJson,
            DashScopeDefaults.SerializationOptions);

        // Assert
        Assert.Equivalent(TextChatMessage.Assistant("391", reasoningContent: "summary", encryptedContent: "ciphertext"), message);
    }
}
