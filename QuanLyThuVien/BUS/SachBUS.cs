using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace QuanLyThuVien.BUS
{
    public class SachBUS
    {
        // Nhớ thay Pwd=123456; bằng mật khẩu MySQL thực tế trên máy bạn (nếu có)
        private string connStr = "Server=localhost;Database=QuanLyThuVien;Uid=root;Pwd=12345;";

        public DataTable LayDanhSachSach()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT s.MaSach AS 'Mã Sách', 
                                        s.TenSach AS 'Tên Sách', 
                                        tl.TenTheLoai AS 'Thể Loại', 
                                        nxb.TenNXB AS 'Nhà Xuất Bản', 
                                        s.TacGia AS 'Tác Giả', 
                                        s.NamXuatBan AS 'Năm XB', 
                                        s.SoLuong AS 'Số Lượng',
                                        s.MaTheLoai, 
                                        s.MaNXB
                                 FROM Sach s
                                 LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                                 LEFT JOIN NhaXuatBan nxb ON s.MaNXB = nxb.MaNXB";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public bool ThemSach(string maSach, string tenSach, string maTL, string maNXB, int namXB, int soLuong, string tacGia)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO Sach (MaSach, TenSach, MaTheLoai, MaNXB, NamXuatBan, SoLuong, TacGia) " +
                               "VALUES (@ma, @ten, @tl, @nxb, @nam, @sl, @tg)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maSach);
                cmd.Parameters.AddWithValue("@ten", tenSach);
                cmd.Parameters.AddWithValue("@tl", maTL);
                cmd.Parameters.AddWithValue("@nxb", maNXB);
                cmd.Parameters.AddWithValue("@nam", namXB);
                cmd.Parameters.AddWithValue("@sl", soLuong);
                cmd.Parameters.AddWithValue("@tg", tacGia);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaSach(string maSach, string tenSach, string maTL, string maNXB, int namXB, int soLuong, string tacGia)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE Sach SET TenSach=@ten, MaTheLoai=@tl, MaNXB=@nxb, NamXuatBan=@nam, SoLuong=@sl, TacGia=@tg WHERE MaSach=@ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maSach);
                cmd.Parameters.AddWithValue("@ten", tenSach);
                cmd.Parameters.AddWithValue("@tl", maTL);
                cmd.Parameters.AddWithValue("@nxb", maNXB);
                cmd.Parameters.AddWithValue("@nam", namXB);
                cmd.Parameters.AddWithValue("@sl", soLuong);
                cmd.Parameters.AddWithValue("@tg", tacGia);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaSach(string maSach)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM Sach WHERE MaSach=@ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maSach);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}