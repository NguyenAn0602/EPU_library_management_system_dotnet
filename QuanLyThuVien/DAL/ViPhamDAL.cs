
using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class ViPhamDAL
    {
        // Ket noi MySQL
        // Lay mat khau tu bien moi truong cua tung may.
        private MySqlConnection TaoKetNoi()
        {
            string connectionString =
                "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;Charset=utf8mb4;";

            return new MySqlConnection(connectionString);
        }

        // 1. Lay danh sach va tim kiem vi pham
        public DataTable LayDanhSach(string tuKhoa = "")
        {
            string sql = @"
                SELECT
                    vp.MaViPham,
                    vp.MaPhieu,
                    vp.MaSach,
                    dg.HoTen AS TenDocGia,
                    s.TenSach,
                    vp.MaNV,
                    vp.LoaiViPham,
                    vp.MoTa,
                    vp.SoNgayQuaHan,
                    vp.TienPhat,
                    vp.NgayLap,
                    vp.TrangThaiThanhToan,
                    vp.NgayThanhToan
                FROM ViPham vp
                JOIN PhieuMuon pm
                    ON vp.MaPhieu = pm.MaPhieu
                JOIN DocGia dg
                    ON pm.MaDocGia = dg.MaDocGia
                JOIN Sach s
                    ON vp.MaSach = s.MaSach
                WHERE @TuKhoa = ''
                   OR vp.MaViPham LIKE @MauTim
                   OR vp.MaPhieu LIKE @MauTim
                   OR dg.HoTen LIKE @MauTim
                   OR s.TenSach LIKE @MauTim
                ORDER BY vp.NgayLap DESC,
                         vp.MaViPham DESC";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@TuKhoa", tuKhoa ?? "");

                cmd.Parameters.AddWithValue(
                    "@MauTim",
                    "%" + (tuKhoa ?? "") + "%");

                using (MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Lay danh sach phieu muon
        public DataTable LayPhieuMuon()
        {
            string sql = @"
                SELECT
                    pm.MaPhieu,
                    CONCAT(
                        pm.MaPhieu, ' - ', dg.HoTen
                    ) AS HienThi
                FROM PhieuMuon pm
                JOIN DocGia dg
                    ON pm.MaDocGia = dg.MaDocGia
                ORDER BY pm.MaPhieu";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlDataAdapter da =
                new MySqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // 3. Lay sach theo phieu muon
        public DataTable LaySachTheoPhieu(string maPhieu)
        {
            string sql = @"
                SELECT
                    ct.MaSach,
                    CONCAT(
                        ct.MaSach, ' - ', s.TenSach
                    ) AS HienThi
                FROM ChiTietPhieuMuon ct
                JOIN Sach s
                    ON ct.MaSach = s.MaSach
                WHERE ct.MaPhieu = @MaPhieu
                ORDER BY ct.MaSach";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaPhieu", maPhieu);

                using (MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 4. Lay danh sach nhan vien dang hoat dong
        public DataTable LayNhanVien()
        {
            string sql = @"
                SELECT
                    MaNV,
                    CONCAT(
                        MaNV, ' - ', HoTen
                    ) AS HienThi
                FROM NhanVien
                WHERE TrangThai = 1
                ORDER BY MaNV";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlDataAdapter da =
                new MySqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // 5. Tao ma vi pham moi
        public string TaoMaMoi()
        {
            string sql = @"
                SELECT COALESCE(
                    MAX(
                        CAST(
                            SUBSTRING(MaViPham, 3)
                            AS UNSIGNED
                        )
                    ), 0
                ) + 1
                FROM ViPham
                WHERE MaViPham REGEXP '^VP[0-9]+$'";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                conn.Open();

                int so = Convert.ToInt32(
                    cmd.ExecuteScalar());

                return "VP" + so.ToString("D3");
            }
        }

        // 6. Tinh so ngay qua han
        public int TinhSoNgayQuaHan(string maPhieu)
        {
            string sql = @"
                SELECT GREATEST(
                    DATEDIFF(
                        COALESCE(
                            DATE(NgayTraThucTe),
                            CURDATE()
                        ),
                        DATE(HanTra)
                    ), 0
                )
                FROM PhieuMuon
                WHERE MaPhieu = @MaPhieu";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaPhieu", maPhieu);

                conn.Open();

                object value = cmd.ExecuteScalar();

                if (value == null ||
                    value == DBNull.Value)
                {
                    throw new Exception(
                        "Khong tim thay phieu muon!");
                }

                return Convert.ToInt32(value);
            }
        }

        // 7. Kiem tra vi pham trung
        public bool DaCoViPham(
            string maPhieu,
            string maSach,
            string loaiViPham,
            string maBoQua = "")
        {
            string sql = @"
                SELECT COUNT(*)
                FROM ViPham
                WHERE MaPhieu = @MaPhieu
                  AND MaSach = @MaSach
                  AND LoaiViPham = @LoaiViPham
                  AND (
                    @MaBoQua = ''
                    OR MaViPham <> @MaBoQua
                  )";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaPhieu", maPhieu);

                cmd.Parameters.AddWithValue(
                    "@MaSach", maSach);

                cmd.Parameters.AddWithValue(
                    "@LoaiViPham", loaiViPham);

                cmd.Parameters.AddWithValue(
                    "@MaBoQua", maBoQua ?? "");

                conn.Open();

                return Convert.ToInt32(
                    cmd.ExecuteScalar()) > 0;
            }
        }

        // 8. Gan tham so cho cau lenh SQL
        private void GanThamSo(
            MySqlCommand cmd, ViPhamDTO vp)
        {
            cmd.Parameters.AddWithValue(
                "@MaViPham", vp.MaViPham);

            cmd.Parameters.AddWithValue(
                "@MaPhieu", vp.MaPhieu);

            cmd.Parameters.AddWithValue(
                "@MaSach", vp.MaSach);

            int maNV;
            cmd.Parameters.AddWithValue(
                "@MaNV",
                int.TryParse(vp.MaNV, out maNV)
                    ? (object)maNV
                    : DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@LoaiViPham", vp.LoaiViPham);

            cmd.Parameters.AddWithValue(
                "@MoTa",
                string.IsNullOrWhiteSpace(vp.MoTa)
                    ? (object)DBNull.Value
                    : vp.MoTa);

            cmd.Parameters.AddWithValue(
                "@SoNgayQuaHan", vp.SoNgayQuaHan);

            cmd.Parameters.AddWithValue(
                "@TienPhat", vp.TienPhat);
        }

        // 9. Them vi pham
        public bool Them(ViPhamDTO vp)
        {
            string sql = @"
                INSERT INTO ViPham
                (
                    MaViPham,
                    MaPhieu,
                    MaSach,
                    MaNV,
                    LoaiViPham,
                    MoTa,
                    SoNgayQuaHan,
                    TienPhat,
                    TrangThaiThanhToan
                )
                VALUES
                (
                    @MaViPham,
                    @MaPhieu,
                    @MaSach,
                    @MaNV,
                    @LoaiViPham,
                    @MoTa,
                    @SoNgayQuaHan,
                    @TienPhat,
                    'Chưa thanh toán'
                )";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, vp);

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }

        // 10. Sua vi pham chua thanh toan
        public bool Sua(ViPhamDTO vp)
        {
            string sql = @"
                UPDATE ViPham
                SET MaNV = @MaNV,
                    LoaiViPham = @LoaiViPham,
                    MoTa = @MoTa,
                    SoNgayQuaHan = @SoNgayQuaHan,
                    TienPhat = @TienPhat
                WHERE MaViPham = @MaViPham
                  AND TrangThaiThanhToan =
                      'Chưa thanh toán'";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, vp);

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 11. Xac nhan da dong tien
        public bool XacNhanThanhToan(string maViPham)
        {
            string sql = @"
                UPDATE ViPham
                SET TrangThaiThanhToan =
                        'Đã thanh toán',
                    NgayThanhToan = NOW()
                WHERE MaViPham = @MaViPham
                  AND TrangThaiThanhToan =
                        'Chưa thanh toán'";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlCommand cmd =
                new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaViPham", maViPham);

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}
