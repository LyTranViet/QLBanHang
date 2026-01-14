namespace QLbanhang
{
    partial class FrmDMSanPham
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
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnThem = new Button();
            DgvSanPham = new DataGridView();
            splitContainer2 = new SplitContainer();
            BtnSua = new Button();
            TxtDonGia = new TextBox();
            TxtDonViTinh = new TextBox();
            TxtMaSP = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            splitContainer1 = new SplitContainer();
            pbHinhAnh = new PictureBox();
            txtSanPham = new TextBox();
            TxtTenSP = new TextBox();
            lbhinhanh = new Label();
            toolTip1 = new ToolTip(components);
            MaSP = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            ChiTiet = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)DgvSanPham).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(169, 169, 169);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTaiLai.ForeColor = Color.White;
            BtnTaiLai.Location = new Point(870, 18);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 39);
            BtnTaiLai.TabIndex = 5;
            BtnTaiLai.Text = "🔄 Tải";
            toolTip1.SetToolTip(BtnTaiLai, "Tải lại danh sách sản phẩm");
            BtnTaiLai.UseVisualStyleBackColor = false;
            BtnTaiLai.Click += BtnTaiLai_Click;
            // 
            // BtnXoa
            // 
            BtnXoa.BackColor = Color.FromArgb(255, 99, 71);
            BtnXoa.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnXoa.FlatStyle = FlatStyle.Flat;
            BtnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnXoa.ForeColor = Color.White;
            BtnXoa.Location = new Point(434, 18);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 39);
            BtnXoa.TabIndex = 4;
            BtnXoa.Text = "❌ Xóa";
            toolTip1.SetToolTip(BtnXoa, "Xóa sản phẩm đã chọn");
            BtnXoa.UseVisualStyleBackColor = false;
            BtnXoa.Click += BtnXoa_Click;
            // 
            // BtnHuy
            // 
            BtnHuy.BackColor = Color.FromArgb(169, 169, 169);
            BtnHuy.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnHuy.FlatStyle = FlatStyle.Flat;
            BtnHuy.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnHuy.ForeColor = Color.White;
            BtnHuy.Location = new Point(334, 18);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 39);
            BtnHuy.TabIndex = 9;
            BtnHuy.Text = "↩️ Hủy";
            toolTip1.SetToolTip(BtnHuy, "Hủy thao tác hiện tại");
            BtnHuy.UseVisualStyleBackColor = false;
            BtnHuy.Click += BtnHuy_Click;
            // 
            // BtnLuu
            // 
            BtnLuu.BackColor = Color.FromArgb(255, 147, 79);
            BtnLuu.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnLuu.FlatStyle = FlatStyle.Flat;
            BtnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnLuu.ForeColor = Color.White;
            BtnLuu.Location = new Point(234, 18);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 39);
            BtnLuu.TabIndex = 8;
            BtnLuu.Text = "💾 Lưu";
            toolTip1.SetToolTip(BtnLuu, "Lưu thông tin sản phẩm");
            BtnLuu.UseVisualStyleBackColor = false;
            BtnLuu.Click += BtnLuu_Click;
            // 
            // BtnThem
            // 
            BtnThem.BackColor = Color.FromArgb(144, 238, 144);
            BtnThem.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnThem.ForeColor = Color.Black;
            BtnThem.Location = new Point(16, 18);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(112, 39);
            BtnThem.TabIndex = 6;
            BtnThem.Text = "➕ Thêm";
            toolTip1.SetToolTip(BtnThem, "Thêm sản phẩm mới");
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // DgvSanPham
            // 
            DgvSanPham.AllowUserToAddRows = false;
            DgvSanPham.AllowUserToDeleteRows = false;
            DgvSanPham.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(139, 69, 19);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSanPham.Columns.AddRange(new DataGridViewColumn[] { MaSP, TenSP, DonViTinh, DonGia, ChiTiet, HinhAnh });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvSanPham.DefaultCellStyle = dataGridViewCellStyle2;
            DgvSanPham.Dock = DockStyle.Fill;
            DgvSanPham.EnableHeadersVisualStyles = false;
            DgvSanPham.GridColor = Color.Gray;
            DgvSanPham.Location = new Point(0, 0);
            DgvSanPham.Name = "DgvSanPham";
            DgvSanPham.ReadOnly = true;
            DgvSanPham.RowHeadersWidth = 51;
            DgvSanPham.Size = new Size(1054, 273);
            DgvSanPham.TabIndex = 0;
            toolTip1.SetToolTip(DgvSanPham, "Danh sách sản phẩm");
            DgvSanPham.CellClick += DgvSanPham_CellClick;
            DgvSanPham.CellContentClick += DgvSanPham_CellContentClick;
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
            splitContainer2.Panel1.BackColor = Color.FromArgb(255, 235, 205);
            splitContainer2.Panel1.Controls.Add(DgvSanPham);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.BackColor = Color.FromArgb(255, 235, 205);
            splitContainer2.Panel2.Controls.Add(BtnTaiLai);
            splitContainer2.Panel2.Controls.Add(BtnXoa);
            splitContainer2.Panel2.Controls.Add(BtnHuy);
            splitContainer2.Panel2.Controls.Add(BtnLuu);
            splitContainer2.Panel2.Controls.Add(BtnSua);
            splitContainer2.Panel2.Controls.Add(BtnThem);
            splitContainer2.Size = new Size(1054, 346);
            splitContainer2.SplitterDistance = 273;
            splitContainer2.TabIndex = 0;
            splitContainer2.SplitterMoved += splitContainer2_SplitterMoved;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = Color.FromArgb(255, 147, 79);
            BtnSua.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnSua.ForeColor = Color.White;
            BtnSua.Location = new Point(134, 18);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 39);
            BtnSua.TabIndex = 7;
            BtnSua.Text = "✏️ Sửa";
            toolTip1.SetToolTip(BtnSua, "Sửa thông tin sản phẩm");
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // TxtDonGia
            // 
            TxtDonGia.BackColor = Color.FromArgb(255, 235, 205);
            TxtDonGia.BorderStyle = BorderStyle.FixedSingle;
            TxtDonGia.Font = new Font("Segoe UI", 12F);
            TxtDonGia.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDonGia.Location = new Point(607, 6);
            TxtDonGia.Name = "TxtDonGia";
            TxtDonGia.Size = new Size(152, 34);
            TxtDonGia.TabIndex = 8;
            toolTip1.SetToolTip(TxtDonGia, "Đơn giá sản phẩm");
            // 
            // TxtDonViTinh
            // 
            TxtDonViTinh.BackColor = Color.FromArgb(255, 235, 205);
            TxtDonViTinh.BorderStyle = BorderStyle.FixedSingle;
            TxtDonViTinh.Font = new Font("Segoe UI", 12F);
            TxtDonViTinh.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDonViTinh.Location = new Point(156, 76);
            TxtDonViTinh.Name = "TxtDonViTinh";
            TxtDonViTinh.Size = new Size(313, 34);
            TxtDonViTinh.TabIndex = 7;
            toolTip1.SetToolTip(TxtDonViTinh, "Đơn vị tính của sản phẩm");
            // 
            // TxtMaSP
            // 
            TxtMaSP.BackColor = Color.FromArgb(255, 235, 205);
            TxtMaSP.BorderStyle = BorderStyle.FixedSingle;
            TxtMaSP.Font = new Font("Segoe UI", 12F);
            TxtMaSP.ForeColor = Color.FromArgb(101, 67, 33);
            TxtMaSP.Location = new Point(156, 3);
            TxtMaSP.Name = "TxtMaSP";
            TxtMaSP.Size = new Size(313, 34);
            TxtMaSP.TabIndex = 5;
            toolTip1.SetToolTip(TxtMaSP, "Mã sản phẩm");
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(486, 52);
            label5.Name = "label5";
            label5.Size = new Size(115, 28);
            label5.TabIndex = 4;
            label5.Text = "📝 Chi tiết";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(486, 9);
            label4.Name = "label4";
            label4.Size = new Size(121, 28);
            label4.TabIndex = 3;
            label4.Text = "💵 Đơn giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(3, 79);
            label3.Name = "label3";
            label3.Size = new Size(157, 28);
            label3.TabIndex = 2;
            label3.Text = "📏 Đơn vị Tính";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(21, 42);
            label2.Name = "label2";
            label2.Size = new Size(108, 28);
            label2.TabIndex = 1;
            label2.Text = "☕ Tên SP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(21, 6);
            label1.Name = "label1";
            label1.Size = new Size(105, 28);
            label1.TabIndex = 0;
            label1.Text = "📋 Mã SP";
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
            splitContainer1.Panel1.BackColor = Color.FromArgb(255, 235, 205);
            splitContainer1.Panel1.Controls.Add(pbHinhAnh);
            splitContainer1.Panel1.Controls.Add(txtSanPham);
            splitContainer1.Panel1.Controls.Add(TxtDonGia);
            splitContainer1.Panel1.Controls.Add(TxtDonViTinh);
            splitContainer1.Panel1.Controls.Add(TxtTenSP);
            splitContainer1.Panel1.Controls.Add(TxtMaSP);
            splitContainer1.Panel1.Controls.Add(lbhinhanh);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1054, 463);
            splitContainer1.SplitterDistance = 113;
            splitContainer1.TabIndex = 1;
            // 
            // pbHinhAnh
            // 
            pbHinhAnh.BackColor = Color.Transparent;
            pbHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            pbHinhAnh.Location = new Point(857, 11);
            pbHinhAnh.Name = "pbHinhAnh";
            pbHinhAnh.Size = new Size(177, 80);
            pbHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            pbHinhAnh.TabIndex = 9;
            pbHinhAnh.TabStop = false;
            toolTip1.SetToolTip(pbHinhAnh, "Hình ảnh sản phẩm");
            pbHinhAnh.Click += pbHinhAnh_Click;
            // 
            // txtSanPham
            // 
            txtSanPham.BackColor = Color.FromArgb(255, 235, 205);
            txtSanPham.BorderStyle = BorderStyle.FixedSingle;
            txtSanPham.Font = new Font("Segoe UI", 12F);
            txtSanPham.ForeColor = Color.FromArgb(101, 67, 33);
            txtSanPham.Location = new Point(607, 52);
            txtSanPham.Name = "txtSanPham";
            txtSanPham.Size = new Size(152, 34);
            txtSanPham.TabIndex = 8;
            toolTip1.SetToolTip(txtSanPham, "Chi tiết sản phẩm");
            // 
            // TxtTenSP
            // 
            TxtTenSP.BackColor = Color.FromArgb(255, 235, 205);
            TxtTenSP.BorderStyle = BorderStyle.FixedSingle;
            TxtTenSP.Font = new Font("Segoe UI", 12F);
            TxtTenSP.ForeColor = Color.FromArgb(101, 67, 33);
            TxtTenSP.Location = new Point(156, 39);
            TxtTenSP.Name = "TxtTenSP";
            TxtTenSP.Size = new Size(313, 34);
            TxtTenSP.TabIndex = 6;
            toolTip1.SetToolTip(TxtTenSP, "Tên sản phẩm");
            // 
            // lbhinhanh
            // 
            lbhinhanh.AutoSize = true;
            lbhinhanh.BackColor = Color.Transparent;
            lbhinhanh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbhinhanh.ForeColor = Color.FromArgb(101, 67, 33);
            lbhinhanh.Location = new Point(765, 14);
            lbhinhanh.Name = "lbhinhanh";
            lbhinhanh.Size = new Size(91, 28);
            lbhinhanh.TabIndex = 4;
            lbhinhanh.Text = "🌰 Hình";
            // 
            // MaSP
            // 
            MaSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "📋 Mã SP";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            // 
            // TenSP
            // 
            TenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "☕ Tên SP";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // DonViTinh
            // 
            DonViTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonViTinh.DataPropertyName = "DonViTinh";
            DonViTinh.HeaderText = "📏 Đơn vị tính";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            DonViTinh.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "💵 Đơn giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // ChiTiet
            // 
            ChiTiet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ChiTiet.DataPropertyName = "ChiTiet";
            ChiTiet.HeaderText = "📝 Chi Tiết";
            ChiTiet.MinimumWidth = 6;
            ChiTiet.Name = "ChiTiet";
            ChiTiet.ReadOnly = true;
            // 
            // HinhAnh
            // 
            HinhAnh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "🌰 Hình Ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            // 
            // FrmDMSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 235, 205);
            ClientSize = new Size(1054, 463);
            Controls.Add(splitContainer1);
            Name = "FrmDMSanPham";
            Text = "Quản lý sản phẩm - Quán Cà Phê";
            Load += FrmDMSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)DgvSanPham).EndInit();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbHinhAnh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnThem;
        private DataGridView DgvSanPham;
        private SplitContainer splitContainer2;
        private Button BtnSua;
        private TextBox TxtDonGia;
        private TextBox TxtDonViTinh;
        private TextBox TxtMaSP;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private SplitContainer splitContainer1;
        private PictureBox pbHinhAnh;
        private TextBox txtSanPham;
        private TextBox TxtTenSP;
        private Label lbhinhanh;
        private ToolTip toolTip1;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ChiTiet;
        private DataGridViewImageColumn HinhAnh;
    }
}