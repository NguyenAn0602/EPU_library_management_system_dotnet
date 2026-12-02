using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace QuanLyThuVien.BUS
{
    public class TheLoaiBUS
    {
        // Kiểm tra Pwd= nếu MySQL máy bạn có mật khẩu (ví dụ Pwd=123456;)
        private string connStr = "Server=localhost;Database=QuanLyThuVien;Uid=root;Pwd=12345;";

        public DataTable LayDanhSachTheLoai()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT MaTheLoai AS 'Mã Thể Loại', TenTheLoai AS 'Tên Thể Loại' FROM TheLoai";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public bool ThemTheLoai(string ma, string ten)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO TheLoai (MaTheLoai, TenTheLoai) VALUES (@ma, @ten)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@ten", ten);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaTheLoai(string ma, string ten)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE TheLoai SET TenTheLoai = @ten WHERE MaTheLoai = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@ten", ten);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaTheLoai(string ma)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM TheLoai WHERE MaTheLoai = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}