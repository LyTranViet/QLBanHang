namespace Myusercontrol
{
    partial class UCTimKiem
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox2 = new GroupBox();
            DgvChiTietHoaDon = new DataGridView();
            hthdMaHD = new DataGridViewTextBoxColumn();
            MaSP = new DataGridViewComboBoxColumn();
            Soluong = new DataGridViewTextBoxColumn();
            Dongia = new DataGridViewTextBoxColumn();
            Thanhtien = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            DgvHoaDon = new DataGridView();
            MaHD = new DataGridViewTextBoxColumn();
            MaNV = new DataGridViewComboBoxColumn();
            MaKH = new DataGridViewComboBoxColumn();
            NgaylapHD = new DataGridViewButtonColumn();
            NgayNhanHang = new DataGridViewButtonColumn();
            MaThanhToan = new DataGridViewTextBoxColumn();
            TxtSoMH = new TextBox();
            TxtSoHD = new TextBox();
            TxtSoKH = new TextBox();
            CboKhachHang = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            CboThanhPho = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvChiTietHoaDon).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(255, 222, 173);
            groupBox2.Controls.Add(DgvChiTietHoaDon);
            groupBox2.FlatStyle = FlatStyle.Flat;
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox2.ForeColor = Color.FromArgb(101, 67, 33);
            groupBox2.Location = new Point(72, 462);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(847, 166);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "📜 Chi Tiết Hóa Đơn";
            // 
            // DgvChiTietHoaDon
            // 
            DgvChiTietHoaDon.AllowUserToAddRows = false;
            DgvChiTietHoaDon.AllowUserToDeleteRows = false;
            DgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvChiTietHoaDon.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvChiTietHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvChiTietHoaDon.Columns.AddRange(new DataGridViewColumn[] { hthdMaHD, MaSP, Soluong, Dongia, Thanhtien });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(173, 216, 230);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvChiTietHoaDon.DefaultCellStyle = dataGridViewCellStyle2;
            DgvChiTietHoaDon.EnableHeadersVisualStyles = false;
            DgvChiTietHoaDon.GridColor = Color.Gray;
            DgvChiTietHoaDon.Location = new Point(6, 26);
            DgvChiTietHoaDon.Name = "DgvChiTietHoaDon";
            DgvChiTietHoaDon.ReadOnly = true;
            DgvChiTietHoaDon.RowHeadersWidth = 51;
            DgvChiTietHoaDon.Size = new Size(835, 134);
            DgvChiTietHoaDon.TabIndex = 0;
            // 
            // hthdMaHD
            // 
            hthdMaHD.DataPropertyName = "MaHD";
            hthdMaHD.HeaderText = "Mã HĐ";
            hthdMaHD.MinimumWidth = 6;
            hthdMaHD.Name = "hthdMaHD";
            hthdMaHD.ReadOnly = true;
            // 
            // MaSP
            // 
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "Mã SP";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            MaSP.Resizable = DataGridViewTriState.True;
            MaSP.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Soluong
            // 
            Soluong.DataPropertyName = "Soluong";
            Soluong.HeaderText = "Số lượng";
            Soluong.MinimumWidth = 6;
            Soluong.Name = "Soluong";
            Soluong.ReadOnly = true;
            // 
            // Dongia
            // 
            Dongia.DataPropertyName = "Dongia";
            Dongia.HeaderText = "Đơn giá";
            Dongia.MinimumWidth = 6;
            Dongia.Name = "Dongia";
            Dongia.ReadOnly = true;
            // 
            // Thanhtien
            // 
            Thanhtien.DataPropertyName = "Thanhtien";
            Thanhtien.HeaderText = "Thành tiền";
            Thanhtien.MinimumWidth = 6;
            Thanhtien.Name = "Thanhtien";
            Thanhtien.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 222, 173);
            groupBox1.Controls.Add(DgvHoaDon);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(101, 67, 33);
            groupBox1.Location = new Point(72, 196);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(847, 195);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "📜 Danh Sách Hóa Đơn";
            // 
            // DgvHoaDon
            // 
            DgvHoaDon.AllowUserToAddRows = false;
            DgvHoaDon.AllowUserToDeleteRows = false;
            DgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvHoaDon.BackgroundColor = Color.WhiteSmoke;
            DgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { MaHD, MaNV, MaKH, NgaylapHD, NgayNhanHang, MaThanhToan });
            DgvHoaDon.DefaultCellStyle = dataGridViewCellStyle2;
            DgvHoaDon.EnableHeadersVisualStyles = false;
            DgvHoaDon.GridColor = Color.Gray;
            DgvHoaDon.Location = new Point(6, 35);
            DgvHoaDon.Name = "DgvHoaDon";
            DgvHoaDon.ReadOnly = true;
            DgvHoaDon.RowHeadersWidth = 51;
            DgvHoaDon.Size = new Size(835, 154);
            DgvHoaDon.TabIndex = 0;
            DgvHoaDon.CellClick += DgvHoaDon_CellClick;
            DgvHoaDon.CellContentClick += DgvHoaDon_CellContentClick;
            DgvHoaDon.RowEnter += DgvHoaDon_RowEnter;
            // 
            // MaHD
            // 
            MaHD.DataPropertyName = "MaHD";
            MaHD.HeaderText = "Mã hóa đơn";
            MaHD.MinimumWidth = 6;
            MaHD.Name = "MaHD";
            MaHD.ReadOnly = true;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Nhân viên lập HĐ";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            MaNV.Resizable = DataGridViewTriState.True;
            MaNV.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // MaKH
            // 
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "Mã khách hàng";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            // 
            // NgaylapHD
            // 
            NgaylapHD.DataPropertyName = "NgaylapHD";
            NgaylapHD.HeaderText = "Ngày lập hóa đơn";
            NgaylapHD.MinimumWidth = 6;
            NgaylapHD.Name = "NgaylapHD";
            NgaylapHD.ReadOnly = true;
            NgaylapHD.Resizable = DataGridViewTriState.True;
            // 
            // NgayNhanHang
            // 
            NgayNhanHang.DataPropertyName = "NgayNhanHang";
            NgayNhanHang.HeaderText = "Ngày nhận hàng";
            NgayNhanHang.MinimumWidth = 6;
            NgayNhanHang.Name = "NgayNhanHang";
            NgayNhanHang.ReadOnly = true;
            NgayNhanHang.Resizable = DataGridViewTriState.True;
            // 
            // MaThanhToan
            // 
            MaThanhToan.DataPropertyName = "MaThanhToan";
            MaThanhToan.HeaderText = "Mã thanh toán";
            MaThanhToan.MinimumWidth = 6;
            MaThanhToan.Name = "MaThanhToan";
            MaThanhToan.ReadOnly = true;
            // 
            // TxtSoMH
            // 
            TxtSoMH.BackColor = Color.FromArgb(255, 218, 185);
            TxtSoMH.BorderStyle = BorderStyle.FixedSingle;
            TxtSoMH.Font = new Font("Segoe UI", 12F);
            TxtSoMH.ForeColor = Color.FromArgb(101, 67, 33);
            TxtSoMH.Location = new Point(823, 407);
            TxtSoMH.Name = "TxtSoMH";
            TxtSoMH.ReadOnly = true;
            TxtSoMH.Size = new Size(75, 34);
            TxtSoMH.TabIndex = 12;
            // 
            // TxtSoHD
            // 
            TxtSoHD.BackColor = Color.FromArgb(255, 218, 185);
            TxtSoHD.BorderStyle = BorderStyle.FixedSingle;
            TxtSoHD.Font = new Font("Segoe UI", 12F);
            TxtSoHD.ForeColor = Color.FromArgb(101, 67, 33);
            TxtSoHD.Location = new Point(786, 147);
            TxtSoHD.Name = "TxtSoHD";
            TxtSoHD.ReadOnly = true;
            TxtSoHD.Size = new Size(86, 34);
            TxtSoHD.TabIndex = 13;
            // 
            // TxtSoKH
            // 
            TxtSoKH.BackColor = Color.FromArgb(255, 218, 185);
            TxtSoKH.BorderStyle = BorderStyle.FixedSingle;
            TxtSoKH.Font = new Font("Segoe UI", 12F);
            TxtSoKH.ForeColor = Color.FromArgb(101, 67, 33);
            TxtSoKH.Location = new Point(786, 83);
            TxtSoKH.Name = "TxtSoKH";
            TxtSoKH.ReadOnly = true;
            TxtSoKH.Size = new Size(86, 34);
            TxtSoKH.TabIndex = 14;
            // 
            // CboKhachHang
            // 
            CboKhachHang.BackColor = Color.FromArgb(255, 218, 185);
            CboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            CboKhachHang.FlatStyle = FlatStyle.Flat;
            CboKhachHang.Font = new Font("Segoe UI", 12F);
            CboKhachHang.ForeColor = Color.FromArgb(101, 67, 33);
            CboKhachHang.FormattingEnabled = true;
            CboKhachHang.Location = new Point(225, 147);
            CboKhachHang.Name = "CboKhachHang";
            CboKhachHang.Size = new Size(151, 36);
            CboKhachHang.TabIndex = 10;
            CboKhachHang.SelectedIndexChanged += CboKhachHang_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 67, 33);
            label4.Location = new Point(590, 413);
            label4.Name = "label4";
            label4.Size = new Size(227, 28);
            label4.TabIndex = 5;
            label4.Text = "📦 Số lượng mặt hàng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(101, 67, 33);
            label5.Location = new Point(514, 153);
            label5.Name = "label5";
            label5.Size = new Size(216, 28);
            label5.TabIndex = 6;
            label5.Text = "📜 Số lượng hóa đơn";
            // 
            // CboThanhPho
            // 
            CboThanhPho.BackColor = Color.FromArgb(255, 218, 185);
            CboThanhPho.DropDownStyle = ComboBoxStyle.DropDownList;
            CboThanhPho.FlatStyle = FlatStyle.Flat;
            CboThanhPho.Font = new Font("Segoe UI", 12F);
            CboThanhPho.ForeColor = Color.FromArgb(101, 67, 33);
            CboThanhPho.FormattingEnabled = true;
            CboThanhPho.Location = new Point(225, 83);
            CboThanhPho.Name = "CboThanhPho";
            CboThanhPho.Size = new Size(151, 36);
            CboThanhPho.TabIndex = 11;
            CboThanhPho.SelectedIndexChanged += CboThanhPho_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(101, 67, 33);
            label3.Location = new Point(514, 86);
            label3.Name = "label3";
            label3.Size = new Size(246, 28);
            label3.TabIndex = 7;
            label3.Text = "👥 Số lượng khách hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(62, 147);
            label2.Name = "label2";
            label2.Size = new Size(157, 28);
            label2.TabIndex = 8;
            label2.Text = "👤 Khách hàng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(72, 85);
            label1.Name = "label1";
            label1.Size = new Size(147, 28);
            label1.TabIndex = 9;
            label1.Text = "🏙️ Thành phố";
            // 
            // UCTimKiem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(TxtSoMH);
            Controls.Add(TxtSoHD);
            Controls.Add(TxtSoKH);
            Controls.Add(CboKhachHang);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(CboThanhPho);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UCTimKiem";
            Size = new Size(985, 667);
            Load += UserControl1_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvChiTietHoaDon).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView DgvChiTietHoaDon;
        private GroupBox groupBox1;
        private DataGridView DgvHoaDon;
        private TextBox TxtSoMH;
        private TextBox TxtSoHD;
        private TextBox TxtSoKH;
        private ComboBox CboKhachHang;
        private Label label4;
        private Label label5;
        private ComboBox CboThanhPho;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridViewTextBoxColumn hthdMaHD;
        private DataGridViewComboBoxColumn MaSP;
        private DataGridViewTextBoxColumn Soluong;
        private DataGridViewTextBoxColumn Dongia;
        private DataGridViewTextBoxColumn Thanhtien;
        private DataGridViewTextBoxColumn MaHD;
        private DataGridViewComboBoxColumn MaNV;
        private DataGridViewComboBoxColumn MaKH;
        private DataGridViewButtonColumn NgaylapHD;
        private DataGridViewButtonColumn NgayNhanHang;
        private DataGridViewTextBoxColumn MaThanhToan;
    }
}
