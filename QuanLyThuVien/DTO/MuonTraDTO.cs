using System;

namespace QuanLyThuVien.DTO
{
    public class DocGiaDTO
    {
        public string MaDocGia { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public DateTime NgayCapThe { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThaiThe { get; set; }
    }

    public class ChiTietMuonDTO
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public int SoLuongMuon { get; set; }
    }
}
