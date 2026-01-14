using DocumentFormat.OpenXml.Office2010.Drawing;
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

namespace QLbanhang
{
    public partial class FrmCongThuc : Form
    {
        public FrmCongThuc()
        {
            InitializeComponent();
        }
        bool isEdit = false;
        void SetEnable(bool enable)
        {
            cboSanPham.Enabled = enable;
            cboNguyenLieu.Enabled = enable;
            txtDonViTinh.Enabled = enable;
            txtSoLuong.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;

            BtnXoa.Enabled = !isEdit;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtDonViTinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void FrmCongThuc_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadNguyenLieu();
            LoadCongThuc();
            SetEnable(false);
        }

        private void LoadNguyenLieu()
        {
            string query = "SELECT MaNguyenLieu, TenNguyenLieu FROM NguyenLieu";
            DataTable dt = QLbanhang.DataProvider.TruyVanLayDuLieu(query);

            DataRow emptyRow = dt.NewRow();
            emptyRow["MaNguyenLieu"] = DBNull.Value;
            emptyRow["TenNguyenLieu"] = "Chọn nguyên liệu...";
            dt.Rows.InsertAt(emptyRow, 0);

            cboNguyenLieu.DataSource = dt;
            cboNguyenLieu.DisplayMember = "TenNguyenLieu";
            cboNguyenLieu.ValueMember = "MaNguyenLieu";
        }


        private void LoadSanPham()
        {
            string query = "SELECT MaSP, TenSP FROM SanPham";
            DataTable dt = QLbanhang.DataProvider.TruyVanLayDuLieu(query);

            DataRow newRow = dt.NewRow();

            cboSanPham.DataSource = dt;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

        }
        private void cboNguyenLieu1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cboNguyenLieu2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cboNguyenLieu3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        

        private void dgvCongThuc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadCongThuc()
        {
            string query = @"
                SELECT 
                    sp.TenSP AS SanPham, 
                    nl.TenNguyenLieu AS NguyenLieu,
                    cb.SoLuong, 
                    cb.DonViTinh,
                    cb.MaSanPham, 
                    cb.MaNguyenLieu
                FROM 
                    CheBien cb
                JOIN 
                    SanPham sp ON cb.MaSanPham = sp.MaSP
                JOIN 
                    NguyenLieu nl ON cb.MaNguyenLieu = nl.MaNguyenLieu";

            DataTable dt = QLbanhang.DataProvider.TruyVanLayDuLieu(query);

            dgvCongThuc.DataSource = dt;
            dgvCongThuc.Columns["SanPham"].HeaderText = "Sản phẩm";
            dgvCongThuc.Columns["NguyenLieu"].HeaderText = "Nguyên liệu";
            dgvCongThuc.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvCongThuc.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
        }
        private void dgvCongThuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCongThuc.Rows[e.RowIndex];

                cboSanPham.SelectedValue = row.Cells["MaSanPham"].Value.ToString(); 
                cboNguyenLieu.SelectedValue = row.Cells["MaNguyenLieu"].Value.ToString(); 
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtDonViTinh.Text = row.Cells["DonViTinh"].Value.ToString();

                // Enable editing
                BtnSua.Enabled = true;
                BtnXoa.Enabled = true;
                BtnLuu.Enabled = true;
                BtnHuy.Enabled = true;
                BtnThem.Enabled = false;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtSoLuong.Clear();
            txtDonViTinh.Clear();
            cboNguyenLieu.SelectedIndex = 0;
            cboSanPham.SelectedIndex = 0;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (cboNguyenLieu.SelectedValue == null || cboSanPham.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtDonViTinh.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maNguyenLieu = Convert.ToInt32(cboNguyenLieu.SelectedValue);
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue);
            float soLuong = float.Parse(txtSoLuong.Text);
            string donViTinh = txtDonViTinh.Text;

            string query = "INSERT INTO CheBien (MaNguyenLieu, MaSanPham, SoLuong, DonViTinh) VALUES (@MaNguyenLieu, @MaSanPham, @SoLuong, @DonViTinh)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguyenLieu", maNguyenLieu),
                new SqlParameter("@MaSanPham", maSanPham),
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@DonViTinh", donViTinh)
            };

            if (QLbanhang.DataProvider.Execute(query, CommandType.Text, parameters))
            {
                MessageBox.Show("Thêm nguyên liệu vào công thức thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCongThuc();
                SetEnable(false);
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm nguyên liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongThuc.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvCongThuc.SelectedRows[0];
                int maNguyenLieu = Convert.ToInt32(row.Cells["MaNguyenLieu"].Value);
                int maSanPham = Convert.ToInt32(row.Cells["MaSanPham"].Value);

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nguyên liệu khỏi công thức?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM CheBien WHERE MaNguyenLieu = @MaNguyenLieu AND MaSanPham = @MaSanPham";
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@MaNguyenLieu", maNguyenLieu),
                        new SqlParameter("@MaSanPham", maSanPham)
                    };

                    if (QLbanhang.DataProvider.Execute(query, CommandType.Text, parameters))
                    {
                        MessageBox.Show("Xóa nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCongThuc();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa nguyên liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}