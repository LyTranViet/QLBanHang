using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmDMNguyenLieu : Form
    {
        public FrmDMNguyenLieu()
        {
            InitializeComponent();
        }
        private FrmMain formMain;
        public FrmDMNguyenLieu(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        bool isEdit = false;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtBoxMaNL.Clear();
            txtBoxTenNL.Clear();
            txtBoxDonViTinh.Clear();
            txtBoxSoLuongTon.Enabled = false;
        }

        private void FrmDMKhoHang_Load(object sender, EventArgs e)
        {
            LoadNguyenLieu();
            txtBoxSoLuongTon.Enabled = false;
        }

        private void LoadNguyenLieu()
        {
            var sql = "SELECT * FROM NguyenLieu";
            dgvKhoHang.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }
        void SetEnable(bool enable)
        {
            txtBoxMaNL.Enabled = false;
            txtBoxTenNL.Enabled = enable;
            txtBoxSoLuongTon.Enabled = false;
            txtBoxDonViTinh.Enabled = enable;
            txtBoxGhiChu.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;
            BtnXoa.Enabled = !enable;
        }

        private void dgvKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtBoxMaNL.Text = dgvKhoHang.Rows[e.RowIndex].Cells["MaNguyenLieu"].Value.ToString();
            txtBoxTenNL.Text = dgvKhoHang.Rows[e.RowIndex].Cells["TenNguyenLieu"].Value.ToString();
            txtBoxSoLuongTon.Text = dgvKhoHang.Rows[e.RowIndex].Cells["SoLuongTon"].Value.ToString();
            txtBoxDonViTinh.Text = dgvKhoHang.Rows[e.RowIndex].Cells["KHDonViTinh"].Value.ToString();
            txtBoxGhiChu.Text = dgvKhoHang.Rows[e.RowIndex].Cells["GhiChu"].Value.ToString();
            SetEnable(false);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            txtBoxMaNL.Enabled = false;
            txtBoxSoLuongTon.Enabled = false;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (isEdit)
            {
                var sqlEdit = "UPDATE NguyenLieu SET TenNguyenLieu = @TenNguyenLieu, DonViTinh = @DonViTinh, GhiChu = @GhiChu WHERE MaNguyenLieu = @MaNguyenLieu";
                using (var connection = new SqlConnection(DataProvider.ChuoiKetNoi))
                using (var cmd = new SqlCommand(sqlEdit, connection))
                {
                    cmd.Parameters.AddWithValue("@MaNguyenLieu", txtBoxMaNL.Text);
                    cmd.Parameters.AddWithValue("@TenNguyenLieu", txtBoxTenNL.Text);
                    cmd.Parameters.AddWithValue("@DonViTinh", txtBoxDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@GhiChu", txtBoxGhiChu.Text);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật nguyên liệu thành công.");
                }
                isEdit = false;
            }
            else
            {
                var sqlInsert = "INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, GhiChu) VALUES (@TenNguyenLieu, @DonViTinh, @GhiChu)";
                using (var connection = new SqlConnection(DataProvider.ChuoiKetNoi))
                using (var cmd = new SqlCommand(sqlInsert, connection))
                {
                    cmd.Parameters.AddWithValue("@TenNguyenLieu", txtBoxTenNL.Text);
                    cmd.Parameters.AddWithValue("@DonViTinh", txtBoxDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@GhiChu", txtBoxGhiChu.Text);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm nguyên liệu thành công.");
                }
            }
            LoadNguyenLieu();
            SetEnable(false);
            isEdit = false;
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (txtBoxMaNL.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var traloi = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                var sqlDelete = $"DELETE FROM NguyenLieu WHERE MaNguyenLieu = '{txtBoxMaNL.Text}'";

                if (DataProvider.TruyVanXuLyDuLieu(sqlDelete))
                {
                    LoadNguyenLieu();
                    MessageBox.Show("Nguyên liệu đã được xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {
            LoadNguyenLieu();
        }

        private void txtBoxMaNL_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
