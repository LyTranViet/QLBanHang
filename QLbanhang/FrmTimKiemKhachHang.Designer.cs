namespace QLbanhang
{
    partial class FrmTimKiemKhachHang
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
            cboThanhPho = new ComboBox();
            label2 = new Label();
            txtSoLuongKhachHang = new TextBox();
            dgvKhachHang = new DataGridView();
            MaKH = new DataGridViewTextBoxColumn();
            TenCty = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(36, 39);
            label1.Name = "label1";
            label1.Size = new Size(147, 28);
            label1.TabIndex = 0;
            label1.Text = "🏙️ Thành Phố";
            // 
            // cboThanhPho
            // 
            cboThanhPho.BackColor = Color.FromArgb(255, 218, 185);
            cboThanhPho.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThanhPho.FlatStyle = FlatStyle.Flat;
            cboThanhPho.Font = new Font("Segoe UI", 12F);
            cboThanhPho.ForeColor = Color.FromArgb(101, 67, 33);
            cboThanhPho.FormattingEnabled = true;
            cboThanhPho.Location = new Point(179, 39);
            cboThanhPho.Name = "cboThanhPho";
            cboThanhPho.Size = new Size(151, 36);
            cboThanhPho.TabIndex = 1;
            cboThanhPho.SelectedIndexChanged += cboThanhPho_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(382, 41);
            label2.Name = "label2";
            label2.Size = new Size(243, 28);
            label2.TabIndex = 2;
            label2.Text = "👥 Tổng Số Khách Hàng";
            // 
            // txtSoLuongKhachHang
            // 
            txtSoLuongKhachHang.BackColor = Color.FromArgb(255, 218, 185);
            txtSoLuongKhachHang.BorderStyle = BorderStyle.FixedSingle;
            txtSoLuongKhachHang.Font = new Font("Segoe UI", 12F);
            txtSoLuongKhachHang.ForeColor = Color.FromArgb(101, 67, 33);
            txtSoLuongKhachHang.Location = new Point(631, 39);
            txtSoLuongKhachHang.Name = "txtSoLuongKhachHang";
            txtSoLuongKhachHang.ReadOnly = true;
            txtSoLuongKhachHang.Size = new Size(125, 34);
            txtSoLuongKhachHang.TabIndex = 3;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(101, 67, 33);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { MaKH, TenCty, DiaChi, DienThoai });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle4;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.GridColor = Color.Gray;
            dgvKhachHang.Location = new Point(12, 120);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.Size = new Size(776, 318);
            dgvKhachHang.TabIndex = 4;
            // 
            // MaKH
            // 
            MaKH.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "Mã KH";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            // 
            // TenCty
            // 
            TenCty.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenCty.DataPropertyName = "TenCty";
            TenCty.HeaderText = "Khách Hàng";
            TenCty.MinimumWidth = 6;
            TenCty.Name = "TenCty";
            TenCty.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa Chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Điện Thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // FrmTimKiemKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 220);
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKhachHang);
            Controls.Add(txtSoLuongKhachHang);
            Controls.Add(label2);
            Controls.Add(cboThanhPho);
            Controls.Add(label1);
            Name = "FrmTimKiemKhachHang";
            Text = "☕ Tìm Kiếm Khách Hàng";
            Load += FrmTimKiemKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboThanhPho;
        private Label label2;
        private TextBox txtSoLuongKhachHang;
        private DataGridView dgvKhachHang;
        private DataGridViewTextBoxColumn MaKH;
        private DataGridViewTextBoxColumn TenCty;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn DienThoai;
    }
}