namespace MyUCTimkiemhoadon
{
    partial class UserControl1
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
            groupBox2 = new GroupBox();
            DgvChiTietHoaDon = new DataGridView();
            hthdMaHD = new DataGridViewTextBoxColumn();
            MaSP = new DataGridViewTextBoxColumn();
            Soluong = new DataGridViewTextBoxColumn();
            Dongia = new DataGridViewTextBoxColumn();
            Thanhtien = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            DgvHoaDon = new DataGridView();
            MaHD = new DataGridViewTextBoxColumn();
            MaNV = new DataGridViewTextBoxColumn();
            MaKH = new DataGridViewComboBoxColumn();
            NgaylapHD = new DataGridViewComboBoxColumn();
            NgayNhanHang = new DataGridViewComboBoxColumn();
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
            groupBox2.Controls.Add(DgvChiTietHoaDon);
            groupBox2.Location = new Point(67, 368);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(693, 166);
            groupBox2.TabIndex = 28;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chi tiết đơn hàng";
            // 
            // DgvChiTietHoaDon
            // 
            DgvChiTietHoaDon.AllowUserToAddRows = false;
            DgvChiTietHoaDon.AllowUserToDeleteRows = false;
            DgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvChiTietHoaDon.Columns.AddRange(new DataGridViewColumn[] { hthdMaHD, MaSP, Soluong, Dongia, Thanhtien });
            DgvChiTietHoaDon.Location = new Point(6, 26);
            DgvChiTietHoaDon.Name = "DgvChiTietHoaDon";
            DgvChiTietHoaDon.ReadOnly = true;
            DgvChiTietHoaDon.RowHeadersWidth = 51;
            DgvChiTietHoaDon.Size = new Size(679, 131);
            DgvChiTietHoaDon.TabIndex = 0;
            // 
            // hthdMaHD
            // 
            hthdMaHD.HeaderText = "Mã HĐ";
            hthdMaHD.MinimumWidth = 6;
            hthdMaHD.Name = "hthdMaHD";
            hthdMaHD.ReadOnly = true;
            hthdMaHD.Width = 125;
            // 
            // MaSP
            // 
            MaSP.HeaderText = "Mã SP";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            MaSP.Width = 125;
            // 
            // Soluong
            // 
            Soluong.HeaderText = "Số lượng";
            Soluong.MinimumWidth = 6;
            Soluong.Name = "Soluong";
            Soluong.ReadOnly = true;
            Soluong.Width = 125;
            // 
            // Dongia
            // 
            Dongia.HeaderText = "Đơn giá";
            Dongia.MinimumWidth = 6;
            Dongia.Name = "Dongia";
            Dongia.ReadOnly = true;
            Dongia.Width = 125;
            // 
            // Thanhtien
            // 
            Thanhtien.HeaderText = "Thành tiền";
            Thanhtien.MinimumWidth = 6;
            Thanhtien.Name = "Thanhtien";
            Thanhtien.ReadOnly = true;
            Thanhtien.Width = 125;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(DgvHoaDon);
            groupBox1.Location = new Point(67, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(692, 207);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách đơn hàng";
            // 
            // DgvHoaDon
            // 
            DgvHoaDon.AllowUserToAddRows = false;
            DgvHoaDon.AllowUserToDeleteRows = false;
            DgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { MaHD, MaNV, MaKH, NgaylapHD, NgayNhanHang });
            DgvHoaDon.Location = new Point(6, 46);
            DgvHoaDon.Name = "DgvHoaDon";
            DgvHoaDon.ReadOnly = true;
            DgvHoaDon.RowHeadersWidth = 51;
            DgvHoaDon.Size = new Size(679, 155);
            DgvHoaDon.TabIndex = 0;
            // 
            // MaHD
            // 
            MaHD.DataPropertyName = "MaHD";
            MaHD.HeaderText = "Mã hóa đơn";
            MaHD.MinimumWidth = 6;
            MaHD.Name = "MaHD";
            MaHD.ReadOnly = true;
            MaHD.Width = 125;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Nhân viên lập HĐ";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            MaNV.Width = 125;
            // 
            // MaKH
            // 
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "Mã khách hàng";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            MaKH.Width = 125;
            // 
            // NgaylapHD
            // 
            NgaylapHD.DataPropertyName = "NgaylapHD";
            NgaylapHD.HeaderText = "Ngày lập hóa đơn";
            NgaylapHD.MinimumWidth = 6;
            NgaylapHD.Name = "NgaylapHD";
            NgaylapHD.ReadOnly = true;
            NgaylapHD.Width = 125;
            // 
            // NgayNhanHang
            // 
            NgayNhanHang.DataPropertyName = "NgayNhanHang";
            NgayNhanHang.HeaderText = "Ngày nhận hàng";
            NgayNhanHang.MinimumWidth = 6;
            NgayNhanHang.Name = "NgayNhanHang";
            NgayNhanHang.ReadOnly = true;
            NgayNhanHang.Width = 125;
            // 
            // TxtSoMH
            // 
            TxtSoMH.Location = new Point(839, 340);
            TxtSoMH.Name = "TxtSoMH";
            TxtSoMH.Size = new Size(75, 27);
            TxtSoMH.TabIndex = 24;
            // 
            // TxtSoHD
            // 
            TxtSoHD.Location = new Point(786, 108);
            TxtSoHD.Name = "TxtSoHD";
            TxtSoHD.Size = new Size(75, 27);
            TxtSoHD.TabIndex = 25;
            // 
            // TxtSoKH
            // 
            TxtSoKH.Location = new Point(786, 28);
            TxtSoKH.Name = "TxtSoKH";
            TxtSoKH.Size = new Size(75, 27);
            TxtSoKH.TabIndex = 26;
            // 
            // CboKhachHang
            // 
            CboKhachHang.FormattingEnabled = true;
            CboKhachHang.Location = new Point(412, 23);
            CboKhachHang.Name = "CboKhachHang";
            CboKhachHang.Size = new Size(151, 28);
            CboKhachHang.TabIndex = 22;
            CboKhachHang.SelectedIndexChanged += CboKhachHang_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(685, 343);
            label4.Name = "label4";
            label4.Size = new Size(136, 20);
            label4.TabIndex = 17;
            label4.Text = "Số lượng mặt hàng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(632, 111);
            label5.Name = "label5";
            label5.Size = new Size(128, 20);
            label5.TabIndex = 18;
            label5.Text = "Số lượng hóa đơn";
            // 
            // CboThanhPho
            // 
            CboThanhPho.FormattingEnabled = true;
            CboThanhPho.Location = new Point(152, 23);
            CboThanhPho.Name = "CboThanhPho";
            CboThanhPho.Size = new Size(151, 28);
            CboThanhPho.TabIndex = 23;
            CboThanhPho.SelectedIndexChanged += CboThanhPho_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(632, 31);
            label3.Name = "label3";
            label3.Size = new Size(148, 20);
            label3.TabIndex = 19;
            label3.Text = "Số lượng khách hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(320, 31);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 20;
            label2.Text = "Khách hàng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 26);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 21;
            label1.Text = "Thành phố";
            // 
            // UserControl1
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
            Name = "UserControl1";
            Size = new Size(942, 660);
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
        private DataGridViewTextBoxColumn hthdMaHD;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn Soluong;
        private DataGridViewTextBoxColumn Dongia;
        private DataGridViewTextBoxColumn Thanhtien;
        private GroupBox groupBox1;
        private DataGridView DgvHoaDon;
        private DataGridViewTextBoxColumn MaHD;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewComboBoxColumn MaKH;
        private DataGridViewComboBoxColumn NgaylapHD;
        private DataGridViewComboBoxColumn NgayNhanHang;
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
    }
}
