namespace QuanLyThuVien.DTO
{
    public class SachDTO
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string MaTheLoai { get; set; }
        public string TenTheLoai { get; set; } // Hiển thị trên DataGridView
        public string MaNXB { get; set; }
        public string TenNXB { get; set; }     // Hiển thị trên DataGridView
        public int NamXuatBan { get; set; }
        public int SoLuong { get; set; }
        public string TacGia { get; set; }

        public SachDTO() { }
    }
}