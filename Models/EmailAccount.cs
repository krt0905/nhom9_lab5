namespace EmailClient.Models;

/// <summary>
/// Authenticated account information.
///
/// Credential strategy (documented per the assignment): the Gmail App Password
/// is held in this single object, in memory only, for the lifetime of the
/// session. It is required again when the SMTP service authenticates before
/// sending. It is never written to disk, never logged, never placed in
/// exception messages, and cleared on logout via <see cref="ClearSecret"/>.
/// </summary>
public sealed class EmailAccount
{
    public EmailAccount(string address, string appPassword)
    {
        Address = address;
        AppPassword = appPassword;
    }

    public string Address { get; }

    public string AppPassword { get; private set; }

    /// <summary>Removes the secret from memory (best effort for managed strings).</summary>
    public void ClearSecret() => AppPassword = string.Empty;
}
