using System;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class TaiKhoanBUS
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();

        public (bool IsSuccess, string Message, TaiKhoanDTO Account) XuLyDangNhap(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return (false, "Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", null);
            }

            try
            {
                TaiKhoanDTO tk = dal.KiemTraDangNhap(username.Trim(), password);
                if (tk != null)
                {
                    // Lưu vết vào Session dùng chung cho toàn ứng dụng
                    UserSession.TenDangNhap = tk.TenDangNhap;
                    UserSession.Role = tk.Role;
                    UserSession.MaNV = tk.MaNV;

                    return (true, "Đăng nhập thành công!", tk);
                }
                else
                {
                    return (false, "Tên đăng nhập hoặc mật khẩu không đúng!", null);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}