namespace Cnblogs.DashScope.Core;

/// <summary>
/// Definition of function that can be called by model.
/// </summary>
public record FunctionDefinition
{
    /// <summary>
    /// Create a new function definition.
    /// </summary>
    /// <param name="name">The name of the function.</param>
    /// <param name="description">Descriptions about this function for model to reference on.</param>
    /// <param name="parameters">Parameter maps of this function, can be dictionary or JsonSchema.</param>
    public FunctionDefinition(string name, string description, object? parameters)
    {
        Name = name;
        Description = description;
        Parameters = parameters;
    }

    /// <summary>
    /// The name of the function.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Descriptions about this function for model to reference on.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// JSON schema of the function parameters.
    /// </summary>
    public object? Parameters { get; }
}
