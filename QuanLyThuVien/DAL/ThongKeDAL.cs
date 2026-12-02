
using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class ThongKeDAL
    {
        // KET NOI MYSQL
        // Dung cung bien moi truong voi Form 8
        private MySqlConnection TaoKetNoi()
        {
            string connectionString =
                "Server=localhost;Port=3306;Database=QuanLyThuVien;Uid=root;Pwd=12345;Charset=utf8mb4;";

            return new MySqlConnection(connectionString);
        }
        // 1. LAY THONG KE TONG QUAN
        public ThongKeDTO LayTongQuan()
        {
            ThongKeDTO ketQua = new ThongKeDTO();

            using (MySqlConnection conn = TaoKetNoi())
            {
                conn.Open();

                // Tong so cuon sach da muon
                string sqlMuon = @"
                    SELECT COALESCE(
                        SUM(SoLuongMuon), 0
                    )
                    FROM ChiTietPhieuMuon";

                using (MySqlCommand cmd =
                    new MySqlCommand(sqlMuon, conn))
                {
                    ketQua.TongSachDaMuon =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());
                }

                // So sach thuoc phieu dang qua han
                string sqlQuaHan = @"
                    SELECT COALESCE(
                        SUM(ct.SoLuongMuon), 0
                    )
                    FROM PhieuMuon pm
                    JOIN ChiTietPhieuMuon ct
                        ON pm.MaPhieu = ct.MaPhieu
                    WHERE pm.TrangThai = 'Đang mượn'
                      AND pm.HanTra < NOW()";

                using (MySqlCommand cmd =
                    new MySqlCommand(sqlQuaHan, conn))
                {
                    ketQua.SoSachQuaHan =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());
                }

                // Tong tien phat da thanh toan
                string sqlTienPhat = @"
                    SELECT COALESCE(
                        SUM(TienPhat), 0
                    )
                    FROM ViPham
                    WHERE TrangThaiThanhToan =
                        'Đã thanh toán'";

                using (MySqlCommand cmd =
                    new MySqlCommand(sqlTienPhat, conn))
                {
                    ketQua.TongTienPhatDaThu =
                        Convert.ToDecimal(
                            cmd.ExecuteScalar());
                }
            }

            return ketQua;
        }

        // 2. TOP 5 SACH DUOC MUON NHIEU NHAT
        public DataTable LayTopSach()
        {
            string sql = @"
                SELECT
                    s.MaSach,
                    s.TenSach,
                    SUM(ct.SoLuongMuon)
                        AS TongSoLuongMuon
                FROM Sach s
                JOIN ChiTietPhieuMuon ct
                    ON s.MaSach = ct.MaSach
                GROUP BY
                    s.MaSach,
                    s.TenSach
                ORDER BY
                    TongSoLuongMuon DESC,
                    s.TenSach
                LIMIT 5";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlDataAdapter da =
                new MySqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // 3. DANH SACH DOC GIA DANG QUA HAN
        public DataTable LayDocGiaQuaHan()
        {
            string sql = @"
                SELECT
                    pm.MaPhieu,
                    dg.MaDocGia,
                    dg.HoTen,
                    s.TenSach,
                    ct.SoLuongMuon,
                    pm.HanTra,
                    GREATEST(
                        DATEDIFF(
                            CURDATE(),
                            DATE(pm.HanTra)
                        ), 1
                    ) AS SoNgayQuaHan
                FROM PhieuMuon pm
                JOIN DocGia dg
                    ON pm.MaDocGia = dg.MaDocGia
                JOIN ChiTietPhieuMuon ct
                    ON pm.MaPhieu = ct.MaPhieu
                JOIN Sach s
                    ON ct.MaSach = s.MaSach
                WHERE pm.TrangThai = 'Đang mượn'
                  AND pm.HanTra < NOW()
                ORDER BY
                    SoNgayQuaHan DESC,
                    dg.HoTen,
                    s.TenSach";

            using (MySqlConnection conn = TaoKetNoi())
            using (MySqlDataAdapter da =
                new MySqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }
    }
}
