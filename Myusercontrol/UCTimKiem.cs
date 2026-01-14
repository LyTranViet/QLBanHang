using QLbanhang;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Myusercontrol
{
    
    public partial class UCTimKiem : UserControl
    {
        public UCTimKiem()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadThanhPho();
            LoadSanPham();

            //CboThanhPho.SelectedIndex = 0; // ép chọn Thành phố đầu tiên
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(255, 245, 200), // Màu vàng nhạt
                Color.FromArgb(255, 222, 173), // Màu cam nhạt
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void LoadSanPham()
        {
            var sql = "SELECT MaSP, TenSP FROM SanPham";
            var cboMaSP = DgvChiTietHoaDon.Columns["MaSP"] as DataGridViewComboBoxColumn;

            cboMaSP.ValueMember = "MaSP";
            cboMaSP.DisplayMember = "TenSP";
            cboMaSP.DataSource = DataProvider.TruyVanLayDuLieu(sql);

        }

        private void LoadNhanVien()
        {
            var sql = "SELECT MaNV, CONCAT(Ho, ' ', Ten) as HoTen FROM NhanVien";
            var cboMaNV = DgvHoaDon.Columns["MaNV"] as DataGridViewComboBoxColumn;
            var dataSource = DataProvider.TruyVanLayDuLieu(sql);


            cboMaNV.ValueMember = "MaNV";
            cboMaNV.DisplayMember = "HoTen";
            cboMaNV.DataSource = dataSource;


        }

        private void LoadThanhPho()
        {
            var sql = "SELECT MaThanhPho, TenThanhPho FROM ThanhPho";
            var dataSource = DataProvider.TruyVanLayDuLieu(sql);

            if (dataSource != null)
            {
                CboThanhPho.ValueMember = "MaThanhPho";
                CboThanhPho.DisplayMember = "TenThanhPho";
                CboThanhPho.DataSource = dataSource;
            }
        }

        private void CboThanhPho_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void LoadHoaDon()
        {
            var sql = $"SELECT * FROM HoaDon WHERE MaKH ='{CboKhachHang.SelectedValue}'";
            var dtHoaDon = DataProvider.TruyVanLayDuLieu(sql);
            DgvHoaDon.DataSource = dtHoaDon;
            TxtSoHD.Text = dtHoaDon.Rows.Count.ToString();
        }

        private void CboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        private void LoadKhachHang()
        {
            var sql = $"SELECT MaKH, TenCty FROM KhachHang WHERE MaThanhPho = '{CboThanhPho.SelectedValue}' ORDER BY TenCty";
            var dtKhachHang = DataProvider.TruyVanLayDuLieu(sql);
            CboKhachHang.ValueMember = "MaKH";
            CboKhachHang.DisplayMember = "TenCty";
            CboKhachHang.DataSource = dtKhachHang;
            TxtSoKH.Text = dtKhachHang.Rows.Count.ToString();

            var hdCboMaKh = DgvHoaDon.Columns["MaKH"] as DataGridViewComboBoxColumn;

            if (hdCboMaKh != null)
            {
                hdCboMaKh.ValueMember = "MaKH";
                hdCboMaKh.DisplayMember = "TenCty";
                hdCboMaKh.DataSource = dtKhachHang;
            }

            if (dtKhachHang.Rows.Count > 0)
            {
                CboKhachHang.SelectedIndex = 0;
            }
        }

        private void DgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DgvHoaDon_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void DgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                var sql = $"SELECT cthd.*, sp.DonGia, SoLuong * DonGia as ThanhTien FROM ChiTietHoaDon cthd JOIN SanPham sp ON cthd.MaSP = sp.MaSP WHERE MaHD = '{DgvHoaDon.Rows[e.RowIndex].Cells[0].Value}'";
                var dtCTHD = DataProvider.TruyVanLayDuLieu(sql);
                DgvChiTietHoaDon.DataSource = dtCTHD;
                TxtSoMH.Text = dtCTHD.Rows.Count.ToString();
            }
        }
    }
}
