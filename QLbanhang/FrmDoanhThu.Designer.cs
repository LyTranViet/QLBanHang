namespace QLbanhang
{
    partial class FrmDoanhThu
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
            cboLoaiThongKe = new ComboBox();
            panelContainer = new Panel();
            lblTitle = new Label();
            toolTip1 = new ToolTip(components);
            pnlHeader = new Panel();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // cboLoaiThongKe
            // 
            cboLoaiThongKe.BackColor = Color.FromArgb(245, 245, 220);
            cboLoaiThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiThongKe.FlatStyle = FlatStyle.Flat;
            cboLoaiThongKe.Font = new Font("Segoe UI", 12F);
            cboLoaiThongKe.ForeColor = Color.FromArgb(101, 67, 33);
            cboLoaiThongKe.FormattingEnabled = true;
            cboLoaiThongKe.Location = new Point(346, 9);
            cboLoaiThongKe.Name = "cboLoaiThongKe";
            cboLoaiThongKe.Size = new Size(300, 36);
            cboLoaiThongKe.TabIndex = 2;
            toolTip1.SetToolTip(cboLoaiThongKe, "Chọn loại thống kê doanh thu");
            cboLoaiThongKe.SelectedIndexChanged += cboLoaiThongKe_SelectedIndexChanged_1;
            // 
            // panelContainer
            // 
            panelContainer.BackColor = Color.FromArgb(245, 245, 220);
            panelContainer.BorderStyle = BorderStyle.FixedSingle;
            panelContainer.Location = new Point(12, 12);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1149, 665);
            panelContainer.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(101, 67, 33);
            lblTitle.Location = new Point(10, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📊 Thống Kê Doanh Thu";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(200, 230, 201);
            pnlHeader.Controls.Add(cboLoaiThongKe);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1185, 50);
            pnlHeader.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(200, 230, 201);
            pnlContent.Controls.Add(panelContainer);
            pnlContent.Location = new Point(12, 68);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1185, 680);
            pnlContent.TabIndex = 1;
            // 
            // FrmDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(200, 230, 201);
            ClientSize = new Size(1210, 750);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmDoanhThu";
            Text = "Thống Kê Doanh Thu";
            Load += FrmDoanhThu_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboLoaiThongKe;
        private Panel panelContainer;
        private Label lblTitle;
        private ToolTip toolTip1;
        private Panel pnlHeader;
        private Panel pnlContent;
    }
}