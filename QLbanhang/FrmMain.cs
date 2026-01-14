using PaymentApp;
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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            try
            {
                picLogo.Image = Image.FromFile("Coffee Shop.png");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message);
            }


        }

        private void MnuDanhMucKhachHang_Click(object sender, EventArgs e)
        {
            var f = new FrmQuanLyKhachHang();
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 15;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void MnuTimKiemKhachHang_Click(object sender, EventArgs e)
        {
            var f = new FrmTimKiemKhachHang();
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            LblDongHo.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void MnuQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            var f = new FrmQuanLyKhachHang();
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            PhanQuyen();

        }


        public bool DaDangNhap { get; set; } = false;
        public string HoTenNhanVien { get; set; }
        public string MaNV { get; set; }
        public VaiTro Quyen { get; set; }
        public void PhanQuyen()
        {
            MnuQuanLyKhachHang.Enabled = DaDangNhap;
            MnuDangXuat.Enabled = DaDangNhap;
            MnuDangNhap.Enabled = !DaDangNhap;
            LblHoTenNhanVien.Text = DaDangNhap ? $"Xin chào: {HoTenNhanVien}" : "Chưa Đăng Nhập";

            MnuLapHoaDon.Enabled = DaDangNhap;
            danhMụcToolStripMenuItem.Visible = true;
            hóaToolStripMenuItem.Visible = true;
            tìmKiếmToolStripMenuItem.Visible = true;
            quảnLýToolStripMenuItem.Visible = true;
            if (!DaDangNhap)
            {

                MnuDangXuat.Enabled = false;
                danhMụcToolStripMenuItem.Visible = false;
                hóaToolStripMenuItem.Visible = false;
                tìmKiếmToolStripMenuItem.Visible = false;
                quảnLýToolStripMenuItem.Visible = false;

                return;
            }
            switch (Quyen)
            {
                case VaiTro.NhanVienBanHang:
                    thànhPhốToolStripMenuItem.Visible = false;
                    nhânViênToolStripMenuItem.Visible = false;
                    sảnPhẩmToolStripMenuItem.Visible = false;
                    khoHàngToolStripMenuItem.Visible = false;
                    nhàCungCấpToolStripMenuItem.Visible = false;
                    phiếuNhậpToolStripMenuItem.Visible = false;
                    phiếuXuấtToolStripMenuItem.Visible = false;
                    quảnLýToolStripMenuItem.Visible = false;
                    break;

                case VaiTro.NhanVienKho:
                    thànhPhốToolStripMenuItem.Visible = false;
                    nhânViênToolStripMenuItem.Visible = false;
                    sảnPhẩmToolStripMenuItem.Visible = false;
                    quảnLýToolStripMenuItem.Visible = false;
                    MnuLapHoaDon.Visible = false;
                    chiTiếtHóaĐơnToolStripMenuItem.Visible = false;
                    thanhToánToolStripMenuItem.Visible = false;
                    tìmKiếmToolStripMenuItem.Visible = false;
                    MnuDanhMucKhachHang.Visible = false;
                    break;

                case VaiTro.NhanVienKeToan:
                    danhMụcToolStripMenuItem.Visible = false;
                    hóaToolStripMenuItem.Visible = false;
                    break;

                case VaiTro.QuanTri:
                    break;
            }
        }

        private void MnuDangNhap_Click(object sender, EventArgs e)
        {
            var f = new FrmLogin(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void MnuDangXuat_Click(object sender, EventArgs e)
        {
            DaDangNhap = false;
            HoTenNhanVien = string.Empty;
            PhanQuyen();

            foreach (var form in MdiChildren)
            {
                if (form is FrmQuanLyKhachHang || form is FrmLapHoaDon)
                {
                    form.Close();
                }
            }
        }

        private void MnuLapHoaDon_Click(object sender, EventArgs e)
        {
            var f = new FrmLapHoaDon(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void MnuCauHinhHeThong_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void thànhPhốToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmDMThanhPho(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrnDMQuanLyNhanVien(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmDMSanPham(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void sảnPhẩmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var f = new FrmMenu(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void khoHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmDMNguyenLieu(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void đơnHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmTimKiemHoaDon(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void thanhToánToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Customer(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void chiTiếtHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmTimKiemHoaDon(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmDMNhaCungCap(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void phiếuNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmPhieuNhap(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void phiếuXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmPhieuXuat(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void hóaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmDoanhThu(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void danhMụcToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void OpenChildForm()
        {
            var childForm = new Form();
            childForm.MdiParent = this; // Gán FrmMain làm MDI parent
            childForm.StartPosition = FormStartPosition.Manual; // Cho phép định vị trí thủ công

            // Tính toán vị trí để form con nằm giữa và ngay phía trên timer1
            int x = (this.ClientSize.Width - childForm.Width) / 2; // Căn giữa theo chiều ngang
            int y = this.ClientSize.Height - childForm.Height - statusStrip1.Height - 10; // Căn trên timer1, cách 10px

            childForm.Location = new Point(x, y); // Đặt vị trí
            childForm.Size = new Size(500, 400); // Kích thước form con (nếu cần)
            childForm.Show();

        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nguyênLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FrmKhoHang(this);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.Manual;

            // Tính toán vị trí
            int x = (this.ClientSize.Width - f.Width) / 2;
            int y = this.ClientSize.Height - f.Height - statusStrip1.Height - 20;

            f.Location = new Point(x, y);
            f.Show(); ;
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbHuongDan.Text = "☕ Lớp: 22BITV03\n\n" +
                      "Thành viên nhóm:\n" +
                      "- Phan Lê Minh - MSSV: 2200002333\n" +
                      "- Trần Văn Khánh - MSSV: 2200003109\n" +
                      "- Lê Văn Thanh Tùng - MSSV: 2200002925\n" +
                      "- Lý Trần Việt - MSSV: 2200005914\n" +
                      "- Nguyễn Hoàng Nhật Duy - MSSV: 2200001108\n\n" +
                      "📖 Hướng dẫn sử dụng:\n\n" +
                      "1. Đăng nhập và Giao diện chính:\n" +
                      "• Đăng nhập: Thông thường, bạn sẽ cần nhập tên đăng nhập và mật khẩu được cung cấp khi đăng ký hoặc cài đặt phần mềm.\n" +
                      "• Giao diện chính (Dashboard): Sau khi đăng nhập, bạn sẽ thấy giao diện chính. Giao diện này thường hiển thị các thông tin tổng quan như:\n" +
                      "   - Số lượng đơn hàng mới.\n" +
                      "   - Tổng doanh thu trong ngày/tuần/tháng.\n" +
                      "   - Tình trạng bàn (bàn trống, bàn đang phục vụ).\n" +
                      "   - Các thông báo hoặc thống kê nhanh khác.\n" +
                      "   - Các menu chức năng chính thường được đặt ở bên trái, bên trên hoặc dưới màn hình.\n\n" +
                      "2. Quản lý Menu:\n" +
                      "• Thêm/Sửa/Xóa sản phẩm:\n" +
                      "   - Tìm đến mục \"Menu\", \"Sản phẩm\" hoặc tương tự.\n" +
                      "   - Để thêm sản phẩm mới, bạn thường nhấp vào nút \"Thêm mới\" hoặc biểu tượng \"+\". Bạn sẽ cần nhập các thông tin như:\n" +
                      "      + Tên sản phẩm.\n" +
                      "      + Giá bán.\n" +
                      "      + Mã sản phẩm (nếu có).\n" +
                      "      + Danh mục (ví dụ: Cà phê, Nước ép, Đồ ăn vặt).\n" +
                      "      + Hình ảnh (tùy chọn).\n" +
                      "      + Mô tả (tùy chọn).\n" +
                      "   - Để sửa thông tin sản phẩm, chọn sản phẩm cần sửa và nhấp vào nút \"Sửa\" hoặc biểu tượng cây bút.\n" +
                      "   - Để xóa sản phẩm, chọn sản phẩm và nhấp vào nút \"Xóa\" hoặc biểu tượng thùng rác.\n" +
                      "• Quản lý danh mục: Tạo, sửa, xóa các danh mục sản phẩm để dễ dàng quản lý và phân loại.\n" +
                      "• Thiết lập giá và khuyến mãi: Thiết lập giá bán cho từng sản phẩm và tạo các chương trình khuyến mãi (giảm giá theo phần trăm, giảm giá theo số tiền, mua X tặng Y...).\n\n" +
                      "3. Quản lý Bàn:\n" +
                      "• Thiết lập sơ đồ bàn: Tạo sơ đồ các bàn trong quán của bạn (số lượng bàn, vị trí tương đối). Một số phần mềm cho phép bạn tùy chỉnh hình dáng và kích thước bàn.\n" +
                      "• Theo dõi trạng thái bàn: Giao diện thường hiển thị màu sắc khác nhau để biểu thị trạng thái của từng bàn (ví dụ: xanh lá cây - trống, đỏ - đang có khách, vàng - đã thanh toán nhưng chưa dọn).\n" +
                      "• Chuyển bàn, gộp bàn: Một số phần mềm cho phép bạn chuyển khách từ bàn này sang bàn khác hoặc gộp nhiều bàn lại với nhau.\n\n" +
                      "4. Order và Tính tiền:\n" +
                      "• Chọn bàn: Nhấp vào bàn mà khách đang ngồi để bắt đầu order.\n" +
                      "• Gọi món: Duyệt menu sản phẩm và chọn các món khách order. Bạn có thể điều chỉnh số lượng, thêm ghi chú (ví dụ: ít đường, thêm đá).\n" +
                      "• Xác nhận order: Sau khi chọn xong, xác nhận order để in hóa đơn tạm (nếu cần) hoặc chuyển order xuống bếp/bar.\n" +
                      "• Tính tiền: Khi khách yêu cầu thanh toán, chọn bàn và nhấp vào nút \"Tính tiền\". Phần mềm sẽ hiển thị tổng tiền. Bạn có thể áp dụng khuyến mãi (nếu có), chọn hình thức thanh toán (tiền mặt, thẻ, chuyển khoản), và in hóa đơn thanh toán.\n" +
                      "• Quản lý hóa đơn: Xem lại lịch sử các hóa đơn đã thanh toán, in lại hóa đơn (khi cần).\n\n" +
                      "5. Quản lý Kho:\n" +
                      "• Nhập kho: Ghi nhận thông tin các nguyên vật liệu nhập vào (tên, số lượng, đơn vị tính, giá nhập, nhà cung cấp...).\n" +
                      "• Xuất kho: Phần mềm có thể tự động trừ số lượng nguyên vật liệu khi có đơn hàng được tạo. Bạn cũng có thể thực hiện xuất kho thủ công cho các mục đích khác.\n" +
                      "• Kiểm kho: Thực hiện kiểm kê kho định kỳ để đảm bảo số lượng thực tế khớp với số liệu trên phần mềm.\n" +
                      "• Báo cáo tồn kho: Xem báo cáo về số lượng tồn kho của từng nguyên vật liệu, cảnh báo khi số lượng xuống thấp hơn mức cho phép.\n\n" +
                      "6. Quản lý Nhân viên:\n" +
                      "• Thêm/Sửa/Xóa nhân viên: Quản lý thông tin nhân viên (tên, số điện thoại, vai trò, tài khoản đăng nhập...).\n" +
                      "• Phân quyền: Gán quyền truy cập khác nhau cho từng nhân viên (ví dụ: nhân viên order chỉ được gọi món và tính tiền, quản lý có quyền xem báo cáo và cấu hình hệ thống).\n" +
                      "• Theo dõi hiệu suất: Một số phần mềm có thể theo dõi hiệu suất làm việc của nhân viên (số lượng đơn hàng, doanh số...).\n\n" +
                      "7. Báo cáo:\n" +
                      "• Báo cáo doanh thu: Xem các báo cáo về doanh thu theo ngày, tuần, tháng, năm, theo sản phẩm, theo nhân viên...\n" +
                      "• Báo cáo chi phí: Theo dõi các chi phí hoạt động của quán.\n" +
                      "• Báo cáo lợi nhuận: Tính toán lợi nhuận thu được.\n" +
                      "• Báo cáo kho: Xem báo cáo tồn kho, lịch sử nhập xuất kho.\n" +
                      "• Các báo cáo khác: Tùy thuộc vào phần mềm, có thể có các báo cáo khác như báo cáo khách hàng, báo cáo ca làm việc...";

            panelHuongDan.Visible = true;
            panelHuongDan.BringToFront();
        }

        private void giớiThiệuChươngTrìnhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string message = "☕ Lớp: 22BITV03\n\n" +
                    "TÊN NHÓM: NONAME\n\n" +
                    "Thành viên nhóm:\n" +
                    "- Phan Lê Minh - MSSV: 2200002333\n\n" +
                    "- Trần Văn Khánh - MSSV: 2200003109\n\n" +
                    "- Lê Văn Thanh Tùng - MSSV: 2200002925\n\n" +
                    "- Lý Trần Việt - MSSV: 2200005914\n\n" +
                    "- Phạm Văn Chiến - MSSV: 2200002193\n\n" +
                    "- Nguyễn Hoàng Nhật Duy - MSSV: 2200001108\n\n\n" +
                    "•Các tính năng chung của phần mềm quản lý quán cafe:\r\n\r\n•Hầu hết các phần mềm quản lý quán cafe đều cung cấp các tính năng cơ bản sau:\r\n\r\n•Quản lý Menu: Tạo, chỉnh sửa, phân loại sản phẩm, thiết lập giá bán và các chương trình khuyến mãi.\r\n\n•Quản lý Bàn: Thiết lập sơ đồ bàn, theo dõi trạng thái bàn (trống, đang phục vụ, đã thanh toán).\r\n\n•Order và Tính tiền: Thực hiện order nhanh chóng, chính xác, hỗ trợ nhiều hình thức thanh toán, in hóa đơn.\r\n\n•Quản lý Kho: Theo dõi số lượng nguyên vật liệu, cảnh báo khi hết hàng, quản lý nhập xuất kho (tùy phần mềm).\r\n\n•Quản lý Nhân viên: Phân quyền truy cập, theo dõi ca làm việc, tính lương (tùy phần mềm).\r\n\n•Báo cáo: Cung cấp các báo cáo về doanh thu, chi phí, lợi nhuận, sản phẩm bán chạy, hiệu suất nhân viên";
            MessageBox.Show(message, "☕ Giới thiệu chương trình - Quản lý quán cà phê", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDongHuongDan_Click(object sender, EventArgs e)
        {
            panelHuongDan.Visible = false;
        }
    }
}
