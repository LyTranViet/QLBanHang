namespace QLbanhang
{
    partial class FrmQuanLyKhachHang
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
            splitContainer1 = new SplitContainer();
            CboThanhPho = new ComboBox();
            TxtDienThoai = new TextBox();
            TxtDiaChi = new TextBox();
            TxtTenCty = new TextBox();
            TxtMaKh = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            splitContainer2 = new SplitContainer();
            DgvKhachHang = new DataGridView();
            MaKH = new DataGridViewTextBoxColumn();
            TenCty = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            MaThanhPho = new DataGridViewComboBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(255, 245, 220);
            splitContainer1.Panel1.Controls.Add(CboThanhPho);
            splitContainer1.Panel1.Controls.Add(TxtDienThoai);
            splitContainer1.Panel1.Controls.Add(TxtDiaChi);
            splitContainer1.Panel1.Controls.Add(TxtTenCty);
            splitContainer1.Panel1.Controls.Add(TxtMaKh);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1031, 475);
            splitContainer1.SplitterDistance = 116;
            splitContainer1.TabIndex = 0;
            // 
            // CboThanhPho
            // 
            CboThanhPho.BackColor = Color.FromArgb(255, 239, 213);
            CboThanhPho.DropDownStyle = ComboBoxStyle.DropDownList;
            CboThanhPho.FlatStyle = FlatStyle.Flat;
            CboThanhPho.Font = new Font("Segoe UI", 12F);
            CboThanhPho.ForeColor = Color.FromArgb(101, 67, 33);
            CboThanhPho.FormattingEnabled = true;
            CboThanhPho.Location = new Point(703, 12);
            CboThanhPho.Name = "CboThanhPho";
            CboThanhPho.Size = new Size(151, 36);
            CboThanhPho.TabIndex = 9;
            // 
            // TxtDienThoai
            // 
            TxtDienThoai.BackColor = Color.FromArgb(255, 239, 213);
            TxtDienThoai.BorderStyle = BorderStyle.FixedSingle;
            TxtDienThoai.Font = new Font("Segoe UI", 12F);
            TxtDienThoai.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDienThoai.Location = new Point(703, 60);
            TxtDienThoai.Name = "TxtDienThoai";
            TxtDienThoai.Size = new Size(151, 34);
            TxtDienThoai.TabIndex = 8;
            // 
            // TxtDiaChi
            // 
            TxtDiaChi.BackColor = Color.FromArgb(255, 239, 213);
            TxtDiaChi.BorderStyle = BorderStyle.FixedSingle;
            TxtDiaChi.Font = new Font("Segoe UI", 12F);
            TxtDiaChi.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDiaChi.Location = new Point(166, 79);
            TxtDiaChi.Name = "TxtDiaChi";
            TxtDiaChi.Size = new Size(354, 34);
            TxtDiaChi.TabIndex = 7;
            // 
            // TxtTenCty
            // 
            TxtTenCty.BackColor = Color.FromArgb(255, 239, 213);
            TxtTenCty.BorderStyle = BorderStyle.FixedSingle;
            TxtTenCty.Font = new Font("Segoe UI", 12F);
            TxtTenCty.ForeColor = Color.FromArgb(101, 67, 33);
            TxtTenCty.Location = new Point(166, 41);
            TxtTenCty.Name = "TxtTenCty";
            TxtTenCty.Size = new Size(354, 34);
            TxtTenCty.TabIndex = 6;
            // 
            // TxtMaKh
            // 
            TxtMaKh.BackColor = Color.FromArgb(255, 239, 213);
            TxtMaKh.BorderStyle = BorderStyle.FixedSingle;
            TxtMaKh.Font = new Font("Segoe UI", 12F);
            TxtMaKh.ForeColor = Color.FromArgb(101, 67, 33);
            TxtMaKh.Location = new Point(166, 6);
            TxtMaKh.Name = "TxtMaKh";
            TxtMaKh.Size = new Size(354, 34);
            TxtMaKh.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(550, 60);
            label5.Name = "label5";
            label5.Size = new Size(149, 28);
            label5.TabIndex = 4;
            label5.Text = "📞 Điện Thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(550, 17);
            label4.Name = "label4";
            label4.Size = new Size(147, 28);
            label4.TabIndex = 3;
            label4.Text = "🏙️ Thành Phố";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(21, 80);
            label3.Name = "label3";
            label3.Size = new Size(114, 28);
            label3.TabIndex = 2;
            label3.Text = "🏠 Địa Chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(3, 41);
            label2.Name = "label2";
            label2.Size = new Size(157, 28);
            label2.TabIndex = 1;
            label2.Text = "👤 Khách hàng";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(21, 6);
            label1.Name = "label1";
            label1.Size = new Size(110, 28);
            label1.TabIndex = 0;
            label1.Text = "🆔 Mã KH";
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(DgvKhachHang);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.BackColor = Color.FromArgb(255, 245, 220);
            splitContainer2.Panel2.Controls.Add(BtnTaiLai);
            splitContainer2.Panel2.Controls.Add(BtnXoa);
            splitContainer2.Panel2.Controls.Add(BtnHuy);
            splitContainer2.Panel2.Controls.Add(BtnLuu);
            splitContainer2.Panel2.Controls.Add(BtnSua);
            splitContainer2.Panel2.Controls.Add(BtnThem);
            splitContainer2.Size = new Size(1031, 355);
            splitContainer2.SplitterDistance = 281;
            splitContainer2.TabIndex = 0;
            // 
            // DgvKhachHang
            // 
            DgvKhachHang.AllowUserToAddRows = false;
            DgvKhachHang.AllowUserToDeleteRows = false;
            DgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvKhachHang.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { MaKH, TenCty, DiaChi, MaThanhPho, DienThoai });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvKhachHang.DefaultCellStyle = dataGridViewCellStyle2;
            DgvKhachHang.Dock = DockStyle.Fill;
            DgvKhachHang.EnableHeadersVisualStyles = false;
            DgvKhachHang.GridColor = Color.Gray;
            DgvKhachHang.Location = new Point(0, 0);
            DgvKhachHang.Name = "DgvKhachHang";
            DgvKhachHang.ReadOnly = true;
            DgvKhachHang.RowHeadersWidth = 51;
            DgvKhachHang.Size = new Size(1031, 281);
            DgvKhachHang.TabIndex = 0;
            DgvKhachHang.CellClick += DgvKhachHang_CellClick;
            // 
            // MaKH
            // 
            MaKH.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "MÃ KH";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            // 
            // TenCty
            // 
            TenCty.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenCty.DataPropertyName = "TenCty";
            TenCty.HeaderText = "Khách hàng";
            TenCty.MinimumWidth = 6;
            TenCty.Name = "TenCty";
            TenCty.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "ĐỊA CHỈ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // MaThanhPho
            // 
            MaThanhPho.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaThanhPho.DataPropertyName = "MaThanhPho";
            MaThanhPho.HeaderText = "THÀNH PHỐ";
            MaThanhPho.MinimumWidth = 6;
            MaThanhPho.Name = "MaThanhPho";
            MaThanhPho.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "ĐIỆN THOẠI";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(147, 112, 219);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F);
            BtnTaiLai.ForeColor = Color.Black;
            BtnTaiLai.Location = new Point(880, 18);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 40);
            BtnTaiLai.TabIndex = 5;
            BtnTaiLai.Text = "🔄 Tải lại";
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
            BtnXoa.Location = new Point(716, 18);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 40);
            BtnXoa.TabIndex = 4;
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
            BtnHuy.Location = new Point(495, 18);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 40);
            BtnHuy.TabIndex = 3;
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
            BtnLuu.Location = new Point(297, 18);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 40);
            BtnLuu.TabIndex = 2;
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
            BtnSua.Location = new Point(132, 18);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 40);
            BtnSua.TabIndex = 1;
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
            BtnThem.Location = new Point(21, 18);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(114, 40);
            BtnThem.TabIndex = 0;
            BtnThem.Text = "➕ Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // FrmQuanLyKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 475);
            Controls.Add(splitContainer1);
            Name = "FrmQuanLyKhachHang";
            Text = "☕ Quản Lý Khách Hàng";
            Load += FrmQuanLyKhachHang_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Label label2;
        private Label label1;
        private SplitContainer splitContainer2;
        private DataGridView DgvKhachHang;
        private ComboBox CboThanhPho;
        private TextBox TxtDienThoai;
        private TextBox TxtDiaChi;
        private TextBox TxtTenCty;
        private TextBox TxtMaKh;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private DataGridViewTextBoxColumn MaKH;
        private DataGridViewTextBoxColumn TenCty;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewComboBoxColumn MaThanhPho;
        private DataGridViewTextBoxColumn DienThoai;
    }
}