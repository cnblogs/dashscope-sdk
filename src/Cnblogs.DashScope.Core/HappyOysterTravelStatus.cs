namespace Cnblogs.DashScope.Core;

/// <summary>
/// The status of a HappyOyster travel, returned by
/// <see cref="IDashScopeClient.HappyOysterGetTravelStatusAsync"/>.
/// </summary>
/// <param name="EncryptedTravelId">The encrypted id of the travel.</param>
/// <param name="Status">The lifecycle status: init, pending, running, paused (Directing and Acting
/// only), failed or completed. Failed is final and produces no video, read <see cref="ErrorCode"/>.</param>
/// <param name="RtcStatus">The pushing status of the server side stream, e.g. STREAMING. It is not
/// the playing status a client reports.</param>
/// <param name="UpdateTime">The time of the last update.</param>
/// <param name="UserInstructions">The text instructions sent during the travel. Null or empty for
/// Adventure, which has no text instructions.</param>
/// <param name="Chapters">The chapters of the story, null until the chapter detection ran.</param>
/// <param name="CharacterActions">The action ids the character of an Adventure world can perform
/// next, e.g. dash, jump, crouch or attack. Empty for the other modes, null when the travel failed.</param>
/// <param name="EnvironmentActions">The action ids the scene of an Adventure world offers, e.g.
/// ride_horse or enter_exit_car. Empty for the other modes, null when the travel failed.</param>
/// <param name="ErrorCode">The reason of a failed travel, e.g. TRAVEL_SESSION_INIT_FAILED or
/// TRAVEL_NO_STREAM_AUTO_END. Only returned when the status is failed; branch on it, not on the text.</param>
/// <param name="ErrorMessage">The English description of <see cref="ErrorCode"/>.</param>
/// <param name="Mode">The experience mode of the travel. Observed as null, not documented.</param>
/// <param name="Resolution">The resolution of the video. Not documented.</param>
public record HappyOysterTravelStatus(
    string EncryptedTravelId,
    string Status,
    string? RtcStatus = null,
    DateTimeOffset? UpdateTime = null,
    List<HappyOysterUserInstruction>? UserInstructions = null,
    List<HappyOysterChapter>? Chapters = null,
    List<string>? CharacterActions = null,
    List<string>? EnvironmentActions = null,
    string? ErrorCode = null,
    string? ErrorMessage = null,
    int? Mode = null,
    string? Resolution = null);
