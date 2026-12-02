using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace QuanLyThuVien.BUS
{
    public class NhaXuatBanBUS
    {
        private string connStr = "Server=localhost;Database=QuanLyThuVien;Uid=root;Pwd=12345;";

        public DataTable LayDanhSachNhaXuatBan()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT MaNXB AS 'Mã NXB', TenNXB AS 'Tên NXB' FROM NhaXuatBan";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public bool ThemNhaXuatBan(string ma, string ten)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO NhaXuatBan (MaNXB, TenNXB) VALUES (@ma, @ten)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@ten", ten);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaNhaXuatBan(string ma, string ten)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE NhaXuatBan SET TenNXB = @ten WHERE MaNXB = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@ten", ten);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaNhaXuatBan(string ma)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM NhaXuatBan WHERE MaNXB = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}