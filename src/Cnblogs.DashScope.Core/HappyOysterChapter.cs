namespace Cnblogs.DashScope.Core;

/// <summary>
/// A chapter of the story of a HappyOyster travel, see <see cref="HappyOysterTravelStatus.Chapters"/>.
/// </summary>
/// <param name="ChapterId">The id of the chapter.</param>
/// <param name="Title">The title of the chapter.</param>
/// <param name="Brief">The summary of the chapter.</param>
/// <param name="ActRange">The range of the acts the chapter covers, as the first and the last act.</param>
/// <param name="StartTime">The start of the chapter on the timeline, in seconds.</param>
/// <param name="EndTime">The end of the chapter on the timeline, in seconds.</param>
/// <param name="ChapterImage">The url of the image of the chapter.</param>
public record HappyOysterChapter(
    int ChapterId,
    string Title,
    string? Brief = null,
    List<int>? ActRange = null,
    double? StartTime = null,
    double? EndTime = null,
    string? ChapterImage = null);
