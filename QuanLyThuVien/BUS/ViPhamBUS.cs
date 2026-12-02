
using System;
using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class ViPhamBUS
    {
        private readonly ViPhamDAL dal =
            new ViPhamDAL();

        // Muc phat minh hoa: 5000 dong/ngay
        public const decimal MucPhatQuaHanMoiNgay = 5000m;

        // 1. Lay danh sach
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            return dal.LayDanhSach(tuKhoa);
        }

        // 2. Lay phieu muon
        public DataTable LayPhieuMuon()
        {
            return dal.LayPhieuMuon();
        }

        // 3. Lay sach theo phieu
        public DataTable LaySachTheoPhieu(string maPhieu)
        {
            return dal.LaySachTheoPhieu(maPhieu);
        }

        // 4. Lay nhan vien
        public DataTable LayNhanVien()
        {
            return dal.LayNhanVien();
        }

        // 5. Tao ma moi
        public string TaoMaMoi()
        {
            return dal.TaoMaMoi();
        }

        // 6. Tinh so ngay qua han
        public int TinhSoNgayQuaHan(string maPhieu)
        {
            return dal.TinhSoNgayQuaHan(maPhieu);
        }

        // 7. Kiem tra thong tin vi pham
        private void KiemTra(
            ViPhamDTO vp, bool themMoi)
        {
            if (string.IsNullOrWhiteSpace(vp.MaViPham))
            {
                throw new Exception(
                    "Ma vi pham khong duoc de trong!");
            }

            if (vp.MaViPham.Length > 10)
            {
                throw new Exception(
                    "Ma vi pham qua 10 ky tu!");
            }

            if (string.IsNullOrWhiteSpace(vp.MaPhieu))
            {
                throw new Exception(
                    "Vui long chon phieu muon!");
            }

            if (string.IsNullOrWhiteSpace(vp.MaSach))
            {
                throw new Exception(
                    "Vui long chon sach!");
            }

            if (vp.LoaiViPham != "Quá hạn" &&
                vp.LoaiViPham != "Mất sách" &&
                vp.LoaiViPham != "Hư hỏng")
            {
                throw new Exception(
                    "Loai vi pham khong hop le!");
            }

            if (vp.SoNgayQuaHan < 0)
            {
                throw new Exception(
                    "So ngay qua han khong duoc am!");
            }

            if (vp.TienPhat < 0)
            {
                throw new Exception(
                    "Tien phat khong duoc am!");
            }

            if (vp.LoaiViPham == "Quá hạn" &&
                vp.SoNgayQuaHan == 0)
            {
                throw new Exception(
                    "Phieu muon chua qua han!");
            }

            if (vp.MoTa != null &&
                vp.MoTa.Length > 255)
            {
                throw new Exception(
                    "Mo ta khong qua 255 ky tu!");
            }

            if (dal.DaCoViPham(
                vp.MaPhieu,
                vp.MaSach,
                vp.LoaiViPham,
                themMoi ? "" : vp.MaViPham))
            {
                throw new Exception(
                    "Da ton tai vi pham cung loai!");
            }
        }

        // 8. Them vi pham
        public bool Them(ViPhamDTO vp)
        {
            KiemTra(vp, true);
            return dal.Them(vp);
        }

        // 9. Sua vi pham
        public bool Sua(ViPhamDTO vp)
        {
            KiemTra(vp, false);
            return dal.Sua(vp);
        }

        // 10. Xac nhan thanh toan
        public bool XacNhanThanhToan(string maViPham)
        {
            if (string.IsNullOrWhiteSpace(maViPham))
            {
                throw new Exception(
                    "Vui long chon vi pham!");
            }

            return dal.XacNhanThanhToan(maViPham);
        }
    }
}
