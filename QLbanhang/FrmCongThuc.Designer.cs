namespace QLbanhang
{
    partial class FrmCongThuc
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
            lblSoLuong = new Label();
            label2 = new Label();
            lblDonViTinh = new Label();
            cboSanPham = new ComboBox();
            txtSoLuong = new TextBox();
            txtDonViTinh = new TextBox();
            dgvCongThuc = new DataGridView();
            MaNguyenLieu = new DataGridViewTextBoxColumn();
            MaSanPham = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            btnDong = new Button();
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            cboNguyenLieu = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvCongThuc).BeginInit();
            SuspendLayout();
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(36, 95);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(69, 20);
            lblSoLuong.TabIndex = 0;
            lblSoLuong.Text = "Số lượng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 25);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 0;
            label2.Text = "Sản phẩm";
            // 
            // lblDonViTinh
            // 
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(303, 88);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Size = new Size(81, 20);
            lblDonViTinh.TabIndex = 0;
            lblDonViTinh.Text = "Đơn vị tính";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(114, 17);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(151, 28);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(114, 92);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(151, 27);
            txtSoLuong.TabIndex = 2;
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Location = new Point(397, 88);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(151, 27);
            txtDonViTinh.TabIndex = 2;
            txtDonViTinh.TextChanged += txtDonViTinh_TextChanged;
            // 
            // dgvCongThuc
            // 
            dgvCongThuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongThuc.Columns.AddRange(new DataGridViewColumn[] { MaNguyenLieu, MaSanPham, SoLuong, DonViTinh });
            dgvCongThuc.Location = new Point(36, 141);
            dgvCongThuc.Name = "dgvCongThuc";
            dgvCongThuc.RowHeadersWidth = 51;
            dgvCongThuc.Size = new Size(860, 304);
            dgvCongThuc.TabIndex = 3;
            dgvCongThuc.CellClick += dgvCongThuc_CellClick;
            dgvCongThuc.CellContentClick += dgvCongThuc_CellContentClick;
            // 
            // MaNguyenLieu
            // 
            MaNguyenLieu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            MaNguyenLieu.HeaderText = "MaNguyenLieu";
            MaNguyenLieu.MinimumWidth = 6;
            MaNguyenLieu.Name = "MaNguyenLieu";
            // 
            // MaSanPham
            // 
            MaSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaSanPham.DataPropertyName = "MaSanPham";
            MaSanPham.HeaderText = "Mã sản phẩm ";
            MaSanPham.MinimumWidth = 6;
            MaSanPham.Name = "MaSanPham";
            // 
            // SoLuong
            // 
            SoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // DonViTinh
            // 
            DonViTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonViTinh.DataPropertyName = "DonViTinh";
            DonViTinh.HeaderText = "Đon vị tính";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(224, 224, 224);
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnDong.FlatAppearance.BorderSize = 2;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.Black;
            btnDong.Location = new Point(781, 465);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 40);
            btnDong.TabIndex = 20;
            btnDong.Text = "◀️ Thoát";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(169, 169, 169);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTaiLai.ForeColor = Color.White;
            BtnTaiLai.Location = new Point(681, 465);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 40);
            BtnTaiLai.TabIndex = 19;
            BtnTaiLai.Text = "🔄 Tải";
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
            BtnXoa.Location = new Point(454, 465);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 40);
            BtnXoa.TabIndex = 18;
            BtnXoa.Text = "❌ Xóa";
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
            BtnHuy.Location = new Point(354, 465);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 40);
            BtnHuy.TabIndex = 17;
            BtnHuy.Text = "↩️ Hủy";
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
            BtnLuu.Location = new Point(254, 465);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 40);
            BtnLuu.TabIndex = 16;
            BtnLuu.Text = "💾 Lưu";
            BtnLuu.UseVisualStyleBackColor = false;
            BtnLuu.Click += BtnLuu_Click;
            // 
            // BtnSua
            // 
            BtnSua.BackColor = Color.FromArgb(255, 147, 79);
            BtnSua.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnSua.FlatStyle = FlatStyle.Flat;
            BtnSua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnSua.ForeColor = Color.White;
            BtnSua.Location = new Point(154, 465);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 40);
            BtnSua.TabIndex = 15;
            BtnSua.Text = "✏️ Sửa";
            BtnSua.UseVisualStyleBackColor = false;
            BtnSua.Click += BtnSua_Click;
            // 
            // BtnThem
            // 
            BtnThem.BackColor = Color.FromArgb(144, 238, 144);
            BtnThem.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnThem.FlatStyle = FlatStyle.Flat;
            BtnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnThem.ForeColor = Color.Black;
            BtnThem.Location = new Point(36, 465);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(112, 40);
            BtnThem.TabIndex = 14;
            BtnThem.Text = "➕ Thêm";
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // cboNguyenLieu
            // 
            cboNguyenLieu.FormattingEnabled = true;
            cboNguyenLieu.Location = new Point(408, 12);
            cboNguyenLieu.Name = "cboNguyenLieu";
            cboNguyenLieu.Size = new Size(151, 28);
            cboNguyenLieu.TabIndex = 1;
            cboNguyenLieu.SelectedIndexChanged += cboNguyenLieu2_SelectedIndexChanged;
            // 
            // FrmCongThuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 541);
            Controls.Add(btnDong);
            Controls.Add(BtnTaiLai);
            Controls.Add(BtnXoa);
            Controls.Add(BtnHuy);
            Controls.Add(BtnLuu);
            Controls.Add(BtnSua);
            Controls.Add(BtnThem);
            Controls.Add(dgvCongThuc);
            Controls.Add(txtDonViTinh);
            Controls.Add(txtSoLuong);
            Controls.Add(cboNguyenLieu);
            Controls.Add(cboSanPham);
            Controls.Add(lblDonViTinh);
            Controls.Add(label2);
            Controls.Add(lblSoLuong);
            Name = "FrmCongThuc";
            Text = "FrmCongThuc";
            Load += FrmCongThuc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCongThuc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSoLuong;
        private Label label2;
        private Label lblNguyenLieu1;
        private Label lblDonViTinh;
        private ComboBox cboSanPham;
        private ComboBox cboNguyenLieu1;
        private TextBox txtSoLuong;
        private TextBox txtDonViTinh;
        private DataGridView dgvCongThuc;
        private Button btnDong;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private DataGridViewTextBoxColumn MaNguyenLieu;
        private DataGridViewTextBoxColumn MaSanPham;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonViTinh;
        private Label lblNguyenLieu2;
        private ComboBox cboNguyenLieu;
        private Label lblNguyenLieu3;
        private ComboBox cboNguyenLieu3;
    }
}