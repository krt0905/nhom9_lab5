using Bai02.Models;
using Bai02.Services;

namespace Bai02.Forms
{
    public partial class ImapReaderForm : Form
    {
        private readonly ImapMailService _imapService = new ImapMailService();

        public ImapReaderForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var settings = ReadConnectionSettings();
            string? validationError = settings.Validate();
            if (validationError != null)
            {
                MessageBox.Show(validationError, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetLoadingState(true);
            lvEmails.Items.Clear();
            rtbEmailBody.Clear();

            var progress = new Progress<string>(status => lblStatus.Text = status);

            try
            {
                InboxFetchResult result = await _imapService.FetchInboxAsync(settings, progress);
                DisplayFetchResult(result);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Kết nối thất bại.";
                MessageBox.Show(
                    $"Không thể đọc email qua IMAP.\n\nChi tiết lỗi: {ex.Message}",
                    "Lỗi IMAP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lvEmails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0)
            {
                rtbEmailBody.Clear();
                return;
            }

            if (lvEmails.SelectedItems[0].Tag is EmailSummary email)
            {
                rtbEmailBody.Text =
                    $"Tiêu đề: {email.Subject}{Environment.NewLine}" +
                    $"Người gửi: {email.From}{Environment.NewLine}" +
                    $"Người nhận: {email.To}{Environment.NewLine}" +
                    $"Thời gian: {email.FormattedDate}{Environment.NewLine}" +
                    $"{new string('-', 60)}{Environment.NewLine}" +
                    email.BodyPreview;
            }
        }

        private MailConnectionSettings ReadConnectionSettings()
        {
            return new MailConnectionSettings
            {
                Host = txtServer.Text.Trim(),
                Port = (int)nudPort.Value,
                UseSsl = chkUseSsl.Checked,
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                MaxMessages = (int)nudLimit.Value
            };
        }

        private void DisplayFetchResult(InboxFetchResult result)
        {
            lblTotalValue.Text = result.TotalCount.ToString();
            lblRecentValue.Text = result.RecentCount.ToString();

            lvEmails.BeginUpdate();
            try
            {
                lvEmails.Items.Clear();
                foreach (EmailSummary email in result.Emails)
                {
                    var item = new ListViewItem(email.Subject)
                    {
                        Tag = email
                    };
                    item.SubItems.Add(email.From);
                    item.SubItems.Add(email.FormattedDate);
                    lvEmails.Items.Add(item);
                }
            }
            finally
            {
                lvEmails.EndUpdate();
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            btnLogin.Enabled = !isLoading;
            btnLogin.Text = isLoading ? "Đang tải..." : "LOGIN";
            txtEmail.Enabled = !isLoading;
            txtPassword.Enabled = !isLoading;
            txtServer.Enabled = !isLoading;
            nudPort.Enabled = !isLoading;
            chkUseSsl.Enabled = !isLoading;
            nudLimit.Enabled = !isLoading;
            Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
