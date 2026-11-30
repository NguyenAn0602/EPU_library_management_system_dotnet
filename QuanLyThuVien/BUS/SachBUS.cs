using System;
using System.Collections.Generic;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class SachBUS
    {
        private SachDAL dal = new SachDAL();

        // Lấy danh sách sách
        public List<SachDTO> GetList() => dal.LayDanhSachSach();

        // Tìm kiếm sách
        public List<SachDTO> Search(string kw) => dal.TimKiem(kw);

        // Thêm sách mới
        public (bool Success, string Message) Them(SachDTO s)
        {
            if (string.IsNullOrWhiteSpace(s.MaSach) || string.IsNullOrWhiteSpace(s.TenSach))
                return (false, "Mã sách và Tên sách không được để trống!");

            try
            {
                bool res = dal.Them(s);
                return res ? (true, "Thêm sách thành công!") : (false, "Thêm sách thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm: " + ex.Message);
            }
        }

        // Cập nhật thông tin sách
        public (bool Success, string Message) Sua(SachDTO s)
        {
            if (string.IsNullOrWhiteSpace(s.MaSach) || string.IsNullOrWhiteSpace(s.TenSach))
                return (false, "Vui lòng chọn sách và nhập đầy đủ Tên sách!");

            try
            {
                bool res = dal.Sua(s);
                return res ? (true, "Cập nhật thông tin sách thành công!") : (false, "Cập nhật thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật: " + ex.Message);
            }
        }

        // Xóa sách
        public (bool Success, string Message) Xoa(string maSach)
        {
            if (string.IsNullOrWhiteSpace(maSach))
                return (false, "Vui lòng chọn Mã sách cần xóa!");

            try
            {
                bool res = dal.Xoa(maSach);
                return res ? (true, "Xóa sách thành công!") : (false, "Xóa thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa (Sách có thể đang được mượn): " + ex.Message);
            }
        }
    }
}