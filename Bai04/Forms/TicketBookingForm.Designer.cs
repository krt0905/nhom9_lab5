namespace Bai04.Forms
{
    partial class TicketBookingForm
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
            grpMovieInfo = new System.Windows.Forms.GroupBox();
            txtPosterPath = new System.Windows.Forms.TextBox();
            lblPosterUrlTitle = new System.Windows.Forms.Label();
            btnReloadMovies = new System.Windows.Forms.Button();
            btnChoosePoster = new System.Windows.Forms.Button();
            lblPosterHint = new System.Windows.Forms.Label();
            picPoster = new System.Windows.Forms.PictureBox();
            lblBasePriceValue = new System.Windows.Forms.Label();
            lblBasePriceTitle = new System.Windows.Forms.Label();
            cmbRoom = new System.Windows.Forms.ComboBox();
            lblRoom = new System.Windows.Forms.Label();
            cmbMovie = new System.Windows.Forms.ComboBox();
            lblMovie = new System.Windows.Forms.Label();
            grpSeats = new System.Windows.Forms.GroupBox();
            lblSelectedSeatsValue = new System.Windows.Forms.Label();
            lblSelectedSeatsTitle = new System.Windows.Forms.Label();
            clbSeats = new System.Windows.Forms.CheckedListBox();
            lblSeatLegend = new System.Windows.Forms.Label();
            grpCustomer = new System.Windows.Forms.GroupBox();
            btnBookAndSend = new System.Windows.Forms.Button();
            lblEstimatedTotalValue = new System.Windows.Forms.Label();
            lblEstimatedTotalTitle = new System.Windows.Forms.Label();
            txtCustomerEmail = new System.Windows.Forms.TextBox();
            lblCustomerEmail = new System.Windows.Forms.Label();
            txtCustomerName = new System.Windows.Forms.TextBox();
            lblCustomerName = new System.Windows.Forms.Label();
            grpSmtp = new System.Windows.Forms.GroupBox();
            txtSlogan = new System.Windows.Forms.TextBox();
            lblSlogan = new System.Windows.Forms.Label();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            chkSmtpSsl = new System.Windows.Forms.CheckBox();
            nudSmtpPort = new System.Windows.Forms.NumericUpDown();
            lblSmtpPort = new System.Windows.Forms.Label();
            txtAppPassword = new System.Windows.Forms.TextBox();
            lblAppPassword = new System.Windows.Forms.Label();
            txtSmtpHost = new System.Windows.Forms.TextBox();
            lblSmtpHost = new System.Windows.Forms.Label();
            txtSenderEmail = new System.Windows.Forms.TextBox();
            lblSenderEmail = new System.Windows.Forms.Label();
            grpStatistics = new System.Windows.Forms.GroupBox();
            rtbStatistics = new System.Windows.Forms.RichTextBox();
            prgExport = new System.Windows.Forms.ProgressBar();
            btnExportStats = new System.Windows.Forms.Button();
            grpMovieInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            grpSeats.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpSmtp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).BeginInit();
            grpStatistics.SuspendLayout();
            SuspendLayout();
            // 
            // grpMovieInfo
            // 
            grpMovieInfo.Controls.Add(txtPosterPath);
            grpMovieInfo.Controls.Add(lblPosterUrlTitle);
            grpMovieInfo.Controls.Add(btnReloadMovies);
            grpMovieInfo.Controls.Add(btnChoosePoster);
            grpMovieInfo.Controls.Add(lblPosterHint);
            grpMovieInfo.Controls.Add(picPoster);
            grpMovieInfo.Controls.Add(lblBasePriceValue);
            grpMovieInfo.Controls.Add(lblBasePriceTitle);
            grpMovieInfo.Controls.Add(cmbRoom);
            grpMovieInfo.Controls.Add(lblRoom);
            grpMovieInfo.Controls.Add(cmbMovie);
            grpMovieInfo.Controls.Add(lblMovie);
            grpMovieInfo.Location = new System.Drawing.Point(16, 12);
            grpMovieInfo.Name = "grpMovieInfo";
            grpMovieInfo.Size = new System.Drawing.Size(430, 422);
            grpMovieInfo.TabIndex = 0;
            grpMovieInfo.TabStop = false;
            grpMovieInfo.Text = "Thông tin phim && Poster";
            // 
            // txtPosterPath
            // 
            txtPosterPath.Location = new System.Drawing.Point(16, 389);
            txtPosterPath.Name = "txtPosterPath";
            txtPosterPath.PlaceholderText = "Đường dẫn ảnh cục bộ hoặc URL poster";
            txtPosterPath.Size = new System.Drawing.Size(396, 23);
            txtPosterPath.TabIndex = 11;
            txtPosterPath.Leave += txtPosterPath_Leave;
            // 
            // lblPosterUrlTitle
            // 
            lblPosterUrlTitle.AutoSize = true;
            lblPosterUrlTitle.Location = new System.Drawing.Point(16, 370);
            lblPosterUrlTitle.Name = "lblPosterUrlTitle";
            lblPosterUrlTitle.Size = new System.Drawing.Size(134, 15);
            lblPosterUrlTitle.TabIndex = 10;
            lblPosterUrlTitle.Text = "Đường dẫn / URL Poster:";
            // 
            // btnReloadMovies
            // 
            btnReloadMovies.Location = new System.Drawing.Point(258, 198);
            btnReloadMovies.Name = "btnReloadMovies";
            btnReloadMovies.Size = new System.Drawing.Size(154, 34);
            btnReloadMovies.TabIndex = 9;
            btnReloadMovies.Text = "Tải lại DS phim";
            btnReloadMovies.UseVisualStyleBackColor = true;
            btnReloadMovies.Click += btnReloadMovies_Click;
            // 
            // btnChoosePoster
            // 
            btnChoosePoster.Location = new System.Drawing.Point(258, 154);
            btnChoosePoster.Name = "btnChoosePoster";
            btnChoosePoster.Size = new System.Drawing.Size(154, 34);
            btnChoosePoster.TabIndex = 8;
            btnChoosePoster.Text = "Chọn ảnh Poster...";
            btnChoosePoster.UseVisualStyleBackColor = true;
            btnChoosePoster.Click += btnChoosePoster_Click;
            // 
            // lblPosterHint
            // 
            lblPosterHint.ForeColor = System.Drawing.Color.DimGray;
            lblPosterHint.Location = new System.Drawing.Point(258, 94);
            lblPosterHint.Name = "lblPosterHint";
            lblPosterHint.Size = new System.Drawing.Size(154, 52);
            lblPosterHint.TabIndex = 7;
            lblPosterHint.Text = "Poster của bộ phim sẽ được đính kèm làm nền trong email xác nhận vé.";
            // 
            // picPoster
            // 
            picPoster.BackColor = System.Drawing.Color.FromArgb(24, 28, 40);
            picPoster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picPoster.Location = new System.Drawing.Point(16, 94);
            picPoster.Name = "picPoster";
            picPoster.Size = new System.Drawing.Size(230, 268);
            picPoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picPoster.TabIndex = 6;
            picPoster.TabStop = false;
            // 
            // lblBasePriceValue
            // 
            lblBasePriceValue.AutoSize = true;
            lblBasePriceValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblBasePriceValue.ForeColor = System.Drawing.Color.DarkBlue;
            lblBasePriceValue.Location = new System.Drawing.Point(308, 61);
            lblBasePriceValue.Name = "lblBasePriceValue";
            lblBasePriceValue.Size = new System.Drawing.Size(44, 15);
            lblBasePriceValue.TabIndex = 5;
            lblBasePriceValue.Text = "0 VNĐ";
            // 
            // lblBasePriceTitle
            // 
            lblBasePriceTitle.AutoSize = true;
            lblBasePriceTitle.Location = new System.Drawing.Point(238, 61);
            lblBasePriceTitle.Name = "lblBasePriceTitle";
            lblBasePriceTitle.Size = new System.Drawing.Size(64, 15);
            lblBasePriceTitle.TabIndex = 4;
            lblBasePriceTitle.Text = "Giá chuẩn:";
            // 
            // cmbRoom
            // 
            cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRoom.FormattingEnabled = true;
            cmbRoom.Location = new System.Drawing.Point(110, 58);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new System.Drawing.Size(114, 23);
            cmbRoom.TabIndex = 3;
            cmbRoom.SelectedIndexChanged += cmbRoom_SelectedIndexChanged;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Location = new System.Drawing.Point(16, 61);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new System.Drawing.Size(78, 15);
            lblRoom.TabIndex = 2;
            lblRoom.Text = "Phòng chiếu:";
            // 
            // cmbMovie
            // 
            cmbMovie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMovie.FormattingEnabled = true;
            cmbMovie.Location = new System.Drawing.Point(110, 26);
            cmbMovie.Name = "cmbMovie";
            cmbMovie.Size = new System.Drawing.Size(302, 23);
            cmbMovie.TabIndex = 1;
            cmbMovie.SelectedIndexChanged += cmbMovie_SelectedIndexChanged;
            // 
            // lblMovie
            // 
            lblMovie.AutoSize = true;
            lblMovie.Location = new System.Drawing.Point(16, 29);
            lblMovie.Name = "lblMovie";
            lblMovie.Size = new System.Drawing.Size(68, 15);
            lblMovie.TabIndex = 0;
            lblMovie.Text = "Chọn phim:";
            // 
            // grpSeats
            // 
            grpSeats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            grpSeats.Controls.Add(lblSelectedSeatsValue);
            grpSeats.Controls.Add(lblSelectedSeatsTitle);
            grpSeats.Controls.Add(clbSeats);
            grpSeats.Controls.Add(lblSeatLegend);
            grpSeats.Location = new System.Drawing.Point(16, 444);
            grpSeats.Name = "grpSeats";
            grpSeats.Size = new System.Drawing.Size(430, 244);
            grpSeats.TabIndex = 1;
            grpSeats.TabStop = false;
            grpSeats.Text = "Chọn ghế ngồi";
            // 
            // lblSelectedSeatsValue
            // 
            lblSelectedSeatsValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSelectedSeatsValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblSelectedSeatsValue.ForeColor = System.Drawing.Color.DarkGreen;
            lblSelectedSeatsValue.Location = new System.Drawing.Point(128, 214);
            lblSelectedSeatsValue.Name = "lblSelectedSeatsValue";
            lblSelectedSeatsValue.Size = new System.Drawing.Size(286, 18);
            lblSelectedSeatsValue.TabIndex = 3;
            lblSelectedSeatsValue.Text = "(Chưa chọn ghế)";
            // 
            // lblSelectedSeatsTitle
            // 
            lblSelectedSeatsTitle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblSelectedSeatsTitle.AutoSize = true;
            lblSelectedSeatsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblSelectedSeatsTitle.Location = new System.Drawing.Point(16, 214);
            lblSelectedSeatsTitle.Name = "lblSelectedSeatsTitle";
            lblSelectedSeatsTitle.Size = new System.Drawing.Size(90, 15);
            lblSelectedSeatsTitle.TabIndex = 2;
            lblSelectedSeatsTitle.Text = "Ghế đang chọn:";
            // 
            // clbSeats
            // 
            clbSeats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            clbSeats.CheckOnClick = true;
            clbSeats.ColumnWidth = 76;
            clbSeats.FormattingEnabled = true;
            clbSeats.Location = new System.Drawing.Point(16, 62);
            clbSeats.MultiColumn = true;
            clbSeats.Name = "clbSeats";
            clbSeats.Size = new System.Drawing.Size(398, 142);
            clbSeats.TabIndex = 1;
            clbSeats.ItemCheck += clbSeats_ItemCheck;
            // 
            // lblSeatLegend
            // 
            lblSeatLegend.ForeColor = System.Drawing.Color.DimGray;
            lblSeatLegend.Location = new System.Drawing.Point(16, 24);
            lblSeatLegend.Name = "lblSeatLegend";
            lblSeatLegend.Size = new System.Drawing.Size(398, 34);
            lblSeatLegend.TabIndex = 0;
            lblSeatLegend.Text = "Vé vớt (25%): A1, A5, C1, C5  |  Vé VIP (200%): B2, B3, B4\r\nVé thường (100%): Các ghế còn lại";
            // 
            // grpCustomer
            // 
            grpCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpCustomer.Controls.Add(btnBookAndSend);
            grpCustomer.Controls.Add(lblEstimatedTotalValue);
            grpCustomer.Controls.Add(lblEstimatedTotalTitle);
            grpCustomer.Controls.Add(txtCustomerEmail);
            grpCustomer.Controls.Add(lblCustomerEmail);
            grpCustomer.Controls.Add(txtCustomerName);
            grpCustomer.Controls.Add(lblCustomerName);
            grpCustomer.Location = new System.Drawing.Point(462, 12);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new System.Drawing.Size(562, 194);
            grpCustomer.TabIndex = 2;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Thông tin khách hàng && Đặt vé";
            // 
            // btnBookAndSend
            // 
            btnBookAndSend.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnBookAndSend.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            btnBookAndSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBookAndSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnBookAndSend.ForeColor = System.Drawing.Color.White;
            btnBookAndSend.Location = new System.Drawing.Point(16, 134);
            btnBookAndSend.Name = "btnBookAndSend";
            btnBookAndSend.Size = new System.Drawing.Size(528, 44);
            btnBookAndSend.TabIndex = 6;
            btnBookAndSend.Text = "ĐẶT VÉ && GỬI EMAIL XÁC NHẬN";
            btnBookAndSend.UseVisualStyleBackColor = false;
            btnBookAndSend.Click += btnBookAndSend_Click;
            // 
            // lblEstimatedTotalValue
            // 
            lblEstimatedTotalValue.AutoSize = true;
            lblEstimatedTotalValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblEstimatedTotalValue.ForeColor = System.Drawing.Color.Firebrick;
            lblEstimatedTotalValue.Location = new System.Drawing.Point(124, 98);
            lblEstimatedTotalValue.Name = "lblEstimatedTotalValue";
            lblEstimatedTotalValue.Size = new System.Drawing.Size(56, 20);
            lblEstimatedTotalValue.TabIndex = 5;
            lblEstimatedTotalValue.Text = "0 VNĐ";
            // 
            // lblEstimatedTotalTitle
            // 
            lblEstimatedTotalTitle.AutoSize = true;
            lblEstimatedTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblEstimatedTotalTitle.Location = new System.Drawing.Point(16, 101);
            lblEstimatedTotalTitle.Name = "lblEstimatedTotalTitle";
            lblEstimatedTotalTitle.Size = new System.Drawing.Size(102, 15);
            lblEstimatedTotalTitle.TabIndex = 4;
            lblEstimatedTotalTitle.Text = "Tổng thanh toán:";
            // 
            // txtCustomerEmail
            // 
            txtCustomerEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtCustomerEmail.Location = new System.Drawing.Point(124, 60);
            txtCustomerEmail.Name = "txtCustomerEmail";
            txtCustomerEmail.PlaceholderText = "khachhang@gmail.com";
            txtCustomerEmail.Size = new System.Drawing.Size(420, 23);
            txtCustomerEmail.TabIndex = 3;
            // 
            // lblCustomerEmail
            // 
            lblCustomerEmail.AutoSize = true;
            lblCustomerEmail.Location = new System.Drawing.Point(16, 63);
            lblCustomerEmail.Name = "lblCustomerEmail";
            lblCustomerEmail.Size = new System.Drawing.Size(87, 15);
            lblCustomerEmail.TabIndex = 2;
            lblCustomerEmail.Text = "Email nhận vé:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtCustomerName.Location = new System.Drawing.Point(124, 26);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Nguyễn Văn A";
            txtCustomerName.Size = new System.Drawing.Size(420, 23);
            txtCustomerName.TabIndex = 1;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new System.Drawing.Point(16, 29);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new System.Drawing.Size(96, 15);
            lblCustomerName.TabIndex = 0;
            lblCustomerName.Text = "Họ tên khách:";
            // 
            // grpSmtp
            // 
            grpSmtp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpSmtp.Controls.Add(txtSlogan);
            grpSmtp.Controls.Add(lblSlogan);
            grpSmtp.Controls.Add(chkShowPassword);
            grpSmtp.Controls.Add(chkSmtpSsl);
            grpSmtp.Controls.Add(nudSmtpPort);
            grpSmtp.Controls.Add(lblSmtpPort);
            grpSmtp.Controls.Add(txtAppPassword);
            grpSmtp.Controls.Add(lblAppPassword);
            grpSmtp.Controls.Add(txtSmtpHost);
            grpSmtp.Controls.Add(lblSmtpHost);
            grpSmtp.Controls.Add(txtSenderEmail);
            grpSmtp.Controls.Add(lblSenderEmail);
            grpSmtp.Location = new System.Drawing.Point(462, 216);
            grpSmtp.Name = "grpSmtp";
            grpSmtp.Size = new System.Drawing.Size(562, 200);
            grpSmtp.TabIndex = 3;
            grpSmtp.TabStop = false;
            grpSmtp.Text = "Cấu hình gửi Email (SMTP) && Slogan của rạp";
            // 
            // txtSlogan
            // 
            txtSlogan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSlogan.Location = new System.Drawing.Point(126, 120);
            txtSlogan.Multiline = true;
            txtSlogan.Name = "txtSlogan";
            txtSlogan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSlogan.Size = new System.Drawing.Size(418, 64);
            txtSlogan.TabIndex = 11;
            txtSlogan.Text = "Chúc quý khách có những giây phút thưởng thức điện ảnh tuyệt vời tại UIT Cinema!";
            // 
            // lblSlogan
            // 
            lblSlogan.AutoSize = true;
            lblSlogan.Location = new System.Drawing.Point(16, 123);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new System.Drawing.Size(94, 15);
            lblSlogan.TabIndex = 10;
            lblSlogan.Text = "Slogan rạp:";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new System.Drawing.Point(126, 92);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(104, 19);
            chkShowPassword.TabIndex = 9;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkSmtpSsl
            // 
            chkSmtpSsl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            chkSmtpSsl.AutoSize = true;
            chkSmtpSsl.Checked = true;
            chkSmtpSsl.CheckState = System.Windows.Forms.CheckState.Checked;
            chkSmtpSsl.Location = new System.Drawing.Point(496, 62);
            chkSmtpSsl.Name = "chkSmtpSsl";
            chkSmtpSsl.Size = new System.Drawing.Size(46, 19);
            chkSmtpSsl.TabIndex = 8;
            chkSmtpSsl.Text = "SSL";
            chkSmtpSsl.UseVisualStyleBackColor = true;
            // 
            // nudSmtpPort
            // 
            nudSmtpPort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            nudSmtpPort.Location = new System.Drawing.Point(410, 60);
            nudSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSmtpPort.Name = "nudSmtpPort";
            nudSmtpPort.Size = new System.Drawing.Size(74, 23);
            nudSmtpPort.TabIndex = 7;
            nudSmtpPort.Value = new decimal(new int[] { 465, 0, 0, 0 });
            // 
            // lblSmtpPort
            // 
            lblSmtpPort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblSmtpPort.AutoSize = true;
            lblSmtpPort.Location = new System.Drawing.Point(372, 63);
            lblSmtpPort.Name = "lblSmtpPort";
            lblSmtpPort.Size = new System.Drawing.Size(32, 15);
            lblSmtpPort.TabIndex = 6;
            lblSmtpPort.Text = "Port:";
            // 
            // txtAppPassword
            // 
            txtAppPassword.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtAppPassword.Location = new System.Drawing.Point(126, 60);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.PlaceholderText = "Gmail App Password (16 ký tự)";
            txtAppPassword.Size = new System.Drawing.Size(230, 23);
            txtAppPassword.TabIndex = 5;
            txtAppPassword.UseSystemPasswordChar = true;
            // 
            // lblAppPassword
            // 
            lblAppPassword.AutoSize = true;
            lblAppPassword.Location = new System.Drawing.Point(16, 63);
            lblAppPassword.Name = "lblAppPassword";
            lblAppPassword.Size = new System.Drawing.Size(85, 15);
            lblAppPassword.TabIndex = 4;
            lblAppPassword.Text = "App Password:";
            // 
            // txtSmtpHost
            // 
            txtSmtpHost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtSmtpHost.Location = new System.Drawing.Point(410, 26);
            txtSmtpHost.Name = "txtSmtpHost";
            txtSmtpHost.Size = new System.Drawing.Size(134, 23);
            txtSmtpHost.TabIndex = 3;
            txtSmtpHost.Text = "smtp.gmail.com";
            // 
            // lblSmtpHost
            // 
            lblSmtpHost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblSmtpHost.AutoSize = true;
            lblSmtpHost.Location = new System.Drawing.Point(370, 29);
            lblSmtpHost.Name = "lblSmtpHost";
            lblSmtpHost.Size = new System.Drawing.Size(35, 15);
            lblSmtpHost.TabIndex = 2;
            lblSmtpHost.Text = "Host:";
            // 
            // txtSenderEmail
            // 
            txtSenderEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSenderEmail.Location = new System.Drawing.Point(126, 26);
            txtSenderEmail.Name = "txtSenderEmail";
            txtSenderEmail.PlaceholderText = "cinema-sender@gmail.com";
            txtSenderEmail.Size = new System.Drawing.Size(230, 23);
            txtSenderEmail.TabIndex = 1;
            // 
            // lblSenderEmail
            // 
            lblSenderEmail.AutoSize = true;
            lblSenderEmail.Location = new System.Drawing.Point(16, 29);
            lblSenderEmail.Name = "lblSenderEmail";
            lblSenderEmail.Size = new System.Drawing.Size(61, 15);
            lblSenderEmail.TabIndex = 0;
            lblSenderEmail.Text = "Email gửi:";
            // 
            // grpStatistics
            // 
            grpStatistics.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpStatistics.Controls.Add(rtbStatistics);
            grpStatistics.Controls.Add(prgExport);
            grpStatistics.Controls.Add(btnExportStats);
            grpStatistics.Location = new System.Drawing.Point(462, 426);
            grpStatistics.Name = "grpStatistics";
            grpStatistics.Size = new System.Drawing.Size(562, 262);
            grpStatistics.TabIndex = 4;
            grpStatistics.TabStop = false;
            grpStatistics.Text = "Thống kê doanh thu phòng vé";
            // 
            // rtbStatistics
            // 
            rtbStatistics.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbStatistics.BackColor = System.Drawing.Color.White;
            rtbStatistics.Location = new System.Drawing.Point(16, 66);
            rtbStatistics.Name = "rtbStatistics";
            rtbStatistics.ReadOnly = true;
            rtbStatistics.Size = new System.Drawing.Size(528, 182);
            rtbStatistics.TabIndex = 2;
            rtbStatistics.Text = "";
            // 
            // prgExport
            // 
            prgExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            prgExport.Location = new System.Drawing.Point(216, 29);
            prgExport.Name = "prgExport";
            prgExport.Size = new System.Drawing.Size(328, 24);
            prgExport.TabIndex = 1;
            // 
            // btnExportStats
            // 
            btnExportStats.Location = new System.Drawing.Point(16, 26);
            btnExportStats.Name = "btnExportStats";
            btnExportStats.Size = new System.Drawing.Size(188, 30);
            btnExportStats.TabIndex = 0;
            btnExportStats.Text = "Xuất thống kê (output5.txt)";
            btnExportStats.UseVisualStyleBackColor = true;
            btnExportStats.Click += btnExportStats_Click;
            // 
            // TicketBookingForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1040, 700);
            Controls.Add(grpStatistics);
            Controls.Add(grpSmtp);
            Controls.Add(grpCustomer);
            Controls.Add(grpSeats);
            Controls.Add(grpMovieInfo);
            MinimumSize = new System.Drawing.Size(960, 660);
            Name = "TicketBookingForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Lab 5 - Bài 4: Quản lý phòng vé (Phiên bản 5)";
            Load += TicketBookingForm_Load;
            grpMovieInfo.ResumeLayout(false);
            grpMovieInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            grpSeats.ResumeLayout(false);
            grpSeats.PerformLayout();
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpSmtp.ResumeLayout(false);
            grpSmtp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSmtpPort).EndInit();
            grpStatistics.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpMovieInfo;
        private System.Windows.Forms.Label lblMovie;
        private System.Windows.Forms.ComboBox cmbMovie;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.Label lblBasePriceTitle;
        private System.Windows.Forms.Label lblBasePriceValue;
        private System.Windows.Forms.PictureBox picPoster;
        private System.Windows.Forms.Label lblPosterHint;
        private System.Windows.Forms.Button btnChoosePoster;
        private System.Windows.Forms.Button btnReloadMovies;
        private System.Windows.Forms.Label lblPosterUrlTitle;
        private System.Windows.Forms.TextBox txtPosterPath;
        private System.Windows.Forms.GroupBox grpSeats;
        private System.Windows.Forms.Label lblSeatLegend;
        private System.Windows.Forms.CheckedListBox clbSeats;
        private System.Windows.Forms.Label lblSelectedSeatsTitle;
        private System.Windows.Forms.Label lblSelectedSeatsValue;
        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomerEmail;
        private System.Windows.Forms.TextBox txtCustomerEmail;
        private System.Windows.Forms.Label lblEstimatedTotalTitle;
        private System.Windows.Forms.Label lblEstimatedTotalValue;
        private System.Windows.Forms.Button btnBookAndSend;
        private System.Windows.Forms.GroupBox grpSmtp;
        private System.Windows.Forms.Label lblSenderEmail;
        private System.Windows.Forms.TextBox txtSenderEmail;
        private System.Windows.Forms.Label lblSmtpHost;
        private System.Windows.Forms.TextBox txtSmtpHost;
        private System.Windows.Forms.Label lblAppPassword;
        private System.Windows.Forms.TextBox txtAppPassword;
        private System.Windows.Forms.Label lblSmtpPort;
        private System.Windows.Forms.NumericUpDown nudSmtpPort;
        private System.Windows.Forms.CheckBox chkSmtpSsl;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.TextBox txtSlogan;
        private System.Windows.Forms.GroupBox grpStatistics;
        private System.Windows.Forms.Button btnExportStats;
        private System.Windows.Forms.ProgressBar prgExport;
        private System.Windows.Forms.RichTextBox rtbStatistics;
    }
}
