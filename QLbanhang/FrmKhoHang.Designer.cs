namespace QLbanhang
{
    partial class FrmKhoHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblSanPham = new Label();
            cboNguyenLieu = new ComboBox();
            dgvBangNhap = new DataGridView();
            MaNguyenLieu = new DataGridViewTextBoxColumn();
            MaNhapKho = new DataGridViewTextBoxColumn();
            NgayNhap = new DataGridViewTextBoxColumn();
            SoLuongNhap = new DataGridViewTextBoxColumn();
            MaNCC = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            dgvBangXuat = new DataGridView();
            XMaNguyenLieu = new DataGridViewTextBoxColumn();
            MaXuatKho = new DataGridViewTextBoxColumn();
            NgayXuat = new DataGridViewTextBoxColumn();
            SoLuongXuat = new DataGridViewTextBoxColumn();
            MucDich = new DataGridViewTextBoxColumn();
            lblSoLuongTon = new Label();
            txtSoLuongTon = new TextBox();
            lblBangNhap = new Label();
            lblBangXuat = new Label();
            txtTongSLNhap = new TextBox();
            lblTongSLNhap = new Label();
            txtTongSLXuat = new TextBox();
            lblTongSLXuat = new Label();
            txtSoDonNhap = new TextBox();
            txtSoDonXuat = new TextBox();
            lblSoDonNhap = new Label();
            lblSoDonXuat = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBangNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBangXuat).BeginInit();
            SuspendLayout();
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.FromArgb(101, 67, 33);
            lblSanPham.Location = new Point(51, 28);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(213, 23);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "\U0001fad8 Mã Nguyên Liệu";
            // 
            // cboNguyenLieu
            // 
            cboNguyenLieu.BackColor = Color.FromArgb(255, 218, 185);
            cboNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguyenLieu.FlatStyle = FlatStyle.Flat;
            cboNguyenLieu.Font = new Font("Verdana", 11F);
            cboNguyenLieu.ForeColor = Color.FromArgb(101, 67, 33);
            cboNguyenLieu.FormattingEnabled = true;
            cboNguyenLieu.Location = new Point(270, 25);
            cboNguyenLieu.Name = "cboNguyenLieu";
            cboNguyenLieu.Size = new Size(216, 30);
            cboNguyenLieu.TabIndex = 1;
            cboNguyenLieu.SelectedIndexChanged += cboNguyenLieu_SelectedIndexChanged;
            // 
            // dgvBangNhap
            // 
            dgvBangNhap.AllowUserToAddRows = false;
            dgvBangNhap.AllowUserToDeleteRows = false;
            dgvBangNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangNhap.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.Font = new Font("Verdana", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBangNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBangNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangNhap.Columns.AddRange(new DataGridViewColumn[] { MaNguyenLieu, MaNhapKho, NgayNhap, SoLuongNhap, MaNCC, GhiChu, DonGiaNhap });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Verdana", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(173, 216, 230);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBangNhap.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBangNhap.EnableHeadersVisualStyles = false;
            dgvBangNhap.GridColor = Color.Gray;
            dgvBangNhap.Location = new Point(51, 105);
            dgvBangNhap.Name = "dgvBangNhap";
            dgvBangNhap.ReadOnly = true;
            dgvBangNhap.RowHeadersWidth = 51;
            dgvBangNhap.Size = new Size(1251, 188);
            dgvBangNhap.TabIndex = 2;
            dgvBangNhap.CellContentClick += dgvBangNhap_CellContentClick;
            // 
            // MaNguyenLieu
            // 
            MaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            MaNguyenLieu.HeaderText = "\U0001fad8Mã Nguyên Liệu";
            MaNguyenLieu.MinimumWidth = 6;
            MaNguyenLieu.Name = "MaNguyenLieu";
            MaNguyenLieu.ReadOnly = true;
            // 
            // MaNhapKho
            // 
            MaNhapKho.DataPropertyName = "MaNhapKho";
            MaNhapKho.HeaderText = "📥Mã Nhập Kho";
            MaNhapKho.MinimumWidth = 6;
            MaNhapKho.Name = "MaNhapKho";
            MaNhapKho.ReadOnly = true;
            // 
            // NgayNhap
            // 
            NgayNhap.HeaderText = "📅Ngày Nhập";
            NgayNhap.MinimumWidth = 6;
            NgayNhap.Name = "NgayNhap";
            NgayNhap.ReadOnly = true;
            // 
            // SoLuongNhap
            // 
            SoLuongNhap.DataPropertyName = "SoLuongNhap";
            SoLuongNhap.HeaderText = "☕Số Lượng Nhập";
            SoLuongNhap.MinimumWidth = 6;
            SoLuongNhap.Name = "SoLuongNhap";
            SoLuongNhap.ReadOnly = true;
            // 
            // MaNCC
            // 
            MaNCC.DataPropertyName = "MaNCC";
            MaNCC.HeaderText = "🏪Mã Nhà Cung Cấp";
            MaNCC.MinimumWidth = 6;
            MaNCC.Name = "MaNCC";
            MaNCC.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "📆Ghi Chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // DonGiaNhap
            // 
            DonGiaNhap.DataPropertyName = "DonGiaNhap";
            DonGiaNhap.HeaderText = "💵Đơn Giá Nhập";
            DonGiaNhap.MinimumWidth = 6;
            DonGiaNhap.Name = "DonGiaNhap";
            DonGiaNhap.ReadOnly = true;
            // 
            // dgvBangXuat
            // 
            dgvBangXuat.AllowUserToAddRows = false;
            dgvBangXuat.AllowUserToDeleteRows = false;
            dgvBangXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangXuat.BackgroundColor = Color.WhiteSmoke;
            dgvBangXuat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBangXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangXuat.Columns.AddRange(new DataGridViewColumn[] { XMaNguyenLieu, MaXuatKho, NgayXuat, SoLuongXuat, MucDich });
            dgvBangXuat.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBangXuat.EnableHeadersVisualStyles = false;
            dgvBangXuat.GridColor = Color.Gray;
            dgvBangXuat.Location = new Point(51, 377);
            dgvBangXuat.Name = "dgvBangXuat";
            dgvBangXuat.ReadOnly = true;
            dgvBangXuat.RowHeadersWidth = 51;
            dgvBangXuat.Size = new Size(1251, 188);
            dgvBangXuat.TabIndex = 2;
            dgvBangXuat.CellContentClick += dgvBangXuat_CellContentClick;
            // 
            // XMaNguyenLieu
            // 
            XMaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            XMaNguyenLieu.HeaderText = "\U0001fad8Mã Nguyên Liệu";
            XMaNguyenLieu.MinimumWidth = 6;
            XMaNguyenLieu.Name = "XMaNguyenLieu";
            XMaNguyenLieu.ReadOnly = true;
            // 
            // MaXuatKho
            // 
            MaXuatKho.DataPropertyName = "MaXuatKho";
            MaXuatKho.HeaderText = "📤Mã Xuất Kho";
            MaXuatKho.MinimumWidth = 6;
            MaXuatKho.Name = "MaXuatKho";
            MaXuatKho.ReadOnly = true;
            // 
            // NgayXuat
            // 
            NgayXuat.DataPropertyName = "NgayXuat";
            NgayXuat.HeaderText = "📆Ngày Xuất";
            NgayXuat.MinimumWidth = 6;
            NgayXuat.Name = "NgayXuat";
            NgayXuat.ReadOnly = true;
            // 
            // SoLuongXuat
            // 
            SoLuongXuat.DataPropertyName = "SoLuongXuat";
            SoLuongXuat.HeaderText = "🍵Số Lượng Xuất";
            SoLuongXuat.MinimumWidth = 6;
            SoLuongXuat.Name = "SoLuongXuat";
            SoLuongXuat.ReadOnly = true;
            // 
            // MucDich
            // 
            MucDich.DataPropertyName = "MucDich";
            MucDich.HeaderText = "🎯Mục Đích";
            MucDich.MinimumWidth = 6;
            MucDich.Name = "MucDich";
            MucDich.ReadOnly = true;
            // 
            // lblSoLuongTon
            // 
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblSoLuongTon.ForeColor = Color.FromArgb(101, 67, 33);
            lblSoLuongTon.Location = new Point(503, 28);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Size = new Size(236, 23);
            lblSoLuongTon.TabIndex = 3;
            lblSoLuongTon.Text = "📦 Số Lượng Tồn Kho";
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.BackColor = Color.FromArgb(255, 218, 185);
            txtSoLuongTon.BorderStyle = BorderStyle.FixedSingle;
            txtSoLuongTon.Font = new Font("Verdana", 11F);
            txtSoLuongTon.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoLuongTon.Location = new Point(745, 26);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.Size = new Size(125, 30);
            txtSoLuongTon.TabIndex = 4;
            txtSoLuongTon.TextChanged += txtSoLuongTon_TextChanged;
            // 
            // lblBangNhap
            // 
            lblBangNhap.AutoSize = true;
            lblBangNhap.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblBangNhap.ForeColor = Color.FromArgb(101, 67, 33);
            lblBangNhap.Location = new Point(56, 82);
            lblBangNhap.Name = "lblBangNhap";
            lblBangNhap.Size = new Size(220, 23);
            lblBangNhap.TabIndex = 5;
            lblBangNhap.Text = "📥 Bảng Nhập Hàng";
            // 
            // lblBangXuat
            // 
            lblBangXuat.AutoSize = true;
            lblBangXuat.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblBangXuat.ForeColor = Color.FromArgb(101, 67, 33);
            lblBangXuat.Location = new Point(56, 354);
            lblBangXuat.Name = "lblBangXuat";
            lblBangXuat.Size = new Size(215, 23);
            lblBangXuat.TabIndex = 5;
            lblBangXuat.Text = "📤 Bảng Xuất Hàng";
            // 
            // txtTongSLNhap
            // 
            txtTongSLNhap.BackColor = Color.FromArgb(255, 218, 185);
            txtTongSLNhap.BorderStyle = BorderStyle.FixedSingle;
            txtTongSLNhap.Font = new Font("Verdana", 11F);
            txtTongSLNhap.ForeColor = Color.FromArgb(101, 67, 33);
            txtTongSLNhap.Location = new Point(1171, 302);
            txtTongSLNhap.Name = "txtTongSLNhap";
            txtTongSLNhap.Size = new Size(131, 30);
            txtTongSLNhap.TabIndex = 6;
            txtTongSLNhap.TextChanged += txtTongSLNhap_TextChanged;
            // 
            // lblTongSLNhap
            // 
            lblTongSLNhap.AutoSize = true;
            lblTongSLNhap.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblTongSLNhap.ForeColor = Color.FromArgb(101, 67, 33);
            lblTongSLNhap.Location = new Point(907, 304);
            lblTongSLNhap.Name = "lblTongSLNhap";
            lblTongSLNhap.Size = new Size(263, 23);
            lblTongSLNhap.TabIndex = 7;
            lblTongSLNhap.Text = "📊 Tổng Số Lượng Nhập";
            lblTongSLNhap.Click += lblTongSLNhap_Click;
            // 
            // txtTongSLXuat
            // 
            txtTongSLXuat.BackColor = Color.FromArgb(255, 218, 185);
            txtTongSLXuat.BorderStyle = BorderStyle.FixedSingle;
            txtTongSLXuat.Font = new Font("Verdana", 11F);
            txtTongSLXuat.ForeColor = Color.FromArgb(101, 67, 33);
            txtTongSLXuat.Location = new Point(1171, 581);
            txtTongSLXuat.Name = "txtTongSLXuat";
            txtTongSLXuat.Size = new Size(131, 30);
            txtTongSLXuat.TabIndex = 6;
            txtTongSLXuat.TextChanged += txtTongSLXuat_TextChanged;
            // 
            // lblTongSLXuat
            // 
            lblTongSLXuat.AutoSize = true;
            lblTongSLXuat.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblTongSLXuat.ForeColor = Color.FromArgb(101, 67, 33);
            lblTongSLXuat.Location = new Point(907, 588);
            lblTongSLXuat.Name = "lblTongSLXuat";
            lblTongSLXuat.Size = new Size(258, 23);
            lblTongSLXuat.TabIndex = 8;
            lblTongSLXuat.Text = "📊 Tổng Số Lượng Xuất";
            // 
            // txtSoDonNhap
            // 
            txtSoDonNhap.BackColor = Color.FromArgb(255, 218, 185);
            txtSoDonNhap.BorderStyle = BorderStyle.FixedSingle;
            txtSoDonNhap.Font = new Font("Verdana", 11F);
            txtSoDonNhap.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoDonNhap.Location = new Point(1171, 69);
            txtSoDonNhap.Name = "txtSoDonNhap";
            txtSoDonNhap.Size = new Size(131, 30);
            txtSoDonNhap.TabIndex = 6;
            txtSoDonNhap.TextChanged += txtSoDonNhap_TextChanged;
            // 
            // txtSoDonXuat
            // 
            txtSoDonXuat.BackColor = Color.FromArgb(255, 218, 185);
            txtSoDonXuat.BorderStyle = BorderStyle.FixedSingle;
            txtSoDonXuat.Font = new Font("Verdana", 11F);
            txtSoDonXuat.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoDonXuat.Location = new Point(1171, 347);
            txtSoDonXuat.Name = "txtSoDonXuat";
            txtSoDonXuat.Size = new Size(131, 30);
            txtSoDonXuat.TabIndex = 6;
            txtSoDonXuat.TextChanged += txtSoDonXuat_TextChanged;
            // 
            // lblSoDonNhap
            // 
            lblSoDonNhap.AutoSize = true;
            lblSoDonNhap.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblSoDonNhap.ForeColor = Color.FromArgb(101, 67, 33);
            lblSoDonNhap.Location = new Point(985, 71);
            lblSoDonNhap.Name = "lblSoDonNhap";
            lblSoDonNhap.Size = new Size(180, 23);
            lblSoDonNhap.TabIndex = 7;
            lblSoDonNhap.Text = "📜 Số Đơn Nhập";
            // 
            // lblSoDonXuat
            // 
            lblSoDonXuat.AutoSize = true;
            lblSoDonXuat.Font = new Font("Verdana", 11F, FontStyle.Bold);
            lblSoDonXuat.ForeColor = Color.FromArgb(101, 67, 33);
            lblSoDonXuat.Location = new Point(990, 349);
            lblSoDonXuat.Name = "lblSoDonXuat";
            lblSoDonXuat.Size = new Size(175, 23);
            lblSoDonXuat.TabIndex = 8;
            lblSoDonXuat.Text = "📜 Số Đơn Xuất";
            // 
            // FrmKhoHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 220);
            ClientSize = new Size(1435, 626);
            Controls.Add(lblSoDonXuat);
            Controls.Add(lblTongSLXuat);
            Controls.Add(lblSoDonNhap);
            Controls.Add(lblTongSLNhap);
            Controls.Add(txtSoDonXuat);
            Controls.Add(txtTongSLXuat);
            Controls.Add(txtSoDonNhap);
            Controls.Add(txtTongSLNhap);
            Controls.Add(lblBangXuat);
            Controls.Add(lblBangNhap);
            Controls.Add(txtSoLuongTon);
            Controls.Add(lblSoLuongTon);
            Controls.Add(dgvBangXuat);
            Controls.Add(dgvBangNhap);
            Controls.Add(cboNguyenLieu);
            Controls.Add(lblSanPham);
            Name = "FrmKhoHang";
            Text = "☕ Quản Lý Kho Hàng - Khanh Coffee";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBangNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBangXuat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSanPham;
        private ComboBox cboNguyenLieu;
        private DataGridView dgvBangNhap;
        private DataGridView dgvBangXuat;
        private Label lblSoLuongTon;
        private TextBox txtSoLuongTon;
        private Label lblBangNhap;
        private Label lblBangXuat;
        private TextBox txtTongSLNhap;
        private Label lblTongSLNhap;
        private TextBox txtTongSLXuat;
        private Label lblTongSLXuat;
        private TextBox txtSoDonNhap;
        private TextBox txtSoDonXuat;
        private Label lblSoDonNhap;
        private Label lblSoDonXuat;
        private DataGridViewTextBoxColumn MaNguyenLieu;
        private DataGridViewTextBoxColumn MaNhapKho;
        private DataGridViewTextBoxColumn NgayNhap;
        private DataGridViewTextBoxColumn SoLuongNhap;
        private DataGridViewTextBoxColumn MaNCC;
        private DataGridViewTextBoxColumn GhiChu;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn XMaNguyenLieu;
        private DataGridViewTextBoxColumn MaXuatKho;
        private DataGridViewTextBoxColumn NgayXuat;
        private DataGridViewTextBoxColumn SoLuongXuat;
        private DataGridViewTextBoxColumn MucDich;
    }
}