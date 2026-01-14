namespace PaymentApp
{
    partial class Customer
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
            lblCustomer = new Label();
            btnSelectPayment = new Button();
            btnSave = new Button();
            btnExit = new Button();
            cboCustomer = new ComboBox();
            lblPayment = new Label();
            txtPayment = new TextBox();
            label1 = new Label();
            cboHoaDon = new ComboBox();
            toolTip1 = new ToolTip(components);
            pnlInput = new Panel();
            pnlButtons = new Panel();
            pnlInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCustomer.ForeColor = Color.FromArgb(101, 67, 33);
            lblCustomer.Location = new Point(17, 10);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(157, 28);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "👤 Khách hàng";
            // 
            // btnSelectPayment
            // 
            btnSelectPayment.BackColor = Color.FromArgb(255, 147, 79);
            btnSelectPayment.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnSelectPayment.FlatAppearance.BorderSize = 2;
            btnSelectPayment.FlatStyle = FlatStyle.Flat;
            btnSelectPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSelectPayment.ForeColor = Color.White;
            btnSelectPayment.Location = new Point(20, 121);
            btnSelectPayment.Margin = new Padding(3, 4, 3, 4);
            btnSelectPayment.Name = "btnSelectPayment";
            btnSelectPayment.Padding = new Padding(5);
            btnSelectPayment.Size = new Size(236, 56);
            btnSelectPayment.TabIndex = 3;
            btnSelectPayment.Text = "💳 Chọn thanh toán";
            toolTip1.SetToolTip(btnSelectPayment, "Chọn phương thức thanh toán");
            btnSelectPayment.UseVisualStyleBackColor = false;
            btnSelectPayment.Click += btnSelectPayment_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 147, 79);
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnSave.FlatAppearance.BorderSize = 2;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(102, 5);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(5);
            btnSave.Size = new Size(113, 49);
            btnSave.TabIndex = 4;
            btnSave.Text = "💾 Lưu";
            toolTip1.SetToolTip(btnSave, "Lưu thông tin thanh toán");
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(169, 169, 169);
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(101, 67, 33);
            btnExit.FlatAppearance.BorderSize = 2;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(212, 5);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Padding = new Padding(5);
            btnExit.Size = new Size(132, 49);
            btnExit.TabIndex = 5;
            btnExit.Text = "❌ Thoát";
            toolTip1.SetToolTip(btnExit, "Thoát khỏi form");
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // cboCustomer
            // 
            cboCustomer.BackColor = Color.FromArgb(255, 245, 220);
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.FlatStyle = FlatStyle.Flat;
            cboCustomer.Font = new Font("Segoe UI", 12F);
            cboCustomer.ForeColor = Color.FromArgb(101, 67, 33);
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(171, 7);
            cboCustomer.Margin = new Padding(3, 4, 3, 4);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(266, 36);
            cboCustomer.TabIndex = 6;
            toolTip1.SetToolTip(cboCustomer, "Chọn khách hàng");
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPayment.ForeColor = Color.FromArgb(101, 67, 33);
            lblPayment.Location = new Point(20, 196);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(154, 28);
            lblPayment.TabIndex = 0;
            lblPayment.Text = "💳 Thanh toán";
            // 
            // txtPayment
            // 
            txtPayment.BackColor = Color.FromArgb(255, 245, 220);
            txtPayment.BorderStyle = BorderStyle.FixedSingle;
            txtPayment.Font = new Font("Segoe UI", 12F);
            txtPayment.ForeColor = Color.FromArgb(101, 67, 33);
            txtPayment.Location = new Point(20, 227);
            txtPayment.Margin = new Padding(3, 4, 3, 4);
            txtPayment.Multiline = true;
            txtPayment.Name = "txtPayment";
            txtPayment.Size = new Size(417, 200);
            txtPayment.TabIndex = 7;
            toolTip1.SetToolTip(txtPayment, "Thông tin thanh toán");
            txtPayment.TextChanged += txtPayment_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(101, 67, 33);
            label1.Location = new Point(17, 65);
            label1.Name = "label1";
            label1.Size = new Size(128, 28);
            label1.TabIndex = 0;
            label1.Text = "📜 Hóa đơn";
            // 
            // cboHoaDon
            // 
            cboHoaDon.BackColor = Color.FromArgb(255, 245, 220);
            cboHoaDon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoaDon.FlatStyle = FlatStyle.Flat;
            cboHoaDon.Font = new Font("Segoe UI", 12F);
            cboHoaDon.ForeColor = Color.FromArgb(101, 67, 33);
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(171, 57);
            cboHoaDon.Margin = new Padding(3, 4, 3, 4);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(266, 36);
            cboHoaDon.TabIndex = 8;
            toolTip1.SetToolTip(cboHoaDon, "Chọn hóa đơn");
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.FromArgb(255, 235, 205);
            pnlInput.Controls.Add(cboHoaDon);
            pnlInput.Controls.Add(label1);
            pnlInput.Controls.Add(txtPayment);
            pnlInput.Controls.Add(lblPayment);
            pnlInput.Controls.Add(cboCustomer);
            pnlInput.Controls.Add(btnSelectPayment);
            pnlInput.Controls.Add(lblCustomer);
            pnlInput.Location = new Point(12, 12);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(453, 450);
            pnlInput.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.FromArgb(255, 235, 205);
            pnlButtons.Controls.Add(btnExit);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Location = new Point(12, 468);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(453, 58);
            pnlButtons.TabIndex = 1;
            // 
            // Customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 235, 205);
            ClientSize = new Size(477, 530);
            Controls.Add(pnlButtons);
            Controls.Add(pnlInput);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Customer";
            Text = "Thanh Toán Khách Hàng";
            FormClosing += Customer_FormClosing;
            Load += Customer_Load;
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblCustomer;
        private Button btnSelectPayment;
        private Button btnSave;
        private Button btnExit;
        private ComboBox cboCustomer;
        private Label lblPayment;
        private TextBox txtPayment;
        private Label label1;
        private ComboBox cboHoaDon;
        private ToolTip toolTip1;
        private Panel pnlInput;
        private Panel pnlButtons;
    }
}