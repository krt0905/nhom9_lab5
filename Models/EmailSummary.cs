namespace EmailClient.Models;

using MailKit;

/// <summary>
/// Lightweight inbox row built from IMAP envelope/flags data (no body download).
/// <see cref="UniqueId"/> is the stable IMAP identifier used to fetch the full
/// message later; list positions are never used as message identifiers (FR-03).
/// </summary>
public sealed class EmailSummary
{
    public required UniqueId UniqueId { get; init; }

    public string From { get; init; } = string.Empty;

    public string Subject { get; init; } = "(no subject)";

    public DateTimeOffset Date { get; init; }

    /// <summary>Updated locally after the message is opened and marked as seen.</summary>
    public bool IsRead { get; set; }
}
