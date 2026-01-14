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
using System.IO;

namespace QLbanhang
{
    public partial class FrnDMQuanLyNhanVien : Form
    {
        private FrmMain formMain;
        public FrnDMQuanLyNhanVien(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        public FrnDMQuanLyNhanVien()
        {
            InitializeComponent();
        }
        bool isEdit = false;
        void SetEnable(bool enable)
        {
            txtBoxHo.Enabled = enable;
            txtBoxTen.Enabled = enable;
            cboNu.Enabled = enable;
            dtpNgayVaoLam.Enabled = enable;
            txtBoxDiaChi.Enabled = enable;
            txtBoxDienThoai.Enabled = enable;
            txtBoxMaDN.Enabled = enable;
            txtBoxMatKhau.Enabled = enable;
            txtBoxVaiTro.Enabled = enable;
            pbNhanVien.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;
            BtnXoa.Enabled = !enable;
        }
        private void FrnDMQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            cboNu.Items.Add("True");
            cboNu.Items.Add("False");
            cboNu.SelectedIndex = 0;
            txtBoxMaNV.Enabled = false;


        }

        private void LoadNhanVien()
        {
            var sql = "SELECT * FROM NhanVien";
            dgvDMNhanVien.DataSource = DataProvider.TruyVanLayDuLieu(sql);
            if (dgvDMNhanVien.Columns.Contains("MatKhau"))
            {
                dgvDMNhanVien.Columns["MatKhau"].Visible = false;
            }

        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            txtBoxHo.Clear();
            txtBoxTen.Clear();
            txtBoxDiaChi.Clear();
            txtBoxDienThoai.Clear();
            txtBoxMaDN.Clear();
            txtBoxMatKhau.Clear();

            pbNhanVien.Image = null;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            txtBoxMaNV.Enabled = false;
        }

        private void pbNhanVien_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            if (open.ShowDialog() == DialogResult.OK)
            {
                pbNhanVien.Image = Image.FromFile(open.FileName);
                this.Text = open.FileName;
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string ho = txtBoxHo.Text;
            string ten = txtBoxTen.Text;
            bool nu = cboNu.SelectedIndex == 0;
            DateTime ngayNV = dtpNgayVaoLam.Value;
            string diaChi = txtBoxDiaChi.Text;
            string dienThoai = txtBoxDienThoai.Text;
            string maDN = txtBoxMaDN.Text;
            string matKhau = txtBoxMatKhau.Text;
            string vaiTro = txtBoxVaiTro.Text;
            byte[] anh = pbNhanVien.Image != null ? ImageToByteArray(pbNhanVien.Image) : null;

            string sql;
            SqlParameter[] parameters;

            if (isEdit)
            {
                sql = "UPDATE NhanVien SET Ho = @Ho, Ten = @Ten, Nu = @Nu, NgayNV = @NgayNV, DiaChi = @DiaChi, DienThoai = @DienThoai, MaDN = @MaDN, MatKhau = @MatKhau, VaiTro = @VaiTro, Anh = @Anh WHERE MaNV = @MaNV";
                parameters = new SqlParameter[]
                {
            new SqlParameter("@MaNV", txtBoxMaNV.Text),
            new SqlParameter("@Ho", ho),
            new SqlParameter("@Ten", ten),
            new SqlParameter("@Nu", nu),
            new SqlParameter("@NgayNV", ngayNV),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@DienThoai", dienThoai),
            new SqlParameter("@MaDN", maDN),
            new SqlParameter("@MatKhau", matKhau),
            new SqlParameter("@VaiTro", vaiTro),
            new SqlParameter("@Anh", anh ?? (object)DBNull.Value)
                };
            }
            else
            {
                sql = "INSERT INTO NhanVien (Ho, Ten, Nu, NgayNV, DiaChi, DienThoai, MaDN, MatKhau, VaiTro, Anh) VALUES (@Ho, @Ten, @Nu, @NgayNV, @DiaChi, @DienThoai, @MaDN, @MatKhau, @VaiTro, @Anh)";
                parameters = new SqlParameter[]
                {
            new SqlParameter("@Ho", ho),
            new SqlParameter("@Ten", ten),
            new SqlParameter("@Nu", nu),
            new SqlParameter("@NgayNV", ngayNV),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@DienThoai", dienThoai),
            new SqlParameter("@MaDN", maDN),
            new SqlParameter("@MatKhau", matKhau),
            new SqlParameter("@VaiTro", vaiTro),
            new SqlParameter("@Anh", anh ?? (object)DBNull.Value)
                };
            }

            bool result = DataProvider.Execute(sql, CommandType.Text, parameters);

            if (result)
            {
                LoadNhanVien();

                SetEnable(false);
                isEdit = false;
            }
            else
            {
                MessageBox.Show("Failed to save the data. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private byte[] ImageToByteArray(Image img)
        {
            using (var ms = new System.IO.MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        private void cboNu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvDMNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtBoxMaNV.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
            txtBoxHo.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["Ho"].Value.ToString();
            txtBoxTen.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["Ten"].Value.ToString();
            cboNu.SelectedItem = dgvDMNhanVien.Rows[e.RowIndex].Cells["Nu"].Value.ToString() == "True" ? "True" : "False";
            dtpNgayVaoLam.Value = Convert.ToDateTime(dgvDMNhanVien.Rows[e.RowIndex].Cells["NgayNV"].Value);
            txtBoxDiaChi.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
            txtBoxDienThoai.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["DienThoai"].Value.ToString();
            txtBoxMaDN.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["MaDN"].Value.ToString();
            txtBoxMatKhau.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
            txtBoxVaiTro.Text = dgvDMNhanVien.Rows[e.RowIndex].Cells["VaiTro"].Value.ToString();

            var imageData = dgvDMNhanVien.Rows[e.RowIndex].Cells["Anh"].Value as byte[];
            pbNhanVien.Image = imageData != null ? Image.FromStream(new MemoryStream(imageData)) : null;
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            var traloi = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                string sqlDelete = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                SqlParameter[] parameters = {
                new SqlParameter("@MaNV", txtBoxMaNV.Text)
            };

                bool result = DataProvider.Execute(sqlDelete, CommandType.Text, parameters);
                if (result)
                {
                    MessageBox.Show("Xóa nhân viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVien();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvDMNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }
    }
}
