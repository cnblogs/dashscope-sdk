namespace Cnblogs.DashScope.Core;

/// <summary>
/// The one-time ticket of a HappyOyster world, exchanged for a travel by the client SDK.
/// </summary>
/// <param name="Ticket">The ticket, prefixed with <c>tk_</c>. It is valid for 30 minutes and for
/// a single travel: a new travel needs a new ticket.</param>
/// <param name="ExpiresIn">The lifetime of the ticket in seconds, 1800.</param>
/// <param name="EncryptedWorldId">The encrypted id of the world the ticket belongs to.</param>
public record HappyOysterTravelCredential(string Ticket, int ExpiresIn, string EncryptedWorldId);
