namespace EmailClient.Services;

using System.Net.Security;
using EmailClient.Configuration;
using EmailClient.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

/// <summary>
/// Sends messages through Gmail SMTP over implicit TLS (port 465, FR-06).
/// A connection is opened, authenticated and closed for every send, so no SMTP
/// session lingers between operations (FR-02, NFR-05).
/// </summary>
public sealed class SmtpService : IAsyncDisposable
{
    private readonly SmtpClient _client = new();

    public async Task SendAsync(EmailAccount account, MimeMessage message, CancellationToken cancellationToken = default)
    {
        await _client.ConnectAsync(
            EmailServerSettings.SmtpHost,
            EmailServerSettings.SmtpPort,
            SecureSocketOptions.SslOnConnect,
            cancellationToken).ConfigureAwait(false);

        try
        {
            await _client.AuthenticateAsync(account.Address, account.AppPassword, cancellationToken).ConfigureAwait(false);

            // MailKit 5.x requires FormatOptions on send.
            await _client.SendAsync(FormatOptions.Default, message, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            await DisconnectCoreAsync().ConfigureAwait(false);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectCoreAsync().ConfigureAwait(false);
        _client.Dispose();
    }

    private async Task DisconnectCoreAsync()
    {
        if (_client.IsConnected)
        {
            await _client.DisconnectAsync(true, CancellationToken.None).ConfigureAwait(false);
        }
    }
}
