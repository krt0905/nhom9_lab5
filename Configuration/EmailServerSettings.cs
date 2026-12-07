namespace EmailClient.Configuration;

/// <summary>
/// Central configuration for the Gmail mail servers used by this client.
/// Kept as constants on purpose: this is a single-provider lab client.
/// </summary>
public static class EmailServerSettings
{
    // --- IMAP (reading mail) ---
    public const string ImapHost = "imap.gmail.com";
    public const int ImapPort = 993;

    // --- SMTP (sending mail) ---
    public const string SmtpHost = "smtp.gmail.com";
    public const int SmtpPort = 465;

    /// <summary>Number of newest messages loaded when the inbox is opened (FR-03).</summary>
    public const int InboxPageSize = 50;

    /// <summary>
    /// Per-file attachment size at which the user is asked to confirm (20 MiB).
    /// Gmail applies its own total message size limit; check the provider
    /// documentation for the current value instead of assuming one.
    /// </summary>
    public const long AttachmentWarnBytes = 20L * 1024 * 1024;

    /// <summary>Hard per-file attachment limit (50 MiB) to avoid loading huge files into memory.</summary>
    public const long AttachmentMaxBytes = 50L * 1024 * 1024;

    /// <summary>
    /// Bounded wait (seconds) for an in-flight IMAP operation to finish during
    /// logout before the session is torn down anyway (D-01 remediation).
    /// </summary>
    public const int LogoutGraceSeconds = 5;

    /// <summary>
    /// Bounded wait (seconds) for the graceful IMAP QUIT during logout/disposal
    /// (F-4 fix). The whole user-visible logout is therefore bounded by
    /// LogoutGraceSeconds + DisconnectGraceSeconds in the worst case.
    /// </summary>
    public const int DisconnectGraceSeconds = 2;
}
