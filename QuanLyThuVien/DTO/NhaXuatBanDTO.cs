namespace QuanLyThuVien.DTO
{
    public class NhaXuatBanDTO
    {
        // Các thuộc tính đại diện cho các cột trong bảng NhaXuatBan
        public string MaNXB { get; set; }
        public string TenNXB { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }

        // Constructor rỗng
        public NhaXuatBanDTO() { }

        // Constructor đầy đủ tham số
        public NhaXuatBanDTO(string ma, string ten, string diaChi, string sdt)
        {
            MaNXB = ma;
            TenNXB = ten;
            DiaChi = diaChi;
            SDT = sdt;
        }
    }
}