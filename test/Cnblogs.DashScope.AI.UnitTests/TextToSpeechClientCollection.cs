namespace Cnblogs.DashScope.AI.UnitTests;

// The sessions of the text to speech tests run over the fake socket of the shared test project,
// whose receive loop gives up on a message after a second. Keep them from running in parallel
// with the rest of the assembly, a loaded machine used to trip that timeout.
[CollectionDefinition(nameof(TextToSpeechClientCollection), DisableParallelization = true)]
public class TextToSpeechClientCollection
{
}
