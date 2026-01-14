using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmKhoHang : Form
    {
        private FrmMain formMain;
        public FrmKhoHang(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNguyenLieu();
        }
        private void LoadNguyenLieu()
        {
            string sql = "SELECT MaNguyenLieu, TenNguyenLieu FROM NguyenLieu";
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql);
            cboNguyenLieu.DataSource = dt;
            cboNguyenLieu.DisplayMember = "TenNguyenLieu";
            cboNguyenLieu.ValueMember = "MaNguyenLieu";
        }
        private void LoadBangNhapTheoNguyenLieu(int maNguyenLieu)
        {
            string sql = $"SELECT * FROM NhapKho WHERE MaNguyenLieu = {maNguyenLieu}";
            dgvBangNhap.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void LoadBangXuatTheoNguyenLieu(int maNguyenLieu)
        {
            string sql = $"SELECT * FROM XuatKho WHERE MaNguyenLieu = {maNguyenLieu}";
            dgvBangXuat.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void ThongKeTheoNguyenLieu(int maNguyenLieu)
        {
            // Tổng số lượng nhập
            string sqlTongNhap = $"SELECT ISNULL(SUM(SoLuongNhap), 0) FROM NhapKho WHERE MaNguyenLieu = {maNguyenLieu}";
            double tongNhap = Convert.ToDouble(DataProvider.TruyVanLayDuLieu(sqlTongNhap).Rows[0][0]);
            txtTongSLNhap.Text = tongNhap.ToString();

            // Tổng số lượng xuất
            string sqlTongXuat = $"SELECT ISNULL(SUM(SoLuongXuat), 0) FROM XuatKho WHERE MaNguyenLieu = {maNguyenLieu}";
            double tongXuat = Convert.ToDouble(DataProvider.TruyVanLayDuLieu(sqlTongXuat).Rows[0][0]);
            txtTongSLXuat.Text = tongXuat.ToString();

            // Số đơn nhập
            string sqlDonNhap = $"SELECT COUNT(*) FROM NhapKho WHERE MaNguyenLieu = {maNguyenLieu}";
            txtSoDonNhap.Text = DataProvider.TruyVanLayDuLieu(sqlDonNhap).Rows[0][0].ToString();

            // Số đơn xuất
            string sqlDonXuat = $"SELECT COUNT(*) FROM XuatKho WHERE MaNguyenLieu = {maNguyenLieu}";
            txtSoDonXuat.Text = DataProvider.TruyVanLayDuLieu(sqlDonXuat).Rows[0][0].ToString();

            // Số lượng tồn
            string sqlTon = $"SELECT ISNULL(SoLuongTon, 0) FROM NguyenLieu WHERE MaNguyenLieu = {maNguyenLieu}";
            txtSoLuongTon.Text = DataProvider.TruyVanLayDuLieu(sqlTon).Rows[0][0].ToString();
        }


        private void cboNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNguyenLieu.SelectedValue != null && int.TryParse(cboNguyenLieu.SelectedValue.ToString(), out int maNguyenLieu))
            {
                
                LoadBangNhapTheoNguyenLieu(maNguyenLieu);
                LoadBangXuatTheoNguyenLieu(maNguyenLieu);
                ThongKeTheoNguyenLieu(maNguyenLieu);
            }
        }

        private void lblTongSLNhap_Click(object sender, EventArgs e)
        {

        }

        private void txtTongSLXuat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoDonXuat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoLuongTon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoDonNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTongSLNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvBangXuat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvBangNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
