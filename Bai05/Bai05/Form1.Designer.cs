namespace Bai05
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            lblTenMon = new Label();
            lblNguoiDongGop = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            btnTaiDongGop = new Button();
            btnRandom = new Button();
            picMonAn = new PictureBox();
            dgvMonAn = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)picMonAn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(95, 39);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(95, 72);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Location = new Point(95, 354);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(111, 20);
            lblTenMon.TabIndex = 2;
            lblTenMon.Text = "Tên món ăn: ---";
            // 
            // lblNguoiDongGop
            // 
            lblNguoiDongGop.AutoSize = true;
            lblNguoiDongGop.Location = new Point(95, 397);
            lblNguoiDongGop.Name = "lblNguoiDongGop";
            lblNguoiDongGop.Size = new Size(146, 20);
            lblNguoiDongGop.TabIndex = 3;
            lblNguoiDongGop.Text = "Người đóng góp: ---";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(182, 36);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(537, 27);
            txtEmail.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(182, 69);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(537, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTaiDongGop
            // 
            btnTaiDongGop.Location = new Point(95, 102);
            btnTaiDongGop.Name = "btnTaiDongGop";
            btnTaiDongGop.Size = new Size(203, 29);
            btnTaiDongGop.TabIndex = 6;
            btnTaiDongGop.Text = "Tải đóng góp từ Email";
            btnTaiDongGop.UseVisualStyleBackColor = true;
            btnTaiDongGop.Click += btnTaiDongGop_Click;
            // 
            // btnRandom
            // 
            btnRandom.Location = new Point(347, 102);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(165, 29);
            btnRandom.TabIndex = 7;
            btnRandom.Text = "Hôm nay ăn gì?";
            btnRandom.UseVisualStyleBackColor = true;
            btnRandom.Click += btnRandom_Click;
            // 
            // picMonAn
            // 
            picMonAn.BorderStyle = BorderStyle.FixedSingle;
            picMonAn.Location = new Point(600, 331);
            picMonAn.Name = "picMonAn";
            picMonAn.Size = new Size(119, 110);
            picMonAn.SizeMode = PictureBoxSizeMode.Zoom;
            picMonAn.TabIndex = 8;
            picMonAn.TabStop = false;
            // 
            // dgvMonAn
            // 
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Location = new Point(99, 137);
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.RowHeadersWidth = 51;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.Size = new Size(620, 188);
            dgvMonAn.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvMonAn);
            Controls.Add(picMonAn);
            Controls.Add(btnRandom);
            Controls.Add(btnTaiDongGop);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblNguoiDongGop);
            Controls.Add(lblTenMon);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picMonAn).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblTenMon;
        private Label lblNguoiDongGop;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnTaiDongGop;
        private Button btnRandom;
        private PictureBox picMonAn;
        private DataGridView dgvMonAn;
    }
}
