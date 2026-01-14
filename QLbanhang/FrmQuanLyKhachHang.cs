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
    public partial class FrmQuanLyKhachHang : Form
    {
        bool isEdit = false;
        public FrmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadThanhPho();
            LoadKhachHang();
            TxtMaKh.Enabled = false;
            SetEnable(false);
        }



        private void LoadKhachHang()
        {
            var sql = "SELECT * FROM KhachHang ORDER BY TenCty";
            DgvKhachHang.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }

        private void LoadThanhPho()
        {
            var sql = "SELECT * FROM ThanhPho ORDER BY TenThanhPho";
            var dtThanhPho = DataProvider.TruyVanLayDuLieu(sql);

            CboThanhPho.DataSource = dtThanhPho;
            CboThanhPho.DisplayMember = "TenThanhPho";
            CboThanhPho.ValueMember = "MaThanhPho";

            var DgvCboThanhPho = DgvKhachHang.Columns["MaThanhPho"] as DataGridViewComboBoxColumn;

            DgvCboThanhPho.DataSource = dtThanhPho;
            DgvCboThanhPho.DisplayMember = "TenThanhPho";
            DgvCboThanhPho.ValueMember = "MaThanhPho";
        }

        void SetEnable(bool enable)
        {
            TxtMaKh.Enabled = enable;
            TxtTenCty.Enabled = enable;
            TxtDiaChi.Enabled = enable;
            TxtDienThoai.Enabled = enable;
            CboThanhPho.Enabled = enable;

            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;

            BtnXoa.Enabled = !isEdit;
        }

        private void DgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtMaKh.Text = DgvKhachHang.Rows[e.RowIndex].Cells["MaKh"].Value.ToString();
            TxtTenCty.Text = DgvKhachHang.Rows[e.RowIndex].Cells["TenCty"].Value.ToString();
            TxtDiaChi.Text = DgvKhachHang.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
            TxtDienThoai.Text = DgvKhachHang.Rows[e.RowIndex].Cells["DienThoai"].Value.ToString();
            CboThanhPho.SelectedValue = DgvKhachHang.Rows[e.RowIndex].Cells["MaThanhPho"].Value.ToString();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            TxtMaKh.Clear();
            TxtTenCty.Clear();
            TxtDiaChi.Clear();
            TxtDienThoai.Clear();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            TxtMaKh.Enabled = false;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (isEdit)
            {
                var sqlEdit = $"UPDATE KhachHang SET TenCty = N'{TxtTenCty.Text}', DiaChi = N'{TxtDiaChi.Text}', DienThoai = '{TxtDienThoai.Text}', MaThanhPho = '{CboThanhPho.SelectedValue}' WHERE MaKh = '{TxtMaKh.Text}'";
                MessageBox.Show(sqlEdit);
                DataProvider.TruyVanXuLyDuLieu(sqlEdit);
                isEdit = false;
            }
            else
            {
                var sqlInsert = $"INSERT INTO KhachHang(MaKH, TenCty, DiaChi, DienThoai, MaThanhPho) VALUES ('{TxtMaKh.Text}', N'{TxtTenCty.Text}', N'{TxtDiaChi.Text}', '{TxtDienThoai.Text}', '{CboThanhPho.SelectedValue}')";
                DataProvider.TruyVanXuLyDuLieu(sqlInsert);

            }
            LoadKhachHang();
            SetEnable(false);



        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (TxtMaKh.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var traloi = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                var sqlDelete = $"DELETE FROM KhachHang WHERE MaKh = '{TxtMaKh.Text}'";
                if (DataProvider.TruyVanXuLyDuLieu(sqlDelete))
                {
                    LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại");
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
