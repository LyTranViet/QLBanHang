using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmDMThanhPho : Form
    {
        private FrmMain formMain;
        public FrmDMThanhPho(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        public FrmDMThanhPho()
        {
            InitializeComponent();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadThanhPho();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(255, 248, 225), // Be nhạt
                Color.FromArgb(255, 204, 153), // Cam nhạt đậm hơn (nổi bật hơn)
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void LoadThanhPho()
        {
            dgvDMThanhPho.DataSource = DataProvider.TruyVanLayDuLieu("SELECT * FROM ThanhPho");

        }

        private void btnThemThanhPho_Click(object sender, EventArgs e)
        {
            txtTenThanhPho.Enabled = false;
            txtTenThanhPho.Clear();
            txtTenThanhPho.Focus();
        }

        private void btnXoaThanhPho_Click(object sender, EventArgs e)
        {
            if (dgvDMThanhPho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thành phố cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maThanhPho = Convert.ToInt32(dgvDMThanhPho.SelectedRows[0].Cells[0].Value);

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa thành phố này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            string sql = $"DELETE FROM ThanhPho WHERE MaThanhPho = {maThanhPho}";

            try
            {
                DataProvider.TruyVanLayDuLieu(sql);
                LoadThanhPho();
                MessageBox.Show("Xóa thành phố thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa thành phố: {ex.Message}", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuuThanhPho_Click(object sender, EventArgs e)
        {
            string tenThanhPho = txtTenThanhPho.Text.Trim(); // txtTenThanhPho là TextBox nhập tên thành phố

            if (string.IsNullOrEmpty(tenThanhPho))
            {
                MessageBox.Show("Vui lòng nhập mã và tên thành phố!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Câu lệnh SQL để thêm thành phố mới (không cần chỉ định giá trị cho MaThanhPho, vì nó là cột IDENTITY)
            string sql = $"INSERT INTO ThanhPho (TenThanhPho) VALUES ('{tenThanhPho}')";

            // Thực thi câu lệnh SQL
            DataProvider.TruyVanLayDuLieu(sql);

            // Làm mới danh sách thành phố
            LoadThanhPho();

            // Thông báo thành công
            MessageBox.Show("Thêm thành phố thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void txtTenThanhPho_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
