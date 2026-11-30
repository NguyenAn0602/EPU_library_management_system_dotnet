using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class SachDAL
    {
        private string connectionString = "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;CharSet=utf8mb4;";

        public List<SachDTO> LayDanhSachSach()
        {
            List<SachDTO> list = new List<SachDTO>();
            string query = @"SELECT s.MaSach, s.TenSach, s.MaTheLoai, tl.TenTheLoai, 
                                    s.MaNXB, s.NamXuatBan, s.SoLuong, s.TacGia
                             FROM Sach s
                             LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SachDTO
                        {
                            MaSach = reader["MaSach"].ToString(),
                            TenSach = reader["TenSach"].ToString(),
                            MaTheLoai = reader["MaTheLoai"] != DBNull.Value ? reader["MaTheLoai"].ToString() : string.Empty,
                            TenTheLoai = reader["TenTheLoai"] != DBNull.Value ? reader["TenTheLoai"].ToString() : string.Empty,
                            MaNXB = reader["MaNXB"] != DBNull.Value ? reader["MaNXB"].ToString() : string.Empty,
                            NamXuatBan = reader["NamXuatBan"] != DBNull.Value ? Convert.ToInt32(reader["NamXuatBan"]) : 0,
                            SoLuong = reader["SoLuong"] != DBNull.Value ? Convert.ToInt32(reader["SoLuong"]) : 0,
                            TacGia = reader["TacGia"] != DBNull.Value ? reader["TacGia"].ToString() : string.Empty
                        });
                    }
                }
            }
            return list;
        }

        public bool Them(SachDTO s)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Sach (MaSach, TenSach, MaTheLoai, MaNXB, NamXuatBan, SoLuong, TacGia) " +
                               "VALUES (@Ma, @Ten, @MaTL, @MaNXB, @NamXB, @SoLuong, @TacGia)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", s.MaSach);
                cmd.Parameters.AddWithValue("@Ten", s.TenSach);
                cmd.Parameters.AddWithValue("@MaTL", string.IsNullOrEmpty(s.MaTheLoai) ? (object)DBNull.Value : s.MaTheLoai);
                cmd.Parameters.AddWithValue("@MaNXB", string.IsNullOrEmpty(s.MaNXB) ? "NXB01" : s.MaNXB);
                cmd.Parameters.AddWithValue("@NamXB", s.NamXuatBan);
                cmd.Parameters.AddWithValue("@SoLuong", s.SoLuong);
                cmd.Parameters.AddWithValue("@TacGia", string.IsNullOrEmpty(s.TacGia) ? (object)DBNull.Value : s.TacGia);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(SachDTO s)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Sach 
                                SET TenSach = @Ten, MaTheLoai = @MaTL, TacGia = @TacGia, 
                                    NamXuatBan = @NamXB, SoLuong = @SoLuong 
                                WHERE MaSach = @Ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", s.MaSach);
                cmd.Parameters.AddWithValue("@Ten", s.TenSach);
                cmd.Parameters.AddWithValue("@MaTL", string.IsNullOrEmpty(s.MaTheLoai) ? (object)DBNull.Value : s.MaTheLoai);
                cmd.Parameters.AddWithValue("@TacGia", string.IsNullOrEmpty(s.TacGia) ? (object)DBNull.Value : s.TacGia);
                cmd.Parameters.AddWithValue("@NamXB", s.NamXuatBan);
                cmd.Parameters.AddWithValue("@SoLuong", s.SoLuong);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(string maSach)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Sach WHERE MaSach = @Ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maSach);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<SachDTO> TimKiem(string tuKhoa)
        {
            List<SachDTO> list = new List<SachDTO>();
            string query = @"SELECT s.MaSach, s.TenSach, s.MaTheLoai, tl.TenTheLoai, 
                                    s.MaNXB, s.NamXuatBan, s.SoLuong, s.TacGia
                             FROM Sach s
                             LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                             WHERE s.TenSach LIKE @Kw OR s.TacGia LIKE @Kw OR tl.TenTheLoai LIKE @Kw OR s.MaSach LIKE @Kw";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Kw", "%" + tuKhoa + "%");
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SachDTO
                        {
                            MaSach = reader["MaSach"].ToString(),
                            TenSach = reader["TenSach"].ToString(),
                            MaTheLoai = reader["MaTheLoai"] != DBNull.Value ? reader["MaTheLoai"].ToString() : string.Empty,
                            TenTheLoai = reader["TenTheLoai"] != DBNull.Value ? reader["TenTheLoai"].ToString() : string.Empty,
                            MaNXB = reader["MaNXB"] != DBNull.Value ? reader["MaNXB"].ToString() : string.Empty,
                            NamXuatBan = reader["NamXuatBan"] != DBNull.Value ? Convert.ToInt32(reader["NamXuatBan"]) : 0,
                            SoLuong = reader["SoLuong"] != DBNull.Value ? Convert.ToInt32(reader["SoLuong"]) : 0,
                            TacGia = reader["TacGia"] != DBNull.Value ? reader["TacGia"].ToString() : string.Empty
                        });
                    }
                }
            }
            return list;
        }
    }
}