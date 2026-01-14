namespace QLbanhang
{
    partial class FrmTimKiemHoaDon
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
            userControl11 = new Myusercontrol.UCTimKiem();
            SuspendLayout();
            // 
            // userControl11
            // 
            userControl11.Location = new Point(2, -1);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(1045, 732);
            userControl11.TabIndex = 0;
            userControl11.Load += userControl11_Load;
            // 
            // FrmTimKiemHoaDon
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1045, 727);
            Controls.Add(userControl11);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmTimKiemHoaDon";
            Text = "📜 Tìm Kiếm Hóa Đơn - Quán Cà Phê ☕";
            Load += FrmTimKiemHoaDon_Load;
            ResumeLayout(false);
        }

        #endregion

        private Myusercontrol.UCTimKiem userControl11;
    }
}