namespace EmailClient.Services;

using System.Net.Security;
using EmailClient.Configuration;
using EmailClient.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

/// <summary>
/// Wraps a single MailKit <see cref="ImapClient"/>.
///
/// MailKit clients do not support unrestricted concurrent operations, so every
/// public operation is serialized through a semaphore. All methods are async
/// and never block the calling (UI) thread (NFR-01).
/// </summary>
public sealed class ImapService : IAsyncDisposable
{
    private readonly ImapClient _client = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _authenticated;

    /// <summary>
    /// Connects to Gmail IMAP over TLS and authenticates.
    /// If authentication fails, the connection is closed before returning (FR-01).
    /// </summary>
    public async Task ConnectAndAuthenticateAsync(string address, string appPassword, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await _client.ConnectAsync(
                EmailServerSettings.ImapHost,
                EmailServerSettings.ImapPort,
                SecureSocketOptions.SslOnConnect,
                cancellationToken).ConfigureAwait(false);

            try
            {
                await _client.AuthenticateAsync(address, appPassword, cancellationToken).ConfigureAwait(false);
                _authenticated = true;
            }
            catch
            {
                // Connected but not authenticated: do not leave a session open.
                await DisconnectCoreAsync().ConfigureAwait(false);
                throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Returns summaries of the <paramref name="count"/> newest messages,
    /// skipping the <paramref name="skipNewest"/> newest ones (for paging).
    /// Only envelope/flags data is downloaded - never full message bodies (FR-03).
    /// </summary>
    public async Task<IReadOnlyList<EmailSummary>> GetSummariesAsync(
        int count,
        int skipNewest = 0,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken).ConfigureAwait(false);

            int total = inbox.Count;
            if (total == 0)
            {
                return Array.Empty<EmailSummary>();
            }

            int endIndex = total - 1 - skipNewest;
            if (endIndex < 0)
            {
                return Array.Empty<EmailSummary>();
            }

            int startIndex = Math.Max(0, endIndex - count + 1);
            IList<IMessageSummary> fetched = await inbox.FetchAsync(
                startIndex,
                endIndex,
                MessageSummaryItems.UniqueId
                    | MessageSummaryItems.Envelope
                    | MessageSummaryItems.Flags
                    | MessageSummaryItems.InternalDate,
                cancellationToken).ConfigureAwait(false);

            // Fetch returns oldest-first within the range; display newest-first.
            return fetched.Select(MapSummary).Reverse().ToList();
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Downloads the full message for a previously listed summary (FR-04).</summary>
    public async Task<MimeMessage> GetMessageAsync(UniqueId uniqueId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken).ConfigureAwait(false);
            return await inbox.GetMessageAsync(uniqueId, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Marks a message as read on the server. Failures are non-fatal.</summary>
    public async Task MarkAsReadAsync(UniqueId uniqueId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken).ConfigureAwait(false);
            await inbox.AddFlagsAsync(uniqueId, MessageFlags.Seen, true, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Closes the IMAP session. Safe to call more than once.</summary>
    public async Task DisconnectAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            await DisconnectCoreAsync().ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync().ConfigureAwait(false);
        _gate.Dispose();
        _client.Dispose();
    }

    private async Task DisconnectCoreAsync()
    {
        if (_client.IsConnected)
        {
            await _client.DisconnectAsync(true, CancellationToken.None).ConfigureAwait(false);
        }

        _authenticated = false;
    }

    private void EnsureAuthenticated()
    {
        if (!_authenticated || !_client.IsConnected)
        {
            throw new InvalidOperationException("Not signed in to the IMAP server.");
        }
    }

    private static EmailSummary MapSummary(IMessageSummary summary)
    {
        string from = "(unknown sender)";
        MailboxAddress? mailbox = summary.Envelope?.From?.OfType<MailboxAddress>().FirstOrDefault();
        if (mailbox is not null)
        {
            from = string.IsNullOrWhiteSpace(mailbox.Name)
                ? mailbox.Address ?? "(unknown sender)"
                : mailbox.Name;
        }

        string subject = string.IsNullOrWhiteSpace(summary.Envelope?.Subject)
            ? "(no subject)"
            : summary.Envelope!.Subject!;

        DateTimeOffset date = summary.Envelope?.Date ?? summary.InternalDate ?? DateTimeOffset.MinValue;
        bool isRead = summary.Flags.HasValue && (summary.Flags.Value & MessageFlags.Seen) != 0;

        return new EmailSummary
        {
            UniqueId = summary.UniqueId,
            From = from,
            Subject = subject,
            Date = date,
            IsRead = isRead,
        };
    }
}
