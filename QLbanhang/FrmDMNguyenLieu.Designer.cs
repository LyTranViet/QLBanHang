namespace QLbanhang
{
    partial class FrmDMNguyenLieu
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dgvKhoHang = new DataGridView();
            MaNguyenLieu = new DataGridViewTextBoxColumn();
            TenNguyenLieu = new DataGridViewTextBoxColumn();
            KHDonViTinh = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBoxMaNL = new TextBox();
            txtBoxTenNL = new TextBox();
            txtBoxDonViTinh = new TextBox();
            txtBoxSoLuongTon = new TextBox();
            txtBoxGhiChu = new TextBox();
            BtnTaiLai = new Button();
            BtnXoa = new Button();
            BtnHuy = new Button();
            BtnLuu = new Button();
            BtnSua = new Button();
            BtnThem = new Button();
            toolTip1 = new ToolTip(components);
            pnlInput = new Panel();
            pnlButtons = new Panel();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).BeginInit();
            pnlInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvKhoHang
            // 
            dgvKhoHang.AllowUserToAddRows = false;
            dgvKhoHang.AllowUserToDeleteRows = false;
            dgvKhoHang.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(139, 69, 19);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvKhoHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvKhoHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoHang.Columns.AddRange(new DataGridViewColumn[] { MaNguyenLieu, TenNguyenLieu, KHDonViTinh, SoLuongTon, GhiChu });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvKhoHang.DefaultCellStyle = dataGridViewCellStyle4;
            dgvKhoHang.EnableHeadersVisualStyles = false;
            dgvKhoHang.GridColor = Color.Gray;
            dgvKhoHang.Location = new Point(12, 150);
            dgvKhoHang.Name = "dgvKhoHang";
            dgvKhoHang.ReadOnly = true;
            dgvKhoHang.RowHeadersWidth = 51;
            dgvKhoHang.Size = new Size(1058, 250);
            dgvKhoHang.TabIndex = 6;
            toolTip1.SetToolTip(dgvKhoHang, "Danh sách nguyên liệu trong kho");
            // 
            // MaNguyenLieu
            // 
            MaNguyenLieu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaNguyenLieu.DataPropertyName = "MaNguyenLieu";
            MaNguyenLieu.HeaderText = "📋 Mã Nguyên Liệu";
            MaNguyenLieu.MinimumWidth = 6;
            MaNguyenLieu.Name = "MaNguyenLieu";
            MaNguyenLieu.ReadOnly = true;
            // 
            // TenNguyenLieu
            // 
            TenNguyenLieu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenNguyenLieu.DataPropertyName = "TenNguyenLieu";
            TenNguyenLieu.HeaderText = "☕ Tên Nguyên Liệu";
            TenNguyenLieu.MinimumWidth = 6;
            TenNguyenLieu.Name = "TenNguyenLieu";
            TenNguyenLieu.ReadOnly = true;
            // 
            // KHDonViTinh
            // 
            KHDonViTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            KHDonViTinh.DataPropertyName = "KHDonViTinh";
            KHDonViTinh.HeaderText = "📏 Đơn Vị Tính";
            KHDonViTinh.MinimumWidth = 6;
            KHDonViTinh.Name = "KHDonViTinh";
            KHDonViTinh.ReadOnly = true;
            // 
            // SoLuongTon
            // 
            SoLuongTon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SoLuongTon.DataPropertyName = "SoLuongTon";
            SoLuongTon.HeaderText = "📦 Số Lượng Tồn";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            SoLuongTon.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "📝 Ghi Chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(20, 48);
            label1.Name = "label1";
            label1.Size = new Size(196, 28);
            label1.TabIndex = 1;
            label1.Text = "☕ Tên nguyên liệu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(20, 10);
            label2.Name = "label2";
            label2.Size = new Size(193, 28);
            label2.TabIndex = 1;
            label2.Text = "📋 Mã nguyên liệu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(21, 88);
            label3.Name = "label3";
            label3.Size = new Size(118, 28);
            label3.TabIndex = 1;
            label3.Text = "📝 Ghi chú";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(365, 10);
            label4.Name = "label4";
            label4.Size = new Size(153, 28);
            label4.TabIndex = 1;
            label4.Text = "📏 Đơn vị tính";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(365, 48);
            label5.Name = "label5";
            label5.Size = new Size(169, 28);
            label5.TabIndex = 1;
            label5.Text = "📦 Số lượng tồn";
            // 
            // txtBoxMaNL
            // 
            txtBoxMaNL.BackColor = Color.FromArgb(255, 235, 205);
            txtBoxMaNL.BorderStyle = BorderStyle.FixedSingle;
            txtBoxMaNL.Font = new Font("Segoe UI", 12F);
            txtBoxMaNL.ForeColor = Color.FromArgb(101, 67, 33);
            txtBoxMaNL.Location = new Point(219, 8);
            txtBoxMaNL.Name = "txtBoxMaNL";
            txtBoxMaNL.Size = new Size(140, 34);
            txtBoxMaNL.TabIndex = 0;
            toolTip1.SetToolTip(txtBoxMaNL, "Mã nguyên liệu");
            txtBoxMaNL.TextChanged += txtBoxMaNL_TextChanged;
            // 
            // txtBoxTenNL
            // 
            txtBoxTenNL.BackColor = Color.FromArgb(255, 235, 205);
            txtBoxTenNL.BorderStyle = BorderStyle.FixedSingle;
            txtBoxTenNL.Font = new Font("Segoe UI", 12F);
            txtBoxTenNL.ForeColor = Color.FromArgb(101, 67, 33);
            txtBoxTenNL.Location = new Point(219, 46);
            txtBoxTenNL.Name = "txtBoxTenNL";
            txtBoxTenNL.Size = new Size(140, 34);
            txtBoxTenNL.TabIndex = 1;
            toolTip1.SetToolTip(txtBoxTenNL, "Tên nguyên liệu");
            // 
            // txtBoxDonViTinh
            // 
            txtBoxDonViTinh.BackColor = Color.FromArgb(255, 235, 205);
            txtBoxDonViTinh.BorderStyle = BorderStyle.FixedSingle;
            txtBoxDonViTinh.Font = new Font("Segoe UI", 12F);
            txtBoxDonViTinh.ForeColor = Color.FromArgb(101, 67, 33);
            txtBoxDonViTinh.Location = new Point(547, 8);
            txtBoxDonViTinh.Name = "txtBoxDonViTinh";
            txtBoxDonViTinh.Size = new Size(140, 34);
            txtBoxDonViTinh.TabIndex = 2;
            toolTip1.SetToolTip(txtBoxDonViTinh, "Đơn vị tính của nguyên liệu");
            // 
            // txtBoxSoLuongTon
            // 
            txtBoxSoLuongTon.BackColor = Color.FromArgb(255, 235, 205);
            txtBoxSoLuongTon.BorderStyle = BorderStyle.FixedSingle;
            txtBoxSoLuongTon.Font = new Font("Segoe UI", 12F);
            txtBoxSoLuongTon.ForeColor = Color.FromArgb(101, 67, 33);
            txtBoxSoLuongTon.Location = new Point(547, 46);
            txtBoxSoLuongTon.Name = "txtBoxSoLuongTon";
            txtBoxSoLuongTon.Size = new Size(140, 34);
            txtBoxSoLuongTon.TabIndex = 3;
            toolTip1.SetToolTip(txtBoxSoLuongTon, "Số lượng tồn trong kho");
            // 
            // txtBoxGhiChu
            // 
            txtBoxGhiChu.BackColor = Color.FromArgb(255, 235, 205);
            txtBoxGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtBoxGhiChu.Font = new Font("Segoe UI", 12F);
            txtBoxGhiChu.ForeColor = Color.FromArgb(101, 67, 33);
            txtBoxGhiChu.Location = new Point(159, 88);
            txtBoxGhiChu.Name = "txtBoxGhiChu";
            txtBoxGhiChu.Size = new Size(200, 34);
            txtBoxGhiChu.TabIndex = 4;
            toolTip1.SetToolTip(txtBoxGhiChu, "Ghi chú về nguyên liệu");
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(169, 169, 169);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTaiLai.ForeColor = Color.White;
            BtnTaiLai.Location = new Point(673, 3);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 40);
            BtnTaiLai.TabIndex = 12;
            BtnTaiLai.Text = "🔄 Tải";
            toolTip1.SetToolTip(BtnTaiLai, "Tải lại danh sách nguyên liệu");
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
            BtnXoa.Location = new Point(421, 5);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 40);
            BtnXoa.TabIndex = 11;
            BtnXoa.Text = "❌ Xóa";
            toolTip1.SetToolTip(BtnXoa, "Xóa nguyên liệu đã chọn");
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
            BtnHuy.Location = new Point(321, 5);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 40);
            BtnHuy.TabIndex = 10;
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
            BtnLuu.Location = new Point(221, 5);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 40);
            BtnLuu.TabIndex = 9;
            BtnLuu.Text = "💾 Lưu";
            toolTip1.SetToolTip(BtnLuu, "Lưu thông tin nguyên liệu");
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
            BtnSua.Location = new Point(121, 5);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 40);
            BtnSua.TabIndex = 8;
            BtnSua.Text = "✏️ Sửa";
            toolTip1.SetToolTip(BtnSua, "Sửa thông tin nguyên liệu");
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
            BtnThem.Location = new Point(3, 5);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(112, 40);
            BtnThem.TabIndex = 7;
            BtnThem.Text = "➕ Thêm";
            toolTip1.SetToolTip(BtnThem, "Thêm nguyên liệu mới");
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.FromArgb(255, 235, 205);
            pnlInput.Controls.Add(txtBoxGhiChu);
            pnlInput.Controls.Add(txtBoxSoLuongTon);
            pnlInput.Controls.Add(txtBoxDonViTinh);
            pnlInput.Controls.Add(txtBoxTenNL);
            pnlInput.Controls.Add(txtBoxMaNL);
            pnlInput.Controls.Add(label5);
            pnlInput.Controls.Add(label4);
            pnlInput.Controls.Add(label3);
            pnlInput.Controls.Add(label2);
            pnlInput.Controls.Add(label1);
            pnlInput.Location = new Point(70, 17);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(931, 127);
            pnlInput.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.FromArgb(255, 235, 205);
            pnlButtons.Controls.Add(btnDong);
            pnlButtons.Controls.Add(BtnTaiLai);
            pnlButtons.Controls.Add(BtnXoa);
            pnlButtons.Controls.Add(BtnHuy);
            pnlButtons.Controls.Add(BtnLuu);
            pnlButtons.Controls.Add(BtnSua);
            pnlButtons.Controls.Add(BtnThem);
            pnlButtons.Location = new Point(70, 406);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(901, 50);
            pnlButtons.TabIndex = 5;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(224, 224, 224);
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnDong.FlatAppearance.BorderSize = 2;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.Black;
            btnDong.Location = new Point(773, 3);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 40);
            btnDong.TabIndex = 13;
            btnDong.Text = "◀️ Thoát";
            toolTip1.SetToolTip(btnDong, "In báo cáo doanh thu");
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // FrmDMNguyenLieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 235, 205);
            ClientSize = new Size(1070, 450);
            Controls.Add(pnlButtons);
            Controls.Add(dgvKhoHang);
            Controls.Add(pnlInput);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmDMNguyenLieu";
            Text = "Quản lý nguyên liệu";
            Load += FrmDMKhoHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhoHang).EndInit();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKhoHang;
        private DataGridViewTextBoxColumn MaNguyenLieu;
        private DataGridViewTextBoxColumn TenNguyenLieu;
        private DataGridViewTextBoxColumn KHDonViTinh;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewTextBoxColumn GhiChu;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBoxMaNL;
        private TextBox txtBoxTenNL;
        private TextBox txtBoxDonViTinh;
        private TextBox txtBoxSoLuongTon;
        private TextBox txtBoxGhiChu;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private ToolTip toolTip1;
        private Panel pnlInput;
        private Panel pnlButtons;
        private Button btnDong;
    }
}