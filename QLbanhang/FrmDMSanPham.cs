using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmDMSanPham : Form
    {
        private FrmMain formMain;
        public FrmDMSanPham(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        bool isEdit = false;
        public FrmDMSanPham()
        {
            InitializeComponent();

        }

        private void splitContainer2_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void FrmDMSanPham_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            TxtMaSP.Enabled = false;
        }

        private void LoadSanPham()
        {
            var sql = "SELECT * FROM SanPham";
            DgvSanPham.DataSource = DataProvider.TruyVanLayDuLieu(sql);
        }
        void SetEnable(bool enable)
        {
            TxtMaSP.Enabled = enable;
            TxtTenSP.Enabled = enable;
            TxtDonViTinh.Enabled = enable;
            TxtDonGia.Enabled = enable;
            txtSanPham.Enabled = enable;
            pbHinhAnh.Enabled = enable;


            BtnLuu.Enabled = enable;
            BtnHuy.Enabled = enable;
            BtnThem.Enabled = !enable;
            BtnSua.Enabled = !enable;
            BtnXoa.Enabled = !enable;
        }

        private void DgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtMaSP.Text = DgvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value.ToString();
            TxtTenSP.Text = DgvSanPham.Rows[e.RowIndex].Cells["TenSP"].Value.ToString();
            TxtDonViTinh.Text = DgvSanPham.Rows[e.RowIndex].Cells["DonViTinh"].Value.ToString();
            TxtDonGia.Text = DgvSanPham.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
            txtSanPham.Text = DgvSanPham.Rows[e.RowIndex].Cells["ChiTiet"].Value.ToString();
            var imageData = DgvSanPham.Rows[e.RowIndex].Cells["HinhAnh"].Value as byte[];

            if (imageData != null)
            {
                using (var ms = new MemoryStream(imageData))
                {
                    pbHinhAnh.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pbHinhAnh.Image = null;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            TxtMaSP.Clear();
            TxtTenSP.Clear();
            TxtDonViTinh.Clear();
            TxtDonGia.Clear();
            pbHinhAnh.Image = null;

        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            SetEnable(true);
            isEdit = true;
            TxtMaSP.Enabled = false;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (isEdit)
            {
                var sqlEdit = "UPDATE SanPham SET TenSP = @TenSP, DonViTinh = @DonViTinh, DonGia = @DonGia, ChiTiet = @ChiTiet, HinhAnh = @HinhAnh WHERE MaSP = @MaSP";
                using (var connection = new SqlConnection(DataProvider.ChuoiKetNoi))
                using (var cmd = new SqlCommand(sqlEdit, connection))
                {
                    cmd.Parameters.AddWithValue("@TenSP", TxtTenSP.Text);
                    cmd.Parameters.AddWithValue("@DonViTinh", TxtDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@DonGia", TxtDonGia.Text);
                    cmd.Parameters.AddWithValue("@ChiTiet", txtSanPham.Text);
                    cmd.Parameters.AddWithValue("@HinhAnh", pbHinhAnh.Image != null ? ImageToByteArray(pbHinhAnh.Image) : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaSP", TxtMaSP.Text);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully.");
                }
                isEdit = false;
            }
            else
            {
                var sqlInsert = "INSERT INTO SanPham (TenSP, DonViTinh, DonGia, ChiTiet, HinhAnh) VALUES (@TenSP, @DonViTinh, @DonGia, @ChiTiet, @HinhAnh)";
                using (var connection = new SqlConnection(DataProvider.ChuoiKetNoi))
                using (var cmd = new SqlCommand(sqlInsert, connection))
                {
                    cmd.Parameters.AddWithValue("@TenSP", TxtTenSP.Text);
                    cmd.Parameters.AddWithValue("@DonViTinh", TxtDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@DonGia", TxtDonGia.Text);
                    cmd.Parameters.AddWithValue("@ChiTiet", txtSanPham.Text);
                    cmd.Parameters.AddWithValue("@HinhAnh", pbHinhAnh.Image != null ? ImageToByteArray(pbHinhAnh.Image) : (object)DBNull.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added successfully.");
                }
            }

            LoadSanPham();
            SetEnable(false);
        }

        private object ImageToByteArray(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            isEdit = false;
            SetEnable(false);
        }

        private void BtnTaiLai_Click(object sender, EventArgs e)
        {
            LoadSanPham();

        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (TxtMaSP.Text == string.Empty)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var traloi = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                var sqlDelete = $"DELETE FROM SanPham WHERE MaSP = '{TxtMaSP.Text}'";
                if (DataProvider.TruyVanXuLyDuLieu(sqlDelete))
                {
                    LoadSanPham();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại");
                }
            }
        }

        private void pbHinhAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            if (open.ShowDialog() == DialogResult.OK)
            {
                pbHinhAnh.Image = Image.FromFile(open.FileName);
                this.Text = open.FileName;
            }
        }

        private void btnSoLuongSanPham_Click(object sender, EventArgs e)
        {

        }
    }
}
