using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;


namespace QLbanhang
{
    public partial class FrmNhap : Form
    {
        public FrmNhap()
        {
            InitializeComponent();
        }

        private void FrmNhap_Load(object sender, EventArgs e)
        {
            txtMaXuatKho.Enabled = false;
            cboMaNguyenLieu.Enabled = false;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(245, 245, 220), // Màu be nhạt
                Color.FromArgb(255, 222, 173), // Màu cam nhạt
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
