
using System;
using System.Data;
using System.Text.RegularExpressions;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL dal =
            new NhanVienDAL();

        // Hien thi va tim kiem
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            return dal.LayDanhSach(tuKhoa);
        }

        // Kiem tra du lieu
        private void KiemTra(NhanVienDTO nv, bool themMoi)
        {
            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception(
                    "Vui long nhap ho ten!");

            if (nv.HoTen.Length > 100)
                throw new Exception(
                    "Ho ten khong duoc qua 100 ky tu!");

            if (nv.NgaySinh.Date > DateTime.Today)
                throw new Exception(
                    "Ngay sinh khong hop le!");

            if (nv.SoDienThoai?.Length > 15)
                throw new Exception(
                    "So dien thoai qua dai!");

            if (!string.IsNullOrWhiteSpace(nv.SoDienThoai)
                && !Regex.IsMatch(nv.SoDienThoai,
                    @"^[0-9]{9,15}$"))
                throw new Exception(
                    "So dien thoai phai co 9-15 chu so!");

            if (!string.IsNullOrWhiteSpace(nv.Email))
            {
                if (nv.Email.Length > 150 ||
                    !Regex.IsMatch(nv.Email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new Exception(
                        "Email khong hop le!");
            }

            if (string.IsNullOrWhiteSpace(
                nv.TenDangNhap))
                throw new Exception(
                    "Vui long nhap ten dang nhap!");

            if (nv.TenDangNhap.Length > 50)
                throw new Exception(
                    "Ten dang nhap qua 50 ky tu!");

            if (!Regex.IsMatch(nv.TenDangNhap,
                @"^[a-zA-Z0-9_]+$"))
                throw new Exception(
                    "Ten dang nhap chi gom chu, so va _!");

            if (nv.VaiTro != "QuanLy" &&
                nv.VaiTro != "ThuThu")
                throw new Exception(
                    "Vai tro khong hop le!");

            if (themMoi ||
                !string.IsNullOrWhiteSpace(nv.MatKhau))
            {
                if (string.IsNullOrEmpty(nv.MatKhau) ||
                    nv.MatKhau.Length < 8)
                    throw new Exception(
                        "Mat khau phai tu 8 ky tu!");
            }
        }

        // Them nhan vien
        public bool ThemNhanVien(NhanVienDTO nv)
        {
            KiemTra(nv, true);
            return dal.ThemNhanVien(nv);
        }

        // Sua nhan vien
        public bool SuaNhanVien(NhanVienDTO nv)
        {
            if (nv.MaNV <= 0)
                throw new Exception(
                    "Vui long chon nhan vien can sua!");

            KiemTra(nv, false);
            return dal.SuaNhanVien(nv);
        }

        // Xoa nhan vien
        public bool XoaNhanVien(int maNV)
        {
            if (maNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần xóa!");

            return dal.XoaNhanVien(maNV);
        }
    }
}
