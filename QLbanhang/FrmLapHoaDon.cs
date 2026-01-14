using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;
using Xceed.Words.NET;
using Xceed.Document.NET;

namespace QLbanhang
{
    public partial class FrmLapHoaDon : Form
    {
        FrmMain frmMain;
        bool isCreatedInvoice = false;
        public FrmLapHoaDon(FrmMain frmMain)
        {
            InitializeComponent();
            this.frmMain = frmMain;
        }

        private void FrmLapHoaDon_Load(object sender, EventArgs e)
        {
            cboKhachHang.DisplayMember = "TenCty";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.DataSource = DataProvider.TruyVanLayDuLieu("SELECT MaKH, TenCty FROM KhachHang ORDER BY TenCty");

            var CboSanPham = dgvSanPhamMua.Columns["MaSP"] as DataGridViewComboBoxColumn;
            CboSanPham.DisplayMember = "TenSP";
            CboSanPham.ValueMember = "MaSP";
            CboSanPham.DataSource = DataProvider.TruyVanLayDuLieu("SELECT * FROM SanPham");
            UpdateTongTien();
            UpdateTongHD();
        }

        private void dgvSanPhamMua_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                AutoFillOrderItem(e.RowIndex);
                UpdateTongTien();
                UpdateTongHD();
            }
        }

        private void AutoFillOrderItem(int rowIndex)
        {
            var masp = dgvSanPhamMua.Rows[rowIndex].Cells[0].Value;
            if (masp != null)
            {
                var sanPham = DataProvider.TruyVanLayDuLieu($"SELECT * FROM SanPham WHERE MaSP = '{masp}'");
                dgvSanPhamMua.Rows[rowIndex].Cells[2].Value = sanPham.Rows[0]["DonGia"].ToString();

                var soLuong = Convert.ToUInt32(dgvSanPhamMua.Rows[rowIndex].Cells[1].Value ?? 0);
                var donGia = Convert.ToDouble(dgvSanPhamMua.Rows[rowIndex].Cells[2].Value ?? 0);
                dgvSanPhamMua.Rows[rowIndex].Cells[3].Value = soLuong * donGia;

            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {

            if (!isCreatedInvoice)
            {
                XuLyThemHoaDon();
            }
            else
            {
                XuLyCapNhatHoaDon();
            }
            btnLapHoaDon.Text = isCreatedInvoice ? "Cập nhật hóa đơn" : "Tạo mới hóa đơn ";
        }

        private void XuLyCapNhatHoaDon()
        {
            var ChiTietHoaDons = new Dictionary<int, int>();
            var tongTien = 0.0;
            foreach (DataGridViewRow row in dgvSanPhamMua.Rows)
            {
                var maSP = Convert.ToInt32(row.Cells[0].Value);
                var soLuong = Convert.ToInt32(row.Cells[1].Value);
                var donGia = Convert.ToDouble(row.Cells[2].Value);
                if (maSP > 0)
                {
                    ChiTietHoaDons[maSP] = soLuong;
                    tongTien += soLuong * donGia;
                }
            }
            if (ChiTietHoaDons.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào được chọn");
                return;
            }
            var cthds = ChiTietHoaDons.Select(x => $"{x.Key},{x.Value}");

            var sqlParameters = new SqlParameter[3];
            sqlParameters[0] = new SqlParameter("MaHD", lblMaHD.Text);
            sqlParameters[1] = new SqlParameter("MaNV", frmMain.MaNV);
            sqlParameters[2] = new SqlParameter("ChiTietHD", string.Join(";", cthds));

            if (DataProvider.Execute("spCapNhatHoaDon", CommandType.StoredProcedure, sqlParameters))
            {
                lblMaHD.Text = sqlParameters[0].Value.ToString();
                MessageBox.Show("Cập nhật hóa đơn thành công");
                UpdateTongTien();
                UpdateTongHD();
            }
            else
            {
                MessageBox.Show("Cập nhật hóa đơn thất bại");
            }
        }

        private void XuLyThemHoaDon()
        {
            var chiTietHoaDons = new Dictionary<int, int>();
            double tongTien = 0;

            foreach (DataGridViewRow row in dgvSanPhamMua.Rows)
            {
                if (row.IsNewRow) continue;

                var masp = Convert.ToInt32(row.Cells[0].Value ?? 0);
                var soLuong = Convert.ToInt32(row.Cells[1].Value ?? 0);
                var donGia = Convert.ToDouble(row.Cells[2].Value ?? 0);

                if (masp > 0 && soLuong > 0)
                {
                    chiTietHoaDons[masp] = soLuong;
                    tongTien += soLuong * donGia;
                }
            }

            if (chiTietHoaDons.Count == 0)
            {
                MessageBox.Show("Cần mua ít nhất một sản phẩm");
                return;
            }

            SqlParameter[] sqlParameters = new SqlParameter[4];
            sqlParameters[0] = new SqlParameter("@MaHD", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output,
                Value = 0
            };
            sqlParameters[1] = new SqlParameter("@MaKH", cboKhachHang.SelectedValue.ToString());
            sqlParameters[2] = new SqlParameter("@MaNV", frmMain.MaNV);
            sqlParameters[3] = new SqlParameter("@ChiTietHD", string.Join(";", chiTietHoaDons.Select(x => $"{x.Key},{x.Value}")));

            try
            {
                DataProvider.ExecuteWithException("spTaoHoaDon", CommandType.StoredProcedure, sqlParameters);
                MessageBox.Show("Tạo hóa đơn thành công");
                lblMaHD.Text = sqlParameters[0].Value.ToString();
                isCreatedInvoice = true;
                btnLapHoaDon.Text = "Cập nhật hóa đơn";
                UpdateTongTien(); // Cập nhật tổng tiền
                UpdateTongHD();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo hóa đơn: " + ex.Message);
            }
        }
        private void UpdateTongTien()
        {
            double tongTien = 0;

            foreach (DataGridViewRow row in dgvSanPhamMua.Rows)
            {
                if (row.IsNewRow || row.Cells[3].Value == null) continue;

                try
                {
                    double thanhTien = Convert.ToDouble(row.Cells[3].Value);
                    tongTien += thanhTien;
                }
                catch
                {
                    // Bỏ qua nếu giá trị không hợp lệ
                }
            }

            lblTongHD.Text = $"{tongTien:N0} VND";
        }
        private void UpdateTongHD()
        {
            double tongHD = 0;

            foreach (DataGridViewRow row in dgvSanPhamMua.Rows)
            {
                if (row.IsNewRow || row.Cells[1].Value == null) continue;

                try
                {
                    double donGia = Convert.ToDouble(row.Cells[1].Value); // Cột Đơn giá (index 2)
                    tongHD += donGia;
                }
                catch
                {
                    // Bỏ qua nếu giá trị không hợp lệ
                }
            }

            lblTongHD.Text = $"{tongHD:N0}"; // Định dạng số tiền, ví dụ: 1,234,567 VND
        }
        private void dgvSanPhamMua_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {

        }

        private void lblMaHD_Click(object sender, EventArgs e)
        {

        }

        private void BtnInHoaDon_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(lblMaHD.Text))
            {
                MessageBox.Show("Chưa có hóa đơn để in.");
                return;
            }

            using (var doc = DocX.Create("HoaDon_" + lblMaHD.Text + ".docx"))
            {
                // Tiêu đề
                doc.InsertParagraph("HÓA ĐƠN BÁN HÀNG")
                    .FontSize(18)
                    .Bold()
                    .Alignment = Alignment.center;

                doc.InsertParagraph($"Mã hóa đơn: {lblMaHD.Text}")
                    .SpacingAfter(5);
                doc.InsertParagraph($"Khách hàng: {cboKhachHang.Text}")
                    .SpacingAfter(5);
                doc.InsertParagraph($"Nhân viên: {frmMain.MaNV}")
                    .SpacingAfter(5);
                doc.InsertParagraph($"Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .SpacingAfter(10);

                // Bảng sản phẩm
                var table = doc.AddTable(dgvSanPhamMua.Rows.Count + 1, 4);
                table.Design = TableDesign.TableGrid;

                table.Rows[0].Cells[0].Paragraphs[0].Append("Sản phẩm").Bold();
                table.Rows[0].Cells[1].Paragraphs[0].Append("Số lượng").Bold();
                table.Rows[0].Cells[2].Paragraphs[0].Append("Đơn giá").Bold();
                table.Rows[0].Cells[3].Paragraphs[0].Append("Thành tiền").Bold();

                double tongTien = 0;

                for (int i = 0; i < dgvSanPhamMua.Rows.Count; i++)
                {
                    var row = dgvSanPhamMua.Rows[i];
                    if (row.IsNewRow || row.Cells[0].Value == null) continue;

                    string tenSP = ((DataTable)((DataGridViewComboBoxColumn)dgvSanPhamMua.Columns[0]).DataSource)
                        .AsEnumerable()
                        .FirstOrDefault(x => x["MaSP"].ToString() == row.Cells[0].Value.ToString())?["TenSP"].ToString();

                    string soLuong = row.Cells[1].Value?.ToString();
                    string donGia = row.Cells[2].Value?.ToString();
                    string thanhTien = row.Cells[3].Value?.ToString();

                    table.Rows[i + 1].Cells[0].Paragraphs[0].Append(tenSP);
                    table.Rows[i + 1].Cells[1].Paragraphs[0].Append(soLuong);
                    table.Rows[i + 1].Cells[2].Paragraphs[0].Append(donGia);
                    table.Rows[i + 1].Cells[3].Paragraphs[0].Append(thanhTien);

                    tongTien += Convert.ToDouble(thanhTien);
                }

                doc.InsertTable(table);

                doc.InsertParagraph($"\nTổng tiền: {tongTien:N0} VND")
                    .Bold()
                    .FontSize(12)
                    .Alignment = Alignment.right;

                doc.InsertParagraph("\nXin cảm ơn quý khách!")
                    .Italic()
                    .Alignment = Alignment.center;

                string folderPath = @"D:\project-QLUD\QLbanhang\File";
                string fileName = $"HoaDon_{lblMaHD.Text}.docx";
                string filePath = Path.Combine(folderPath, fileName);
                doc.SaveAs(filePath);
                MessageBox.Show("Xuất hóa đơn thành công: " + filePath);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}



