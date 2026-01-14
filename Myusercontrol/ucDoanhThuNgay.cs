using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLbanhang;
using System.Data.SqlClient;
using ClosedXML.Excel;

namespace Myusercontrol
{
    public partial class ucDoanhThuNgay : UserControl
    {
        public ucDoanhThuNgay()
        {
            InitializeComponent();
        }

        private void ucDoanhThuNgay_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.Date;
            dtpDenNgay.Value = DateTime.Now.Date;
            LoadSanPham();
        }
        private void LoadDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string tenSP)
        {
            string query = @"
        SELECT 
            HD.MaHD,
            HD.NgayLapHD,
            SP.TenSP,
            CT.SoLuong,
            SP.DonGia,
            (CT.SoLuong * SP.DonGia) AS ThanhTien
        FROM HoaDon HD
        JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD
        JOIN SanPham SP ON CT.MaSP = SP.MaSP
        WHERE 
            HD.NgayLapHD BETWEEN @TuNgay AND @DenNgay
            AND (@TenSP = N'Tất cả' OR SP.TenSP = @TenSP)
        ORDER BY HD.NgayLapHD DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
        new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
        new SqlParameter("@TenSP", SqlDbType.NVarChar, 100) { Value = tenSP }
            };

            DataTable dt = DataProvider.QueryData(query, CommandType.Text, parameters);
            dgvDoanhThuNgay.DataSource = dt;
            TinhTongTien(dt);
        }
        private void LoadSanPham()
        {
            string query = "SELECT TenSP FROM SanPham";
            DataTable dt = DataProvider.TruyVanLayDuLieu(query);

            cboTenSP.Items.Clear();
            cboTenSP.Items.Add("Tất cả");

            foreach (DataRow row in dt.Rows)
            {
                cboTenSP.Items.Add(row["TenSP"].ToString());
            }

            cboTenSP.SelectedIndex = 0;
        }



        private void TinhTongTien(DataTable dt)
        {
            double tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["ThanhTien"] != DBNull.Value)
                {
                    tongTien += Convert.ToDouble(row["ThanhTien"]);
                }
            }
            txtTongTien.Text = tongTien.ToString("N0") + " $";
        }
        private void cboMaSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTongTien_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            string tenSP = cboTenSP.Text;

            LoadDoanhThuTheoNgay(tuNgay, denNgay, tenSP);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.Date;
            dtpDenNgay.Value = DateTime.Now.Date;
            cboTenSP.SelectedIndex = 0; // Giả sử "Tất cả" là item đầu tiên
            dgvDoanhThuNgay.DataSource = null;
            txtTongTien.Clear();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string path = "D:\\project-QLUD\\QLbanhang\\File\\HoaDon.xlsx";
            ExcelExporter.ExportToExcel(dgvDoanhThuNgay, path);
            MessageBox.Show("Đã xuất hóa đơn ra Excel: " + path);
        }
        public static class ExcelExporter
        {
            public static void ExportToExcel(DataGridView dgv, string filePath)
            {
                var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Hóa đơn");

                // Header
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                }

                // Data
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        if (dgv.Rows[i].Cells[j].Value != null)
                            ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value.ToString();
                    }
                }

                wb.SaveAs(filePath);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Form parentForm = this.FindForm();

            // Đóng Form cha
            if (parentForm != null)
            {
                parentForm.Close();
            }
        }
    }
}
