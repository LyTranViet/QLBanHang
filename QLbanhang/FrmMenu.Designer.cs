namespace QLbanhang
{
    partial class FrmMenu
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
            dgvMenu = new DataGridView();
            HinhAnh = new DataGridViewImageColumn();
            TenSP = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            pbHinhAnh = new PictureBox();
            txtSanPham = new TextBox();
            TxtDonGia = new TextBox();
            TxtDonViTinh = new TextBox();
            TxtTenSP = new TextBox();
            TxtMaSP = new TextBox();
            lbhinhanh = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            gbSanPhamChiTiet = new GroupBox();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbHinhAnh).BeginInit();
            gbSanPhamChiTiet.SuspendLayout();
            SuspendLayout();
            // 
            // dgvMenu
            // 
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(144, 238, 144);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMenu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Columns.AddRange(new DataGridViewColumn[] { HinhAnh, TenSP, DonGia });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMenu.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMenu.EnableHeadersVisualStyles = false;
            dgvMenu.GridColor = Color.Gray;
            dgvMenu.Location = new Point(12, 12);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.RowHeadersWidth = 51;
            dgvMenu.Size = new Size(484, 319);
            dgvMenu.TabIndex = 0;
            toolTip1.SetToolTip(dgvMenu, "Danh sách sản phẩm trong menu");
            dgvMenu.CellClick += dgvMenu_CellClick;
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "🌰 Hình Ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            HinhAnh.Resizable = DataGridViewTriState.True;
            HinhAnh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // TenSP
            // 
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "☕ Tên SP";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "💵 Đơn giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // pbHinhAnh
            // 
            pbHinhAnh.BackColor = Color.Transparent;
            pbHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            pbHinhAnh.Location = new Point(418, 162);
            pbHinhAnh.Name = "pbHinhAnh";
            pbHinhAnh.Size = new Size(160, 161);
            pbHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            pbHinhAnh.TabIndex = 21;
            pbHinhAnh.TabStop = false;
            toolTip1.SetToolTip(pbHinhAnh, "Hình ảnh sản phẩm");
            // 
            // txtSanPham
            // 
            txtSanPham.BackColor = Color.FromArgb(255, 248, 225);
            txtSanPham.BorderStyle = BorderStyle.FixedSingle;
            txtSanPham.Font = new Font("Segoe UI", 12F);
            txtSanPham.ForeColor = Color.FromArgb(101, 67, 33);
            txtSanPham.Location = new Point(164, 206);
            txtSanPham.Name = "txtSanPham";
            txtSanPham.ReadOnly = true;
            txtSanPham.Size = new Size(160, 34);
            txtSanPham.TabIndex = 19;
            toolTip1.SetToolTip(txtSanPham, "Chi tiết sản phẩm");
            // 
            // TxtDonGia
            // 
            TxtDonGia.BackColor = Color.FromArgb(255, 248, 225);
            TxtDonGia.BorderStyle = BorderStyle.FixedSingle;
            TxtDonGia.Font = new Font("Segoe UI", 12F);
            TxtDonGia.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDonGia.Location = new Point(164, 162);
            TxtDonGia.Name = "TxtDonGia";
            TxtDonGia.ReadOnly = true;
            TxtDonGia.Size = new Size(160, 34);
            TxtDonGia.TabIndex = 20;
            toolTip1.SetToolTip(TxtDonGia, "Đơn giá sản phẩm");
            // 
            // TxtDonViTinh
            // 
            TxtDonViTinh.BackColor = Color.FromArgb(255, 248, 225);
            TxtDonViTinh.BorderStyle = BorderStyle.FixedSingle;
            TxtDonViTinh.Font = new Font("Segoe UI", 12F);
            TxtDonViTinh.ForeColor = Color.FromArgb(101, 67, 33);
            TxtDonViTinh.Location = new Point(159, 117);
            TxtDonViTinh.Name = "TxtDonViTinh";
            TxtDonViTinh.ReadOnly = true;
            TxtDonViTinh.Size = new Size(354, 34);
            TxtDonViTinh.TabIndex = 18;
            toolTip1.SetToolTip(TxtDonViTinh, "Đơn vị tính của sản phẩm");
            // 
            // TxtTenSP
            // 
            TxtTenSP.BackColor = Color.FromArgb(255, 248, 225);
            TxtTenSP.BorderStyle = BorderStyle.FixedSingle;
            TxtTenSP.Font = new Font("Segoe UI", 12F);
            TxtTenSP.ForeColor = Color.FromArgb(101, 67, 33);
            TxtTenSP.Location = new Point(159, 81);
            TxtTenSP.Name = "TxtTenSP";
            TxtTenSP.ReadOnly = true;
            TxtTenSP.Size = new Size(354, 34);
            TxtTenSP.TabIndex = 17;
            toolTip1.SetToolTip(TxtTenSP, "Tên sản phẩm");
            // 
            // TxtMaSP
            // 
            TxtMaSP.BackColor = Color.FromArgb(255, 248, 225);
            TxtMaSP.BorderStyle = BorderStyle.FixedSingle;
            TxtMaSP.Font = new Font("Segoe UI", 12F);
            TxtMaSP.ForeColor = Color.FromArgb(101, 67, 33);
            TxtMaSP.Location = new Point(159, 45);
            TxtMaSP.Name = "TxtMaSP";
            TxtMaSP.ReadOnly = true;
            TxtMaSP.Size = new Size(354, 34);
            TxtMaSP.TabIndex = 16;
            toolTip1.SetToolTip(TxtMaSP, "Mã sản phẩm");
            // 
            // lbhinhanh
            // 
            lbhinhanh.AutoSize = true;
            lbhinhanh.BackColor = Color.Transparent;
            lbhinhanh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbhinhanh.ForeColor = Color.FromArgb(101, 67, 33);
            lbhinhanh.Location = new Point(330, 168);
            lbhinhanh.Name = "lbhinhanh";
            lbhinhanh.Size = new Size(91, 28);
            lbhinhanh.TabIndex = 14;
            lbhinhanh.Text = "🌰 Hình";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(36, 208);
            label5.Name = "label5";
            label5.Size = new Size(115, 28);
            label5.TabIndex = 15;
            label5.Text = "📝 Chi tiết";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(36, 165);
            label4.Name = "label4";
            label4.Size = new Size(121, 28);
            label4.TabIndex = 13;
            label4.Text = "💵 Đơn giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(6, 119);
            label3.Name = "label3";
            label3.Size = new Size(157, 28);
            label3.TabIndex = 12;
            label3.Text = "📏 Đơn vị Tính";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(36, 83);
            label2.Name = "label2";
            label2.Size = new Size(108, 28);
            label2.TabIndex = 11;
            label2.Text = "☕ Tên SP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(44, 47);
            label1.Name = "label1";
            label1.Size = new Size(105, 28);
            label1.TabIndex = 10;
            label1.Text = "📋 Mã SP";
            // 
            // gbSanPhamChiTiet
            // 
            gbSanPhamChiTiet.BackColor = Color.Transparent;
            gbSanPhamChiTiet.Controls.Add(pbHinhAnh);
            gbSanPhamChiTiet.Controls.Add(txtSanPham);
            gbSanPhamChiTiet.Controls.Add(TxtDonGia);
            gbSanPhamChiTiet.Controls.Add(TxtDonViTinh);
            gbSanPhamChiTiet.Controls.Add(TxtTenSP);
            gbSanPhamChiTiet.Controls.Add(TxtMaSP);
            gbSanPhamChiTiet.Controls.Add(lbhinhanh);
            gbSanPhamChiTiet.Controls.Add(label5);
            gbSanPhamChiTiet.Controls.Add(label4);
            gbSanPhamChiTiet.Controls.Add(label3);
            gbSanPhamChiTiet.Controls.Add(label2);
            gbSanPhamChiTiet.Controls.Add(label1);
            gbSanPhamChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gbSanPhamChiTiet.ForeColor = Color.FromArgb(101, 67, 33);
            gbSanPhamChiTiet.Location = new Point(496, 2);
            gbSanPhamChiTiet.Name = "gbSanPhamChiTiet";
            gbSanPhamChiTiet.Size = new Size(616, 329);
            gbSanPhamChiTiet.TabIndex = 22;
            gbSanPhamChiTiet.TabStop = false;
            gbSanPhamChiTiet.Text = "☕ Sản phẩm chi tiết";
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1116, 450);
            Controls.Add(gbSanPhamChiTiet);
            Controls.Add(dgvMenu);
            Name = "FrmMenu";
            Text = "📋 Quản Lý Menu Sản Phẩm - Quán Cà Phê ☕";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbHinhAnh).EndInit();
            gbSanPhamChiTiet.ResumeLayout(false);
            gbSanPhamChiTiet.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1;

        private DataGridView dgvMenu;
        private DataGridViewImageColumn HinhAnh;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn DonGia;
        private PictureBox pbHinhAnh;
        private TextBox txtSanPham;
        private TextBox TxtDonGia;
        private TextBox TxtDonViTinh;
        private TextBox TxtTenSP;
        private TextBox TxtMaSP;
        private Label lbhinhanh;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox gbSanPhamChiTiet;
    }
}