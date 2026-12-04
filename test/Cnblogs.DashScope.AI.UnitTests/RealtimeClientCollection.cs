namespace Cnblogs.DashScope.AI.UnitTests;

// The realtime sessions run over the fake socket of the shared test project, whose receive loop
// gives up on a message after a second. Keep them from running in parallel with the rest of the
// assembly, a loaded machine used to trip that timeout.
[CollectionDefinition(nameof(RealtimeClientCollection), DisableParallelization = true)]
public class RealtimeClientCollection;
