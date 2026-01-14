namespace QLbanhang
{
    partial class FrmDMNhaCungCap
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtSoDienThoai = new TextBox();
            txtEmail = new TextBox();
            txtGhiChu = new TextBox();
            txtMaNCC = new TextBox();
            txtTenNCC = new TextBox();
            txtDiaChi = new TextBox();
            dgvNhaCungCap = new DataGridView();
            MaNCC = new DataGridViewTextBoxColumn();
            TenNCC = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).BeginInit();
            pnlInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(20, 10);
            label1.Name = "label1";
            label1.Size = new Size(121, 28);
            label1.TabIndex = 0;
            label1.Text = "📋 Mã NCC";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(20, 48);
            label2.Name = "label2";
            label2.Size = new Size(124, 28);
            label2.TabIndex = 0;
            label2.Text = "🏢 Tên NCC";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(20, 86);
            label3.Name = "label3";
            label3.Size = new Size(112, 28);
            label3.TabIndex = 0;
            label3.Text = "📍 Địa chỉ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(356, 13);
            label4.Name = "label4";
            label4.Size = new Size(172, 28);
            label4.TabIndex = 0;
            label4.Text = "📞 Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(356, 51);
            label5.Name = "label5";
            label5.Size = new Size(98, 28);
            label5.TabIndex = 0;
            label5.Text = "📧 Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(101, 67, 33);
            label6.Location = new Point(356, 89);
            label6.Name = "label6";
            label6.Size = new Size(118, 28);
            label6.TabIndex = 0;
            label6.Text = "📝 Ghi chú";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.BackColor = Color.FromArgb(255, 235, 205);
            txtSoDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtSoDienThoai.Font = new Font("Segoe UI", 12F);
            txtSoDienThoai.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoDienThoai.Location = new Point(527, 7);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(200, 34);
            txtSoDienThoai.TabIndex = 3;
            toolTip1.SetToolTip(txtSoDienThoai, "Số điện thoại nhà cung cấp");
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(255, 235, 205);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.ForeColor = Color.FromArgb(101, 67, 33);
            txtEmail.Location = new Point(527, 45);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 34);
            txtEmail.TabIndex = 4;
            toolTip1.SetToolTip(txtEmail, "Email nhà cung cấp");
            // 
            // txtGhiChu
            // 
            txtGhiChu.BackColor = Color.FromArgb(255, 235, 205);
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Font = new Font("Segoe UI", 12F);
            txtGhiChu.ForeColor = Color.FromArgb(101, 67, 33);
            txtGhiChu.Location = new Point(527, 83);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(200, 34);
            txtGhiChu.TabIndex = 5;
            toolTip1.SetToolTip(txtGhiChu, "Ghi chú về nhà cung cấp");
            // 
            // txtMaNCC
            // 
            txtMaNCC.BackColor = Color.FromArgb(255, 235, 205);
            txtMaNCC.BorderStyle = BorderStyle.FixedSingle;
            txtMaNCC.Font = new Font("Segoe UI", 12F);
            txtMaNCC.ForeColor = Color.FromArgb(101, 67, 33);
            txtMaNCC.Location = new Point(150, 10);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(200, 34);
            txtMaNCC.TabIndex = 0;
            toolTip1.SetToolTip(txtMaNCC, "Mã nhà cung cấp");
            // 
            // txtTenNCC
            // 
            txtTenNCC.BackColor = Color.FromArgb(255, 235, 205);
            txtTenNCC.BorderStyle = BorderStyle.FixedSingle;
            txtTenNCC.Font = new Font("Segoe UI", 12F);
            txtTenNCC.ForeColor = Color.FromArgb(101, 67, 33);
            txtTenNCC.Location = new Point(150, 48);
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(200, 34);
            txtTenNCC.TabIndex = 1;
            toolTip1.SetToolTip(txtTenNCC, "Tên nhà cung cấp");
            // 
            // txtDiaChi
            // 
            txtDiaChi.BackColor = Color.FromArgb(255, 235, 205);
            txtDiaChi.BorderStyle = BorderStyle.FixedSingle;
            txtDiaChi.Font = new Font("Segoe UI", 12F);
            txtDiaChi.ForeColor = Color.FromArgb(101, 67, 33);
            txtDiaChi.Location = new Point(150, 86);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(200, 34);
            txtDiaChi.TabIndex = 2;
            toolTip1.SetToolTip(txtDiaChi, "Địa chỉ nhà cung cấp");
            // 
            // dgvNhaCungCap
            // 
            dgvNhaCungCap.AllowUserToAddRows = false;
            dgvNhaCungCap.AllowUserToDeleteRows = false;
            dgvNhaCungCap.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(139, 69, 19);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvNhaCungCap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhaCungCap.Columns.AddRange(new DataGridViewColumn[] { MaNCC, TenNCC, DiaChi, SoDienThoai, Email, GhiChu });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvNhaCungCap.DefaultCellStyle = dataGridViewCellStyle4;
            dgvNhaCungCap.EnableHeadersVisualStyles = false;
            dgvNhaCungCap.GridColor = Color.Gray;
            dgvNhaCungCap.Location = new Point(12, 150);
            dgvNhaCungCap.Name = "dgvNhaCungCap";
            dgvNhaCungCap.ReadOnly = true;
            dgvNhaCungCap.RowHeadersWidth = 51;
            dgvNhaCungCap.Size = new Size(849, 250);
            dgvNhaCungCap.TabIndex = 7;
            toolTip1.SetToolTip(dgvNhaCungCap, "Danh sách nhà cung cấp");
            dgvNhaCungCap.CellClick += dgvNhaCungCap_CellClick;
            // 
            // MaNCC
            // 
            MaNCC.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaNCC.DataPropertyName = "MaNCC";
            MaNCC.HeaderText = "📋 Mã NCC";
            MaNCC.MinimumWidth = 6;
            MaNCC.Name = "MaNCC";
            MaNCC.ReadOnly = true;
            // 
            // TenNCC
            // 
            TenNCC.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenNCC.DataPropertyName = "TenNCC";
            TenNCC.HeaderText = "🏢 Tên NCC";
            TenNCC.MinimumWidth = 6;
            TenNCC.Name = "TenNCC";
            TenNCC.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "📍 Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // SoDienThoai
            // 
            SoDienThoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SoDienThoai.DataPropertyName = "SoDienThoai";
            SoDienThoai.HeaderText = "📞 Số điện thoại";
            SoDienThoai.MinimumWidth = 6;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.ReadOnly = true;
            // 
            // Email
            // 
            Email.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Email.DataPropertyName = "Email";
            Email.HeaderText = "📧 Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "📝 Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // BtnTaiLai
            // 
            BtnTaiLai.BackColor = Color.FromArgb(169, 169, 169);
            BtnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            BtnTaiLai.FlatStyle = FlatStyle.Flat;
            BtnTaiLai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTaiLai.ForeColor = Color.White;
            BtnTaiLai.Location = new Point(631, 5);
            BtnTaiLai.Name = "BtnTaiLai";
            BtnTaiLai.Size = new Size(94, 40);
            BtnTaiLai.TabIndex = 13;
            BtnTaiLai.Text = "🔄 Tải";
            toolTip1.SetToolTip(BtnTaiLai, "Tải lại danh sách nhà cung cấp");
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
            BtnXoa.Location = new Point(430, 5);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(94, 40);
            BtnXoa.TabIndex = 12;
            BtnXoa.Text = "❌ Xóa";
            toolTip1.SetToolTip(BtnXoa, "Xóa nhà cung cấp đã chọn");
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
            BtnHuy.Location = new Point(330, 5);
            BtnHuy.Name = "BtnHuy";
            BtnHuy.Size = new Size(94, 40);
            BtnHuy.TabIndex = 11;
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
            BtnLuu.Location = new Point(230, 5);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(94, 40);
            BtnLuu.TabIndex = 10;
            BtnLuu.Text = "💾 Lưu";
            toolTip1.SetToolTip(BtnLuu, "Lưu thông tin nhà cung cấp");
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
            BtnSua.Location = new Point(130, 5);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(94, 40);
            BtnSua.TabIndex = 9;
            BtnSua.Text = "✏️ Sửa";
            toolTip1.SetToolTip(BtnSua, "Sửa thông tin nhà cung cấp");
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
            BtnThem.Location = new Point(21, 5);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(111, 40);
            BtnThem.TabIndex = 8;
            BtnThem.Text = "➕ Thêm";
            toolTip1.SetToolTip(BtnThem, "Thêm nhà cung cấp mới");
            BtnThem.UseVisualStyleBackColor = false;
            BtnThem.Click += BtnThem_Click;
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.FromArgb(255, 235, 205);
            pnlInput.Controls.Add(txtDiaChi);
            pnlInput.Controls.Add(txtGhiChu);
            pnlInput.Controls.Add(txtTenNCC);
            pnlInput.Controls.Add(txtEmail);
            pnlInput.Controls.Add(txtMaNCC);
            pnlInput.Controls.Add(txtSoDienThoai);
            pnlInput.Controls.Add(label6);
            pnlInput.Controls.Add(label5);
            pnlInput.Controls.Add(label4);
            pnlInput.Controls.Add(label3);
            pnlInput.Controls.Add(label2);
            pnlInput.Controls.Add(label1);
            pnlInput.Location = new Point(12, 12);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(849, 127);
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
            pnlButtons.Location = new Point(12, 406);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(849, 50);
            pnlButtons.TabIndex = 6;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(224, 224, 224);
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnDong.FlatAppearance.BorderSize = 2;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.Black;
            btnDong.Location = new Point(731, 5);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 40);
            btnDong.TabIndex = 14;
            btnDong.Text = "❌ Thoát";
            toolTip1.SetToolTip(btnDong, "In báo cáo doanh thu");
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // FrmDMNhaCungCap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 235, 205);
            ClientSize = new Size(873, 450);
            Controls.Add(pnlButtons);
            Controls.Add(dgvNhaCungCap);
            Controls.Add(pnlInput);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmDMNhaCungCap";
            Text = "Quản lý nhà cung cấp";
            Load += FrmDMNhaCungCap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).EndInit();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtSoDienThoai;
        private TextBox txtEmail;
        private TextBox txtGhiChu;
        private TextBox txtMaNCC;
        private TextBox txtTenNCC;
        private TextBox txtDiaChi;
        private DataGridView dgvNhaCungCap;
        private Button BtnTaiLai;
        private Button BtnXoa;
        private Button BtnHuy;
        private Button BtnLuu;
        private Button BtnSua;
        private Button BtnThem;
        private DataGridViewTextBoxColumn MaNCC;
        private DataGridViewTextBoxColumn TenNCC;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn SoDienThoai;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn GhiChu;
        private ToolTip toolTip1;
        private Panel pnlInput;
        private Panel pnlButtons;
        private Button btnDong;
    }
}