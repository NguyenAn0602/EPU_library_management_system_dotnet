namespace QuanLyThuVien.DTO
{
    public static class UserSession
    {
        public static string TenDangNhap { get; set; }
        public static string Role { get; set; }
        public static string MaNV { get; set; }

        public static void ClearSession()
        {
            TenDangNhap = null;
            Role = null;
            MaNV = null;
        }
    }
}