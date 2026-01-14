namespace QLbanhang
{
    partial class FrmLapHoaDon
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            cboKhachHang = new ComboBox();
            btnThemKH = new Button();
            groupBox1 = new GroupBox();
            dgvSanPhamMua = new DataGridView();
            MaSP = new DataGridViewComboBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            label3 = new Label();
            label4 = new Label();
            lblTongHD = new Label();
            btnLapHoaDon = new Button();
            BtnInHoaDon = new Button();
            lblMaHD = new Label();
            label5 = new Label();
            label6 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPhamMua).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.FromArgb(25, 25, 112);
            label1.Location = new Point(219, 25);
            label1.Name = "label1";
            label1.Size = new Size(370, 38);
            label1.TabIndex = 0;
            label1.Text = "LẬP HÓA ĐƠN BÁN HÀNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(25, 25, 112);
            label2.Location = new Point(44, 75);
            label2.Name = "label2";
            label2.Size = new Size(123, 28);
            label2.TabIndex = 1;
            label2.Text = "Khách hàng";
            // 
            // cboKhachHang
            // 
            cboKhachHang.BackColor = Color.FromArgb(240, 240, 240);
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.FlatStyle = FlatStyle.Flat;
            cboKhachHang.Font = new Font("Segoe UI", 12F);
            cboKhachHang.ForeColor = Color.FromArgb(25, 25, 112);
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(209, 75);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(370, 36);
            cboKhachHang.TabIndex = 2;
            // 
            // btnThemKH
            // 
            btnThemKH.BackColor = Color.FromArgb(135, 206, 250);
            btnThemKH.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 112);
            btnThemKH.FlatStyle = FlatStyle.Flat;
            btnThemKH.Font = new Font("Segoe UI", 12F);
            btnThemKH.ForeColor = Color.Black;
            btnThemKH.Location = new Point(600, 74);
            btnThemKH.Name = "btnThemKH";
            btnThemKH.Size = new Size(144, 37);
            btnThemKH.TabIndex = 3;
            btnThemKH.Text = "Thêm Khách Hàng";
            btnThemKH.UseVisualStyleBackColor = false;
            btnThemKH.Click += btnThemKH_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(240, 240, 240);
            groupBox1.Controls.Add(dgvSanPhamMua);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(25, 25, 112);
            groupBox1.Location = new Point(41, 168);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(706, 276);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sản phẩm mua";
            // 
            // dgvSanPhamMua
            // 
            dgvSanPhamMua.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(25, 25, 112);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSanPhamMua.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSanPhamMua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPhamMua.Columns.AddRange(new DataGridViewColumn[] { MaSP, SoLuong, DonGia, ThanhTien });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(25, 25, 112);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(135, 206, 250);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvSanPhamMua.DefaultCellStyle = dataGridViewCellStyle4;
            dgvSanPhamMua.Dock = DockStyle.Fill;
            dgvSanPhamMua.EnableHeadersVisualStyles = false;
            dgvSanPhamMua.GridColor = Color.Gray;
            dgvSanPhamMua.Location = new Point(3, 30);
            dgvSanPhamMua.Name = "dgvSanPhamMua";
            dgvSanPhamMua.RowHeadersWidth = 51;
            dgvSanPhamMua.Size = new Size(700, 243);
            dgvSanPhamMua.TabIndex = 0;
            dgvSanPhamMua.CellContentClick += dgvSanPhamMua_CellContentClick;
            dgvSanPhamMua.CellValueChanged += dgvSanPhamMua_CellValueChanged;
            // 
            // MaSP
            // 
            MaSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaSP.DataPropertyName = "MaSp";
            MaSP.HeaderText = "Sản Phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            // 
            // SoLuong
            // 
            SoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số Lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // DonGia
            // 
            DonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành Tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(25, 25, 112);
            label3.Location = new Point(41, 125);
            label3.Name = "label3";
            label3.Size = new Size(132, 28);
            label3.TabIndex = 5;
            label3.Text = "Mã Hóa Đơn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(25, 25, 112);
            label4.Location = new Point(246, 492);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 6;
            label4.Text = "Tổng Đơn";
            // 
            // lblTongHD
            // 
            lblTongHD.AutoSize = true;
            lblTongHD.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongHD.ForeColor = Color.FromArgb(255, 99, 71);
            lblTongHD.Location = new Point(369, 492);
            lblTongHD.Name = "lblTongHD";
            lblTongHD.Size = new Size(24, 28);
            lblTongHD.TabIndex = 7;
            lblTongHD.Text = "0";
            // 
            // btnLapHoaDon
            // 
            btnLapHoaDon.BackColor = Color.FromArgb(255, 165, 0);
            btnLapHoaDon.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 112);
            btnLapHoaDon.FlatStyle = FlatStyle.Flat;
            btnLapHoaDon.Font = new Font("Segoe UI", 12F);
            btnLapHoaDon.ForeColor = Color.Black;
            btnLapHoaDon.Location = new Point(41, 482);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Size = new Size(148, 38);
            btnLapHoaDon.TabIndex = 8;
            btnLapHoaDon.Text = "Tạo mới hóa đơn";
            btnLapHoaDon.UseVisualStyleBackColor = false;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // BtnInHoaDon
            // 
            BtnInHoaDon.BackColor = Color.FromArgb(144, 238, 144);
            BtnInHoaDon.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 112);
            BtnInHoaDon.FlatStyle = FlatStyle.Flat;
            BtnInHoaDon.Font = new Font("Segoe UI", 12F);
            BtnInHoaDon.ForeColor = Color.Black;
            BtnInHoaDon.Location = new Point(575, 489);
            BtnInHoaDon.Name = "BtnInHoaDon";
            BtnInHoaDon.Size = new Size(147, 38);
            BtnInHoaDon.TabIndex = 9;
            BtnInHoaDon.Text = "In Hóa Đơn";
            BtnInHoaDon.UseVisualStyleBackColor = false;
            BtnInHoaDon.Click += BtnInHoaDon_Click;
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(225, 127);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(12, 20);
            lblMaHD.TabIndex = 10;
            lblMaHD.Text = ".";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(255, 99, 71);
            label5.Location = new Point(527, 492);
            label5.Name = "label5";
            label5.Size = new Size(24, 28);
            label5.TabIndex = 12;
            label5.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(25, 25, 112);
            label6.Location = new Point(404, 492);
            label6.Name = "label6";
            label6.Size = new Size(103, 28);
            label6.TabIndex = 11;
            label6.Text = "Tổng tiền";
            // 
            // FrmLapHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(803, 539);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(lblMaHD);
            Controls.Add(BtnInHoaDon);
            Controls.Add(btnLapHoaDon);
            Controls.Add(lblTongHD);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(btnThemKH);
            Controls.Add(cboKhachHang);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmLapHoaDon";
            Text = "Lập Hóa Đơn Bán Hàng";
            Load += FrmLapHoaDon_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanPhamMua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cboKhachHang;
        private Button btnThemKH;
        private GroupBox groupBox1;
        private DataGridView dgvSanPhamMua;
        private Label label3;
        private Label label4;
        private Label lblTongHD;
        private Button btnLapHoaDon;
        private Button BtnInHoaDon;
        private DataGridViewComboBoxColumn MaSP;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
        private Label lblMaHD;
        private Label label5;
        private Label label6;
    }
}