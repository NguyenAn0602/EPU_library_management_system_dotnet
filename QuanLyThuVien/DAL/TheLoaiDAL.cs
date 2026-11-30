using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class TheLoaiDAL
    {
        private string connectionString = "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;CharSet=utf8mb4;";

        public List<TheLoaiDTO> LayDanhSach()
        {
            List<TheLoaiDTO> list = new List<TheLoaiDTO>();
            string query = "SELECT MaTheLoai, TenTheLoai FROM TheLoai";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TheLoaiDTO
                        {
                            MaTheLoai = reader["MaTheLoai"].ToString(),
                            TenTheLoai = reader["TenTheLoai"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public bool Them(TheLoaiDTO tl)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO TheLoai (MaTheLoai, TenTheLoai) VALUES (@Ma, @Ten)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", tl.MaTheLoai);
                cmd.Parameters.AddWithValue("@Ten", tl.TenTheLoai);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(TheLoaiDTO tl)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE TheLoai SET TenTheLoai = @Ten WHERE MaTheLoai = @Ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", tl.MaTheLoai);
                cmd.Parameters.AddWithValue("@Ten", tl.TenTheLoai);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(string maTL)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM TheLoai WHERE MaTheLoai = @Ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maTL);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
