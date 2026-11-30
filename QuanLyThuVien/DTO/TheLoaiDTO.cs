namespace QuanLyThuVien.DTO
{
    public class TheLoaiDTO
    {
        // Thuộc tính lưu Mã thể loại (khớp với cột MaTheLoai trong SQL)
        public string MaTheLoai { get; set; }

        // Thuộc tính lưu Tên thể loại (khớp với cột TenTheLoai trong SQL)
        public string TenTheLoai { get; set; }

        // Constructor rỗng (hàm khởi tạo không tham số)
        public TheLoaiDTO() { }

        // Constructor có tham số giúp gán nhanh dữ liệu khi khởi tạo
        public TheLoaiDTO(string ma, string ten)
        {
            MaTheLoai = ma;
            TenTheLoai = ten;
        }
    }
}