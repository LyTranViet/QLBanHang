using QLbanhang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PaymentApp
{
    public partial class Customer : Form
    {
        private FrmMain formMain;
        public Customer(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        private bool isDataSaved = true;

        public Customer()
        {
            InitializeComponent();
        }

        private void btnSelectPayment_Click(object sender, EventArgs e)
        {
            var form = new Payment();
            if (form.ShowDialog() == DialogResult.OK)
            {
                txtPayment.Text = form.Tag?.ToString();
            }
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            string sql = "SELECT MaKH, TenCty FROM KhachHang";
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql);
            cboCustomer.DataSource = dt;
            cboCustomer.DisplayMember = "TenCty";
            cboCustomer.ValueMember = "MaKH";
            cboCustomer.SelectedIndex = -1;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (isValidData())
            {
                saveData();
            }
        }

        private void saveData()
        {
            string payment = txtPayment.Text;
            int maHD = Convert.ToInt32(cboHoaDon.SelectedValue);

            string phuongThuc = payment.Contains("credit card") ? "Thẻ tín dụng" : "Gửi hóa đơn";
            string loaiThe = "";
            string soThe = "";
            int thang = 0, nam = 0;
            bool laMacDinh = false;

            if (phuongThuc == "Thẻ tín dụng")
            {
                loaiThe = GetBetween(payment, "Card type: ", "\n\n\nCard number:");
                soThe = GetBetween(payment, "Card number: ", "\nExpiration date:");
                string expiration = GetAfter(payment, "Expiration date:").Split('\n')[0];
                string[] parts = expiration.Trim().Split('/');
                thang = int.Parse(parts[0]);
                nam = int.Parse(parts[1]);
                laMacDinh = payment.Contains("Default billing: True");
            }
            else
            {
                loaiThe = "N/A";
                soThe = "N/A";
                thang = 0;
                nam = 0;
                laMacDinh = false;
            }

            string sql = @"
        INSERT INTO ThongTinThanhToan 
        (MaKhachHang, PhuongThucThanhToan, LoaiThe, SoThe, ThangHetHan, NamHetHan, LaThanhToanMacDinh)
        VALUES 
        (@MaKH, @PhuongThucThanhToan, @LoaiThe, @SoThe, @ThangHetHan, @NamHetHan, @LaThanhToanMacDinh);
        SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters =
            {
        new SqlParameter("@MaKH", cboCustomer.SelectedValue.ToString()),
        new SqlParameter("@PhuongThucThanhToan", phuongThuc),
        new SqlParameter("@LoaiThe", loaiThe),
        new SqlParameter("@SoThe", soThe),
        new SqlParameter("@ThangHetHan", thang),
        new SqlParameter("@NamHetHan", nam),
        new SqlParameter("@LaThanhToanMacDinh", laMacDinh),
    };

            object result = DataProvider.ExecuteScalar(sql, parameters);
            if (result != null)
            {
                int maThanhToanMoi = Convert.ToInt32(result);

                // Cập nhật lại HoaDon với MaThanhToan mới
                string updateSql = "UPDATE HoaDon SET MaThanhToan = @MaThanhToan WHERE MaHD = @MaHD";
                SqlParameter[] updateParams =
                {
            new SqlParameter("@MaThanhToan", maThanhToanMoi),
            new SqlParameter("@MaHD", maHD)
        };
                DataProvider.TruyVanXuLyDuLieu(updateSql, updateParams);

                MessageBox.Show("Lưu thanh toán thành công!", "Thông báo");
                HienThiLichSuThanhToan(maHD);
                isDataSaved = true;
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu thông tin!", "Lỗi");
            }

        }

        private void HienThiLichSuThanhToan(int maHD)
        {
            string getMaThanhToanSql = "SELECT MaThanhToan FROM HoaDon WHERE MaHD = @MaHD";
            SqlParameter[] p1 = { new SqlParameter("@MaHD", maHD) };
            object maThanhToanObj = DataProvider.TruyVanXuLyDuLieu(getMaThanhToanSql, p1);
            if (maThanhToanObj == null || maThanhToanObj == DBNull.Value)
            {
                txtPayment.Text = "Chưa có thanh toán nào cho hóa đơn này.";
                return;
            }

            int maThanhToan = Convert.ToInt32(maThanhToanObj);

            string sql = @"
        SELECT PhuongThucThanhToan, LoaiThe, SoThe, ThangHetHan, NamHetHan, 
               LaThanhToanMacDinh, NgayTao
        FROM ThongTinThanhToan
        WHERE MaThanhToan = @MaThanhToan";

            SqlParameter[] parameters =
            {
        new SqlParameter("@MaThanhToan", maThanhToan)
    };

            DataTable dt = DataProvider.QueryData(sql, CommandType.Text, parameters);

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine($"Phương thức: {row["PhuongThucThanhToan"]}");
                sb.AppendLine($"Loại thẻ: {row["LoaiThe"]}");
                sb.AppendLine($"Số thẻ: {row["SoThe"]}");
                sb.AppendLine($"Hết hạn: {row["ThangHetHan"]}/{row["NamHetHan"]}");
                sb.AppendLine($"Mặc định: {(Convert.ToBoolean(row["LaThanhToanMacDinh"]) ? "Có" : "Không")}");
                sb.AppendLine($"Ngày tạo: {Convert.ToDateTime(row["NgayTao"]).ToString("dd/MM/yyyy HH:mm")}");
                sb.AppendLine(new string('-', 40));
            }

            txtPayment.Text = sb.ToString();
        }

        private string GetBetween(string input, string start, string end)
        {
            int startIndex = input.IndexOf(start);
            int endIndex = input.IndexOf(end);

            if (startIndex == -1 || endIndex == -1 || endIndex <= startIndex)
                return "";

            return input.Substring(startIndex + start.Length, endIndex - startIndex - start.Length).Trim();
        }
        private string GetAfter(string input, string keyword)
        {
            int startIndex = input.IndexOf(keyword);
            if (startIndex == -1) return "";
            return input.Substring(startIndex + keyword.Length).Trim();
        }

        private bool isValidData()
        {
            if (cboCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi");
                cboCustomer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPayment.Text))
            {
                MessageBox.Show("Vui lòng nhập thông tin thanh toán.", "Lỗi");
                return false;
            }

            return true;
        }

        private void txtPayment_TextChanged(object sender, EventArgs e)
        {
            isDataSaved = false;
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            isDataSaved = false;
            txtPayment.Text = "";

            if (cboCustomer.SelectedIndex != -1)
            {
                string maKH = cboCustomer.SelectedValue.ToString();
                LoadInvoiceData(maKH); // Load the most recent invoice for the selected customer
            }
        }
        private void LoadInvoiceData(string? maKH)
        {
            string sql = @"
        SELECT MaHD, 
               'HĐ ' + CAST(MaHD AS NVARCHAR) + ' - Ngày: ' + CONVERT(VARCHAR, NgayLapHD, 103) AS ThongTinHD
        FROM HoaDon
        WHERE MaKH = @MaKH
          AND MaThanhToan IS NULL  -- Ensure this condition is here to get only invoices without MaThanhToan
        ORDER BY NgayLapHD DESC";  // Order by date to show the most recent first

            SqlParameter[] parameters =
            {
        new SqlParameter("@MaKH", maKH)
    };

            DataTable dt = DataProvider.QueryData(sql, CommandType.Text, parameters);

            cboHoaDon.DataSource = dt;
            cboHoaDon.DisplayMember = "ThongTinHD";
            cboHoaDon.ValueMember = "MaHD";

            cboHoaDon.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
        }

        private void Customer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isDataSaved)
            {
                DialogResult result = MessageBox.Show("Bạn chưa lưu dữ liệu. Lưu lại trước khi thoát?",
                    "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (!isValidData())
                    {
                        e.Cancel = true;
                        return;
                    }
                    saveData();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
