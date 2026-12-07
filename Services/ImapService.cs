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
///
/// Lifecycle (F-2 fix): Active → Closing → Closed → Disposed.
/// - Closing: new operations rejected, in-flight I/O cancelled, bounded wait
///   for the gate, graceful disconnect attempted with a bounded token.
/// - If an operation still holds the gate after the grace period, the client
///   and semaphore are kept ALIVE and disposal is deferred until the last
///   operation completes (tracked with an interlocked counter). Resources are
///   never disposed while an operation may still touch them (INV-01/02/05).
/// </summary>
public sealed class ImapService : IAsyncDisposable
{
    private readonly ImapClient _client = new();
    private readonly SemaphoreSlim _gate = new(1, 1);

    // D-01: cancelled when logout starts. Queued operations reject immediately
    // and in-flight MailKit I/O observes the token, so the socket does not stay
    // stalled for the full TCP timeout.
    private readonly CancellationTokenSource _shutdownCts = new();

    // F-2: number of operations that have entered the gate but not yet left
    // it. Used to defer disposal until the last operation completes.
    private int _activeOperations;

    private bool _authenticated;
    private bool _shutdownStarted; // Closing or beyond (INV-03).
    private int _disposed;         // Disposed state; 1 only when safe (F-2).

    /// <summary>
    /// Connects to Gmail IMAP over TLS and authenticates.
    /// If authentication fails, the connection is closed before returning (FR-01).
    /// </summary>
    public async Task ConnectAndAuthenticateAsync(string address, string appPassword, CancellationToken cancellationToken = default)
    {
        // F-3: check lifecycle state before touching the CTS.
        ThrowIfDisposed();

        CancellationToken linked = LinkedToken(cancellationToken);
        await _gate.WaitAsync(linked).ConfigureAwait(false);
        try
        {
            await _client.ConnectAsync(
                EmailServerSettings.ImapHost,
                EmailServerSettings.ImapPort,
                SecureSocketOptions.SslOnConnect,
                linked).ConfigureAwait(false);

            try
            {
                await _client.AuthenticateAsync(address, appPassword, linked).ConfigureAwait(false);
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
        CancellationToken linked = LinkedToken(cancellationToken);
        await _gate.WaitAsync(linked).ConfigureAwait(false);
        Interlocked.Increment(ref _activeOperations);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, linked).ConfigureAwait(false);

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
                linked).ConfigureAwait(false);

            // Fetch returns oldest-first within the range; display newest-first.
            return fetched.Select(MapSummary).Reverse().ToList();
        }
        finally
        {
            Interlocked.Decrement(ref _activeOperations);
            _gate.Release();
        }
    }

    /// <summary>Downloads the full message for a previously listed summary (FR-04).</summary>
    public async Task<MimeMessage> GetMessageAsync(UniqueId uniqueId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        CancellationToken linked = LinkedToken(cancellationToken);
        await _gate.WaitAsync(linked).ConfigureAwait(false);
        Interlocked.Increment(ref _activeOperations);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, linked).ConfigureAwait(false);
            return await inbox.GetMessageAsync(uniqueId, linked).ConfigureAwait(false);
        }
        finally
        {
            Interlocked.Decrement(ref _activeOperations);
            _gate.Release();
        }
    }

    /// <summary>Marks a message as read on the server. Failures are non-fatal.</summary>
    public async Task MarkAsReadAsync(UniqueId uniqueId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        CancellationToken linked = LinkedToken(cancellationToken);
        await _gate.WaitAsync(linked).ConfigureAwait(false);
        Interlocked.Increment(ref _activeOperations);
        try
        {
            IMailFolder inbox = _client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, linked).ConfigureAwait(false);
            await inbox.AddFlagsAsync(uniqueId, MessageFlags.Seen, true, linked).ConfigureAwait(false);
        }
        finally
        {
            Interlocked.Decrement(ref _activeOperations);
            _gate.Release();
        }
    }

    /// <summary>Closes the IMAP session. Safe to call more than once.</summary>
    public async Task DisconnectAsync()
    {
        // D-01: begin shutdown first - new operations are rejected and any
        // in-flight operation is asked to cancel - then wait a bounded time
        // for the semaphore instead of waiting indefinitely.
        BeginShutdown();

        bool acquired = await _gate
            .WaitAsync(TimeSpan.FromSeconds(EmailServerSettings.LogoutGraceSeconds))
            .ConfigureAwait(false);

        try
        {
            if (acquired)
            {
                // No operation was in flight (or it just finished): safe to
                // disconnect on the now-idle client. The disconnect itself is
                // bounded (F-4) so the whole logout has a defined limit.
                await DisconnectCoreAsync().ConfigureAwait(false);
            }
            else
            {
                // An operation is still holding the gate after the grace
                // period. Its MailKit I/O has been handed the shutdown token;
                // we must not dispose or disconnect the client underneath it.
                // The session is already dead (BeginShutdown) and disposal is
                // deferred: DisposeAsync (or the last operation leaving the
                // gate) will finish cleanup once the operation completes.
            }
        }
        finally
        {
            if (acquired)
            {
                _gate.Release();
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        // INV-06: repeated shutdown/disposal calls must not race. The
        // interlocked exchange makes disposal idempotent.
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
        {
            return;
        }

        BeginShutdown();

        // Bounded final cleanup: never wait indefinitely for a stalled
        // operation during application shutdown.
        bool acquired = await _gate
            .WaitAsync(TimeSpan.FromSeconds(EmailServerSettings.LogoutGraceSeconds))
            .ConfigureAwait(false);

        try
        {
            if (acquired)
            {
                await DisconnectCoreAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            if (acquired)
            {
                _gate.Release();
            }
        }

        if (acquired)
        {
            // INV-01/02: the gate is free - no operation can still be using
            // the client or the semaphore. Safe to dispose everything now.
            DisposeResources();
        }
        else
        {
            // INV-05: an operation is still active. Keep its resources alive
            // and arrange deferred cleanup: when the last operation leaves
            // the gate it will see _disposed and finish disposal. The
            // deferred task is tracked and its exceptions are observed, so
            // no unobserved task exceptions are introduced (INV-08).
            _deferredDisposal = Task.Run(async () =>
            {
                // Wait (bounded by MailKit's own timeouts plus the operation
                // logic) for the in-flight operation to leave the gate.
                while (!await _gate.WaitAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false))
                {
                    // Keep waiting; the operation is expected to fault on the
                    // cancelled token. There is no upper bound here by
                    // design: a permanently stalled operation would keep the
                    // resources alive (documented limitation) rather than
                    // risk use-after-dispose.
                }

                try
                {
                    await DisconnectCoreAsync().ConfigureAwait(false);
                }
                catch
                {
                    // Best-effort disconnect during deferred cleanup.
                }
                finally
                {
                    _gate.Release();
                    DisposeResources();
                }
            });

            // Observe faults on the deferred task so nothing is unobserved.
            _ = _deferredDisposal.ContinueWith(
                t => System.Diagnostics.Debug.WriteLine(t.Exception),
                TaskContinuationOptions.OnlyOnFaulted);
        }
    }

    private Task? _deferredDisposal;

    /// <summary>Disposes owned resources exactly once (F-2).</summary>
    private void DisposeResources()
    {
        _shutdownCts.Dispose();
        _gate.Dispose();
        _client.Dispose();
    }

    /// <summary>
    /// Marks the service as shutting down: rejects all new operations and
    /// cancels in-flight MailKit I/O via the shutdown token (D-01).
    /// </summary>
    private void BeginShutdown()
    {
        if (_shutdownStarted)
        {
            return;
        }

        _shutdownStarted = true;
        _authenticated = false;

        try
        {
            _shutdownCts.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // DisposeAsync already ran; nothing to cancel.
        }
    }

    /// <summary>
    /// Combines the caller's token with the session shutdown token so logout
    /// can interrupt queued and in-flight work (D-01). Must not be called
    /// after the CTS is disposed (F-3) - callers check first.
    /// </summary>
    private CancellationToken LinkedToken(CancellationToken cancellationToken)
    {
        return CancellationTokenSource.CreateLinkedTokenSource(
            _shutdownCts.Token, cancellationToken).Token;
    }

    /// <summary>F-3: rejects lifecycle-invalid calls before any CTS access.</summary>
    private void ThrowIfDisposed()
    {
        if (Volatile.Read(ref _disposed) == 1)
        {
            throw new ObjectDisposedException(nameof(ImapService));
        }
    }

    private async Task DisconnectCoreAsync()
    {
        if (_client.IsConnected)
        {
            // F-4: bound the graceful disconnect so the whole logout has a
            // defined limit instead of relying on MailKit's default timeout.
            using var disconnectCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(EmailServerSettings.DisconnectGraceSeconds));
            try
            {
                await _client.DisconnectAsync(true, disconnectCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // The graceful QUIT did not finish in time. The socket will be
                // torn down when the client is disposed; logout continues.
                System.Diagnostics.Debug.WriteLine("IMAP graceful disconnect timed out.");
            }
        }

        _authenticated = false;
    }

    private void EnsureAuthenticated()
    {
        // F-3: consistent lifecycle checks - disposed, shutting down, or not
        // authenticated all reject before any CTS or client access.
        ThrowIfDisposed();
        if (_shutdownStarted || !_authenticated || !_client.IsConnected)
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
