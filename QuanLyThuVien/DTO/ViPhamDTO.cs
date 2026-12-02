
using System;

namespace QuanLyThuVien.DTO
{
    public class ViPhamDTO
    {
        public string MaViPham { get; set; } = "";
        public string MaPhieu { get; set; } = "";
        public string MaSach { get; set; } = "";
        public string MaNV { get; set; } = "";

        public string LoaiViPham { get; set; } = "";
        public string MoTa { get; set; } = "";

        public int SoNgayQuaHan { get; set; }
        public decimal TienPhat { get; set; }

        public DateTime NgayLap { get; set; }

        public string TrangThaiThanhToan { get; set; }
            = "Chưa thanh toán";

        public DateTime? NgayThanhToan { get; set; }
    }
}
