namespace QuanLyThuVien.DTO
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string Role { get; set; }
        public string MaNV { get; set; }

        public TaiKhoanDTO() { }
        public TaiKhoanDTO(string tenDangNhap, string matKhau, string role, string maNV)
        {
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            Role = role;
            MaNV = maNV;
        }
    }
}