namespace QLbanhang
{
    partial class FrmPhieuXuat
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtMaXuatKho = new TextBox();
            txtSoLuongTon = new TextBox();
            txtMucDich = new TextBox();
            txtGhiChu = new TextBox();
            textBox1 = new TextBox();
            cboMaNguyenLieu = new ComboBox();
            dtpNgayXuat = new DateTimePicker();
            dgvXuatKho = new DataGridView();
            MaXuatKho = new DataGridViewTextBoxColumn();
            NgayXuat = new DataGridViewTextBoxColumn();
            MaNguyenLieu = new DataGridViewTextBoxColumn();
            SoLuongXuat = new DataGridViewTextBoxColumn();
            MucDich = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvXuatKho).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(445, 139);
            label1.Name = "label1";
            label1.Size = new Size(169, 28);
            label1.TabIndex = 0;
            label1.Text = "📦 Số lượng tồn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(445, 82);
            label2.Name = "label2";
            label2.Size = new Size(134, 28);
            label2.TabIndex = 0;
            label2.Text = "📝 Mục đích";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(789, 35);
            label3.Name = "label3";
            label3.Size = new Size(118, 28);
            label3.TabIndex = 0;
            label3.Text = "📝 Ghi chú";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(60, 35);
            label4.Name = "label4";
            label4.Size = new Size(167, 28);
            label4.TabIndex = 0;
            label4.Text = "📋 Mã Xuất kho";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(60, 84);
            label5.Name = "label5";
            label5.Size = new Size(146, 28);
            label5.TabIndex = 0;
            label5.Text = "📅 Ngày Xuất";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(101, 67, 33);
            label6.Location = new Point(42, 135);
            label6.Name = "label6";
            label6.Size = new Size(193, 28);
            label6.TabIndex = 0;
            label6.Text = "🧀 Mã nguyên liệu";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(101, 67, 33);
            label7.Location = new Point(445, 31);
            label7.Name = "label7";
            label7.Size = new Size(179, 28);
            label7.TabIndex = 0;
            label7.Text = "📦 Số lượng xuất";
            // 
            // txtMaXuatKho
            // 
            txtMaXuatKho.BackColor = Color.FromArgb(245, 245, 220);
            txtMaXuatKho.BorderStyle = BorderStyle.FixedSingle;
            txtMaXuatKho.Font = new Font("Segoe UI", 12F);
            txtMaXuatKho.ForeColor = Color.FromArgb(101, 67, 33);
            txtMaXuatKho.Location = new Point(238, 29);
            txtMaXuatKho.Name = "txtMaXuatKho";
            txtMaXuatKho.Size = new Size(160, 34);
            txtMaXuatKho.TabIndex = 1;
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.BackColor = Color.FromArgb(245, 245, 220);
            txtSoLuongTon.BorderStyle = BorderStyle.FixedSingle;
            txtSoLuongTon.Font = new Font("Segoe UI", 12F);
            txtSoLuongTon.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoLuongTon.Location = new Point(623, 133);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.ReadOnly = true;
            txtSoLuongTon.Size = new Size(160, 34);
            txtSoLuongTon.TabIndex = 1;
            // 
            // txtMucDich
            // 
            txtMucDich.BackColor = Color.FromArgb(245, 245, 220);
            txtMucDich.BorderStyle = BorderStyle.FixedSingle;
            txtMucDich.Font = new Font("Segoe UI", 12F);
            txtMucDich.ForeColor = Color.FromArgb(101, 67, 33);
            txtMucDich.Location = new Point(623, 82);
            txtMucDich.Name = "txtMucDich";
            txtMucDich.Size = new Size(160, 34);
            txtMucDich.TabIndex = 1;
            // 
            // txtGhiChu
            // 
            txtGhiChu.BackColor = Color.FromArgb(245, 245, 220);
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Font = new Font("Segoe UI", 12F);
            txtGhiChu.ForeColor = Color.FromArgb(101, 67, 33);
            txtGhiChu.Location = new Point(913, 31);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(131, 34);
            txtGhiChu.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(245, 245, 220);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.ForeColor = Color.FromArgb(101, 67, 33);
            textBox1.Location = new Point(623, 29);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(160, 34);
            textBox1.TabIndex = 1;
            // 
            // cboMaNguyenLieu
            // 
            cboMaNguyenLieu.BackColor = Color.FromArgb(245, 245, 220);
            cboMaNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNguyenLieu.FlatStyle = FlatStyle.Flat;
            cboMaNguyenLieu.Font = new Font("Segoe UI", 12F);
            cboMaNguyenLieu.ForeColor = Color.FromArgb(101, 67, 33);
            cboMaNguyenLieu.FormattingEnabled = true;
            cboMaNguyenLieu.Location = new Point(238, 136);
            cboMaNguyenLieu.Name = "cboMaNguyenLieu";
            cboMaNguyenLieu.Size = new Size(160, 36);
            cboMaNguyenLieu.TabIndex = 2;
            cboMaNguyenLieu.SelectedIndexChanged += cboMaNguyenLieu_SelectedIndexChanged;
            // 
            // dtpNgayXuat
            // 
            dtpNgayXuat.CalendarFont = new Font("Segoe UI", 12F);
            dtpNgayXuat.CustomFormat = "dd/MM/yyyy";
            dtpNgayXuat.Font = new Font("Segoe UI", 12F);
            dtpNgayXuat.Format = DateTimePickerFormat.Custom;
            dtpNgayXuat.Location = new Point(238, 78);
            dtpNgayXuat.Name = "dtpNgayXuat";
            dtpNgayXuat.Size = new Size(201, 34);
            dtpNgayXuat.TabIndex = 3;
            // 
            // dgvXuatKho
            // 
            dgvXuatKho.AllowUserToAddRows = false;
            dgvXuatKho.AllowUserToDeleteRows = false;
            dgvXuatKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXuatKho.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(144, 238, 144);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvXuatKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvXuatKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXuatKho.Columns.AddRange(new DataGridViewColumn[] { MaXuatKho, NgayXuat, MaNguyenLieu, SoLuongXuat, MucDich, GhiChu });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvXuatKho.DefaultCellStyle = dataGridViewCellStyle2;
            dgvXuatKho.EnableHeadersVisualStyles = false;
            dgvXuatKho.GridColor = Color.Gray;
            dgvXuatKho.Location = new Point(36, 186);
            dgvXuatKho.Name = "dgvXuatKho";
            dgvXuatKho.ReadOnly = true;
            dgvXuatKho.RowHeadersWidth = 51;
            dgvXuatKho.Size = new Size(985, 224);
            dgvXuatKho.TabIndex = 4;
            dgvXuatKho.CellClick += dgvXuatKho_CellClick;
            // 
            // MaXuatKho
            // 
            MaXuatKho.DataPropertyName = "MaXuatKho";
            MaXuatKho.HeaderText = "Mã xuất kho";
            MaXuatKho.MinimumWidth = 6;
            MaXuatKho.Name = "MaXuatKho";
            MaXuatKho.ReadOnly = true;
            // 
            // NgayXuat
            // 
            NgayXuat.DataPropertyName = "NgayXuat";
            NgayXuat.HeaderText = "Ngày xuất";
            NgayXuat.MinimumWidth = 6;
            NgayXuat.Name = "NgayXuat";
            NgayXuat.ReadOnly = true;
            // 
            // MaNguyenLieu
            // 
            MaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            MaNguyenLieu.HeaderText = "Mã Nguyên Liệu";
            MaNguyenLieu.MinimumWidth = 6;
            MaNguyenLieu.Name = "MaNguyenLieu";
            MaNguyenLieu.ReadOnly = true;
            // 
            // SoLuongXuat
            // 
            SoLuongXuat.DataPropertyName = "SoLuongXuat";
            SoLuongXuat.HeaderText = "Số lượng xuất";
            SoLuongXuat.MinimumWidth = 6;
            SoLuongXuat.Name = "SoLuongXuat";
            SoLuongXuat.ReadOnly = true;
            // 
            // MucDich
            // 
            MucDich.DataPropertyName = "MucDich";
            MucDich.HeaderText = "Mục đích";
            MucDich.MinimumWidth = 6;
            MucDich.Name = "MucDich";
            MucDich.ReadOnly = true;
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
            BtnTaiLai.Location = new Point(891, 416);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 38);
            BtnTaiLai.TabIndex = 17;
            BtnTaiLai.Text = "🔄 Tải lại";
            BtnTaiLai.UseVisualStyleBackColor = false;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = Color.FromArgb(169, 169, 169);
            BtnXoa.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Segoe UI", 12F);
            BtnXoa.ForeColor = Color.Black;
            BtnXoa.Location = new Point(693, 416);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 38);
            BtnXoa.TabIndex = 16;
            BtnXoa.Text = "🗑️ Xóa";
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
            BtnHuy.Location = new Point(495, 416);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 38);
            BtnHuy.TabIndex = 15;
            BtnHuy.Text = "❌ Hủy";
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
            BtnLuu.Location = new Point(297, 416);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 38);
            BtnLuu.TabIndex = 14;
            BtnLuu.Text = "💾 Lưu";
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
            BtnSua.Location = new Point(124, 416);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 38);
            BtnSua.TabIndex = 13;
            BtnSua.Text = "✏️ Sửa";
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
            BtnThem.Location = new Point(21, 416);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(106, 38);
            BtnThem.TabIndex = 12;
            BtnThem.Text = "➕ Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // FrmPhieuXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1056, 462);
            Controls.Add(BtnTaiLai);
            Controls.Add(BtnXoa);
            Controls.Add(BtnHuy);
            Controls.Add(BtnLuu);
            Controls.Add(BtnSua);
            Controls.Add(BtnThem);
            Controls.Add(dgvXuatKho);
            Controls.Add(dtpNgayXuat);
            Controls.Add(cboMaNguyenLieu);
            Controls.Add(txtGhiChu);
            Controls.Add(txtMucDich);
            Controls.Add(textBox1);
            Controls.Add(txtSoLuongTon);
            Controls.Add(txtMaXuatKho);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label1);
            Name = "FrmPhieuXuat";
            Text = "📋 Phiếu Xuất Kho - Quán Cà Phê ☕";
            Load += FrmPhieuXuat_Load;
            ((System.ComponentModel.ISupportInitialize)dgvXuatKho).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMaXuatKho;
        private TextBox txtSoLuongTon;
        private TextBox txtMucDich;
        private TextBox txtGhiChu;
        private ComboBox cboMaNguyenLieu;
        private DateTimePicker dtpNgayXuat;
        private DataGridView dgvXuatKho;
        private DataGridViewTextBoxColumn MaXuatKho;
        private DataGridViewTextBoxColumn NgayXuat;
        private DataGridViewTextBoxColumn MaNguyenLieu;
        private DataGridViewTextBoxColumn SoLuongXuat;
        private DataGridViewTextBoxColumn MucDich;
        private DataGridViewTextBoxColumn GhiChu;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private Label label7;
        private TextBox textBox1;
    }
}