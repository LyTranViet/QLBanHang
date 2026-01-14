using PaymentApp;

namespace QLbanhang
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new FrmQuanLyKhachHang());
            //Application.Run(new FrmCongThuc());
            Application.Run(new FrmMain());
            //Application.Run(new FrnDMQuanLyNhanVien());
            //Application.Run(new FrmPhieuNhap());
        }
    }
}