namespace Cnblogs.DashScope.Core.Internals;

internal static class ApiLinks
{
    public const string TextGeneration = "services/aigc/text-generation/generation";
    public const string MultimodalGeneration = "services/aigc/multimodal-generation/generation";
    public const string SpeechSynthesizer = "services/audio/tts/SpeechSynthesizer";
    public const string AsrTranscription = "services/audio/asr/transcription";
    public const string VoiceCustomization = "services/audio/tts/customization";
    public const string VocabularyCustomization = "services/audio/asr/customization";
    public const string TextEmbedding = "services/embeddings/text-embedding/text-embedding";
    public const string MultimodalEmbedding = "services/embeddings/multimodal-embedding/multimodal-embedding";
    public const string TextRerank = "services/rerank/text-rerank/text-rerank";
    public const string Text2ImageSynthesis = "services/aigc/text2image/image-synthesis";
    public const string Image2ImageSynthesis = "services/aigc/image2image/image-synthesis";
    public const string VideoSynthesis = "services/aigc/video-generation/video-synthesis";
    public const string Image2VideoSynthesis = "services/aigc/image2video/video-synthesis";
    public const string ThreeDGeneration = "services/aigc/video-generation/3d-generation";
    public const string FaceDetect = "services/aigc/image2video/face-detect";
    public const string FaceDetection = "services/vision/facedetection/detect";
    public const string FineTunes = "fine-tunes";
    public const string ModelCompression = "fine-tunes/compress";
    public const string ImageGeneration = "services/aigc/image-generation/generation";
    public const string BackgroundGeneration = "services/aigc/background-generation/generation/";
    public const string Tasks = "tasks/";
    public const string Uploads = "uploads/";
    public const string Tokenizer = "tokenizer";
    public const string Tokens = "tokens";
    public const string Models = "models";
    public const string CustomModelImports = "custom_models/import";
    public const string ModelLimits = "models/limits";
    public const string ModelPermissions = "models/permissions";
    public const string Deployments = "deployments";
    public static string Files(string? id = null) => string.IsNullOrWhiteSpace(id) ? "files" : $"files/{id}";
    public const string FilesCompatible = "/compatible-mode/v1/files";
    public const string BatchesCompatible = "/compatible-mode/v1/batches";
    public const string ChatCompletionsCompatible = "/compatible-mode/v1/chat/completions";
    public const string SystemOneCompatible = "/compatible-mode/v1/systemone";
    public static string Application(string applicationId) => $"apps/{applicationId}/completion";

    // the Open API of HappyOyster lives under /api/v2, the path is absolute because the base
    // address of the client ends with /api/v1/
    public static string HappyOyster(HappyOysterMode mode, string resource)
        => $"/api/v2/apps/happyoyster-1.0-{mode.ToString().ToLowerInvariant()}/openapi/v1/{resource}";
}
