namespace EmailClient.Forms;

using System.Text;
using EmailClient.Configuration;
using EmailClient.Services;
using MailKit;
using MailKit.Security;
using MimeKit;

/// <summary>
/// Compose / reply window (FR-05 to FR-08). Validates recipients, builds a
/// MIME message (with threading headers when replying) and sends it through
/// the session. The form content is preserved when sending fails.
/// </summary>
public sealed class ComposeEmailForm : Form
{
    private readonly EmailSession _session;
    private readonly MimeMessage? _original;
    private readonly TextBox _toBox = new();
    private readonly TextBox _subjectBox = new();
    private readonly TextBox _bodyBox = new();
    private readonly ListBox _attachmentList = new();
    private readonly Button _attachButton = new();
    private readonly Button _removeButton = new();
    private readonly Button _sendButton = new();
    private readonly Button _cancelButton = new();
    private readonly Label _statusLabel = new();
    private readonly List<AttachmentItem> _attachments = new();
    private bool _sending;

    /// <summary>
    /// Opens a new-message window, or a reply window when
    /// <paramref name="original"/> is provided (FR-07).
    /// </summary>
    public ComposeEmailForm(EmailSession session, MimeMessage? original = null)
    {
        _session = session;
        _original = original;
        BuildUi();

        if (original is not null)
        {
            PrefillReply(original);
        }
    }

    private void BuildUi()
    {
        Text = _original is null ? "New message" : "Reply";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(680, 560);
        MinimumSize = new Size(520, 440);
        Font = new Font("Segoe UI", 9.75f);
        ShowInTaskbar = false;

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        table.Controls.Add(new Label { Text = "To:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        _toBox.Dock = DockStyle.Fill;
        _toBox.PlaceholderText = "recipient@example.com";
        table.Controls.Add(_toBox, 1, 0);

        table.Controls.Add(new Label { Text = "Subject:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        _subjectBox.Dock = DockStyle.Fill;
        table.Controls.Add(_subjectBox, 1, 1);

        table.Controls.Add(new Label { Text = "Attachments:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft }, 0, 2);

        var attachmentPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        attachmentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        attachmentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));

        _attachmentList.Dock = DockStyle.Fill;
        _attachmentList.SelectionMode = SelectionMode.One;
        _attachmentList.SelectedIndexChanged += (_, _) => _removeButton.Enabled = _attachmentList.SelectedIndex >= 0;
        attachmentPanel.Controls.Add(_attachmentList, 0, 0);

        var attachmentButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(6, 0, 0, 0),
        };
        _attachButton.Text = "Attach...";
        _attachButton.AutoSize = true;
        _attachButton.Click += (_, _) => AddAttachments();
        _removeButton.Text = "Remove";
        _removeButton.AutoSize = true;
        _removeButton.Enabled = false;
        _removeButton.Click += (_, _) => RemoveSelectedAttachment();
        attachmentButtons.Controls.Add(_attachButton);
        attachmentButtons.Controls.Add(_removeButton);
        attachmentPanel.Controls.Add(attachmentButtons, 1, 0);

        table.Controls.Add(attachmentPanel, 0, 2);
        table.SetColumnSpan(attachmentPanel, 2);

        _bodyBox.Dock = DockStyle.Fill;
        _bodyBox.Multiline = true;
        _bodyBox.ScrollBars = ScrollBars.Vertical;
        _bodyBox.AcceptsReturn = true;
        _bodyBox.AcceptsTab = true;
        table.Controls.Add(_bodyBox, 0, 3);
        table.SetColumnSpan(_bodyBox, 2);

        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.ForeColor = Color.Firebrick;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.AutoEllipsis = true;
        table.Controls.Add(_statusLabel, 0, 4);
        table.SetColumnSpan(_statusLabel, 2);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 6, 0, 0),
        };
        _cancelButton.Text = "Cancel";
        _cancelButton.AutoSize = true;
        _cancelButton.DialogResult = DialogResult.Cancel;
        _sendButton.Text = "Send";
        _sendButton.AutoSize = true;
        _sendButton.Click += async (_, _) => await SendAsync().ConfigureAwait(true);
        buttonPanel.Controls.Add(_cancelButton);
        buttonPanel.Controls.Add(_sendButton);
        table.Controls.Add(buttonPanel, 0, 5);
        table.SetColumnSpan(buttonPanel, 2);

        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        Controls.Add(table);
        CancelButton = _cancelButton;
    }

    private void PrefillReply(MimeMessage original)
    {
        // FR-07: prefer Reply-To, fall back to the original sender.
        MailboxAddress? target = original.ReplyTo.Mailboxes.FirstOrDefault()
            ?? original.From.Mailboxes.FirstOrDefault();

        if (target?.Address is not null)
        {
            _toBox.Text = target.Address;
        }

        string subject = original.Subject ?? string.Empty;
        _subjectBox.Text = subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
            ? subject
            : $"Re: {subject}".TrimEnd();

        _bodyBox.Text = BuildQuotedBody(original);
        ActiveControl = _bodyBox;
    }

    private static string BuildQuotedBody(MimeMessage original)
    {
        string sender = original.From.Mailboxes.FirstOrDefault() is { } mailbox
            ? (string.IsNullOrWhiteSpace(mailbox.Name) ? mailbox.Address ?? "unknown" : mailbox.Name)
            : "unknown sender";

        var quoted = new StringBuilder();
        quoted.AppendLine($"On {original.Date.ToLocalTime():dd MMM yyyy HH:mm}, {sender} wrote:");

        string text = EmailBodyFormatter.ToPlainText(original);
        foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
        {
            quoted.AppendLine("> " + line);
        }

        return quoted.ToString();
    }

    private void AddAttachments()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select files to attach",
            Multiselect = true,
            Filter = "All files (*.*)|*.*",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string file in dialog.FileNames)
        {
            AddAttachment(file);
        }

        RefreshAttachmentList();
    }

    private void AddAttachment(string file)
    {
        FileInfo info;
        try
        {
            info = new FileInfo(file);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(this, $"Could not access '{file}': {ex.Message}", "Attachment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!info.Exists)
        {
            MessageBox.Show(this, $"File not found: {file}", "Attachment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        long maxMb = EmailServerSettings.AttachmentMaxBytes / (1024 * 1024);
        if (info.Length > EmailServerSettings.AttachmentMaxBytes)
        {
            MessageBox.Show(
                this,
                $"'{info.Name}' ({info.Length / (1024 * 1024)} MB) exceeds the per-file limit of {maxMb} MB and was not added.",
                "Attachment too large",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (info.Length > EmailServerSettings.AttachmentWarnBytes)
        {
            DialogResult answer = MessageBox.Show(
                this,
                $"'{info.Name}' is {info.Length / (1024 * 1024)} MB. Attach it anyway?",
                "Large attachment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }
        }

        if (_attachments.Any(a => string.Equals(a.Path, info.FullName, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        _attachments.Add(new AttachmentItem(info.FullName));
    }

    private void RemoveSelectedAttachment()
    {
        if (_attachmentList.SelectedItem is not AttachmentItem item)
        {
            return;
        }

        _attachments.Remove(item);
        RefreshAttachmentList();
    }

    private void RefreshAttachmentList()
    {
        _attachmentList.BeginUpdate();
        _attachmentList.Items.Clear();
        foreach (AttachmentItem item in _attachments)
        {
            _attachmentList.Items.Add(item);
        }

        _attachmentList.EndUpdate();
        _removeButton.Enabled = _attachmentList.SelectedIndex >= 0;
    }

    private async Task SendAsync()
    {
        if (_sending)
        {
            return; // FR-05: repeated clicks must not create duplicate sends.
        }

        List<MailboxAddress> recipients = ParseRecipients(_toBox.Text, out string invalid);
        if (recipients.Count == 0)
        {
            ShowError("Enter at least one valid recipient address.");
            _toBox.Focus();
            return;
        }

        if (invalid.Length > 0)
        {
            ShowError($"'{invalid}' is not a valid email address.");
            _toBox.Focus();
            return;
        }

        if (_subjectBox.Text.Trim().Length == 0)
        {
            if (MessageBox.Show(this, "Send this message without a subject?", "Empty subject", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                _subjectBox.Focus();
                return;
            }
        }

        foreach (AttachmentItem attachment in _attachments)
        {
            if (!File.Exists(attachment.Path))
            {
                ShowError($"Attachment '{System.IO.Path.GetFileName(attachment.Path)}' is no longer available. Remove it and attach the file again.");
                return;
            }
        }

        _sending = true;
        _sendButton.Enabled = false;
        _attachButton.Enabled = false;
        _removeButton.Enabled = false;
        _statusLabel.ForeColor = Color.DimGray;
        _statusLabel.Text = "Sending...";

        try
        {
            MimeMessage message = BuildMessage(recipients);
            await _session.SendAsync(message).ConfigureAwait(true);

            MessageBox.Show(
                this,
                "Message sent.\n\nNote: the SMTP server accepted the message. Final delivery to the recipient's inbox is handled by the email system and is not confirmed here.",
                "Email Client",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (AuthenticationException)
        {
            ShowError("Sending failed: Gmail rejected the sign-in. Check your app password and sign in again.");
        }
        catch (ServiceNotConnectedException)
        {
            ShowError("Sending failed: could not reach the Gmail SMTP server. Check your internet connection.");
        }
        catch (System.Net.Sockets.SocketException)
        {
            ShowError("Network error: the Gmail SMTP server could not be reached.");
        }
        catch (TimeoutException)
        {
            ShowError("Sending timed out. Please try again.");
        }
        catch (InvalidOperationException)
        {
            // D-05: do not surface raw internal exception text; the only
            // InvalidOperationException this form throws itself carries an
            // attachment name, which the attachment re-validation above
            // already reports. Keep details in the debug output.
            ShowError("Sending failed. Please check the recipients and attachments, then try again.");
            System.Diagnostics.Debug.WriteLine("Send failed with InvalidOperationException.");
        }
        catch (Exception ex)
        {
            ShowError($"Unexpected error ({ex.GetType().Name}). See debug output for details.");
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            // FR-05: the compose content is preserved when sending fails.
            _sending = false;
            _sendButton.Enabled = true;
            _attachButton.Enabled = true;
            _removeButton.Enabled = _attachmentList.SelectedIndex >= 0;
            if (_statusLabel.Text == "Sending...")
            {
                _statusLabel.Text = string.Empty;
            }
        }
    }

    private MimeMessage BuildMessage(IReadOnlyList<MailboxAddress> recipients)
    {
        var message = new MimeMessage
        {
            Subject = _subjectBox.Text,
        };
        message.From.Add(MailboxAddress.Parse(_session.Account.Address));
        message.To.AddRange(recipients);

        if (_original is not null && !string.IsNullOrEmpty(_original.MessageId))
        {
            // FR-07: keep the reply in the same thread.
            message.InReplyTo = _original.MessageId;
            foreach (string reference in _original.References)
            {
                message.References.Add(reference);
            }

            message.References.Add(_original.MessageId);
        }

        var builder = new BodyBuilder
        {
            TextBody = _bodyBox.Text,
        };

        foreach (AttachmentItem attachment in _attachments)
        {
            try
            {
                builder.Attachments.Add(attachment.Path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FileNotFoundException)
            {
                throw new InvalidOperationException($"Could not read attachment '{System.IO.Path.GetFileName(attachment.Path)}'.", ex);
            }
        }

        message.Body = builder.ToMessageBody();
        return message;
    }

    private static List<MailboxAddress> ParseRecipients(string input, out string invalid)
    {
        var recipients = new List<MailboxAddress>();
        invalid = string.Empty;

        foreach (string part in input.Split(',', ';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            // D-06: MailboxAddress.TryParse can throw FormatException for some
            // malformed inputs (e.g. unbalanced quotes/comments). Treat any
            // parse failure as an invalid address, never let it escape.
            MailboxAddress? address = null;
            try
            {
                MailboxAddress.TryParse(part, out address);
            }
            catch (FormatException)
            {
                address = null;
            }
            catch (ArgumentException)
            {
                address = null;
            }

            if (address is not null)
            {
                recipients.Add(address);
            }
            else if (invalid.Length == 0)
            {
                invalid = part;
            }
        }

        return recipients;
    }

    private void ShowError(string message)
    {
        _statusLabel.ForeColor = Color.Firebrick;
        _statusLabel.Text = message;
    }

    private sealed record AttachmentItem(string Path)
    {
        public override string ToString() => System.IO.Path.GetFileName(Path);
    }
}
