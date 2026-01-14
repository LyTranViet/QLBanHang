namespace Myusercontrol
{
    partial class ucDoanhThuNgay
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            cboTenSP = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            txtTongTien = new TextBox();
            dgvDoanhThuNgay = new DataGridView();
            MaHD = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            MaSP = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            PhuongThucThanhToan = new DataGridViewTextBoxColumn();
            NgayLapHD = new DataGridViewTextBoxColumn();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            btnTimKiem = new Button();
            btnReset = new Button();
            label2 = new Label();
            label1 = new Label();
            btnPrint = new Button();
            toolTip1 = new ToolTip(components);
            pnlFilter = new Panel();
            pnlGrid = new Panel();
            pnlSummary = new Panel();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).BeginInit();
            pnlFilter.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // cboTenSP
            // 
            cboTenSP.BackColor = Color.FromArgb(245, 245, 220);
            cboTenSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTenSP.FlatStyle = FlatStyle.Flat;
            cboTenSP.Font = new Font("Segoe UI", 12F);
            cboTenSP.ForeColor = Color.FromArgb(101, 67, 33);
            cboTenSP.FormattingEnabled = true;
            cboTenSP.Location = new Point(633, 43);
            cboTenSP.Name = "cboTenSP";
            cboTenSP.Size = new Size(200, 36);
            cboTenSP.TabIndex = 2;
            toolTip1.SetToolTip(cboTenSP, "Chọn sản phẩm để lọc doanh thu");
            cboTenSP.SelectedIndexChanged += cboMaSP_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(522, 48);
            label4.Name = "label4";
            label4.Size = new Size(105, 28);
            label4.TabIndex = 0;
            label4.Text = "Sản phẩm";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(20, 10);
            label3.Name = "label3";
            label3.Size = new Size(137, 28);
            label3.TabIndex = 0;
            label3.Text = "💰 Tổng tiền";
            // 
            // txtTongTien
            // 
            txtTongTien.BackColor = Color.FromArgb(245, 245, 220);
            txtTongTien.BorderStyle = BorderStyle.FixedSingle;
            txtTongTien.Font = new Font("Segoe UI", 12F);
            txtTongTien.ForeColor = Color.FromArgb(101, 67, 33);
            txtTongTien.Location = new Point(154, 10);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(150, 34);
            txtTongTien.TabIndex = 1;
            toolTip1.SetToolTip(txtTongTien, "Tổng doanh thu theo ngày");
            txtTongTien.TextChanged += txtTongTien_TextChanged;
            // 
            // dgvDoanhThuNgay
            // 
            dgvDoanhThuNgay.AllowUserToAddRows = false;
            dgvDoanhThuNgay.AllowUserToDeleteRows = false;
            dgvDoanhThuNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThuNgay.BackgroundColor = Color.FromArgb(245, 245, 220);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDoanhThuNgay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDoanhThuNgay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThuNgay.Columns.AddRange(new DataGridViewColumn[] { MaHD, TenSP, MaSP, SoLuong, DonGia, PhuongThucThanhToan, NgayLapHD });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(245, 245, 220);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 245, 157);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDoanhThuNgay.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDoanhThuNgay.EnableHeadersVisualStyles = false;
            dgvDoanhThuNgay.GridColor = Color.FromArgb(101, 67, 33);
            dgvDoanhThuNgay.Location = new Point(0, 3);
            dgvDoanhThuNgay.Name = "dgvDoanhThuNgay";
            dgvDoanhThuNgay.ReadOnly = true;
            dgvDoanhThuNgay.RowHeadersWidth = 51;
            dgvDoanhThuNgay.Size = new Size(1119, 409);
            dgvDoanhThuNgay.TabIndex = 0;
            // 
            // MaHD
            // 
            MaHD.DataPropertyName = "MaHD";
            MaHD.HeaderText = "🆔 Mã HĐ";
            MaHD.MinimumWidth = 6;
            MaHD.Name = "MaHD";
            MaHD.ReadOnly = true;
            // 
            // TenSP
            // 
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "☕ Tên Sản Phẩm";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // MaSP
            // 
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "🆔 Mã Sản Phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "📦 Số Lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "💵 Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // PhuongThucThanhToan
            // 
            PhuongThucThanhToan.DataPropertyName = "PhuongThucThanhToan";
            PhuongThucThanhToan.HeaderText = "💳 Phương Thức Thanh Toán";
            PhuongThucThanhToan.MinimumWidth = 6;
            PhuongThucThanhToan.Name = "PhuongThucThanhToan";
            PhuongThucThanhToan.ReadOnly = true;
            // 
            // NgayLapHD
            // 
            NgayLapHD.DataPropertyName = "NgayLapHD";
            NgayLapHD.HeaderText = "📅 Ngày Lập Hóa Đơn";
            NgayLapHD.MinimumWidth = 6;
            NgayLapHD.Name = "NgayLapHD";
            NgayLapHD.ReadOnly = true;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.BackColor = Color.FromArgb(245, 245, 220);
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 12F);
            dtpDenNgay.ForeColor = Color.FromArgb(101, 67, 33);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(226, 88);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(250, 34);
            dtpDenNgay.TabIndex = 1;
            toolTip1.SetToolTip(dtpDenNgay, "Chọn ngày kết thúc để lọc doanh thu");
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.BackColor = Color.FromArgb(245, 245, 220);
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 12F);
            dtpTuNgay.ForeColor = Color.FromArgb(101, 67, 33);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(226, 43);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(250, 34);
            dtpTuNgay.TabIndex = 0;
            toolTip1.SetToolTip(dtpTuNgay, "Chọn ngày bắt đầu để lọc doanh thu");
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(144, 238, 144);
            btnTimKiem.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnTimKiem.FlatAppearance.BorderSize = 2;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.Black;
            btnTimKiem.Location = new Point(592, 7);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(120, 40);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "🔍 Tìm Kiếm";
            toolTip1.SetToolTip(btnTimKiem, "Tìm kiếm doanh thu theo bộ lọc");
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(255, 165, 0);
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnReset.FlatAppearance.BorderSize = 2;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnReset.ForeColor = Color.Black;
            btnReset.Location = new Point(732, 7);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 40);
            btnReset.TabIndex = 3;
            btnReset.Text = "🔄 Reset";
            toolTip1.SetToolTip(btnReset, "Đặt lại bộ lọc");
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(88, 88);
            label2.Name = "label2";
            label2.Size = new Size(136, 28);
            label2.TabIndex = 0;
            label2.Text = "📅 Đến ngày";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(88, 43);
            label1.Name = "label1";
            label1.Size = new Size(123, 28);
            label1.TabIndex = 0;
            label1.Text = "📅 Từ ngày";
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(216, 191, 216);
            btnPrint.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnPrint.FlatAppearance.BorderSize = 2;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(872, 7);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(120, 40);
            btnPrint.TabIndex = 4;
            btnPrint.Text = "🖨️ In Báo Cáo";
            toolTip1.SetToolTip(btnPrint, "In báo cáo doanh thu");
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.FromArgb(255, 215, 128);
            pnlFilter.Controls.Add(cboTenSP);
            pnlFilter.Controls.Add(label4);
            pnlFilter.Controls.Add(dtpDenNgay);
            pnlFilter.Controls.Add(dtpTuNgay);
            pnlFilter.Controls.Add(label2);
            pnlFilter.Controls.Add(label1);
            pnlFilter.Location = new Point(12, 12);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(1119, 150);
            pnlFilter.TabIndex = 0;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.FromArgb(255, 215, 128);
            pnlGrid.Controls.Add(dgvDoanhThuNgay);
            pnlGrid.Location = new Point(12, 168);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(1119, 424);
            pnlGrid.TabIndex = 1;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(255, 215, 128);
            pnlSummary.Controls.Add(btnDong);
            pnlSummary.Controls.Add(btnPrint);
            pnlSummary.Controls.Add(btnReset);
            pnlSummary.Controls.Add(btnTimKiem);
            pnlSummary.Controls.Add(txtTongTien);
            pnlSummary.Controls.Add(label3);
            pnlSummary.Location = new Point(12, 598);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(1119, 50);
            pnlSummary.TabIndex = 2;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(224, 224, 224);
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnDong.FlatAppearance.BorderSize = 2;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.Black;
            btnDong.Location = new Point(1001, 7);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 40);
            btnDong.TabIndex = 6;
            btnDong.Text = "❌ Thoát";
            toolTip1.SetToolTip(btnDong, "In báo cáo doanh thu");
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // ucDoanhThuNgay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 215, 128);
            Controls.Add(pnlSummary);
            Controls.Add(pnlGrid);
            Controls.Add(pnlFilter);
            Name = "ucDoanhThuNgay";
            Size = new Size(1143, 655);
            Load += ucDoanhThuNgay_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).EndInit();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboTenSP;
        private Label label4;
        private Label label3;
        private TextBox txtTongTien;
        private DataGridView dgvDoanhThuNgay;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Button btnTimKiem;
        private Button btnReset;
        private Label label2;
        private Label label1;
        private DataGridViewTextBoxColumn MaHD;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn PhuongThucThanhToan;
        private DataGridViewTextBoxColumn NgayLapHD;
        private Button btnPrint;
        private ToolTip toolTip1;
        private Panel pnlFilter;
        private Panel pnlGrid;
        private Panel pnlSummary;
        private Button btnDong;
    }
}