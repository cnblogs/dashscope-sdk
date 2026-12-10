using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the series_amount parameter in <see cref="IMultimodalParameters"/>, the number of images
/// of a kling image series, sent as an int or as a string: kling-v3-omni takes 2-9, kling-v4 takes 2-10
/// and <see cref="Auto"/>, which lets the model pick a number from 2-9 when the task is submitted.
/// </summary>
/// <example>
/// <code>
/// var parameters = new MultimodalParameters()
/// {
///     ResultType = "series",
///     SeriesAmount = 4,
///     // SeriesAmount = MultimodalSeriesAmount.Auto,
///     // SeriesAmount = "auto",
/// };
/// </code>
/// </example>
[JsonConverter(typeof(MultimodalSeriesAmountJsonConverter))]
public class MultimodalSeriesAmount
{
    /// <summary>
    /// The model picks the number of images, from 2 to 9, when the task is submitted. kling-v4 only.
    /// </summary>
    public static readonly MultimodalSeriesAmount Auto = new("auto");

    /// <summary>
    /// The number of images in the series, when the value was given as a number.
    /// </summary>
    public int? Amount { get; }

    /// <summary>
    /// The value as it was given as a string: <see cref="Auto"/>, or a number in its string form,
    /// which the documentation of kling-v4 allows as well.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Creates a <see cref="MultimodalSeriesAmount"/> with a number of images.
    /// </summary>
    /// <param name="amount">The number of images in the series.</param>
    public MultimodalSeriesAmount(int amount)
    {
        Amount = amount;
    }

    /// <summary>
    /// Creates a <see cref="MultimodalSeriesAmount"/> with a string value.
    /// </summary>
    /// <param name="value">The value to send as a string, e.g. <c>auto</c>.</param>
    public MultimodalSeriesAmount(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a <see cref="MultimodalSeriesAmount"/> with a number of images.
    /// </summary>
    /// <param name="amount">The number of images in the series.</param>
    /// <returns>The <see cref="MultimodalSeriesAmount"/> carrying the number.</returns>
    public static implicit operator MultimodalSeriesAmount(int amount) => new(amount);

    /// <summary>
    /// Creates a <see cref="MultimodalSeriesAmount"/> with a string value.
    /// </summary>
    /// <param name="value">The value to send as a string, e.g. <c>auto</c>.</param>
    /// <returns>The <see cref="MultimodalSeriesAmount"/> carrying the string.</returns>
    public static implicit operator MultimodalSeriesAmount(string value) => new(value);
}
