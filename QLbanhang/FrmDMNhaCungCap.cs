using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmDMNhaCungCap : Form
    {
        public FrmDMNhaCungCap()
        {
            InitializeComponent();
        }
        private FrmMain formMain;
        public FrmDMNhaCungCap(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        bool isEdit = false;

        private void FrmDMNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadNhaCungCap();
            txtMaNCC.Enabled = false;
        }

        private void LoadNhaCungCap()
        {
            var sql = "SELECT * FROM NhaCungCap";
            dgvNhaCungCap.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
            isEdit = false;
        }

        private void SetEnable(bool v)
        {
            txtMaNCC.Enabled = v;
            txtTenNCC.Enabled = v;
            txtDiaChi.Enabled = v;
            txtSoDienThoai.Enabled = v;
            txtEmail.Enabled = v;
            txtGhiChu.Enabled = v;


            BtnLuu.Enabled = v;
            BtnHuy.Enabled = v;
            BtnThem.Enabled = !v;
            BtnXoa.Enabled = !v;
            BtnSua.Enabled = !v;
            BtnTaiLai.Enabled = !v;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            txtMaNCC.Enabled = false;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Tên nhà cung cấp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ten = txtTenNCC.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();

            string sql;
            if (isEdit)
            {
                // Sửa
                sql = "UPDATE NhaCungCap SET TenNCC=@Ten, DiaChi=@DiaChi, SoDienThoai=@SDT, Email=@Email, GhiChu=@GhiChu WHERE MaNCC=@Ma";
            }
            else
            {
                // Thêm
                sql = "INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai, Email, GhiChu) VALUES (@Ten, @DiaChi, @SDT, @Email, @GhiChu)";
            }

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Ten", ten),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@SDT", soDienThoai),
                new SqlParameter("@Email", email),
                new SqlParameter("@GhiChu", ghiChu)
            };

            if (isEdit)
            {
                parameters = parameters.Append(new SqlParameter("@Ma", txtMaNCC.Text)).ToArray();
            }

            if (DataProvider.TruyVanXuLyDuLieu(sql, parameters))
            {
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhaCungCap();
                SetEnable(false);
            }
            else
            {
                MessageBox.Show("Thao tác thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            SetEnable(false);
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {
            LoadNhaCungCap();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @Ma";
                var para = new SqlParameter[] { new SqlParameter("@Ma", txtMaNCC.Text) };
                if (DataProvider.TruyVanXuLyDuLieu(sql, para))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaCungCap();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvNhaCungCap.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
