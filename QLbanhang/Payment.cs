using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PaymentApp
{
    public partial class Payment: Form
    {
        public Payment()
        {
            InitializeComponent();
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            lstCardType.SelectedIndex = 0;

            var currentYear = DateTime.Now.Year;
            for(int i = 0;i < 5; i++)
            {
                cboExpirationYear.Items.Add(currentYear + i);
            }

        }

        void EnableControls(bool enable = true)
        {
            lstCardType.Enabled = enable;
            txtCardNumber.Enabled = enable;
            cboExpirationMonth.Enabled = enable;
            cboExpirationYear.Enabled = enable;
        }

        private void Billing_CheckedChanged(object sender, EventArgs e)

        {
            if (radCreditCard.Checked)
            {
                EnableControls(true);
            }
            else
            {
                EnableControls(false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
        private bool IsValidData()
        {
            if (radCreditCard.Checked)
            {
                if (lstCardType.SelectedIndex == -1)
                {
                    MessageBox.Show("Bạn phải chọn loại thẻ tín dụng.", "Lỗi nhập liệu");
                    lstCardType.Focus();
                    return false;
                }
                if (txtCardNumber.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập số thẻ tín dụng.", "Lỗi nhập liệu");
                    txtCardNumber.Focus();
                    return false;
                }
                if (cboExpirationMonth.SelectedIndex == 0)
                {
                    MessageBox.Show("Bạn phải chọn tháng hết hạn.", "Lỗi nhập liệu");
                    cboExpirationMonth.Focus();
                    return false;
                }
                if (cboExpirationYear.SelectedIndex == 0)
                {
                    MessageBox.Show("Bạn phải chọn năm hết hạn.", "Lỗi nhập liệu");
                    cboExpirationYear.Focus();
                    return false;
                }
            }
            return true;
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!IsValidData())
            {
                return;
            }
            string msg = string.Empty;
            if (radCreditCard.Checked)
            {
                msg += "Thanh toán qua thẻ tín dụng.\n\n\nLoại thẻ: " +
                    lstCardType.Text + "\n\n\nSố thẻ: " +
                    txtCardNumber.Text + "\nNgày hết hạn: " +
                    cboExpirationMonth.Text + "/" +
                    cboExpirationYear.Text + " \n";
            }
            else
            {
                msg += "Gửi hóa đơn cho khách hàng.\n\n";
            }
            msg += "Thanh toán mặc định: " + (chkDefaultBilling.Checked ? "Có" : "Không");
            this.Tag = msg;

            this.DialogResult = DialogResult.OK;
        }
    }
}
