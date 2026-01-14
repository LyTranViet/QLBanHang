namespace QLbanhang
{
    partial class FrmPhieuNhap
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSoLuongNhap = new TextBox();
            txtDonGiaNhap = new TextBox();
            txtGhiChu = new TextBox();
            txtMaNhapKho = new TextBox();
            txtNguoiGiao = new TextBox();
            cboMaNguyenLieu = new ComboBox();
            cboMaNCC = new ComboBox();
            dtpNgayNhapKho = new DateTimePicker();
            dgvPhieuNhap = new DataGridView();
            MaNhapKho = new DataGridViewTextBoxColumn();
            NguoiGiao = new DataGridViewTextBoxColumn();
            NgayNhap = new DataGridViewTextBoxColumn();
            MaNguyenLieu = new DataGridViewTextBoxColumn();
            SoLuongNhap = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            MaNCC = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            btnWord = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(396, 30);
            label1.Name = "label1";
            label1.Size = new Size(184, 28);
            label1.TabIndex = 0;
            label1.Text = "📦 Số lượng nhập";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(777, 32);
            label2.Name = "label2";
            label2.Size = new Size(121, 28);
            label2.TabIndex = 0;
            label2.Text = "💵 Đơn giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(396, 148);
            label3.Name = "label3";
            label3.Size = new Size(176, 28);
            label3.TabIndex = 0;
            label3.Text = "🏢 Nhà cung cấp";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(29, 30);
            label4.Name = "label4";
            label4.Size = new Size(170, 28);
            label4.TabIndex = 0;
            label4.Text = "📋 Mã nhập kho";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(22, 84);
            label5.Name = "label5";
            label5.Size = new Size(190, 28);
            label5.TabIndex = 0;
            label5.Text = "📅 Ngày nhập kho";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(101, 67, 33);
            label6.Location = new Point(28, 143);
            label6.Name = "label6";
            label6.Size = new Size(196, 28);
            label6.TabIndex = 0;
            label6.Text = "🧀 Tên nguyên liệu";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(101, 67, 33);
            label7.Location = new Point(780, 90);
            label7.Name = "label7";
            label7.Size = new Size(118, 28);
            label7.TabIndex = 0;
            label7.Text = "📝 Ghi chú";
            label7.Click += label1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(101, 67, 33);
            label8.Location = new Point(396, 90);
            label8.Name = "label8";
            label8.Size = new Size(153, 28);
            label8.TabIndex = 20;
            label8.Text = "\U0001f9d1‍💼 Người giao";
            // 
            // txtSoLuongNhap
            // 
            txtSoLuongNhap.BackColor = Color.FromArgb(245, 245, 220);
            txtSoLuongNhap.BorderStyle = BorderStyle.FixedSingle;
            txtSoLuongNhap.Font = new Font("Segoe UI", 12F);
            txtSoLuongNhap.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoLuongNhap.Location = new Point(597, 28);
            txtSoLuongNhap.Name = "txtSoLuongNhap";
            txtSoLuongNhap.Size = new Size(145, 34);
            txtSoLuongNhap.TabIndex = 1;
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.BackColor = Color.FromArgb(245, 245, 220);
            txtDonGiaNhap.BorderStyle = BorderStyle.FixedSingle;
            txtDonGiaNhap.Font = new Font("Segoe UI", 12F);
            txtDonGiaNhap.ForeColor = Color.FromArgb(101, 67, 33);
            txtDonGiaNhap.Location = new Point(929, 32);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(145, 34);
            txtDonGiaNhap.TabIndex = 1;
            // 
            // txtGhiChu
            // 
            txtGhiChu.BackColor = Color.FromArgb(245, 245, 220);
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Font = new Font("Segoe UI", 12F);
            txtGhiChu.ForeColor = Color.FromArgb(101, 67, 33);
            txtGhiChu.Location = new Point(929, 90);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(145, 34);
            txtGhiChu.TabIndex = 1;
            // 
            // txtMaNhapKho
            // 
            txtMaNhapKho.BackColor = Color.FromArgb(245, 245, 220);
            txtMaNhapKho.BorderStyle = BorderStyle.FixedSingle;
            txtMaNhapKho.Font = new Font("Segoe UI", 12F);
            txtMaNhapKho.ForeColor = Color.FromArgb(101, 67, 33);
            txtMaNhapKho.Location = new Point(231, 26);
            txtMaNhapKho.Name = "txtMaNhapKho";
            txtMaNhapKho.Size = new Size(145, 34);
            txtMaNhapKho.TabIndex = 1;
            // 
            // txtNguoiGiao
            // 
            txtNguoiGiao.BackColor = Color.FromArgb(245, 245, 220);
            txtNguoiGiao.BorderStyle = BorderStyle.FixedSingle;
            txtNguoiGiao.Font = new Font("Segoe UI", 12F);
            txtNguoiGiao.ForeColor = Color.FromArgb(101, 67, 33);
            txtNguoiGiao.Location = new Point(597, 84);
            txtNguoiGiao.Name = "txtNguoiGiao";
            txtNguoiGiao.Size = new Size(145, 34);
            txtNguoiGiao.TabIndex = 1;
            // 
            // cboMaNguyenLieu
            // 
            cboMaNguyenLieu.BackColor = Color.FromArgb(245, 245, 220);
            cboMaNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNguyenLieu.FlatStyle = FlatStyle.Flat;
            cboMaNguyenLieu.Font = new Font("Segoe UI", 12F);
            cboMaNguyenLieu.ForeColor = Color.FromArgb(101, 67, 33);
            cboMaNguyenLieu.FormattingEnabled = true;
            cboMaNguyenLieu.Location = new Point(231, 140);
            cboMaNguyenLieu.Name = "cboMaNguyenLieu";
            cboMaNguyenLieu.Size = new Size(145, 36);
            cboMaNguyenLieu.TabIndex = 2;
            cboMaNguyenLieu.SelectedIndexChanged += cboMaNguyenLieu_SelectedIndexChanged;
            // 
            // cboMaNCC
            // 
            cboMaNCC.BackColor = Color.FromArgb(245, 245, 220);
            cboMaNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNCC.FlatStyle = FlatStyle.Flat;
            cboMaNCC.Font = new Font("Segoe UI", 12F);
            cboMaNCC.ForeColor = Color.FromArgb(101, 67, 33);
            cboMaNCC.FormattingEnabled = true;
            cboMaNCC.Location = new Point(594, 140);
            cboMaNCC.Name = "cboMaNCC";
            cboMaNCC.Size = new Size(145, 36);
            cboMaNCC.TabIndex = 3;
            // 
            // dtpNgayNhapKho
            // 
            dtpNgayNhapKho.CalendarFont = new Font("Segoe UI", 12F);
            dtpNgayNhapKho.CustomFormat = "dd/MM/yyyy";
            dtpNgayNhapKho.Font = new Font("Segoe UI", 12F);
            dtpNgayNhapKho.Format = DateTimePickerFormat.Custom;
            dtpNgayNhapKho.Location = new Point(231, 81);
            dtpNgayNhapKho.Name = "dtpNgayNhapKho";
            dtpNgayNhapKho.Size = new Size(157, 34);
            dtpNgayNhapKho.TabIndex = 18;
            // 
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.AllowUserToDeleteRows = false;
            dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(144, 238, 144);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuNhap.Columns.AddRange(new DataGridViewColumn[] { MaNhapKho, NguoiGiao, NgayNhap, MaNguyenLieu, SoLuongNhap, DonGiaNhap, MaNCC, GhiChu });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPhieuNhap.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPhieuNhap.EnableHeadersVisualStyles = false;
            dgvPhieuNhap.GridColor = Color.Gray;
            dgvPhieuNhap.Location = new Point(22, 186);
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dgvPhieuNhap.ReadOnly = true;
            dgvPhieuNhap.RowHeadersWidth = 51;
            dgvPhieuNhap.Size = new Size(1236, 230);
            dgvPhieuNhap.TabIndex = 4;
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
            // 
            // MaNhapKho
            // 
            MaNhapKho.DataPropertyName = "MaNhapKho";
            MaNhapKho.HeaderText = "Mã Nhập Kho";
            MaNhapKho.MinimumWidth = 6;
            MaNhapKho.Name = "MaNhapKho";
            MaNhapKho.ReadOnly = true;
            // 
            // NguoiGiao
            // 
            NguoiGiao.DataPropertyName = "NguoiGiao";
            NguoiGiao.HeaderText = "Người giao";
            NguoiGiao.MinimumWidth = 6;
            NguoiGiao.Name = "NguoiGiao";
            NguoiGiao.ReadOnly = true;
            // 
            // NgayNhap
            // 
            NgayNhap.DataPropertyName = "NgayNhap";
            NgayNhap.HeaderText = "Ngày Nhập kho";
            NgayNhap.MinimumWidth = 6;
            NgayNhap.Name = "NgayNhap";
            NgayNhap.ReadOnly = true;
            // 
            // MaNguyenLieu
            // 
            MaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            MaNguyenLieu.HeaderText = "Tên nguyên liệu";
            MaNguyenLieu.MinimumWidth = 6;
            MaNguyenLieu.Name = "MaNguyenLieu";
            MaNguyenLieu.ReadOnly = true;
            // 
            // SoLuongNhap
            // 
            SoLuongNhap.DataPropertyName = "SoLuongNhap";
            SoLuongNhap.HeaderText = "Số Lượng nhập";
            SoLuongNhap.MinimumWidth = 6;
            SoLuongNhap.Name = "SoLuongNhap";
            SoLuongNhap.ReadOnly = true;
            // 
            // DonGiaNhap
            // 
            DonGiaNhap.DataPropertyName = "DonGiaNhap";
            DonGiaNhap.HeaderText = "Đơn giá nhập";
            DonGiaNhap.MinimumWidth = 6;
            DonGiaNhap.Name = "DonGiaNhap";
            DonGiaNhap.ReadOnly = true;
            // 
            // MaNCC
            // 
            MaNCC.DataPropertyName = "MaNCC";
            MaNCC.HeaderText = "Mã NCC";
            MaNCC.MinimumWidth = 6;
            MaNCC.Name = "MaNCC";
            MaNCC.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(147, 112, 219);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F);
            BtnTaiLai.ForeColor = Color.Black;
            BtnTaiLai.Location = new Point(1027, 435);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 37);
            BtnTaiLai.TabIndex = 17;
            BtnTaiLai.Text = "🔄 Tải lại";
            toolTip1.SetToolTip(BtnTaiLai, "Tải lại danh sách phiếu nhập");
            BtnTaiLai.UseVisualStyleBackColor = false;
            BtnTaiLai.Click += BtnTaiLai_Click;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = Color.FromArgb(169, 169, 169);
            BtnXoa.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Segoe UI", 12F);
            BtnXoa.ForeColor = Color.Black;
            BtnXoa.Location = new Point(794, 435);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 37);
            BtnXoa.TabIndex = 16;
            BtnXoa.Text = "🗑️ Xóa";
            toolTip1.SetToolTip(BtnXoa, "Xóa phiếu nhập đã chọn");
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // BtnHuy
            // 
            BtnHuy.BackColor = Color.FromArgb(255, 99, 71);
            BtnHuy.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnHuy.FlatStyle = FlatStyle.Flat;
            BtnHuy.Font = new Font("Segoe UI", 12F);
            BtnHuy.ForeColor = Color.Black;
            BtnHuy.Location = new Point(540, 435);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 37);
            BtnHuy.TabIndex = 15;
            BtnHuy.Text = "❌ Hủy";
            toolTip1.SetToolTip(BtnHuy, "Hủy thao tác hiện tại");
            BtnHuy.UseVisualStyleBackColor = false;
            BtnHuy.Click += BtnHuy_Click;
            // 
            // BtnLuu
            // 
            BtnLuu.BackColor = Color.FromArgb(135, 206, 250);
            BtnLuu.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnLuu.FlatStyle = FlatStyle.Flat;
            BtnLuu.Font = new Font("Segoe UI", 12F);
            BtnLuu.ForeColor = Color.Black;
            BtnLuu.Location = new Point(323, 435);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 37);
            BtnLuu.TabIndex = 14;
            BtnLuu.Text = "💾 Lưu";
            toolTip1.SetToolTip(BtnLuu, "Lưu phiếu nhập");
            BtnLuu.UseVisualStyleBackColor = false;
            BtnLuu.Click += BtnLuu_Click;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = Color.FromArgb(255, 215, 0);
            BtnSua.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Segoe UI", 12F);
            BtnSua.ForeColor = Color.Black;
            BtnSua.Location = new Point(130, 435);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 37);
            BtnSua.TabIndex = 13;
            BtnSua.Text = "✏️ Sửa";
            toolTip1.SetToolTip(BtnSua, "Sửa phiếu nhập đã chọn");
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // BtnThem
            // 
            BtnThem.BackColor = Color.FromArgb(144, 238, 144);
            BtnThem.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Segoe UI", 12F);
            BtnThem.ForeColor = Color.Black;
            BtnThem.Location = new Point(29, 435);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(104, 37);
            BtnThem.TabIndex = 12;
            BtnThem.Text = "➕ Thêm";
            toolTip1.SetToolTip(BtnThem, "Thêm phiếu nhập mới");
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // btnWord
            // 
            btnWord.BackColor = Color.FromArgb(70, 130, 180);
            btnWord.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnWord.FlatStyle = FlatStyle.Flat;
            btnWord.Font = new Font("Segoe UI", 12F);
            btnWord.ForeColor = Color.Black;
            btnWord.Location = new Point(1127, 435);
            btnWord.Name = "btnWord";
            btnWord.Size = new Size(103, 37);
            btnWord.TabIndex = 19;
            btnWord.Text = "📄 In Phiếu";
            toolTip1.SetToolTip(btnWord, "Xuất phiếu nhập ra file Word");
            btnWord.UseVisualStyleBackColor = false;
            btnWord.Click += btnWord_Click;
            // 
            // FrmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 494);
            Controls.Add(label8);
            Controls.Add(btnWord);
            Controls.Add(dtpNgayNhapKho);
            Controls.Add(BtnTaiLai);
            Controls.Add(BtnXoa);
            Controls.Add(BtnHuy);
            Controls.Add(BtnLuu);
            Controls.Add(BtnSua);
            Controls.Add(BtnThem);
            Controls.Add(dgvPhieuNhap);
            Controls.Add(cboMaNCC);
            Controls.Add(cboMaNguyenLieu);
            Controls.Add(txtNguoiGiao);
            Controls.Add(txtGhiChu);
            Controls.Add(txtDonGiaNhap);
            Controls.Add(txtMaNhapKho);
            Controls.Add(txtSoLuongNhap);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label1);
            Name = "FrmPhieuNhap";
            Text = "📋 Phiếu Nhập Kho - Quán Cà Phê ☕";
            Load += FrmPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolTip toolTip1;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtSoLuongNhap;
        private TextBox txtDonGiaNhap;
        private TextBox textBox3;
        private TextBox txtGhiChu;
        private TextBox txtMaNhapKho;
        private ComboBox cboMaNguyenLieu;
        private ComboBox cboMaNCC;
        private DataGridView dgvPhieuNhap;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private DateTimePicker dtpNgayNhapKho;
        private Button btnWord;
        private Label label8;
        private TextBox txtNguoiGiao;
        private DataGridViewTextBoxColumn MaNhapKho;
        private DataGridViewTextBoxColumn NguoiGiao;
        private DataGridViewTextBoxColumn NgayNhap;
        private DataGridViewTextBoxColumn MaNguyenLieu;
        private DataGridViewTextBoxColumn SoLuongNhap;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn MaNCC;
        private DataGridViewTextBoxColumn GhiChu;
    }
}