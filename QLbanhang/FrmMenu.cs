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

namespace QLbanhang
{
    public partial class FrmMenu : Form
    {
        private FrmMain formMain;
        public FrmMenu(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        public FrmMenu()
        {
            InitializeComponent();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(255, 248, 225), // Be nhạt
                Color.FromArgb(255, 239, 205), // Cam nhạt
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            TxtMaSP.Enabled = false;
            TxtTenSP.Enabled = false;
            TxtDonViTinh.Enabled = false;
            TxtDonGia.Enabled = false;
            txtSanPham.Enabled = false;
            pbHinhAnh.Enabled = false;

        }

        private void LoadNhanVien()
        {
            var sql = "SELECT * FROM SanPham";
            dgvMenu.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtMaSP.Text = dgvMenu.Rows[e.RowIndex].Cells["MaSP"].Value.ToString();
            TxtTenSP.Text = dgvMenu.Rows[e.RowIndex].Cells["TenSP"].Value.ToString();
            TxtDonViTinh.Text = dgvMenu.Rows[e.RowIndex].Cells["DonViTinh"].Value.ToString();
            TxtDonGia.Text = dgvMenu.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
            txtSanPham.Text = dgvMenu.Rows[e.RowIndex].Cells["ChiTiet"].Value.ToString();
            var imageData = dgvMenu.Rows[e.RowIndex].Cells["HinhAnh"].Value as byte[];

            if (imageData != null)
            {
                using (var ms = new MemoryStream(imageData))
                {
                    pbHinhAnh.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pbHinhAnh.Image = null;
            }
        }
    }
}
