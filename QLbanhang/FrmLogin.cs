using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QLbanhang
{
    public partial class FrmLogin : Form
    {
        private FrmMain formMain;
        public FrmLogin(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
            panelMain.Paint += PanelMain_Paint;
        }
        private void PanelMain_Paint(object sender, PaintEventArgs e)
        {
            // Gradient nhẹ hơn, tươi sáng hơn
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panelMain.ClientRectangle,
                Color.FromArgb(255, 248, 225), // Be nhạt (màu cũ của bạn)
                Color.FromArgb(255, 239, 205), // Cam rất nhạt
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, panelMain.ClientRectangle);
            }

            // Bỏ bóng nếu không cần thiết
            // Nếu bạn muốn giữ bóng, có thể thêm lại đoạn mã bóng ở đây
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }
        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            var sql = $"SELECT CONCAT(Ho, ' ', Ten) as HoTen, MaDN, MaNV, VaiTro FROM NhanVien WHERE MaDN=@TenDN AND MatKhau=@MatKhau";
            var parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("TenDN", TxtTenDN.Text);
            parameters[1] = new SqlParameter("MatKhau", TxtMatKhau.Text);

            var dtNhanVien = DataProvider.QueryData(sql, CommandType.Text, parameters);
            if (dtNhanVien.Rows.Count > 0)
            {
                MessageBox.Show("Đăng nhập thành công");
                formMain.DaDangNhap = true;
                formMain.MaNV = dtNhanVien.Rows[0]["MaNV"].ToString();
                formMain.HoTenNhanVien = dtNhanVien.Rows[0]["HoTen"].ToString();
                formMain.Quyen = (VaiTro)dtNhanVien.Rows[0]["VaiTro"];
                formMain.PhanQuyen();
                this.Close();
            }
            else
            {
                MessageBox.Show("Đăng nhập không thành công");
            }
        }



        private void btnDong_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            string imagePath = Path.Combine(Application.StartupPath, "hinh1.jpg");

            if (File.Exists(imagePath))
            {
                pictureBoxLogo.Image = Image.FromFile(imagePath);
            }
            else
            {
                MessageBox.Show("Không tìm thấy hình logo.png tại: " + imagePath);
            }
        }
    }
}
