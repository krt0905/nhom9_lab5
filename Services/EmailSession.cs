namespace EmailClient.Services;

using EmailClient.Models;
using MimeKit;

/// <summary>
/// Represents one authenticated user session.
///
/// Owns the IMAP service and coordinates SMTP sends. After <see cref="LogoutAsync"/>
/// (or disposal) the session is dead: the IMAP connection is closed, the stored
/// App Password is cleared, and further operations throw (FR-02).
/// </summary>
public sealed class EmailSession : IAsyncDisposable
{
    private EmailSession(EmailAccount account, ImapService imap)
    {
        Account = account;
        Imap = imap;
        IsAuthenticated = true;
    }

    public EmailAccount Account { get; }

    public ImapService Imap { get; }

    public bool IsAuthenticated { get; private set; }

    /// <summary>
    /// Connects to Gmail IMAP and authenticates. Throws on any failure; when
    /// authentication fails, <see cref="ImapService"/> closes the connection.
    /// </summary>
    public static async Task<EmailSession> LoginAsync(string address, string appPassword, CancellationToken cancellationToken = default)
    {
        var account = new EmailAccount(address, appPassword);
        var imap = new ImapService();
        try
        {
            await imap.ConnectAndAuthenticateAsync(address, appPassword, cancellationToken).ConfigureAwait(false);
            return new EmailSession(account, imap);
        }
        catch
        {
            await imap.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>Sends a message through SMTP using the session's credentials.</summary>
    public async Task SendAsync(MimeMessage message, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        await using var smtp = new SmtpService();
        await smtp.SendAsync(Account, message, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Ends the session: disconnects IMAP (best effort - a broken network must
    /// not prevent logout) and clears the stored password.
    ///
    /// D-01: <see cref="ImapService.DisconnectAsync"/> now uses a bounded wait
    /// and cancels in-flight work, so this method cannot hang the caller on a
    /// stalled socket. Credentials are cleared even if the disconnect fails.
    /// </summary>
    public async Task LogoutAsync()
    {
        IsAuthenticated = false;
        try
        {
            await Imap.DisconnectAsync().ConfigureAwait(false);
        }
        catch
        {
            // Logout must always succeed locally, even if the network is gone.
        }

        Account.ClearSecret();
    }

    public async ValueTask DisposeAsync()
    {
        IsAuthenticated = false;
        try
        {
            await Imap.DisposeAsync().ConfigureAwait(false);
        }
        catch
        {
            // Disposal must never throw during application shutdown.
        }

        Account.ClearSecret();
    }

    private void EnsureAuthenticated()
    {
        if (!IsAuthenticated)
        {
            throw new InvalidOperationException("The session has ended. Please sign in again.");
        }
    }
}
