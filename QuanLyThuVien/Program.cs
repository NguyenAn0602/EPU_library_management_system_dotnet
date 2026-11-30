using System;
using System.Windows.Forms;
using QuanLyThuVien.GUI;

namespace QuanLyThuVien
{
    internal static class Program
    {
        /// <summary>
        /// Điểm khởi chạy chính (Main entry point) của ứng dụng.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Khởi chạy ứng dụng bắt đầu từ Màn hình Đăng nhập (frmLogin)
            Application.Run(new frmLogin());
        }
    }
}