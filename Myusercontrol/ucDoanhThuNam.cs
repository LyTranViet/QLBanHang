using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using ClosedXML.Excel;

namespace Myusercontrol
{
    public partial class ucDoanhThuNam : UserControl
    {
        public ucDoanhThuNam()
        {
            InitializeComponent();
        }

        private void ucDoanhThuNam_Load(object sender, EventArgs e)
        {
            dtpTuNam.Value = DateTime.Now.Date;
            dtpDenNam.Value = DateTime.Now.Date;
            LoadSanPham();
        }

        private void LoadSanPham()
        {
            string query = "SELECT TenSP FROM SanPham";
            DataTable dt = QLbanhang.DataProvider.TruyVanLayDuLieu(query);

            DataRow newRow = dt.NewRow();
            newRow["TenSP"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);

            cboTenSP.DataSource = dt;
            cboTenSP.DisplayMember = "TenSP";
            cboTenSP.ValueMember = "TenSP";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = new DateTime(dtpTuNam.Value.Year, 1, 1);
            DateTime denNgay = new DateTime(dtpDenNam.Value.Year, 12, 31);
            string tenSP = cboTenSP.Text;

            string query = @"
        SELECT 
            hd.MaHD,
            sp.TenSP,
            cthd.SoLuong * sp.DonGia AS SoLuongDonGia,
            ttt.PhuongThucThanhToan,
            hd.NgayLapHD
        FROM HoaDon hd
        JOIN ChiTietHoaDon cthd ON hd.MaHD = cthd.MaHD
        JOIN SanPham sp ON cthd.MaSP = sp.MaSP
        LEFT JOIN ThongTinThanhToan ttt ON hd.MaThanhToan = ttt.MaThanhToan
        WHERE hd.NgayLapHD BETWEEN @TuNgay AND @DenNgay
        AND (@TenSP = N'Tất cả' OR sp.TenSP = @TenSP)
    ";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@TuNgay", tuNgay),
        new SqlParameter("@DenNgay", denNgay),
        new SqlParameter("@TenSP", tenSP)
            };

            DataTable dt = QLbanhang.DataProvider.QueryData(query, CommandType.Text, parameters);
            dgvDoanhThuNam.DataSource = dt;

            // Tính tổng doanh thu
            double tongTien = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["SoLuongDonGia"] != DBNull.Value)
                    tongTien += Convert.ToDouble(row["SoLuongDonGia"]);
            }
            txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dtpTuNam.Value = DateTime.Now.Date;
            dtpDenNam.Value = DateTime.Now.Date;
            cboTenSP.SelectedIndex = 0;
            dgvDoanhThuNam.DataSource = null;
            txtTongTien.Clear();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string path = "D:\\project-QLUD\\QLbanhang\\File\\HoaDon.xlsx";
            ExcelExporter.ExportToExcel(dgvDoanhThuNam, path);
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

        private void cboTenSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
