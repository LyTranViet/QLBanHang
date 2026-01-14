namespace QLbanhang
{
    partial class FrmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            TxtTenDN = new TextBox();
            TxtMatKhau = new TextBox();
            TxtDangNhap = new Label();
            MatKhau = new Label();
            BtnDangNhap = new Button();
            btnDong = new Button();
            panelMain = new Panel();
            lblTitle = new Label();
            pictureBoxLogo = new PictureBox();
            toolTip1 = new ToolTip(components);
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // TxtTenDN
            // 
            TxtTenDN.BackColor = Color.FromArgb(255, 248, 225);
            TxtTenDN.BorderStyle = BorderStyle.FixedSingle;
            TxtTenDN.Font = new Font("Segoe UI", 12F);
            TxtTenDN.ForeColor = Color.FromArgb(101, 67, 33);
            TxtTenDN.Location = new Point(594, 165);
            TxtTenDN.Name = "TxtTenDN";
            TxtTenDN.Size = new Size(165, 34);
            TxtTenDN.TabIndex = 2;
            // 
            // TxtMatKhau
            // 
            TxtMatKhau.BackColor = Color.FromArgb(255, 248, 225);
            TxtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            TxtMatKhau.Font = new Font("Segoe UI", 12F);
            TxtMatKhau.ForeColor = Color.FromArgb(101, 67, 33);
            TxtMatKhau.Location = new Point(590, 229);
            TxtMatKhau.Name = "TxtMatKhau";
            TxtMatKhau.PasswordChar = '*';
            TxtMatKhau.Size = new Size(169, 34);
            TxtMatKhau.TabIndex = 4;
            // 
            // TxtDangNhap
            // 
            TxtDangNhap.AutoSize = true;
            TxtDangNhap.BackColor = Color.Transparent;
            TxtDangNhap.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            TxtDangNhap.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDangNhap.Location = new Point(402, 167);
            TxtDangNhap.Name = "TxtDangNhap";
            TxtDangNhap.Size = new Size(191, 28);
            TxtDangNhap.TabIndex = 1;
            TxtDangNhap.Text = "✍️ Tên đăng nhập:";
            // 
            // MatKhau
            // 
            MatKhau.AutoSize = true;
            MatKhau.BackColor = Color.Transparent;
            MatKhau.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            MatKhau.ForeColor = Color.FromArgb(101, 67, 33);
            MatKhau.Location = new Point(425, 235);
            MatKhau.Name = "MatKhau";
            MatKhau.Size = new Size(141, 28);
            MatKhau.TabIndex = 3;
            MatKhau.Text = "🗝️ Mật khẩu:";
            // 
            // BtnDangNhap
            // 
            BtnDangNhap.BackColor = Color.FromArgb(255, 147, 79);
            BtnDangNhap.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnDangNhap.FlatStyle = FlatStyle.Flat;
            BtnDangNhap.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDangNhap.ForeColor = Color.White;
            BtnDangNhap.Location = new Point(437, 318);
            BtnDangNhap.Name = "BtnDangNhap";
            BtnDangNhap.Size = new Size(171, 47);
            BtnDangNhap.TabIndex = 5;
            BtnDangNhap.Text = "✅ Đăng Nhập";
            toolTip1.SetToolTip(BtnDangNhap, "Đăng nhập vào hệ thống");
            BtnDangNhap.UseVisualStyleBackColor = false;
            BtnDangNhap.Click += BtnDangNhap_Click;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(169, 169, 169);
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(614, 318);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(145, 47);
            btnDong.TabIndex = 6;
            btnDong.Text = "❌ Thoát";
            toolTip1.SetToolTip(btnDong, "Thoát khỏi hệ thống");
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.Transparent;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(pictureBoxLogo);
            panelMain.Controls.Add(TxtDangNhap);
            panelMain.Controls.Add(TxtTenDN);
            panelMain.Controls.Add(MatKhau);
            panelMain.Controls.Add(TxtMatKhau);
            panelMain.Controls.Add(BtnDangNhap);
            panelMain.Controls.Add(btnDong);
            panelMain.Location = new Point(1, -1);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(788, 392);
            panelMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(101, 67, 33);
            lblTitle.Location = new Point(402, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(385, 73);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "☕ Đăng Nhập Hệ Thống";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.Transparent;
            pictureBoxLogo.Location = new Point(3, 3);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(393, 362);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 389);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập - Quản Lý Quán Cà Phê ☕";
            Load += FrmLogin_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1;
        private Panel panelMain;
        private PictureBox pictureBoxLogo;

        private TextBox TxtTenDN;
        private TextBox TxtMatKhau;
        private Label TxtDangNhap;
        private Label MatKhau;
        private Button BtnDangNhap;
        private Button btnDong;
        private Label lblTitle;
    }
}