using Myusercontrol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLbanhang
{
    public partial class FrmDoanhThu : Form
    {
        private FrmMain formMain;
        public FrmDoanhThu(FrmMain fMain)
        {
            InitializeComponent();
            formMain = fMain;
        }
        public FrmDoanhThu()
        {
            InitializeComponent();
        }

        private void FrmDoanhThu_Load(object sender, EventArgs e)
        {
            cboLoaiThongKe.Items.AddRange(new string[] { "Theo ngày", "Theo tháng", "Theo năm" });
            cboLoaiThongKe.SelectedIndex = 0;
            LoadUserControl(new ucDoanhThuNam());
        }
        private void cboLoaiThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void LoadUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(uc);
        }

        private void cboLoaiThongKe_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            panelContainer.Controls.Clear();

            switch (cboLoaiThongKe.SelectedItem.ToString())
            {
                case "Theo ngày":
                    LoadUserControl(new ucDoanhThuNgay());
                    break;
                case "Theo tháng":
                    LoadUserControl(new ucDoanhThuThang());
                    break;
                case "Theo năm":
                    LoadUserControl(new ucDoanhThuNam());
                    break;
            }
        }
    }
}
