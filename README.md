# Email Client — Lab 5, Exercise 6

A Windows Forms email client for Gmail written in C# / .NET 8 using MailKit and MimeKit.
It signs in over IMAP, lists the inbox, reads messages, and sends or replies to mail
over SMTP, with file attachments.

## Features

- **Login / Logout** — Gmail App Password authentication over IMAP with TLS; logout
  disconnects the session and clears the stored password.
- **Browse inbox** — newest 50 message summaries (sender, subject, date, read status)
  fetched with IMAP envelope data only; "Load more" pages through older mail.
- **Read email** — full message view (From, To, Subject, Date, body). Plain text and
  HTML mail are both shown as plain text (see *Security* below). Messages are marked
  as read on the server.
- **Compose & send** — SMTP over implicit TLS (port 465), recipient validation,
  empty-subject confirmation, content preserved on failure.
- **Reply** — pre-fills the recipient (Reply-To preferred), `Re:` subject without
  duplication, quoted body, and `In-Reply-To` / `References` threading headers.
- **Attachments** — multi-file selection, size warning (20 MB) and per-file limit
  (50 MB), removable attachment list, files re-validated at send time.

## Project structure

```
EmailClient/
├── Program.cs                  # entry point → LoginForm
├── EmailClient.csproj          # net8.0-windows, WinForms, MailKit
├── Configuration/
│   └── EmailServerSettings.cs  # Gmail hosts/ports, page size, attachment limits
├── Models/
│   ├── EmailAccount.cs         # address + in-memory app password
│   └── EmailSummary.cs         # inbox row (UniqueId, from, subject, date, read)
├── Services/
│   ├── ImapService.cs          # serialized MailKit ImapClient wrapper
│   ├── SmtpService.cs          # per-send SmtpClient (connect → auth → send → close)
│   ├── EmailSession.cs         # authenticated session; owns IMAP, coordinates SMTP
│   └── EmailBodyFormatter.cs   # safe HTML→plain-text conversion
└── Forms/
    ├── LoginForm.cs            # sign-in screen
    ├── MainForm.cs             # inbox list, refresh, compose, logout
    ├── ReadEmailForm.cs        # message reader + reply
    └── ComposeEmailForm.cs     # compose / reply / attachments
```

## Prerequisites

- Windows 10/11
- .NET 8 SDK
- A Gmail account with **2-Step Verification** enabled and an **App Password**
  (Google Account → Security → 2-Step Verification → App passwords).
  App Password availability depends on Google account settings; if the option is
  missing, this client cannot sign in (OAuth is out of scope).

## Build & run

```powershell
dotnet restore
dotnet build
dotnet run
```

> **Offline note (corporate proxy):** if `dotnet restore` fails with
> `407 Proxy Authentication Required`, run `..\get-mailkit-offline.ps1` once —
> it downloads MailKit and its dependencies into `local-packages/`, which
> `nuget.config` (in the parent folder) already references.

## Gmail configuration

The client uses fixed Gmail endpoints (see `Configuration/EmailServerSettings.cs`):

| Protocol | Host             | Port | Security  |
|----------|------------------|------|-----------|
| IMAP     | imap.gmail.com   | 993  | SSL/TLS   |
| SMTP     | smtp.gmail.com   | 465  | SSL/TLS   |

Sign in with your Gmail address and a 16-character App Password (not your normal
password). The password is kept in memory only and cleared on logout.

## Security considerations

- All connections use TLS (`SecureSocketOptions.SslOnConnect`); certificate
  validation is never disabled.
- The App Password lives in a single `EmailAccount` object in memory, is never
  logged, persisted, or included in exception messages, and is cleared on logout.
- **Email HTML is never rendered.** Incoming HTML bodies are converted to plain
  text (`EmailBodyFormatter`), which removes scripts, styles, iframes and remote
  images by construction. Trade-off: no rich formatting or inline images.
- Errors are shown as friendly messages; full details go to the debug output
  without credentials.

## Known limitations

- Plain-text rendering only (no HTML formatting, no inline images).
- Inbox only — no folders, search, delete, or forwarding.
- Single account, no OAuth 2.0 (App Passwords required).
- SMTP acceptance does not guarantee final delivery to the recipient's inbox.

## Testing

Automated: `dotnet build` must succeed with zero warnings.

Manual (requires real Gmail credentials):
1. Run the app, sign in with a Gmail address + App Password.
2. Verify the inbox lists messages newest-first.
3. Double-click a message to read it; confirm it is marked as read.
4. Click **Reply**, check the recipient/subject/threading, send.
5. Click **Compose**, attach a file, send to yourself, verify receipt.
6. Click **Logout**, then sign in again.
7. Disconnect the network and try Refresh — the app must show an error, not crash.
