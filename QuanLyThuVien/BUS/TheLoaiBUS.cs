using System;
using System.Collections.Generic;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class TheLoaiBUS
    {
        private TheLoaiDAL dal = new TheLoaiDAL();

        // 1. Lấy danh sách thể loại để hiển thị lên bảng
        public List<TheLoaiDTO> GetList()
        {
            return dal.LayDanhSach();
        }

        // 2. Kiểm tra tính hợp lệ và thêm thể loại mới
        public (bool Success, string Message) Them(TheLoaiDTO tl)
        {
            // Kiểm tra nghiệp vụ: Không để trống dữ liệu
            if (string.IsNullOrWhiteSpace(tl.MaTheLoai) || string.IsNullOrWhiteSpace(tl.TenTheLoai))
            {
                return (false, "Vui lòng nhập đầy đủ Mã và Tên thể loại!");
            }

            try
            {
                bool res = dal.Them(tl);
                return res ? (true, "Thêm thể loại thành công!") : (false, "Thêm thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm: " + ex.Message);
            }
        }
    }
}