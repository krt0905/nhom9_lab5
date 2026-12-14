namespace Bai03.Forms
{
    partial class Pop3ReaderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpLogin = new System.Windows.Forms.GroupBox();
            radImap = new System.Windows.Forms.RadioButton();
            radPop3 = new System.Windows.Forms.RadioButton();
            lblProtocol = new System.Windows.Forms.Label();
            lblNote = new System.Windows.Forms.Label();
            btnLogin = new System.Windows.Forms.Button();
            nudLimit = new System.Windows.Forms.NumericUpDown();
            lblLimit = new System.Windows.Forms.Label();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            chkUseSsl = new System.Windows.Forms.CheckBox();
            nudPort = new System.Windows.Forms.NumericUpDown();
            lblPort = new System.Windows.Forms.Label();
            txtServer = new System.Windows.Forms.TextBox();
            lblServer = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            lblTotalTitle = new System.Windows.Forms.Label();
            lblTotalValue = new System.Windows.Forms.Label();
            lblRecentTitle = new System.Windows.Forms.Label();
            lblRecentValue = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            splitContainerEmails = new System.Windows.Forms.SplitContainer();
            lvEmails = new System.Windows.Forms.ListView();
            colSubject = new System.Windows.Forms.ColumnHeader();
            colFrom = new System.Windows.Forms.ColumnHeader();
            colDate = new System.Windows.Forms.ColumnHeader();
            grpEmailDetail = new System.Windows.Forms.GroupBox();
            rtbEmailBody = new System.Windows.Forms.RichTextBox();
            grpLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLimit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerEmails).BeginInit();
            splitContainerEmails.Panel1.SuspendLayout();
            splitContainerEmails.Panel2.SuspendLayout();
            splitContainerEmails.SuspendLayout();
            grpEmailDetail.SuspendLayout();
            SuspendLayout();
            // 
            // grpLogin
            // 
            grpLogin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpLogin.Controls.Add(radImap);
            grpLogin.Controls.Add(radPop3);
            grpLogin.Controls.Add(lblProtocol);
            grpLogin.Controls.Add(lblNote);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(nudLimit);
            grpLogin.Controls.Add(lblLimit);
            grpLogin.Controls.Add(chkShowPassword);
            grpLogin.Controls.Add(chkUseSsl);
            grpLogin.Controls.Add(nudPort);
            grpLogin.Controls.Add(lblPort);
            grpLogin.Controls.Add(txtServer);
            grpLogin.Controls.Add(lblServer);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtEmail);
            grpLogin.Controls.Add(lblEmail);
            grpLogin.Location = new System.Drawing.Point(16, 12);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new System.Drawing.Size(852, 160);
            grpLogin.TabIndex = 0;
            grpLogin.TabStop = false;
            grpLogin.Text = "Thông tin đăng nhập (POP3 / IMAP)";
            // 
            // radImap
            // 
            radImap.AutoSize = true;
            radImap.Location = new System.Drawing.Point(190, 98);
            radImap.Name = "radImap";
            radImap.Size = new System.Drawing.Size(55, 19);
            radImap.TabIndex = 16;
            radImap.Text = "IMAP";
            radImap.UseVisualStyleBackColor = true;
            radImap.CheckedChanged += radProtocol_CheckedChanged;
            // 
            // radPop3
            // 
            radPop3.AutoSize = true;
            radPop3.Checked = true;
            radPop3.Location = new System.Drawing.Point(86, 98);
            radPop3.Name = "radPop3";
            radPop3.Size = new System.Drawing.Size(84, 19);
            radPop3.TabIndex = 15;
            radPop3.TabStop = true;
            radPop3.Text = "POP3 (POP)";
            radPop3.UseVisualStyleBackColor = true;
            radPop3.CheckedChanged += radProtocol_CheckedChanged;
            // 
            // lblProtocol
            // 
            lblProtocol.AutoSize = true;
            lblProtocol.Location = new System.Drawing.Point(16, 100);
            lblProtocol.Name = "lblProtocol";
            lblProtocol.Size = new System.Drawing.Size(61, 15);
            lblProtocol.TabIndex = 14;
            lblProtocol.Text = "Giao thức:";
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.ForeColor = System.Drawing.Color.DimGray;
            lblNote.Location = new System.Drawing.Point(16, 129);
            lblNote.Name = "lblNote";
            lblNote.Size = new System.Drawing.Size(610, 15);
            lblNote.TabIndex = 13;
            lblNote.Text = "Lưu ý: Với Gmail POP3, cần bật POP trong cài đặt Gmail và dùng App Password (có thể thêm tiền tố recent: trước email).";
            // 
            // btnLogin
            // 
            btnLogin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLogin.BackColor = System.Drawing.Color.FromArgb(16, 124, 16);
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(706, 62);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(130, 38);
            btnLogin.TabIndex = 12;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // nudLimit
            // 
            nudLimit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            nudLimit.Location = new System.Drawing.Point(622, 64);
            nudLimit.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudLimit.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudLimit.Name = "nudLimit";
            nudLimit.Size = new System.Drawing.Size(68, 23);
            nudLimit.TabIndex = 11;
            nudLimit.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblLimit
            // 
            lblLimit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblLimit.AutoSize = true;
            lblLimit.Location = new System.Drawing.Point(552, 67);
            lblLimit.Name = "lblLimit";
            lblLimit.Size = new System.Drawing.Size(64, 15);
            lblLimit.TabIndex = 10;
            lblLimit.Text = "Tải tối đa:";
            // 
            // chkShowPassword
            // 
            chkShowPassword.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new System.Drawing.Point(420, 66);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(104, 19);
            chkShowPassword.TabIndex = 9;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkUseSsl
            // 
            chkUseSsl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            chkUseSsl.AutoSize = true;
            chkUseSsl.Checked = true;
            chkUseSsl.CheckState = System.Windows.Forms.CheckState.Checked;
            chkUseSsl.Location = new System.Drawing.Point(790, 30);
            chkUseSsl.Name = "chkUseSsl";
            chkUseSsl.Size = new System.Drawing.Size(46, 19);
            chkUseSsl.TabIndex = 8;
            chkUseSsl.Text = "SSL";
            chkUseSsl.UseVisualStyleBackColor = true;
            // 
            // nudPort
            // 
            nudPort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            nudPort.Location = new System.Drawing.Point(714, 28);
            nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPort.Name = "nudPort";
            nudPort.Size = new System.Drawing.Size(68, 23);
            nudPort.TabIndex = 7;
            nudPort.Value = new decimal(new int[] { 995, 0, 0, 0 });
            // 
            // lblPort
            // 
            lblPort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(676, 31);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(32, 15);
            lblPort.TabIndex = 6;
            lblPort.Text = "Port:";
            // 
            // txtServer
            // 
            txtServer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtServer.Location = new System.Drawing.Point(504, 28);
            txtServer.Name = "txtServer";
            txtServer.Size = new System.Drawing.Size(162, 23);
            txtServer.TabIndex = 5;
            txtServer.Text = "pop.gmail.com";
            // 
            // lblServer
            // 
            lblServer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblServer.AutoSize = true;
            lblServer.Location = new System.Drawing.Point(420, 31);
            lblServer.Name = "lblServer";
            lblServer.Size = new System.Drawing.Size(74, 15);
            lblServer.TabIndex = 4;
            lblServer.Text = "POP3 Server:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPassword.Location = new System.Drawing.Point(86, 64);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập App Password";
            txtPassword.Size = new System.Drawing.Size(316, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(16, 67);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(60, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtEmail.Location = new System.Drawing.Point(86, 28);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@gmail.com";
            txtEmail.Size = new System.Drawing.Size(316, 23);
            txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new System.Drawing.Point(16, 31);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(39, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTotalTitle.Location = new System.Drawing.Point(18, 182);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new System.Drawing.Size(39, 15);
            lblTotalTitle.TabIndex = 1;
            lblTotalTitle.Text = "Total:";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Location = new System.Drawing.Point(64, 182);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new System.Drawing.Size(13, 15);
            lblTotalValue.TabIndex = 2;
            lblTotalValue.Text = "0";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRecentTitle.Location = new System.Drawing.Point(150, 182);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new System.Drawing.Size(55, 15);
            lblRecentTitle.TabIndex = 3;
            lblRecentTitle.Text = "Loaded:";
            // 
            // lblRecentValue
            // 
            lblRecentValue.AutoSize = true;
            lblRecentValue.Location = new System.Drawing.Point(211, 182);
            lblRecentValue.Name = "lblRecentValue";
            lblRecentValue.Size = new System.Drawing.Size(13, 15);
            lblRecentValue.TabIndex = 4;
            lblRecentValue.Text = "0";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(16, 124, 16);
            lblStatus.Location = new System.Drawing.Point(290, 181);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(578, 18);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Sẵn sàng (POP3)";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitContainerEmails
            // 
            splitContainerEmails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            splitContainerEmails.Location = new System.Drawing.Point(16, 208);
            splitContainerEmails.Name = "splitContainerEmails";
            splitContainerEmails.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerEmails.Panel1
            // 
            splitContainerEmails.Panel1.Controls.Add(lvEmails);
            // 
            // splitContainerEmails.Panel2
            // 
            splitContainerEmails.Panel2.Controls.Add(grpEmailDetail);
            splitContainerEmails.Size = new System.Drawing.Size(852, 395);
            splitContainerEmails.SplitterDistance = 230;
            splitContainerEmails.TabIndex = 6;
            // 
            // lvEmails
            // 
            lvEmails.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { colSubject, colFrom, colDate });
            lvEmails.Dock = System.Windows.Forms.DockStyle.Fill;
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.HideSelection = false;
            lvEmails.Location = new System.Drawing.Point(0, 0);
            lvEmails.MultiSelect = false;
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new System.Drawing.Size(852, 230);
            lvEmails.TabIndex = 0;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = System.Windows.Forms.View.Details;
            lvEmails.SelectedIndexChanged += lvEmails_SelectedIndexChanged;
            // 
            // colSubject
            // 
            colSubject.Text = "Email";
            colSubject.Width = 370;
            // 
            // colFrom
            // 
            colFrom.Text = "From";
            colFrom.Width = 280;
            // 
            // colDate
            // 
            colDate.Text = "Thời gian";
            colDate.Width = 175;
            // 
            // grpEmailDetail
            // 
            grpEmailDetail.Controls.Add(rtbEmailBody);
            grpEmailDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            grpEmailDetail.Location = new System.Drawing.Point(0, 0);
            grpEmailDetail.Name = "grpEmailDetail";
            grpEmailDetail.Padding = new System.Windows.Forms.Padding(8);
            grpEmailDetail.Size = new System.Drawing.Size(852, 161);
            grpEmailDetail.TabIndex = 0;
            grpEmailDetail.TabStop = false;
            grpEmailDetail.Text = "Nội dung email (chọn một dòng phía trên để xem chi tiết)";
            // 
            // rtbEmailBody
            // 
            rtbEmailBody.BackColor = System.Drawing.Color.White;
            rtbEmailBody.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbEmailBody.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbEmailBody.Location = new System.Drawing.Point(8, 24);
            rtbEmailBody.Name = "rtbEmailBody";
            rtbEmailBody.ReadOnly = true;
            rtbEmailBody.Size = new System.Drawing.Size(836, 129);
            rtbEmailBody.TabIndex = 0;
            rtbEmailBody.Text = "";
            // 
            // Pop3ReaderForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(884, 617);
            Controls.Add(splitContainerEmails);
            Controls.Add(lblStatus);
            Controls.Add(lblRecentValue);
            Controls.Add(lblRecentTitle);
            Controls.Add(lblTotalValue);
            Controls.Add(lblTotalTitle);
            Controls.Add(grpLogin);
            MinimumSize = new System.Drawing.Size(780, 520);
            Name = "Pop3ReaderForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Lab 5 - Bài 3: Đọc Email (POP3 / IMAP)";
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLimit).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
            splitContainerEmails.Panel1.ResumeLayout(false);
            splitContainerEmails.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerEmails).EndInit();
            splitContainerEmails.ResumeLayout(false);
            grpEmailDetail.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown nudPort;
        private System.Windows.Forms.CheckBox chkUseSsl;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown nudLimit;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblProtocol;
        private System.Windows.Forms.RadioButton radPop3;
        private System.Windows.Forms.RadioButton radImap;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Label lblRecentValue;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.SplitContainer splitContainerEmails;
        private System.Windows.Forms.ListView lvEmails;
        private System.Windows.Forms.ColumnHeader colSubject;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.GroupBox grpEmailDetail;
        private System.Windows.Forms.RichTextBox rtbEmailBody;
    }
}
