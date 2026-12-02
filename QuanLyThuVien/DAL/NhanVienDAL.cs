using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class NhanVienDAL
    {
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;Charset=utf8mb4;";

        private static object GiaTriHoacNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            return value.Trim();
        }

        // 1. Lay danh sach nhan vien
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        MaNV,
                        HoTen,
                        NgaySinh,
                        GioiTinh,
                        SoDienThoai,
                        Email,
                        DiaChi,
                        TrangThai,
                        TenDangNhap,
                        VaiTro,
                        TrangThai AS TrangThaiTaiKhoan
                    FROM NhanVien
                    WHERE
                        @TuKhoa = ''
                        OR HoTen LIKE @TimKiem
                        OR SoDienThoai LIKE @TimKiem
                        OR TenDangNhap LIKE @TimKiem
                        OR CAST(MaNV AS CHAR(20)) LIKE @TimKiem
                    ORDER BY MaNV DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                    cmd.Parameters.AddWithValue("@TimKiem", "%" + (tuKhoa ?? "") + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 2. Them nhan vien (Trigger trong MySQL se tu dong dong bo sang bang TaiKhoan)
        public bool ThemNhanVien(NhanVienDTO nv)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sqlNV = @"
                    INSERT INTO NhanVien
                    (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, TrangThai, TenDangNhap, MatKhau, VaiTro)
                    VALUES
                    (@HoTen, @NgaySinh, @GioiTinh, @SDT, @Email, @DiaChi, @TrangThai, @TenDangNhap, @MatKhau, @VaiTro)";

                using (MySqlCommand cmd = new MySqlCommand(sqlNV, conn))
                {
                    ThemThamSoNhanVien(cmd, nv);
                    cmd.Parameters.AddWithValue("@TenDangNhap", nv.TenDangNhap.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                    cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 3. Sua thong tin nhan vien
        public bool SuaNhanVien(NhanVienDTO nv)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sqlNV = @"
                    UPDATE NhanVien SET
                        HoTen = @HoTen,
                        NgaySinh = @NgaySinh,
                        GioiTinh = @GioiTinh,
                        SoDienThoai = @SDT,
                        Email = @Email,
                        DiaChi = @DiaChi,
                        TenDangNhap = @TenDangNhap,
                        VaiTro = @VaiTro
                    WHERE MaNV = @MaNV";

                using (MySqlCommand cmd = new MySqlCommand(sqlNV, conn))
                {
                    ThemThamSoNhanVien(cmd, nv);
                    cmd.Parameters.AddWithValue("@TenDangNhap", nv.TenDangNhap.Trim());
                    cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);
                    cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new Exception("Khong tim thay nhan vien!");
                }

                // Chi doi mat khau neu co nhap moi
                if (!string.IsNullOrWhiteSpace(nv.MatKhau))
                {
                    string sqlMK = "UPDATE NhanVien SET MatKhau = @MatKhau WHERE MaNV = @MaNV";
                    using (MySqlCommand cmd = new MySqlCommand(sqlMK, conn))
                    {
                        cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                        cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
        }

        // 4. Xoa nhan vien va tai khoan
        public bool XoaNhanVien(int maNV)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Xoa tai khoan lien quan (neu co)
                string sqlTK = "DELETE FROM TaiKhoan WHERE TenDangNhap = (SELECT TenDangNhap FROM NhanVien WHERE MaNV = @MaNV)";
                using (MySqlCommand cmdTK = new MySqlCommand(sqlTK, conn))
                {
                    cmdTK.Parameters.AddWithValue("@MaNV", maNV);
                    cmdTK.ExecuteNonQuery();
                }

                // Xoa nhan vien
                string sqlNV = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                using (MySqlCommand cmdNV = new MySqlCommand(sqlNV, conn))
                {
                    cmdNV.Parameters.AddWithValue("@MaNV", maNV);
                    return cmdNV.ExecuteNonQuery() > 0;
                }
            }
        }

        // Ham dung chung de truyen du lieu
        private void ThemThamSoNhanVien(MySqlCommand cmd, NhanVienDTO nv)
        {
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen.Trim());
            cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh.Date);
            cmd.Parameters.AddWithValue("@GioiTinh", GiaTriHoacNull(nv.GioiTinh));
            cmd.Parameters.AddWithValue("@SDT", GiaTriHoacNull(nv.SoDienThoai));
            cmd.Parameters.AddWithValue("@Email", GiaTriHoacNull(nv.Email));
            cmd.Parameters.AddWithValue("@DiaChi", GiaTriHoacNull(nv.DiaChi));
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai ? 1 : 0);
        }
    }
}