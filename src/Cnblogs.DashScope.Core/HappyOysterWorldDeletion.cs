namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.HappyOysterDeleteWorldAsync"/>.
/// </summary>
/// <param name="EncryptedWorldId">The encrypted id of the world of the request.</param>
/// <param name="Deleted">Whether a world was deleted. It is false when the world does not exist
/// (anymore), which is not an error.</param>
public record HappyOysterWorldDeletion(string EncryptedWorldId, bool Deleted);
