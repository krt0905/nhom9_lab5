using Bai03.Models;
using Bai03.Services;

namespace Bai03.Forms
{
    public partial class Pop3ReaderForm : Form
    {
        private readonly MailReaderService _mailService = new MailReaderService();

        public Pop3ReaderForm()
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
                MailFetchResult result = await _mailService.FetchEmailsAsync(settings, progress);
                DisplayFetchResult(result);
            }
            catch (Exception ex)
            {
                string protocolName = settings.Protocol == MailProtocol.Pop3 ? "POP3" : "IMAP";
                lblStatus.Text = $"Kết nối {protocolName} thất bại.";
                MessageBox.Show(
                    $"Không thể đọc email qua {protocolName}.\n\nChi tiết lỗi: {ex.Message}",
                    $"Lỗi {protocolName}",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void radProtocol_CheckedChanged(object sender, EventArgs e)
        {
            if (radPop3.Checked)
            {
                lblServer.Text = "POP3 Server:";
                txtServer.Text = "pop.gmail.com";
                nudPort.Value = 995;
                lblRecentTitle.Text = "Loaded:";
                lblStatus.Text = "Sẵn sàng (POP3)";
            }
            else if (radImap.Checked)
            {
                lblServer.Text = "IMAP Server:";
                txtServer.Text = "imap.gmail.com";
                nudPort.Value = 993;
                lblRecentTitle.Text = "Recent:";
                lblStatus.Text = "Sẵn sàng (IMAP)";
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
                Protocol = radPop3.Checked ? MailProtocol.Pop3 : MailProtocol.Imap,
                Host = txtServer.Text.Trim(),
                Port = (int)nudPort.Value,
                UseSsl = chkUseSsl.Checked,
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                MaxMessages = (int)nudLimit.Value
            };
        }

        private void DisplayFetchResult(MailFetchResult result)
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
            radPop3.Enabled = !isLoading;
            radImap.Enabled = !isLoading;
            Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
