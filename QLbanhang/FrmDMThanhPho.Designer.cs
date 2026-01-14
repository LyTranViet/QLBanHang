namespace QLbanhang
{
    partial class FrmDMThanhPho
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
            dgvDMThanhPho = new DataGridView();
            MaThanhPho = new DataGridViewTextBoxColumn();
            TenThanhPho = new DataGridViewTextBoxColumn();
            btnThemThanhPho = new Button();
            label1 = new Label();
            label2 = new Label();
            txtMaThanhPho = new TextBox();
            txtTenThanhPho = new TextBox();
            btnXoaThanhPho = new Button();
            btnLuuThanhPho = new Button();
            groupBox1 = new GroupBox();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvDMThanhPho).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDMThanhPho
            // 
            dgvDMThanhPho.AllowUserToAddRows = false;
            dgvDMThanhPho.AllowUserToDeleteRows = false;
            dgvDMThanhPho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDMThanhPho.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(144, 238, 144);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDMThanhPho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDMThanhPho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDMThanhPho.Columns.AddRange(new DataGridViewColumn[] { MaThanhPho, TenThanhPho });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 147, 79);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDMThanhPho.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDMThanhPho.EnableHeadersVisualStyles = false;
            dgvDMThanhPho.GridColor = Color.Gray;
            dgvDMThanhPho.Location = new Point(36, 161);
            dgvDMThanhPho.Name = "dgvDMThanhPho";
            dgvDMThanhPho.RowHeadersWidth = 51;
            dgvDMThanhPho.Size = new Size(570, 177);
            dgvDMThanhPho.TabIndex = 1;
            toolTip1.SetToolTip(dgvDMThanhPho, "Danh sách thành phố");
            dgvDMThanhPho.CellContentClick += dataGridView2_CellContentClick;
            // 
            // MaThanhPho
            // 
            MaThanhPho.DataPropertyName = "MaThanhPho";
            MaThanhPho.HeaderText = "📋 Mã thành phố";
            MaThanhPho.MinimumWidth = 6;
            MaThanhPho.Name = "MaThanhPho";
            // 
            // TenThanhPho
            // 
            TenThanhPho.DataPropertyName = "TenThanhPho";
            TenThanhPho.HeaderText = "🏙️ Tên thành phố";
            TenThanhPho.MinimumWidth = 6;
            TenThanhPho.Name = "TenThanhPho";
            // 
            // btnThemThanhPho
            // 
            btnThemThanhPho.BackColor = Color.FromArgb(144, 238, 144);
            btnThemThanhPho.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnThemThanhPho.FlatStyle = FlatStyle.Flat;
            btnThemThanhPho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThemThanhPho.ForeColor = Color.Black;
            btnThemThanhPho.Location = new Point(59, 344);
            btnThemThanhPho.Name = "btnThemThanhPho";
            btnThemThanhPho.Size = new Size(138, 40);
            btnThemThanhPho.TabIndex = 2;
            btnThemThanhPho.Text = "➕ Thêm";
            toolTip1.SetToolTip(btnThemThanhPho, "Thêm thành phố mới");
            btnThemThanhPho.UseVisualStyleBackColor = false;
            btnThemThanhPho.Click += btnThemThanhPho_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(53, 30);
            label1.Name = "label1";
            label1.Size = new Size(179, 28);
            label1.TabIndex = 3;
            label1.Text = "📋 Mã thành phố";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(101, 67, 33);
            label2.Location = new Point(53, 69);
            label2.Name = "label2";
            label2.Size = new Size(182, 28);
            label2.TabIndex = 3;
            label2.Text = "🏢 Tên thành phố";
            // 
            // txtMaThanhPho
            // 
            txtMaThanhPho.BackColor = Color.FromArgb(255, 248, 225);
            txtMaThanhPho.BorderStyle = BorderStyle.FixedSingle;
            txtMaThanhPho.Font = new Font("Segoe UI", 12F);
            txtMaThanhPho.ForeColor = Color.FromArgb(101, 67, 33);
            txtMaThanhPho.Location = new Point(244, 23);
            txtMaThanhPho.Name = "txtMaThanhPho";
            txtMaThanhPho.Size = new Size(299, 34);
            txtMaThanhPho.TabIndex = 4;
            toolTip1.SetToolTip(txtMaThanhPho, "Mã thành phố");
            // 
            // txtTenThanhPho
            // 
            txtTenThanhPho.BackColor = Color.FromArgb(255, 248, 225);
            txtTenThanhPho.BorderStyle = BorderStyle.FixedSingle;
            txtTenThanhPho.Font = new Font("Segoe UI", 12F);
            txtTenThanhPho.ForeColor = Color.FromArgb(101, 67, 33);
            txtTenThanhPho.Location = new Point(244, 62);
            txtTenThanhPho.Name = "txtTenThanhPho";
            txtTenThanhPho.Size = new Size(299, 34);
            txtTenThanhPho.TabIndex = 4;
            toolTip1.SetToolTip(txtTenThanhPho, "Tên thành phố");
            txtTenThanhPho.TextChanged += txtTenThanhPho_TextChanged;
            // 
            // btnXoaThanhPho
            // 
            btnXoaThanhPho.BackColor = Color.FromArgb(255, 99, 71);
            btnXoaThanhPho.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnXoaThanhPho.FlatStyle = FlatStyle.Flat;
            btnXoaThanhPho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoaThanhPho.ForeColor = Color.White;
            btnXoaThanhPho.Location = new Point(261, 344);
            btnXoaThanhPho.Name = "btnXoaThanhPho";
            btnXoaThanhPho.Size = new Size(138, 40);
            btnXoaThanhPho.TabIndex = 2;
            btnXoaThanhPho.Text = "❌ Xóa";
            toolTip1.SetToolTip(btnXoaThanhPho, "Xóa thành phố đã chọn");
            btnXoaThanhPho.UseVisualStyleBackColor = false;
            btnXoaThanhPho.Click += btnXoaThanhPho_Click;
            // 
            // btnLuuThanhPho
            // 
            btnLuuThanhPho.BackColor = Color.FromArgb(255, 147, 79);
            btnLuuThanhPho.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnLuuThanhPho.FlatStyle = FlatStyle.Flat;
            btnLuuThanhPho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLuuThanhPho.ForeColor = Color.White;
            btnLuuThanhPho.Location = new Point(443, 344);
            btnLuuThanhPho.Name = "btnLuuThanhPho";
            btnLuuThanhPho.Size = new Size(138, 40);
            btnLuuThanhPho.TabIndex = 2;
            btnLuuThanhPho.Text = "💾 Lưu";
            toolTip1.SetToolTip(btnLuuThanhPho, "Lưu thông tin thành phố");
            btnLuuThanhPho.UseVisualStyleBackColor = false;
            btnLuuThanhPho.Click += btnLuuThanhPho_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtTenThanhPho);
            groupBox1.Controls.Add(txtMaThanhPho);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(101, 67, 33);
            groupBox1.Location = new Point(38, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(573, 109);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "🏢 Thông tin Thành phố";
            // 
            // FrmDMThanhPho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 402);
            Controls.Add(groupBox1);
            Controls.Add(btnLuuThanhPho);
            Controls.Add(btnXoaThanhPho);
            Controls.Add(btnThemThanhPho);
            Controls.Add(dgvDMThanhPho);
            Name = "FrmDMThanhPho";
            Text = "🏙️ Quản lý Thành phố - Quán Cà Phê ☕";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDMThanhPho).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1;
        private DataGridView dgvDMThanhPho;
        private DataGridViewTextBoxColumn MaThanhPho;
        private DataGridViewTextBoxColumn TenThanhPho;
        private Button btnThemThanhPho;
        private Label label1;
        private Label label2;
        private TextBox txtMaThanhPho;
        private TextBox txtTenThanhPho;
        private Button btnXoaThanhPho;
        private Button btnLuuThanhPho;
        private GroupBox groupBox1;
    }
}