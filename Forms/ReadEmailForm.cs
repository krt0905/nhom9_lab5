namespace EmailClient.Forms;

using EmailClient.Models;
using EmailClient.Services;
using MimeKit;

/// <summary>
/// Message reader (FR-04, FR-07). Shows headers and the body as plain text -
/// email HTML is never rendered as active content (see <see cref="EmailBodyFormatter"/>).
/// Marks the message as seen on the server and offers Reply.
/// </summary>
public sealed class ReadEmailForm : Form
{
    private readonly EmailSession _session;
    private readonly EmailSummary _summary;
    private readonly MimeMessage _message;
    private readonly RichTextBox _bodyBox = new();
    private readonly Button _replyButton = new();
    private readonly Button _closeButton = new();
    private bool _markedAsRead;

    /// <summary>True when the message was successfully marked as seen.</summary>
    public bool MarkedAsRead => _markedAsRead;

    public ReadEmailForm(EmailSession session, EmailSummary summary, MimeMessage message)
    {
        _session = session;
        _summary = summary;
        _message = message;

        Text = string.IsNullOrWhiteSpace(message.Subject) ? "Read email" : message.Subject;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 560);
        MinimumSize = new Size(560, 420);
        Font = new Font("Segoe UI", 9.75f);
        ShowInTaskbar = false;

        var headerTable = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12, 12, 12, 6),
        };
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddHeaderRow(headerTable, 0, "From:", FormatMailbox(message.From.Mailboxes.FirstOrDefault()));
        AddHeaderRow(headerTable, 1, "To:", string.Join(", ", message.To.Mailboxes.Select(FormatMailbox)));
        AddHeaderRow(headerTable, 2, "Subject:", string.IsNullOrWhiteSpace(message.Subject) ? "(no subject)" : message.Subject);
        AddHeaderRow(headerTable, 3, "Date:", message.Date.ToLocalTime().ToString("ddd, dd MMM yyyy HH:mm"));

        _bodyBox.Dock = DockStyle.Fill;
        _bodyBox.ReadOnly = true;
        _bodyBox.BorderStyle = BorderStyle.None;
        _bodyBox.DetectUrls = false; // FR-04: email content is untrusted; no active content.
        _bodyBox.WordWrap = true;
        _bodyBox.Text = EmailBodyFormatter.ToPlainText(message);
        _bodyBox.Font = new Font("Consolas", 10f);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12),
            Height = 52,
        };
        _closeButton.Text = "Close";
        _closeButton.DialogResult = DialogResult.Cancel;
        _closeButton.AutoSize = true;
        _replyButton.Text = "Reply";
        _replyButton.AutoSize = true;
        _replyButton.Click += (_, _) => OpenReply();
        buttonPanel.Controls.Add(_closeButton);
        buttonPanel.Controls.Add(_replyButton);

        Controls.Add(_bodyBox);
        Controls.Add(headerTable);
        Controls.Add(buttonPanel);

        CancelButton = _closeButton;

        Load += async (_, _) => await MarkAsReadAsync().ConfigureAwait(true);
    }

    private async Task MarkAsReadAsync()
    {
        try
        {
            await _session.Imap.MarkAsReadAsync(_summary.UniqueId).ConfigureAwait(true);
            _markedAsRead = true;
        }
        catch (Exception ex)
        {
            // Non-fatal: the message is still readable in this window.
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void OpenReply()
    {
        using var compose = new ComposeEmailForm(_session, _message);
        compose.ShowDialog(this);
    }

    private static void AddHeaderRow(TableLayoutPanel table, int row, string caption, string value)
    {
        table.Controls.Add(new Label { Text = caption, TextAlign = ContentAlignment.TopLeft, Dock = DockStyle.Fill, ForeColor = Color.DimGray }, 0, row);
        table.Controls.Add(new Label { Text = value, TextAlign = ContentAlignment.TopLeft, Dock = DockStyle.Fill, AutoEllipsis = true }, 1, row);
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
    }

    private static string FormatMailbox(MailboxAddress? mailbox)
    {
        if (mailbox is null)
        {
            return "(unknown)";
        }

        return string.IsNullOrWhiteSpace(mailbox.Name)
            ? mailbox.Address ?? "(unknown)"
            : $"{mailbox.Name} <{mailbox.Address}>";
    }
}
