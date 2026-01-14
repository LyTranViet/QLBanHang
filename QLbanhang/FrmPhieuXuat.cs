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
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QLbanhang
{
    public partial class FrmPhieuXuat : Form
    {
        public FrmPhieuXuat()
        {
            InitializeComponent();
        }
        private FrmMain formMain;
        public FrmPhieuXuat(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        bool isEdit = false;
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
        private void FrmPhieuXuat_Load(object sender, EventArgs e)
        {
            LoadPhieuXuat();
            LoadComboBox();
            LoadSoLuongTon();
            txtSoLuongTon.Enabled = false;
            txtMaXuatKho.Enabled = false;
            cboMaNguyenLieu.Enabled = false;
        }

        private void LoadSoLuongTon()
        {
            // Truy vấn dữ liệu
            string query = "SELECT MaNguyenLieu, TenNguyenLieu, SoLuongTon FROM NguyenLieu";
            DataTable dt = DataProvider.TruyVanLayDuLieu(query);

            // Gán dữ liệu vào ComboBox
            cboMaNguyenLieu.DisplayMember = "TenNguyenLieu";
            cboMaNguyenLieu.ValueMember = "MaNguyenLieu";
            cboMaNguyenLieu.DataSource = dt;

            // Xử lý sự kiện khi chọn nguyên liệu
            cboMaNguyenLieu.SelectedIndexChanged += (s, e) =>
            {
                var row = dt.AsEnumerable()
                            .FirstOrDefault(r => r.Field<int>("MaNguyenLieu") == (int)cboMaNguyenLieu.SelectedValue);
                txtSoLuongTon.Text = row != null ? row.Field<double>("SoLuongTon").ToString() : "";
            };
        }

        private void LoadComboBox()
        {
            cboMaNguyenLieu.DataSource = DataProvider.TruyVanLayDuLieu(
                "SELECT MaNguyenLieu, TenNguyenLieu FROM NguyenLieu WHERE SoLuongTon > 0"
            );
            cboMaNguyenLieu.DisplayMember = "TenNguyenLieu";
            cboMaNguyenLieu.ValueMember = "MaNguyenLieu";
            cboMaNguyenLieu.SelectedIndex = -1;
        }

        private void LoadPhieuXuat()
        {
            var sql = "SELECT * FROM XuatKho";
            dgvXuatKho.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }
        void SetEnable(bool enable)
        {
            txtMaXuatKho.Enabled = enable;
            dtpNgayXuat.Enabled = enable;
            txtSoLuongTon.Enabled = enable;
            cboMaNguyenLieu.Enabled = enable;
            txtMucDich.Enabled = enable;
            txtGhiChu.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;
            BtnXoa.Enabled = !enable;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtMaXuatKho.Clear();
            dtpNgayXuat.Value = DateTime.Now;
            txtSoLuongTon.Clear();
            cboMaNguyenLieu.SelectedIndex = -1;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            txtMaXuatKho.Enabled = false;
            dtpNgayXuat.Enabled = false;
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoLuongTon.Text) || cboMaNguyenLieu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ nguyên liệu và số lượng xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuongTon.Text, out int maNL) || !float.TryParse(cboMaNguyenLieu.Text, out float soLuong))
            {
                MessageBox.Show("Mã nguyên liệu hoặc số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayXuat = dtpNgayXuat.Value;
            string mucDich = txtMucDich.Text;
            string ghiChu = txtGhiChu.Text;

            string sql;
            SqlParameter[] parameters;

            if (isEdit)
            {
                sql = @"UPDATE XuatKho SET 
                    MaNguyenLieu = @MaNL, 
                    SoLuongXuat = @SoLuong, 
                    MucDich = @MucDich, 
                    GhiChu = @GhiChu 
                WHERE MaXuatKho = @MaXuat";

                parameters = new SqlParameter[]
                {
            new SqlParameter("@MaXuat", txtMaXuatKho.Text),
            new SqlParameter("@MaNL", maNL),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@MucDich", mucDich),
            new SqlParameter("@GhiChu", ghiChu)
                };
            }
            else
            {
                sql = @"INSERT INTO XuatKho (NgayXuat, MaNguyenLieu, SoLuongXuat, MucDich, GhiChu)
                VALUES (@NgayXuat, @MaNL, @SoLuong, @MucDich, @GhiChu)";

                parameters = new SqlParameter[]
                {
            new SqlParameter("@NgayXuat", ngayXuat),
            new SqlParameter("@MaNL", maNL),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@MucDich", mucDich),
            new SqlParameter("@GhiChu", ghiChu)
                };
            }

            if (DataProvider.TruyVanXuLyDuLieu(sql, parameters))
            {
                // Nếu là thêm mới thì trừ số lượng tồn
                if (!isEdit)
                {
                    string sqlUpdateTon = @"UPDATE NguyenLieu 
                                    SET SoLuongTon = ISNULL(SoLuongTon, 0) - @SoLuong 
                                    WHERE MaNguyenLieu = @MaNL";
                    SqlParameter[] paraUpdateTon = new SqlParameter[]
                    {
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@MaNL", maNL)
                    };
                    DataProvider.TruyVanXuLyDuLieu(sqlUpdateTon, paraUpdateTon);
                }

                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuXuat();
                SetEnable(false);
                isEdit = false;
            }
            else
            {
                MessageBox.Show("Lưu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvXuatKho.CurrentRow == null || dgvXuatKho.CurrentRow.Cells["MaXuatKho"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maXuatKho = dgvXuatKho.CurrentRow.Cells["MaXuatKho"].Value.ToString();

            var result = MessageBox.Show($"Bạn có chắc muốn xóa phiếu xuất '{maXuatKho}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Xóa phiếu xuất
                string sql = "DELETE FROM XuatKho WHERE MaXuatKho = @MaXuatKho";
                SqlParameter[] parameters = {
            new SqlParameter("@MaXuatKho", maXuatKho)
        };

                if (DataProvider.TruyVanXuLyDuLieu(sql, parameters))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPhieuXuat();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvXuatKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvXuatKho.Rows[e.RowIndex];

                txtMaXuatKho.Text = row.Cells["MaXuatKho"].Value?.ToString();
                dtpNgayXuat.Value = Convert.ToDateTime(row.Cells["NgayXuat"].Value);
                txtSoLuongTon.Text = row.Cells["MaNguyenLieu"].Value?.ToString();
                cboMaNguyenLieu.Text = row.Cells["SoLuongXuat"].Value?.ToString();
                txtMucDich.Text = row.Cells["MucDich"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void cboMaNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
