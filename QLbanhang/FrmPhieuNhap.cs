using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xceed.Document.NET;
using Xceed.Words.NET;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;
using System.Drawing.Drawing2D;
using OfficeOpenXml;
using System.Globalization;
using OfficeOpenXml.Style;


namespace QLbanhang
{
    public partial class FrmPhieuNhap : Form
    {
        public FrmPhieuNhap()
        {
            InitializeComponent();
        }
        bool isEdit = false;
        private FrmMain formMain;
        public FrmPhieuNhap(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        private void label1_Click(object sender, EventArgs e)
        {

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
        private void FrmPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadPhieuNhap();
            LoadComboBoxData();
            SetEnable(false);
            txtMaNhapKho.Enabled = false;
            cboMaNguyenLieu.Enabled = false;
        }

        private void LoadComboBoxData()
        {
            cboMaNguyenLieu.DataSource = DataProvider.TruyVanLayDuLieu("SELECT MaNguyenLieu, TenNguyenLieu FROM NguyenLieu");
            cboMaNguyenLieu.DisplayMember = "TenNguyenLieu";
            cboMaNguyenLieu.ValueMember = "MaNguyenLieu";

            cboMaNCC.DataSource = DataProvider.TruyVanLayDuLieu("SELECT MaNCC, TenNCC FROM NhaCungCap");
            cboMaNCC.DisplayMember = "TenNCC";
            cboMaNCC.ValueMember = "MaNCC";
        }

        private void LoadPhieuNhap()
        {
            var sql = "SELECT * FROM NhapKho";
            dgvPhieuNhap.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtMaNhapKho.Clear();
            txtSoLuongNhap.Clear();
            txtDonGiaNhap.Clear();
            txtGhiChu.Clear();
            txtNguoiGiao.Clear();
            cboMaNguyenLieu.SelectedIndex = -1;
            cboMaNCC.SelectedIndex = -1;
        }

        private void SetEnable(bool enable)
        {
            txtMaNhapKho.Enabled = enable;

            dtpNgayNhapKho.Enabled = enable;
            cboMaNguyenLieu.Enabled = enable;
            txtSoLuongNhap.Enabled = enable;
            txtDonGiaNhap.Enabled = enable;
            cboMaNCC.Enabled = enable;
            txtGhiChu.Enabled = enable;
            txtNguoiGiao.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;
            BtnXoa.Enabled = !enable;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            txtMaNhapKho.Enabled = false;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (cboMaNguyenLieu.SelectedIndex == -1 || cboMaNCC.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu và nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txtSoLuongNhap.Text, out float soLuong) || !decimal.TryParse(txtDonGiaNhap.Text, out decimal donGia))
            {
                MessageBox.Show("Số lượng hoặc đơn giá không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayNhap = dtpNgayNhapKho.Value;
            string ghiChu = txtGhiChu.Text;
            int maNL = Convert.ToInt32(cboMaNguyenLieu.SelectedValue);
            int maNCC = Convert.ToInt32(cboMaNCC.SelectedValue);
            string nguoiGiao = txtNguoiGiao.Text;
            string sql;
            SqlParameter[] parameters;

            if (isEdit)
            {
                sql = @"UPDATE NhapKho SET 
                    MaNguyenLieu = @MaNL,
                    SoLuongNhap = @SoLuong,
                    DonGiaNhap = @DonGia,
                    MaNCC = @MaNCC,
                    GhiChu = @GhiChu,NguoiGiao = @NguoiGiao
                WHERE MaNhapKho = @MaNhap";

                parameters = new SqlParameter[]
                {
            new SqlParameter("@MaNL", maNL),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@DonGia", donGia),
            new SqlParameter("@MaNCC", maNCC),
            new SqlParameter("@GhiChu", ghiChu),
            new SqlParameter("@MaNhap", txtMaNhapKho.Text),
            new SqlParameter("@NguoiGiao", nguoiGiao)
                };
            }
            else
            {
                sql = @"INSERT INTO NhapKho (NgayNhap, MaNguyenLieu, SoLuongNhap, DonGiaNhap, MaNCC, GhiChu,NguoiGiao)
                VALUES (@NgayNhap, @MaNL, @SoLuong, @DonGia, @MaNCC, @GhiChu,@NguoiGiao)";

                parameters = new SqlParameter[]
                {
            new SqlParameter("@NgayNhap", ngayNhap),
            new SqlParameter("@MaNL", maNL),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@DonGia", donGia),
            new SqlParameter("@MaNCC", maNCC),
            new SqlParameter("@GhiChu", ghiChu),
            new SqlParameter("@NguoiGiao", nguoiGiao)
                };
            }

            if (DataProvider.TruyVanXuLyDuLieu(sql, parameters))
            {
                // Nếu là thêm mới => cập nhật lại số lượng tồn của nguyên liệu
                if (!isEdit)
                {
                    string sqlCapNhatTon = @"UPDATE NguyenLieu 
                                 SET SoLuongTon = ISNULL(SoLuongTon, 0) + @SoLuong 
                                 WHERE MaNguyenLieu = @MaNL";
                    SqlParameter[] paraCapNhat = new SqlParameter[]
                    {
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@MaNL", maNL)
                    };

                    // Thực hiện cập nhật số lượng tồn sau khi thêm phiếu nhập
                    DataProvider.TruyVanXuLyDuLieu(sqlCapNhatTon, paraCapNhat);
                }

                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuNhap();
                SetEnable(false);
                isEdit = false;
            }
            else
            {
                MessageBox.Show("Lưu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {
            LoadPhieuNhap();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int maNhapKho = Convert.ToInt32(dgvPhieuNhap.CurrentRow.Cells["MaNhapKho"].Value);
                string sql = "DELETE FROM NhapKho WHERE MaNhapKho = @MaNhapKho";
                SqlParameter[] parameters =
                {
            new SqlParameter("@MaNhapKho", maNhapKho)
        };

                if (DataProvider.TruyVanXuLyDuLieu(sql, parameters))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPhieuNhap();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvPhieuNhap.Rows[e.RowIndex];
                txtMaNhapKho.Text = row.Cells["MaNhapKho"].Value.ToString();
                dtpNgayNhapKho.Text = Convert.ToDateTime(row.Cells["NgayNhap"].Value).ToString("yyyy-MM-dd HH:mm");
                cboMaNguyenLieu.SelectedValue = row.Cells["MaNguyenLieu"].Value;
                txtSoLuongNhap.Text = row.Cells["SoLuongNhap"].Value.ToString();
                txtDonGiaNhap.Text = row.Cells["DonGiaNhap"].Value.ToString();
                cboMaNCC.SelectedValue = row.Cells["MaNCC"].Value;
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
                txtNguoiGiao.Text = row.Cells["NguoiGiao"].Value?.ToString();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cboMaNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private List<ThongTinPhieuNhap> GetInventoryData()
        {
            var data = new List<ThongTinPhieuNhap>();

            foreach (DataGridViewRow row in dgvPhieuNhap.Rows)
            {
                if (row.IsNewRow) continue;

                data.Add(new ThongTinPhieuNhap
                {
                    STT = row.Index + 1,
                    MaNhapKho = row.Cells["MaNhapKho"].Value?.ToString(),
                    NgayNhap = Convert.ToDateTime(row.Cells["NgayNhap"].Value),
                    TenNguyenLieu = cboMaNguyenLieu.Text,
                    SoLuongNhap = Convert.ToInt32(row.Cells["SoLuongNhap"].Value),
                    DonGiaNhap = Convert.ToDecimal(row.Cells["DonGiaNhap"].Value),
                    ThanhTien = Convert.ToInt32(row.Cells["SoLuongNhap"].Value) * Convert.ToDecimal(row.Cells["DonGiaNhap"].Value)
                });
            }

            return data;
        }
        private void btnWord_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void ExportToExcel()
        {
            string filePath = @"D:\QLbanhang\QLbanhang\File\phieu-nhap-kho.xlsx";
            var data = GetInventoryData();
            ExcelPackage.License.SetNonCommercialPersonal("OOO");
            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("PhieuNhapKho");

                // Tiêu đề
                worksheet.Cells["A1:G1"].Merge = true;
                worksheet.Cells["A1"].Value = "PHIẾU NHẬP KHO";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Header
                string[] headers = { "STT", "Mã nhập", "Ngày nhập", "Nguyên liệu", "Số lượng", "Đơn giá", "Thành tiền" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[3, i + 1].Value = headers[i];
                    worksheet.Cells[3, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[3, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                // Dữ liệu
                int row = 4;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value = item.STT;
                    worksheet.Cells[row, 2].Value = item.MaNhapKho;
                    worksheet.Cells[row, 3].Value = item.NgayNhap.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 4].Value = item.TenNguyenLieu;
                    worksheet.Cells[row, 5].Value = item.SoLuongNhap;
                    worksheet.Cells[row, 6].Value = item.DonGiaNhap;
                    worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[row, 7].Value = item.ThanhTien;
                    worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0.00";
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                package.SaveAs(new FileInfo(filePath));
            }

            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public class ThongTinPhieuNhap
        {
            public int STT { get; set; }
            public string MaNhapKho { get; set; }
            public DateTime NgayNhap { get; set; }
            public string TenNguyenLieu { get; set; }
            public int SoLuongNhap { get; set; }
            public decimal DonGiaNhap { get; set; }
            public decimal ThanhTien { get; set; }
        }

    }
}
