namespace EmailClient.Forms;

using EmailClient.Configuration;
using EmailClient.Models;
using EmailClient.Services;
using MimeKit;

/// <summary>
/// Main window (FR-02, FR-03): inbox list of message summaries, refresh,
/// compose entry point and logout. Loads only summaries (no bodies) and pages
/// through the newest messages in chunks of InboxPageSize.
/// </summary>
public sealed class MainForm : Form
{
    private readonly EmailSession _session;
    private readonly ListView _listView = new();
    private readonly Button _composeButton = new();
    private readonly Button _refreshButton = new();
    private readonly Button _loadMoreButton = new();
    private readonly Button _logoutButton = new();
    private readonly Label _accountLabel = new();
    private readonly Label _statusLabel = new();
    private bool _loading;
    private bool _opening;
    private bool _allLoaded;
    private int _skipNewest;

    public MainForm(EmailSession session)
    {
        _session = session;

        Text = "Email Client - Inbox";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(980, 620);
        MinimumSize = new Size(760, 480);
        Font = new Font("Segoe UI", 9.75f);

        BuildListView();
        BuildToolbar();
        BuildStatusBar();

        Load += async (_, _) => await LoadInboxAsync(reset: true).ConfigureAwait(true);
        _listView.DoubleClick += async (_, _) => await OpenSelectedAsync().ConfigureAwait(true);
        _listView.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                await OpenSelectedAsync().ConfigureAwait(true);
            }
        };
    }

    private void BuildToolbar()
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(10, 6, 10, 6) };

        _composeButton.Text = "Compose";
        _composeButton.AutoSize = true;
        _composeButton.Click += (_, _) => OpenCompose();

        _refreshButton.Text = "Refresh";
        _refreshButton.AutoSize = true;
        _refreshButton.Click += async (_, _) => await LoadInboxAsync(reset: true).ConfigureAwait(true);

        _loadMoreButton.Text = "Load more";
        _loadMoreButton.AutoSize = true;
        _loadMoreButton.Click += async (_, _) => await LoadInboxAsync(reset: false).ConfigureAwait(true);

        _logoutButton.Text = "Logout";
        _logoutButton.AutoSize = true;
        _logoutButton.Click += async (_, _) => await LogoutAsync().ConfigureAwait(true);

        _accountLabel.Text = _session.Account.Address;
        _accountLabel.AutoSize = true;
        _accountLabel.ForeColor = Color.DimGray;
        _accountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        buttons.Controls.AddRange(new Control[] { _composeButton, _refreshButton, _loadMoreButton });

        var rightButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
        };
        rightButtons.Controls.Add(_accountLabel);
        rightButtons.Controls.Add(_logoutButton);

        toolbar.Controls.Add(buttons);      // Dock = Fill, chiếm phần còn lại
        toolbar.Controls.Add(rightButtons); // Dock = Right, được layout trước
        Controls.Add(toolbar);
    }

    private void BuildListView()
    {
        _listView.Dock = DockStyle.Fill;
        _listView.View = View.Details;
        _listView.FullRowSelect = true;
        _listView.MultiSelect = false;
        _listView.HideSelection = false;
        _listView.Columns.Add("From", 240);
        _listView.Columns.Add("Subject", 460);
        _listView.Columns.Add("Received", 150);
        _listView.Columns.Add("Status", 90);
        Controls.Add(_listView);
    }

    private void BuildStatusBar()
    {
        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 26;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.Padding = new Padding(10, 0, 0, 0);
        Controls.Add(_statusLabel);
    }

    private async Task LoadInboxAsync(bool reset)
    {
        if (_loading)
        {
            return; // TEST-21: repeated clicks must not stack operations.
        }

        _loading = true;
        SetBusy(true);

        try
        {
            if (reset)
            {
                _skipNewest = 0;
                _allLoaded = false;
                _listView.Items.Clear();
                _loadMoreButton.Text = "Load more";
            }

            IReadOnlyList<EmailSummary> page = await _session.Imap
                .GetSummariesAsync(EmailServerSettings.InboxPageSize, _skipNewest)
                .ConfigureAwait(true);

            foreach (EmailSummary summary in page)
            {
                _listView.Items.Add(CreateItem(summary));
            }

            _skipNewest += page.Count;
            if (page.Count < EmailServerSettings.InboxPageSize)
            {
                _allLoaded = true;
            }

            if (_listView.Items.Count == 0)
            {
                // TEST-08: empty inbox is a normal state, not an error.
                _statusLabel.Text = "Your inbox is empty.";
            }
            else if (_allLoaded)
            {
                _statusLabel.Text = $"{_listView.Items.Count} message(s) - all mail loaded";
            }
            else
            {
                _statusLabel.Text = $"Loaded {_listView.Items.Count} message(s) - use 'Load more' to see older mail";
            }
        }
        catch (OperationCanceledException)
        {
            // D-04: reachable since the D-01 fix - logout (or app shutdown)
            // cancels in-flight IMAP work via the session shutdown token.
            // The window is closing anyway; just avoid an error dialog.
            _statusLabel.Text = "Operation cancelled.";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = FriendlyError(ex, "Could not load the inbox.");
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            _loading = false;
            SetBusy(false);
        }
    }

    private async Task OpenSelectedAsync()
    {
        // D-02: only one reader-opening operation at a time. The ListView is
        // not disabled by SetBusy, so a fast double-click could otherwise
        // start two fetches and stack two reader dialogs.
        if (_opening)
        {
            return;
        }

        if (_listView.SelectedItems.Count == 0)
        {
            return;
        }

        if (_listView.SelectedItems[0].Tag is not EmailSummary summary)
        {
            return;
        }

        _opening = true;
        SetBusy(true);
        try
        {
            // FR-04: fetch the full message by its stable UniqueId.
            MimeMessage message = await _session.Imap.GetMessageAsync(summary.UniqueId).ConfigureAwait(true);

            using var reader = new ReadEmailForm(_session, summary, message);
            reader.ShowDialog(this);

            // Reflect the read/unread change in the list without a full reload.
            if (reader.MarkedAsRead)
            {
                summary.IsRead = true;
                ListViewItem? item = _listView.SelectedItems.Count > 0 ? _listView.SelectedItems[0] : null;
                if (item is not null)
                {
                    item.SubItems[3].Text = "Read";
                    item.Font = new Font(item.Font, FontStyle.Regular);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                FriendlyError(ex, "Could not open the selected message."),
                "Email Client",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            _opening = false;
            SetBusy(false);
        }
    }

    private void OpenCompose()
    {
        using var compose = new ComposeEmailForm(_session);
        compose.ShowDialog(this);
    }

    private async Task LogoutAsync()
    {
        SetBusy(true);
        try
        {
            // FR-02: disconnect, clear credentials, return to the login screen.
            await _session.LogoutAsync().ConfigureAwait(true);
            Close();
        }
        catch (Exception ex)
        {
            // Logout must not trap the user on this screen.
            System.Diagnostics.Debug.WriteLine(ex);
            Close();
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _composeButton.Enabled = !busy;
        _refreshButton.Enabled = !busy;
        _loadMoreButton.Enabled = !busy && !_allLoaded;
        _loadMoreButton.Text = _allLoaded ? "All loaded" : "Load more";
        _logoutButton.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private static ListViewItem CreateItem(EmailSummary summary)
    {
        var item = new ListViewItem(summary.From)
        {
            Tag = summary,
        };
        item.SubItems.Add(summary.Subject);
        item.SubItems.Add(summary.Date.ToLocalTime().ToString("dd MMM yyyy HH:mm"));
        item.SubItems.Add(summary.IsRead ? "Read" : "Unread");

        if (!summary.IsRead)
        {
            item.Font = new Font(item.Font, FontStyle.Bold);
        }

        return item;
    }

    private static string FriendlyError(Exception ex, string fallback)
    {
        return ex switch
        {
            OperationCanceledException => "The operation was cancelled.",
            MailKit.ServiceNotConnectedException => "The connection to Gmail was lost. Try Refresh.",
            System.Net.Sockets.SocketException => "Network error: Gmail could not be reached.",
            TimeoutException => "The operation timed out. Please try again.",
            _ => fallback,
        };
    }
}
