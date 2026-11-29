namespace Cnblogs.DashScope.Core;

/// <summary>
/// A checkpoint that produced a preview for the validation dataset, the item of a
/// <see cref="DashScopeFineTuneValidationResultList"/>. Its previews are read with
/// <see cref="IDashScopeClient.GetFineTuneJobValidationDetailsAsync"/>.
/// </summary>
/// <param name="Checkpoint">The name of the checkpoint, e.g. <c>checkpoint-160</c>.</param>
public record DashScopeFineTuneValidationResult(string Checkpoint);
