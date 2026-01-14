namespace QLbanhang
{
    partial class FrnDMQuanLyNhanVien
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
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            dtpNgayVaoLam = new DateTimePicker();
            cboNu = new ComboBox();
            pbNhanVien = new PictureBox();
            txtBoxDiaChi = new TextBox();
            txtBoxDienThoai = new TextBox();
            txtBoxTen = new TextBox();
            txtBoxMaDN = new TextBox();
            txtBoxMatKhau = new TextBox();
            txtBoxMaNV = new TextBox();
            txtBoxHo = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label6 = new Label();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label11 = new Label();
            label1 = new Label();
            dgvDMNhanVien = new DataGridView();
            label2 = new Label();
            txtBoxVaiTro = new ComboBox();
            MaNV = new DataGridViewTextBoxColumn();
            Ho = new DataGridViewTextBoxColumn();
            Ten = new DataGridViewTextBoxColumn();
            Nu = new DataGridViewTextBoxColumn();
            NgayNV = new DataGridViewTextBoxColumn();
            Diachi = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            MaDN = new DataGridViewTextBoxColumn();
            VaiTro = new DataGridViewTextBoxColumn();
            Anh = new DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)pbNhanVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMNhanVien).BeginInit();
            SuspendLayout();
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(147, 112, 219);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F);
            BtnTaiLai.ForeColor = Color.Black;
            BtnTaiLai.Location = new Point(1006, 522);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 43);
            BtnTaiLai.TabIndex = 64;
            BtnTaiLai.Text = "🔄 Tải lại";
            BtnTaiLai.UseVisualStyleBackColor = false;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = Color.FromArgb(169, 169, 169);
            BtnXoa.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Segoe UI", 12F);
            BtnXoa.ForeColor = Color.Black;
            BtnXoa.Location = new Point(422, 522);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 43);
            BtnXoa.TabIndex = 63;
            BtnXoa.Text = "🗑️ Xóa";
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // BtnHuy
            // 
            BtnHuy.BackColor = Color.FromArgb(255, 99, 71);
            BtnHuy.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnHuy.FlatStyle = FlatStyle.Flat;
            BtnHuy.Font = new Font("Segoe UI", 12F);
            BtnHuy.ForeColor = Color.Black;
            BtnHuy.Location = new Point(322, 522);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 43);
            BtnHuy.TabIndex = 62;
            BtnHuy.Text = "❌ Hủy";
            BtnHuy.UseVisualStyleBackColor = false;
            BtnHuy.Click += BtnHuy_Click;
            // 
            // BtnLuu
            // 
            BtnLuu.BackColor = Color.FromArgb(135, 206, 250);
            BtnLuu.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnLuu.FlatStyle = FlatStyle.Flat;
            BtnLuu.Font = new Font("Segoe UI", 12F);
            BtnLuu.ForeColor = Color.Black;
            BtnLuu.Location = new Point(222, 522);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 43);
            BtnLuu.TabIndex = 61;
            BtnLuu.Text = "💾 Lưu";
            BtnLuu.UseVisualStyleBackColor = false;
            BtnLuu.Click += BtnLuu_Click;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = Color.FromArgb(255, 215, 0);
            BtnSua.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Segoe UI", 12F);
            BtnSua.ForeColor = Color.Black;
            BtnSua.Location = new Point(122, 522);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 43);
            BtnSua.TabIndex = 60;
            BtnSua.Text = "✏️ Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // BtnThem
            // 
            BtnThem.BackColor = Color.FromArgb(144, 238, 144);
            BtnThem.FlatAppearance.BorderColor = Color.FromArgb(139, 69, 19);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Segoe UI", 12F);
            BtnThem.ForeColor = Color.Black;
            BtnThem.Location = new Point(3, 522);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(113, 43);
            BtnThem.TabIndex = 59;
            BtnThem.Text = "➕ Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.BackColor = Color.FromArgb(255, 245, 220);
            dtpNgayVaoLam.CustomFormat = "dd-MM-yyyy";
            dtpNgayVaoLam.Font = new Font("Segoe UI", 12F);
            dtpNgayVaoLam.ForeColor = Color.FromArgb(139, 69, 19);
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.Location = new Point(879, 18);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(244, 34);
            dtpNgayVaoLam.TabIndex = 57;
            // 
            // cboNu
            // 
            cboNu.BackColor = Color.FromArgb(255, 245, 220);
            cboNu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNu.FlatStyle = FlatStyle.Flat;
            cboNu.Font = new Font("Segoe UI", 12F);
            cboNu.ForeColor = Color.FromArgb(139, 69, 19);
            cboNu.FormattingEnabled = true;
            cboNu.Location = new Point(532, 13);
            cboNu.Name = "cboNu";
            cboNu.Size = new Size(151, 36);
            cboNu.TabIndex = 56;
            cboNu.SelectedIndexChanged += cboNu_SelectedIndexChanged;
            // 
            // pbNhanVien
            // 
            pbNhanVien.BackColor = Color.White;
            pbNhanVien.BorderStyle = BorderStyle.FixedSingle;
            pbNhanVien.Location = new Point(1180, 33);
            pbNhanVien.Name = "pbNhanVien";
            pbNhanVien.Size = new Size(166, 141);
            pbNhanVien.SizeMode = PictureBoxSizeMode.Zoom;
            pbNhanVien.TabIndex = 55;
            pbNhanVien.TabStop = false;
            pbNhanVien.Click += pbNhanVien_Click;
            // 
            // txtBoxDiaChi
            // 
            txtBoxDiaChi.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxDiaChi.BorderStyle = BorderStyle.FixedSingle;
            txtBoxDiaChi.Font = new Font("Segoe UI", 12F);
            txtBoxDiaChi.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxDiaChi.Location = new Point(517, 76);
            txtBoxDiaChi.Name = "txtBoxDiaChi";
            txtBoxDiaChi.Size = new Size(189, 34);
            txtBoxDiaChi.TabIndex = 53;
            // 
            // txtBoxDienThoai
            // 
            txtBoxDienThoai.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtBoxDienThoai.Font = new Font("Segoe UI", 12F);
            txtBoxDienThoai.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxDienThoai.Location = new Point(883, 77);
            txtBoxDienThoai.Name = "txtBoxDienThoai";
            txtBoxDienThoai.Size = new Size(189, 34);
            txtBoxDienThoai.TabIndex = 52;
            // 
            // txtBoxTen
            // 
            txtBoxTen.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxTen.BorderStyle = BorderStyle.FixedSingle;
            txtBoxTen.Font = new Font("Segoe UI", 12F);
            txtBoxTen.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxTen.Location = new Point(122, 76);
            txtBoxTen.Name = "txtBoxTen";
            txtBoxTen.Size = new Size(261, 34);
            txtBoxTen.TabIndex = 54;
            // 
            // txtBoxMaDN
            // 
            txtBoxMaDN.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxMaDN.BorderStyle = BorderStyle.FixedSingle;
            txtBoxMaDN.Font = new Font("Segoe UI", 12F);
            txtBoxMaDN.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxMaDN.Location = new Point(191, 137);
            txtBoxMaDN.Name = "txtBoxMaDN";
            txtBoxMaDN.Size = new Size(192, 34);
            txtBoxMaDN.TabIndex = 51;
            // 
            // txtBoxMatKhau
            // 
            txtBoxMatKhau.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtBoxMatKhau.Font = new Font("Segoe UI", 12F);
            txtBoxMatKhau.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxMatKhau.Location = new Point(191, 187);
            txtBoxMatKhau.Name = "txtBoxMatKhau";
            txtBoxMatKhau.Size = new Size(192, 34);
            txtBoxMatKhau.TabIndex = 50;
            // 
            // txtBoxMaNV
            // 
            txtBoxMaNV.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxMaNV.BorderStyle = BorderStyle.FixedSingle;
            txtBoxMaNV.Font = new Font("Segoe UI", 12F);
            txtBoxMaNV.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxMaNV.Location = new Point(528, 137);
            txtBoxMaNV.Name = "txtBoxMaNV";
            txtBoxMaNV.Size = new Size(125, 34);
            txtBoxMaNV.TabIndex = 49;
            // 
            // txtBoxHo
            // 
            txtBoxHo.BackColor = Color.FromArgb(255, 245, 220);
            txtBoxHo.BorderStyle = BorderStyle.FixedSingle;
            txtBoxHo.Font = new Font("Segoe UI", 12F);
            txtBoxHo.ForeColor = Color.FromArgb(139, 69, 19);
            txtBoxHo.Location = new Point(122, 12);
            txtBoxHo.Name = "txtBoxHo";
            txtBoxHo.Size = new Size(259, 34);
            txtBoxHo.TabIndex = 48;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(139, 69, 19);
            label9.Location = new Point(403, 191);
            label9.Name = "label9";
            label9.Size = new Size(108, 28);
            label9.TabIndex = 47;
            label9.Text = "👥 Vai trò";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(139, 69, 19);
            label8.Location = new Point(2, 144);
            label8.Name = "label8";
            label8.Size = new Size(183, 28);
            label8.TabIndex = 46;
            label8.Text = "🔑 Mã đăng nhập";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(139, 69, 19);
            label6.Location = new Point(732, 80);
            label6.Name = "label6";
            label6.Size = new Size(145, 28);
            label6.TabIndex = 45;
            label6.Text = "📞 Điện thoại";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(139, 69, 19);
            label7.Location = new Point(16, 192);
            label7.Name = "label7";
            label7.Size = new Size(136, 28);
            label7.TabIndex = 44;
            label7.Text = "🔒 Mật khẩu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(139, 69, 19);
            label5.Location = new Point(399, 79);
            label5.Name = "label5";
            label5.Size = new Size(112, 28);
            label5.TabIndex = 43;
            label5.Text = "🏠 Địa chỉ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(139, 69, 19);
            label4.Location = new Point(732, 21);
            label4.Name = "label4";
            label4.Size = new Size(131, 28);
            label4.TabIndex = 42;
            label4.Text = "📅 Ngày NV";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(139, 69, 19);
            label3.Location = new Point(397, 18);
            label3.Name = "label3";
            label3.Size = new Size(129, 28);
            label3.TabIndex = 41;
            label3.Text = "👤 Giới tính";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(139, 69, 19);
            label11.Location = new Point(403, 137);
            label11.Name = "label11";
            label11.Size = new Size(111, 28);
            label11.TabIndex = 39;
            label11.Text = "🆔 Mã NV";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(139, 69, 19);
            label1.Location = new Point(24, 14);
            label1.Name = "label1";
            label1.Size = new Size(73, 28);
            label1.TabIndex = 40;
            label1.Text = "👤 Họ";
            // 
            // dgvDMNhanVien
            // 
            dgvDMNhanVien.AllowUserToAddRows = false;
            dgvDMNhanVien.AllowUserToDeleteRows = false;
            dgvDMNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDMNhanVien.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(139, 69, 19);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDMNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDMNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDMNhanVien.Columns.AddRange(new DataGridViewColumn[] { MaNV, Ho, Ten, Nu, NgayNV, Diachi, DienThoai, MaDN, VaiTro, Anh });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(144, 238, 144);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDMNhanVien.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDMNhanVien.EnableHeadersVisualStyles = false;
            dgvDMNhanVien.GridColor = Color.Gray;
            dgvDMNhanVien.Location = new Point(2, 225);
            dgvDMNhanVien.Name = "dgvDMNhanVien";
            dgvDMNhanVien.ReadOnly = true;
            dgvDMNhanVien.RowHeadersWidth = 51;
            dgvDMNhanVien.Size = new Size(1427, 273);
            dgvDMNhanVien.TabIndex = 38;
            dgvDMNhanVien.CellClick += dgvDMNhanVien_CellClick;
            dgvDMNhanVien.CellFormatting += dgvDMNhanVien_CellFormatting;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(139, 69, 19);
            label2.Location = new Point(24, 76);
            label2.Name = "label2";
            label2.Size = new Size(79, 28);
            label2.TabIndex = 65;
            label2.Text = "👤 Tên";
            // 
            // txtBoxVaiTro
            // 
            txtBoxVaiTro.FormattingEnabled = true;
            txtBoxVaiTro.Items.AddRange(new object[] { "1", "2", "3", "4" });
            txtBoxVaiTro.Location = new Point(517, 191);
            txtBoxVaiTro.Name = "txtBoxVaiTro";
            txtBoxVaiTro.Size = new Size(151, 28);
            txtBoxVaiTro.TabIndex = 66;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã NV";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            // 
            // Ho
            // 
            Ho.DataPropertyName = "Ho";
            Ho.HeaderText = "Họ";
            Ho.MinimumWidth = 6;
            Ho.Name = "Ho";
            Ho.ReadOnly = true;
            // 
            // Ten
            // 
            Ten.DataPropertyName = "Ten";
            Ten.HeaderText = "Tên";
            Ten.MinimumWidth = 6;
            Ten.Name = "Ten";
            Ten.ReadOnly = true;
            // 
            // Nu
            // 
            Nu.DataPropertyName = "Nu";
            Nu.HeaderText = "Giới tính";
            Nu.MinimumWidth = 6;
            Nu.Name = "Nu";
            Nu.ReadOnly = true;
            // 
            // NgayNV
            // 
            NgayNV.DataPropertyName = "NgayNV";
            NgayNV.HeaderText = "Ngày vào làm";
            NgayNV.MinimumWidth = 6;
            NgayNV.Name = "NgayNV";
            NgayNV.ReadOnly = true;
            // 
            // Diachi
            // 
            Diachi.DataPropertyName = "Diachi";
            Diachi.HeaderText = "Địa chỉ";
            Diachi.MinimumWidth = 6;
            Diachi.Name = "Diachi";
            Diachi.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // MaDN
            // 
            MaDN.DataPropertyName = "MaDN";
            MaDN.HeaderText = "Mã đăng nhập";
            MaDN.MinimumWidth = 6;
            MaDN.Name = "MaDN";
            MaDN.ReadOnly = true;
            // 
            // VaiTro
            // 
            VaiTro.DataPropertyName = "VaiTro";
            VaiTro.HeaderText = "Vai trò";
            VaiTro.MinimumWidth = 6;
            VaiTro.Name = "VaiTro";
            VaiTro.ReadOnly = true;
            // 
            // Anh
            // 
            Anh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Anh.DataPropertyName = "Anh";
            Anh.HeaderText = "Ảnh";
            Anh.MinimumWidth = 6;
            Anh.Name = "Anh";
            Anh.ReadOnly = true;
            Anh.Resizable = DataGridViewTriState.True;
            Anh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // FrnDMQuanLyNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 220);
            ClientSize = new Size(1443, 591);
            Controls.Add(txtBoxVaiTro);
            Controls.Add(label2);
            Controls.Add(BtnTaiLai);
            Controls.Add(BtnXoa);
            Controls.Add(BtnHuy);
            Controls.Add(BtnLuu);
            Controls.Add(BtnSua);
            Controls.Add(BtnThem);
            Controls.Add(dtpNgayVaoLam);
            Controls.Add(cboNu);
            Controls.Add(pbNhanVien);
            Controls.Add(txtBoxDiaChi);
            Controls.Add(txtBoxDienThoai);
            Controls.Add(txtBoxTen);
            Controls.Add(txtBoxMaDN);
            Controls.Add(txtBoxMatKhau);
            Controls.Add(txtBoxMaNV);
            Controls.Add(txtBoxHo);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label11);
            Controls.Add(label1);
            Controls.Add(dgvDMNhanVien);
            Name = "FrnDMQuanLyNhanVien";
            Text = "☕ Quản Lý Nhân Viên";
            Load += FrnDMQuanLyNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)pbNhanVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private DateTimePicker dtpNgayVaoLam;
        private ComboBox cboNu;
        private PictureBox pbNhanVien;
        private TextBox txtBoxDiaChi;
        private TextBox txtBoxDienThoai;
        private TextBox txtBoxTen;
        private TextBox txtBoxMaDN;
        private TextBox txtBoxMatKhau;
        private TextBox txtBoxMaNV;
        private TextBox txtBoxHo;
        private Label label9;
        private Label label8;
        private Label label6;
        private Label label7;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label11;
        private Label label1;
        private DataGridView dgvDMNhanVien;
        private Label label2;
        private ComboBox txtBoxVaiTro;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn Ho;
        private DataGridViewTextBoxColumn Ten;
        private DataGridViewTextBoxColumn Nu;
        private DataGridViewTextBoxColumn NgayNV;
        private DataGridViewTextBoxColumn Diachi;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn MaDN;
        private DataGridViewTextBoxColumn VaiTro;
        private DataGridViewImageColumn Anh;
    }
}