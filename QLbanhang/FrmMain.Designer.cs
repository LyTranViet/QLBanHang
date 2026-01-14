using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace QLbanhang
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolStrip1 = new ToolStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            MnuDangNhap = new ToolStripMenuItem();
            MnuDangXuat = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            danhMụcToolStripMenuItem = new ToolStripMenuItem();
            thànhPhốToolStripMenuItem = new ToolStripMenuItem();
            nhânViênToolStripMenuItem = new ToolStripMenuItem();
            MnuDanhMucKhachHang = new ToolStripMenuItem();
            sảnPhẩmToolStripMenuItem = new ToolStripMenuItem();
            khoHàngToolStripMenuItem = new ToolStripMenuItem();
            nhàCungCấpToolStripMenuItem = new ToolStripMenuItem();
            hóaToolStripMenuItem = new ToolStripMenuItem();
            MnuLapHoaDon = new ToolStripMenuItem();
            chiTiếtHóaĐơnToolStripMenuItem = new ToolStripMenuItem();
            thanhToánToolStripMenuItem = new ToolStripMenuItem();
            phiếuNhậpToolStripMenuItem = new ToolStripMenuItem();
            phiếuXuấtToolStripMenuItem = new ToolStripMenuItem();
            tìmKiếmToolStripMenuItem = new ToolStripMenuItem();
            MnuTimKiemKhachHang = new ToolStripMenuItem();
            sảnPhẩmToolStripMenuItem1 = new ToolStripMenuItem();
            đơnHàngToolStripMenuItem = new ToolStripMenuItem();
            nguyênLiệuToolStripMenuItem = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem = new ToolStripMenuItem();
            hướngDẫnSửDụngToolStripMenuItem = new ToolStripMenuItem();
            giớiThiệuChươngTrìnhToolStripMenuItem = new ToolStripMenuItem();
            quảnLýToolStripMenuItem = new ToolStripMenuItem();
            MnuQuanLyKhachHang = new ToolStripMenuItem();
            doanhThuToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            LblDongHo = new ToolStripStatusLabel();
            LblHoTenNhanVien = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            picLogo = new PictureBox();
            lblTitle = new Label();
            panelHeader = new Panel();
            panelHuongDan = new Panel();
            rtbHuongDan = new RichTextBox();
            btnDongHuongDan = new Button();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelHeader.SuspendLayout();
            panelHuongDan.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.BackColor = Color.FromArgb(255, 215, 128);
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, danhMụcToolStripMenuItem, hóaToolStripMenuItem, tìmKiếmToolStripMenuItem, trợGiúpToolStripMenuItem, quảnLýToolStripMenuItem });
            toolStrip1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            toolStrip1.Location = new Point(0, 119);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(191, 989);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MnuDangNhap, MnuDangXuat, thoátToolStripMenuItem });
            hệThốngToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            hệThốngToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            hệThốngToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(189, 32);
            hệThốngToolStripMenuItem.Text = "⚙️ Hệ Thống";
            // 
            // MnuDangNhap
            // 
            MnuDangNhap.BackColor = Color.DarkGoldenrod;
            MnuDangNhap.Font = new Font("Segoe UI", 12F);
            MnuDangNhap.ForeColor = Color.White;
            MnuDangNhap.Name = "MnuDangNhap";
            MnuDangNhap.ShowShortcutKeys = false;
            MnuDangNhap.Size = new Size(247, 32);
            MnuDangNhap.Text = "🔑Đăng Nhập";
            MnuDangNhap.Click += MnuDangNhap_Click;
            // 
            // MnuDangXuat
            // 
            MnuDangXuat.BackColor = Color.DarkGoldenrod;
            MnuDangXuat.Font = new Font("Segoe UI", 12F);
            MnuDangXuat.ForeColor = Color.White;
            MnuDangXuat.Name = "MnuDangXuat";
            MnuDangXuat.Size = new Size(247, 32);
            MnuDangXuat.Text = "❌Đăng Xuất";
            MnuDangXuat.Click += MnuDangXuat_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            thoátToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            thoátToolStripMenuItem.ForeColor = Color.White;
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            thoátToolStripMenuItem.Size = new Size(247, 32);
            thoátToolStripMenuItem.Text = "⏏️Thoát";
            thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;
            // 
            // danhMụcToolStripMenuItem
            // 
            danhMụcToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            danhMụcToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { thànhPhốToolStripMenuItem, nhânViênToolStripMenuItem, MnuDanhMucKhachHang, sảnPhẩmToolStripMenuItem, khoHàngToolStripMenuItem, nhàCungCấpToolStripMenuItem });
            danhMụcToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            danhMụcToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            danhMụcToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            danhMụcToolStripMenuItem.Name = "danhMụcToolStripMenuItem";
            danhMụcToolStripMenuItem.Size = new Size(189, 32);
            danhMụcToolStripMenuItem.Text = "📋 Danh Mục";
            // 
            // thànhPhốToolStripMenuItem
            // 
            thànhPhốToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            thànhPhốToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            thànhPhốToolStripMenuItem.ForeColor = Color.White;
            thànhPhốToolStripMenuItem.Name = "thànhPhốToolStripMenuItem";
            thànhPhốToolStripMenuItem.Size = new Size(245, 32);
            thànhPhốToolStripMenuItem.Text = "🏙️Thành Phố ";
            thànhPhốToolStripMenuItem.Click += thànhPhốToolStripMenuItem_Click;
            // 
            // nhânViênToolStripMenuItem
            // 
            nhânViênToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            nhânViênToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            nhânViênToolStripMenuItem.ForeColor = Color.White;
            nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            nhânViênToolStripMenuItem.Size = new Size(245, 32);
            nhânViênToolStripMenuItem.Text = "👥Nhân Viên";
            nhânViênToolStripMenuItem.Click += nhânViênToolStripMenuItem_Click;
            // 
            // MnuDanhMucKhachHang
            // 
            MnuDanhMucKhachHang.BackColor = Color.DarkGoldenrod;
            MnuDanhMucKhachHang.Font = new Font("Segoe UI", 12F);
            MnuDanhMucKhachHang.ForeColor = Color.White;
            MnuDanhMucKhachHang.Name = "MnuDanhMucKhachHang";
            MnuDanhMucKhachHang.Size = new Size(245, 32);
            MnuDanhMucKhachHang.Text = "\U0001f9d1‍\U0001f91d‍\U0001f9d1Khách Hàng";
            MnuDanhMucKhachHang.Click += MnuDanhMucKhachHang_Click;
            // 
            // sảnPhẩmToolStripMenuItem
            // 
            sảnPhẩmToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            sảnPhẩmToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            sảnPhẩmToolStripMenuItem.ForeColor = Color.White;
            sảnPhẩmToolStripMenuItem.Name = "sảnPhẩmToolStripMenuItem";
            sảnPhẩmToolStripMenuItem.Size = new Size(245, 32);
            sảnPhẩmToolStripMenuItem.Text = "📦Sản Phẩm";
            sảnPhẩmToolStripMenuItem.Click += sảnPhẩmToolStripMenuItem_Click;
            // 
            // khoHàngToolStripMenuItem
            // 
            khoHàngToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            khoHàngToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            khoHàngToolStripMenuItem.ForeColor = Color.White;
            khoHàngToolStripMenuItem.Name = "khoHàngToolStripMenuItem";
            khoHàngToolStripMenuItem.Size = new Size(245, 32);
            khoHàngToolStripMenuItem.Text = "🛠️Nguyên liệu";
            khoHàngToolStripMenuItem.Click += khoHàngToolStripMenuItem_Click;
            // 
            // nhàCungCấpToolStripMenuItem
            // 
            nhàCungCấpToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            nhàCungCấpToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            nhàCungCấpToolStripMenuItem.ForeColor = Color.White;
            nhàCungCấpToolStripMenuItem.Name = "nhàCungCấpToolStripMenuItem";
            nhàCungCấpToolStripMenuItem.Size = new Size(245, 32);
            nhàCungCấpToolStripMenuItem.Text = "🏭Nhà cung cấp";
            nhàCungCấpToolStripMenuItem.Click += nhàCungCấpToolStripMenuItem_Click;
            // 
            // hóaToolStripMenuItem
            // 
            hóaToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            hóaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MnuLapHoaDon, chiTiếtHóaĐơnToolStripMenuItem, thanhToánToolStripMenuItem, phiếuNhậpToolStripMenuItem, phiếuXuấtToolStripMenuItem });
            hóaToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            hóaToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            hóaToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            hóaToolStripMenuItem.Name = "hóaToolStripMenuItem";
            hóaToolStripMenuItem.Size = new Size(189, 32);
            hóaToolStripMenuItem.Text = "📜 Hóa Đơn";
            hóaToolStripMenuItem.Click += hóaToolStripMenuItem_Click;
            // 
            // MnuLapHoaDon
            // 
            MnuLapHoaDon.BackColor = Color.DarkGoldenrod;
            MnuLapHoaDon.Font = new Font("Segoe UI", 12F);
            MnuLapHoaDon.ForeColor = Color.White;
            MnuLapHoaDon.Name = "MnuLapHoaDon";
            MnuLapHoaDon.Size = new Size(273, 32);
            MnuLapHoaDon.Text = "\U0001f9feLập Hóa Đơn";
            MnuLapHoaDon.Click += MnuLapHoaDon_Click;
            // 
            // chiTiếtHóaĐơnToolStripMenuItem
            // 
            chiTiếtHóaĐơnToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            chiTiếtHóaĐơnToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            chiTiếtHóaĐơnToolStripMenuItem.ForeColor = Color.White;
            chiTiếtHóaĐơnToolStripMenuItem.Name = "chiTiếtHóaĐơnToolStripMenuItem";
            chiTiếtHóaĐơnToolStripMenuItem.Size = new Size(273, 32);
            chiTiếtHóaĐơnToolStripMenuItem.Text = "📋Chi Tiết Hóa Đơn";
            chiTiếtHóaĐơnToolStripMenuItem.Click += chiTiếtHóaĐơnToolStripMenuItem_Click;
            // 
            // thanhToánToolStripMenuItem
            // 
            thanhToánToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            thanhToánToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            thanhToánToolStripMenuItem.ForeColor = Color.White;
            thanhToánToolStripMenuItem.Name = "thanhToánToolStripMenuItem";
            thanhToánToolStripMenuItem.Size = new Size(273, 32);
            thanhToánToolStripMenuItem.Text = "💳Thanh Toán";
            thanhToánToolStripMenuItem.Click += thanhToánToolStripMenuItem_Click;
            // 
            // phiếuNhậpToolStripMenuItem
            // 
            phiếuNhậpToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            phiếuNhậpToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            phiếuNhậpToolStripMenuItem.ForeColor = Color.White;
            phiếuNhậpToolStripMenuItem.Name = "phiếuNhậpToolStripMenuItem";
            phiếuNhậpToolStripMenuItem.Size = new Size(273, 32);
            phiếuNhậpToolStripMenuItem.Text = "📥Phiếu Nhập";
            phiếuNhậpToolStripMenuItem.Click += phiếuNhậpToolStripMenuItem_Click;
            // 
            // phiếuXuấtToolStripMenuItem
            // 
            phiếuXuấtToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            phiếuXuấtToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            phiếuXuấtToolStripMenuItem.ForeColor = Color.White;
            phiếuXuấtToolStripMenuItem.Name = "phiếuXuấtToolStripMenuItem";
            phiếuXuấtToolStripMenuItem.Size = new Size(273, 32);
            phiếuXuấtToolStripMenuItem.Text = "📤Phiếu Xuất";
            phiếuXuấtToolStripMenuItem.Click += phiếuXuấtToolStripMenuItem_Click;
            // 
            // tìmKiếmToolStripMenuItem
            // 
            tìmKiếmToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            tìmKiếmToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MnuTimKiemKhachHang, sảnPhẩmToolStripMenuItem1, đơnHàngToolStripMenuItem, nguyênLiệuToolStripMenuItem });
            tìmKiếmToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            tìmKiếmToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            tìmKiếmToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
            tìmKiếmToolStripMenuItem.Size = new Size(189, 32);
            tìmKiếmToolStripMenuItem.Text = "🔍 Tìm Kiếm";
            // 
            // MnuTimKiemKhachHang
            // 
            MnuTimKiemKhachHang.BackColor = Color.DarkGoldenrod;
            MnuTimKiemKhachHang.Font = new Font("Segoe UI", 12F);
            MnuTimKiemKhachHang.ForeColor = Color.White;
            MnuTimKiemKhachHang.Name = "MnuTimKiemKhachHang";
            MnuTimKiemKhachHang.Size = new Size(227, 32);
            MnuTimKiemKhachHang.Text = "\U0001f9d1‍\U0001f91d‍\U0001f9d1Khách hàng";
            MnuTimKiemKhachHang.Click += MnuTimKiemKhachHang_Click;
            // 
            // sảnPhẩmToolStripMenuItem1
            // 
            sảnPhẩmToolStripMenuItem1.BackColor = Color.DarkGoldenrod;
            sảnPhẩmToolStripMenuItem1.Font = new Font("Segoe UI", 12F);
            sảnPhẩmToolStripMenuItem1.ForeColor = Color.White;
            sảnPhẩmToolStripMenuItem1.Name = "sảnPhẩmToolStripMenuItem1";
            sảnPhẩmToolStripMenuItem1.Size = new Size(227, 32);
            sảnPhẩmToolStripMenuItem1.Text = "📦Sản Phẩm";
            sảnPhẩmToolStripMenuItem1.Click += sảnPhẩmToolStripMenuItem1_Click;
            // 
            // đơnHàngToolStripMenuItem
            // 
            đơnHàngToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            đơnHàngToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            đơnHàngToolStripMenuItem.ForeColor = Color.White;
            đơnHàngToolStripMenuItem.Name = "đơnHàngToolStripMenuItem";
            đơnHàngToolStripMenuItem.Size = new Size(227, 32);
            đơnHàngToolStripMenuItem.Text = "\U0001f6d2Đơn hàng";
            đơnHàngToolStripMenuItem.Click += đơnHàngToolStripMenuItem_Click;
            // 
            // nguyênLiệuToolStripMenuItem
            // 
            nguyênLiệuToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            nguyênLiệuToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            nguyênLiệuToolStripMenuItem.ForeColor = Color.White;
            nguyênLiệuToolStripMenuItem.Name = "nguyênLiệuToolStripMenuItem";
            nguyênLiệuToolStripMenuItem.Size = new Size(227, 32);
            nguyênLiệuToolStripMenuItem.Text = "🏬Kho hàng";
            nguyênLiệuToolStripMenuItem.Click += nguyênLiệuToolStripMenuItem_Click;
            // 
            // trợGiúpToolStripMenuItem
            // 
            trợGiúpToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            trợGiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hướngDẫnSửDụngToolStripMenuItem, giớiThiệuChươngTrìnhToolStripMenuItem });
            trợGiúpToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            trợGiúpToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            trợGiúpToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            trợGiúpToolStripMenuItem.Size = new Size(189, 32);
            trợGiúpToolStripMenuItem.Text = "❓ Trợ Giúp";
            // 
            // hướngDẫnSửDụngToolStripMenuItem
            // 
            hướngDẫnSửDụngToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            hướngDẫnSửDụngToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            hướngDẫnSửDụngToolStripMenuItem.ForeColor = Color.White;
            hướngDẫnSửDụngToolStripMenuItem.Name = "hướngDẫnSửDụngToolStripMenuItem";
            hướngDẫnSửDụngToolStripMenuItem.Size = new Size(335, 32);
            hướngDẫnSửDụngToolStripMenuItem.Text = "📘Hướng Dẫn Sử Dụng";
            hướngDẫnSửDụngToolStripMenuItem.Click += hướngDẫnSửDụngToolStripMenuItem_Click;
            // 
            // giớiThiệuChươngTrìnhToolStripMenuItem
            // 
            giớiThiệuChươngTrìnhToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            giớiThiệuChươngTrìnhToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            giớiThiệuChươngTrìnhToolStripMenuItem.ForeColor = Color.White;
            giớiThiệuChươngTrìnhToolStripMenuItem.Name = "giớiThiệuChươngTrìnhToolStripMenuItem";
            giớiThiệuChươngTrìnhToolStripMenuItem.Size = new Size(335, 32);
            giớiThiệuChươngTrìnhToolStripMenuItem.Text = "ℹ️Giới Thiệu Chương Trình";
            giớiThiệuChươngTrìnhToolStripMenuItem.Click += giớiThiệuChươngTrìnhToolStripMenuItem_Click;
            // 
            // quảnLýToolStripMenuItem
            // 
            quảnLýToolStripMenuItem.BackColor = Color.FromArgb(255, 215, 128);
            quảnLýToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MnuQuanLyKhachHang, doanhThuToolStripMenuItem });
            quảnLýToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            quảnLýToolStripMenuItem.ForeColor = Color.FromArgb(101, 67, 33);
            quảnLýToolStripMenuItem.Margin = new Padding(0, 50, 0, 0);
            quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            quảnLýToolStripMenuItem.Size = new Size(189, 32);
            quảnLýToolStripMenuItem.Text = "👤 Quản Lý";
            quảnLýToolStripMenuItem.Click += quảnLýToolStripMenuItem_Click;
            // 
            // MnuQuanLyKhachHang
            // 
            MnuQuanLyKhachHang.BackColor = Color.DarkGoldenrod;
            MnuQuanLyKhachHang.Font = new Font("Segoe UI", 12F);
            MnuQuanLyKhachHang.ForeColor = Color.White;
            MnuQuanLyKhachHang.Name = "MnuQuanLyKhachHang";
            MnuQuanLyKhachHang.Size = new Size(230, 32);
            MnuQuanLyKhachHang.Text = "\U0001f9d1‍\U0001f91d‍\U0001f9d1Khách Hàng";
            MnuQuanLyKhachHang.Click += MnuQuanLyKhachHang_Click;
            // 
            // doanhThuToolStripMenuItem
            // 
            doanhThuToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            doanhThuToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            doanhThuToolStripMenuItem.ForeColor = Color.White;
            doanhThuToolStripMenuItem.Name = "doanhThuToolStripMenuItem";
            doanhThuToolStripMenuItem.Size = new Size(230, 32);
            doanhThuToolStripMenuItem.Text = "📈Doanh thu";
            doanhThuToolStripMenuItem.Click += doanhThuToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(245, 245, 220);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { LblDongHo, LblHoTenNhanVien });
            statusStrip1.Location = new Point(0, 669);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1350, 29);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // LblDongHo
            // 
            LblDongHo.Font = new Font("Segoe UI", 10F);
            LblDongHo.ForeColor = Color.FromArgb(101, 67, 33);
            LblDongHo.Name = "LblDongHo";
            LblDongHo.Size = new Size(0, 23);
            // 
            // LblHoTenNhanVien
            // 
            LblHoTenNhanVien.Font = new Font("Segoe UI", 10F);
            LblHoTenNhanVien.ForeColor = Color.FromArgb(101, 67, 33);
            LblHoTenNhanVien.Name = "LblHoTenNhanVien";
            LblHoTenNhanVien.Size = new Size(143, 23);
            LblHoTenNhanVien.Text = "Chưa Đăng Nhập";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(191, 126);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 4;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(101, 67, 33);
            lblTitle.Location = new Point(637, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(525, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ QUÁN CÀ PHÊ";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 190, 80);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(188, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(3000, 126);
            panelHeader.TabIndex = 7;
            // 
            // panelHuongDan
            // 
            panelHuongDan.BackColor = Color.FromArgb(139, 69, 19);
            panelHuongDan.BorderStyle = BorderStyle.FixedSingle;
            panelHuongDan.Controls.Add(rtbHuongDan);
            panelHuongDan.Controls.Add(btnDongHuongDan);
            panelHuongDan.Location = new Point(194, 132);
            panelHuongDan.Name = "panelHuongDan";
            panelHuongDan.Size = new Size(597, 830);
            panelHuongDan.TabIndex = 0;
            panelHuongDan.Visible = false;
            // 
            // rtbHuongDan
            // 
            rtbHuongDan.BackColor = Color.FromArgb(255, 218, 185);
            rtbHuongDan.BorderStyle = BorderStyle.FixedSingle;
            rtbHuongDan.Font = new Font("Verdana", 10F);
            rtbHuongDan.ForeColor = Color.FromArgb(101, 67, 33);
            rtbHuongDan.Location = new Point(12, 12);
            rtbHuongDan.Name = "rtbHuongDan";
            rtbHuongDan.ReadOnly = true;
            rtbHuongDan.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbHuongDan.Size = new Size(576, 770);
            rtbHuongDan.TabIndex = 0;
            rtbHuongDan.Text = "";
            // 
            // btnDongHuongDan
            // 
            btnDongHuongDan.BackColor = Color.FromArgb(255, 218, 185);
            btnDongHuongDan.FlatStyle = FlatStyle.Flat;
            btnDongHuongDan.Font = new Font("Verdana", 10F, FontStyle.Bold);
            btnDongHuongDan.ForeColor = Color.FromArgb(101, 67, 33);
            btnDongHuongDan.Location = new Point(488, 795);
            btnDongHuongDan.Name = "btnDongHuongDan";
            btnDongHuongDan.Size = new Size(100, 34);
            btnDongHuongDan.TabIndex = 1;
            btnDongHuongDan.Text = "Đóng";
            btnDongHuongDan.UseVisualStyleBackColor = false;
            btnDongHuongDan.Click += btnDongHuongDan_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 215, 128);
            ClientSize = new Size(1350, 698);
            Controls.Add(panelHuongDan);
            Controls.Add(picLogo);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(panelHeader);
            IsMdiContainer = true;
            Name = "FrmMain";
            Text = "Khánh Coffee";
            Load += FrmMain_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelHuongDan.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem MnuDangNhap;
        private ToolStripMenuItem MnuDangXuat;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStripMenuItem danhMụcToolStripMenuItem;
        private ToolStripMenuItem thànhPhốToolStripMenuItem;
        private ToolStripMenuItem nhânViênToolStripMenuItem;
        private ToolStripMenuItem MnuDanhMucKhachHang;
        private ToolStripMenuItem sảnPhẩmToolStripMenuItem;
        private ToolStripMenuItem khoHàngToolStripMenuItem;
        private ToolStripMenuItem nhàCungCấpToolStripMenuItem;
        private ToolStripMenuItem hóaToolStripMenuItem;
        private ToolStripMenuItem MnuLapHoaDon;
        private ToolStripMenuItem chiTiếtHóaĐơnToolStripMenuItem;
        private ToolStripMenuItem thanhToánToolStripMenuItem;
        private ToolStripMenuItem phiếuNhậpToolStripMenuItem;
        private ToolStripMenuItem phiếuXuấtToolStripMenuItem;
        private ToolStripMenuItem tìmKiếmToolStripMenuItem;
        private ToolStripMenuItem MnuTimKiemKhachHang;
        private ToolStripMenuItem sảnPhẩmToolStripMenuItem1;
        private ToolStripMenuItem đơnHàngToolStripMenuItem;
        private ToolStripMenuItem nguyênLiệuToolStripMenuItem;
        private ToolStripMenuItem trợGiúpToolStripMenuItem;
        private ToolStripMenuItem hướngDẫnSửDụngToolStripMenuItem;
        private ToolStripMenuItem giớiThiệuChươngTrìnhToolStripMenuItem;
        private ToolStripMenuItem quảnLýToolStripMenuItem;
        private ToolStripMenuItem MnuQuanLyKhachHang;
        private ToolStripMenuItem doanhThuToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel LblDongHo;
        private ToolStripStatusLabel LblHoTenNhanVien;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox picLogo;
        private Label lblTitle;
        private Panel panelContainer;
        private Panel panelHeader;
        private Panel panelHuongDan;
        private RichTextBox rtbHuongDan;
        private Button btnDongHuongDan;
    }
}