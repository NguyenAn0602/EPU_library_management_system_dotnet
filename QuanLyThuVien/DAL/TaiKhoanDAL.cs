using System;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class TaiKhoanDAL
    {
        // Chuỗi kết nối CSDL MySQL chuẩn với mật khẩu root
        private string connectionString = "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;CharSet=utf8mb4;";

        public TaiKhoanDTO KiemTraDangNhap(string user, string pass)
        {
            TaiKhoanDTO tk = null;
            string query = "SELECT TenDangNhap, MatKhau, Role, MaNV FROM TaiKhoan WHERE TenDangNhap = @User AND MatKhau = @Pass";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.Parameters.AddWithValue("@Pass", pass);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        tk = new TaiKhoanDTO
                        {
                            TenDangNhap = reader["TenDangNhap"].ToString(),
                            MatKhau = reader["MatKhau"].ToString(),
                            Role = reader["Role"].ToString(),
                            MaNV = reader["MaNV"] != DBNull.Value ? reader["MaNV"].ToString() : string.Empty
                        };
                    }
                }
            }
            return tk;
        }
    }
}