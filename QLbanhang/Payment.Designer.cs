namespace PaymentApp
{
    partial class Payment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            radCreditCard = new RadioButton();
            radBillCustomer = new RadioButton();
            lblCreditCardType = new Label();
            lstCardType = new ListBox();
            lblCardNumber = new Label();
            txtCardNumber = new TextBox();
            lblExpirationDate = new Label();
            cboExpirationMonth = new ComboBox();
            cboExpirationYear = new ComboBox();
            chkDefaultBilling = new CheckBox();
            btnOK = new Button();
            btnCancel = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // radCreditCard
            // 
            radCreditCard.AutoSize = true;
            radCreditCard.Checked = true;
            radCreditCard.Font = new Font("Segoe UI", 10F);
            radCreditCard.ForeColor = Color.FromArgb(52, 73, 94);
            radCreditCard.Location = new Point(20, 30);
            radCreditCard.Name = "radCreditCard";
            radCreditCard.Size = new Size(146, 27);
            radCreditCard.TabIndex = 0;
            radCreditCard.TabStop = true;
            radCreditCard.Text = "💳 Credit Card";
            radCreditCard.CheckedChanged += Billing_CheckedChanged;
            // 
            // radBillCustomer
            // 
            radBillCustomer.AutoSize = true;
            radBillCustomer.Font = new Font("Segoe UI", 10F);
            radBillCustomer.ForeColor = Color.FromArgb(52, 73, 94);
            radBillCustomer.Location = new Point(180, 30);
            radBillCustomer.Name = "radBillCustomer";
            radBillCustomer.Size = new Size(160, 27);
            radBillCustomer.TabIndex = 1;
            radBillCustomer.Text = "\U0001f9fe Bill Customer";
            radBillCustomer.CheckedChanged += Billing_CheckedChanged;
            // 
            // lblCreditCardType
            // 
            lblCreditCardType.AutoSize = true;
            lblCreditCardType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCreditCardType.ForeColor = Color.FromArgb(52, 73, 94);
            lblCreditCardType.Location = new Point(30, 130);
            lblCreditCardType.Name = "lblCreditCardType";
            lblCreditCardType.Size = new Size(180, 23);
            lblCreditCardType.TabIndex = 1;
            lblCreditCardType.Text = "📋 Credit Card Type:";
            // 
            // lstCardType
            // 
            lstCardType.BackColor = Color.FromArgb(240, 240, 240);
            lstCardType.BorderStyle = BorderStyle.FixedSingle;
            lstCardType.Font = new Font("Segoe UI", 12F);
            lstCardType.ForeColor = Color.Black;
            lstCardType.ItemHeight = 28;
            lstCardType.Items.AddRange(new object[] { "VISA", "MasterCard", "American Express" });
            lstCardType.Location = new Point(216, 130);
            lstCardType.Name = "lstCardType";
            lstCardType.Size = new Size(360, 30);
            lstCardType.TabIndex = 2;
            // 
            // lblCardNumber
            // 
            lblCardNumber.AutoSize = true;
            lblCardNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardNumber.ForeColor = Color.FromArgb(52, 73, 94);
            lblCardNumber.Location = new Point(32, 190);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new Size(154, 23);
            lblCardNumber.TabIndex = 3;
            lblCardNumber.Text = "💳 Card Number:";
            // 
            // txtCardNumber
            // 
            txtCardNumber.BackColor = Color.FromArgb(240, 240, 240);
            txtCardNumber.BorderStyle = BorderStyle.FixedSingle;
            txtCardNumber.Font = new Font("Segoe UI", 12F);
            txtCardNumber.ForeColor = Color.Black;
            txtCardNumber.Location = new Point(216, 183);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(360, 34);
            txtCardNumber.TabIndex = 4;
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblExpirationDate.ForeColor = Color.FromArgb(52, 73, 94);
            lblExpirationDate.Location = new Point(30, 250);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(169, 23);
            lblExpirationDate.TabIndex = 5;
            lblExpirationDate.Text = "📅 Expiration Date:";
            // 
            // cboExpirationMonth
            // 
            cboExpirationMonth.BackColor = Color.FromArgb(240, 240, 240);
            cboExpirationMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExpirationMonth.FlatStyle = FlatStyle.Flat;
            cboExpirationMonth.Font = new Font("Segoe UI", 12F);
            cboExpirationMonth.ForeColor = Color.Black;
            cboExpirationMonth.Items.AddRange(new object[] { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" });
            cboExpirationMonth.Location = new Point(200, 245);
            cboExpirationMonth.Name = "cboExpirationMonth";
            cboExpirationMonth.Size = new Size(160, 36);
            cboExpirationMonth.TabIndex = 6;
            // 
            // cboExpirationYear
            // 
            cboExpirationYear.BackColor = Color.FromArgb(240, 240, 240);
            cboExpirationYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExpirationYear.FlatStyle = FlatStyle.Flat;
            cboExpirationYear.Font = new Font("Segoe UI", 12F);
            cboExpirationYear.ForeColor = Color.Black;
            cboExpirationYear.Items.AddRange(new object[] { "2025", "2026", "2027", "2028", "2029", "2030" });
            cboExpirationYear.Location = new Point(400, 245);
            cboExpirationYear.Name = "cboExpirationYear";
            cboExpirationYear.Size = new Size(160, 36);
            cboExpirationYear.TabIndex = 7;
            // 
            // chkDefaultBilling
            // 
            chkDefaultBilling.AutoSize = true;
            chkDefaultBilling.Checked = true;
            chkDefaultBilling.CheckState = CheckState.Checked;
            chkDefaultBilling.Font = new Font("Segoe UI", 10F);
            chkDefaultBilling.ForeColor = Color.FromArgb(52, 73, 94);
            chkDefaultBilling.Location = new Point(200, 300);
            chkDefaultBilling.Name = "chkDefaultBilling";
            chkDefaultBilling.Size = new Size(251, 27);
            chkDefaultBilling.TabIndex = 8;
            chkDefaultBilling.Text = "Set as default billing method";
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.FromArgb(26, 115, 232);
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOK.ForeColor = Color.White;
            btnOK.Location = new Point(150, 360);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(150, 40);
            btnOK.TabIndex = 9;
            btnOK.Text = "✅ Confirm";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(310, 360);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 40);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "❌ Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(radCreditCard);
            groupBox1.Controls.Add(radBillCustomer);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(52, 73, 94);
            groupBox1.Location = new Point(20, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10);
            groupBox1.Size = new Size(560, 80);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "🔘 Billing Method";
            // 
            // Payment
            // 
            BackColor = Color.White;
            ClientSize = new Size(600, 450);
            Controls.Add(groupBox1);
            Controls.Add(lblCreditCardType);
            Controls.Add(lstCardType);
            Controls.Add(lblCardNumber);
            Controls.Add(txtCardNumber);
            Controls.Add(lblExpirationDate);
            Controls.Add(cboExpirationMonth);
            Controls.Add(cboExpirationYear);
            Controls.Add(chkDefaultBilling);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Payment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "💰 Payment";
            Load += Payment_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.RadioButton radCreditCard;
        private System.Windows.Forms.RadioButton radBillCustomer;
        private System.Windows.Forms.Label lblCreditCardType;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.ComboBox cboExpirationMonth;
        private System.Windows.Forms.ComboBox cboExpirationYear;
        private System.Windows.Forms.CheckBox chkDefaultBilling;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.ListBox lstCardType;
    }
}
