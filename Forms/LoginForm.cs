namespace EmailClient.Forms;

using EmailClient.Services;
using MailKit;
using MailKit.Security;

/// <summary>
/// Login screen (FR-01). Validates input, authenticates against Gmail IMAP
/// asynchronously, and hands the opened <see cref="EmailSession"/> to the main
/// window. The password is never logged or persisted.
/// </summary>
public sealed class LoginForm : Form
{
    private readonly TextBox _emailBox = new();
    private readonly TextBox _passwordBox = new();
    private readonly Button _loginButton = new();
    private readonly Button _togglePasswordButton = new();
    private readonly Label _statusLabel = new();
    private bool _busy;

    public LoginForm()
    {
        Text = "Email Client - Sign in";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(840, 520); // doubled from 420 x 260
        Font = new Font("Segoe UI", 9.75f);

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(48),
            ColumnCount = 3,
            RowCount = 6,
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));

        var title = new Label
        {
            Text = "Sign in with your Gmail account",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        };
        table.SetColumnSpan(title, 3);
        table.Controls.Add(title, 0, 0);

        table.Controls.Add(new Label { Text = "&Email:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        _emailBox.Dock = DockStyle.Fill;
        _emailBox.PlaceholderText = "you@gmail.com";
        table.Controls.Add(_emailBox, 1, 1);
        table.SetColumnSpan(_emailBox, 2);

        table.Controls.Add(new Label { Text = "&App Password:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        _passwordBox.Dock = DockStyle.Fill;
        _passwordBox.UseSystemPasswordChar = true;
        table.Controls.Add(_passwordBox, 1, 2);

        _togglePasswordButton.Text = "Show";
        _togglePasswordButton.Dock = DockStyle.Fill;
        _togglePasswordButton.TabStop = false;
        _togglePasswordButton.Click += (_, _) => TogglePasswordVisibility();
        table.Controls.Add(_togglePasswordButton, 2, 2);

        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.ForeColor = Color.Firebrick;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        table.SetColumnSpan(_statusLabel, 3);
        table.Controls.Add(_statusLabel, 0, 3);

        _loginButton.Text = "&Sign in";
        _loginButton.Dock = DockStyle.Fill;
        _loginButton.Height = 68;
        _loginButton.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _loginButton.Click += async (_, _) => await LoginAsync().ConfigureAwait(true);
        table.SetColumnSpan(_loginButton, 3);
        table.Controls.Add(_loginButton, 0, 4);

        var hint = new Label
        {
            Text = "Use a Gmail App Password (Google Account > Security > 2-Step Verification > App passwords).",
            Dock = DockStyle.Fill,
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            Height = 80,
        };
        table.SetColumnSpan(hint, 3);
        table.Controls.Add(hint, 0, 5);

        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Controls.Add(table);
        AcceptButton = _loginButton;

        _emailBox.TextChanged += (_, _) => _statusLabel.Text = string.Empty;
        _passwordBox.TextChanged += (_, _) => _statusLabel.Text = string.Empty;
    }

    private void TogglePasswordVisibility()
    {
        _passwordBox.UseSystemPasswordChar = !_passwordBox.UseSystemPasswordChar;
        _togglePasswordButton.Text = _passwordBox.UseSystemPasswordChar ? "Show" : "Hide";
    }

    private async Task LoginAsync()
    {
        if (_busy)
        {
            return; // FR-01: one login operation at a time.
        }

        _statusLabel.ForeColor = Color.Firebrick;

        // FR-01: validate input before any network activity.
        string address = _emailBox.Text.Trim();
        string password = _passwordBox.Text;

        if (address.Length == 0 || password.Length == 0)
        {
            _statusLabel.Text = "Please enter both your email address and app password.";
            return;
        }

        if (!IsValidEmailAddress(address))
        {
            _statusLabel.Text = "That does not look like a valid email address.";
            return;
        }

        _busy = true;
        _loginButton.Enabled = false;
        _emailBox.Enabled = false;
        _passwordBox.Enabled = false;
        _statusLabel.ForeColor = Color.DimGray;
        _statusLabel.Text = "Connecting to Gmail...";

        try
        {
            // NFR-01: network work happens off the UI thread.
            EmailSession session = await EmailSession.LoginAsync(address, password).ConfigureAwait(true);

            _statusLabel.Text = string.Empty;
            Hide();

            // F-1 fix: LoginForm owns the session lifetime. The session is
            // disposed exactly once when the main window closes - whether by
            // Logout, the window X button, or an exception - so the IMAP
            // connection and credentials never outlive the UI.
            bool disposed = false;
            try
            {
                using var main = new MainForm(session);
                main.ShowDialog(this);
            }
            finally
            {
                if (!disposed)
                {
                    disposed = true;
                    await session.DisposeAsync().ConfigureAwait(true);
                }
            }

            // The main window closed (logout or close): return to a fresh login.
            _passwordBox.Clear();
            _emailBox.Clear();
            _emailBox.Focus();
            Show();
        }
        catch (OperationCanceledException)
        {
            ShowError("The connection attempt was cancelled.");
        }
        catch (AuthenticationException)
        {
            // FR-01: wrong credentials - the session already disconnected the client.
            ShowError("Sign-in failed: the email address or app password was rejected by Gmail.");
        }
        catch (SslHandshakeException)
        {
            ShowError("Could not establish a secure (TLS) connection to Gmail. Check your network or proxy settings.");
        }
        catch (ServiceNotConnectedException)
        {
            ShowError("Could not reach the Gmail IMAP server. Check your internet connection.");
        }
        catch (System.Net.Sockets.SocketException)
        {
            ShowError("Network error: the Gmail server could not be reached (DNS or connection failure).");
        }
        catch (TimeoutException)
        {
            ShowError("The connection to Gmail timed out. Please try again.");
        }
        catch (Exception ex)
        {
            // NFR-02: friendly message; ex.ToString() may contain sensitive data,
            // so only the exception type is surfaced.
            ShowError($"Unexpected error ({ex.GetType().Name}). See debug output for details.");
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            _busy = false;
            _loginButton.Enabled = true;
            _emailBox.Enabled = true;
            _passwordBox.Enabled = true;
        }
    }

    private void ShowError(string message)
    {
        _statusLabel.ForeColor = Color.Firebrick;
        _statusLabel.Text = message;
    }

    private static bool IsValidEmailAddress(string value)
    {
        return value.Contains('@')
            && !value.StartsWith('@')
            && !value.EndsWith('@')
            && value.Contains('.')
            && !value.Contains(' ');
    }
}
