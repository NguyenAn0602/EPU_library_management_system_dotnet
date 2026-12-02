using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class MuonTraDAL
    {
        private string connStr = "Server=localhost;Database=QuanLyThuVien;Uid=root;Pwd=12345;Port=3306;";

        private DataTable ExecuteQuery(string query, MySqlParameter[] p = null)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                if (p != null) cmd.Parameters.AddRange(p);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private int ExecuteNonQuery(string query, MySqlParameter[] p = null)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                if (p != null) cmd.Parameters.AddRange(p);
                return cmd.ExecuteNonQuery();
            }
        }

        // ================= MÀN HÌNH 4: QUẢN LÝ ĐỘC GIẢ =================
        public DataTable GetAllDocGia()
        {
            // Tự động đồng bộ trạng thái thẻ hết hạn khi load
            ExecuteNonQuery("UPDATE DocGia SET TrangThaiThe = 'Hết hạn' WHERE NgayHetHan < CURDATE()");
            ExecuteNonQuery("UPDATE DocGia SET TrangThaiThe = 'Hoạt động' WHERE NgayHetHan >= CURDATE()");
            return ExecuteQuery("SELECT * FROM DocGia");
        }

        public bool ThemDocGia(DocGiaDTO dg)
        {
            string q = @"INSERT INTO DocGia (MaDocGia, HoTen, NgaySinh, SDT, Email, NgayCapThe, NgayHetHan, TrangThaiThe)
                         VALUES (@Ma, @Ten, @NS, @SDT, @Email, @Cap, @Het, @TT)";
            MySqlParameter[] p = {
                new MySqlParameter("@Ma", dg.MaDocGia),
                new MySqlParameter("@Ten", dg.HoTen),
                new MySqlParameter("@NS", dg.NgaySinh.Date),
                new MySqlParameter("@SDT", dg.SDT),
                new MySqlParameter("@Email", dg.Email),
                new MySqlParameter("@Cap", dg.NgayCapThe.Date),
                new MySqlParameter("@Het", dg.NgayHetHan.Date),
                new MySqlParameter("@TT", dg.NgayHetHan.Date >= DateTime.Now.Date ? "Hoạt động" : "Hết hạn")
            };
            return ExecuteNonQuery(q, p) > 0;
        }

        public bool SuaDocGia(DocGiaDTO dg)
        {
            string q = @"UPDATE DocGia SET HoTen=@Ten, NgaySinh=@NS, SDT=@SDT, Email=@Email,
                         NgayCapThe=@Cap, NgayHetHan=@Het, TrangThaiThe=@TT WHERE MaDocGia=@Ma";
            MySqlParameter[] p = {
                new MySqlParameter("@Ma", dg.MaDocGia),
                new MySqlParameter("@Ten", dg.HoTen),
                new MySqlParameter("@NS", dg.NgaySinh.Date),
                new MySqlParameter("@SDT", dg.SDT),
                new MySqlParameter("@Email", dg.Email),
                new MySqlParameter("@Cap", dg.NgayCapThe.Date),
                new MySqlParameter("@Het", dg.NgayHetHan.Date),
                new MySqlParameter("@TT", dg.NgayHetHan.Date >= DateTime.Now.Date ? "Hoạt động" : "Hết hạn")
            };
            return ExecuteNonQuery(q, p) > 0;
        }

        public bool XoaDocGia(string maDG)
        {
            return ExecuteNonQuery("DELETE FROM DocGia WHERE MaDocGia=@Ma", new[] { new MySqlParameter("@Ma", maDG) }) > 0;
        }

        public bool GiaHanThe(string maDG)
        {
            string q = "UPDATE DocGia SET NgayHetHan = DATE_ADD(CURDATE(), INTERVAL 1 YEAR), TrangThaiThe = 'Hoạt động' WHERE MaDocGia = @Ma";
            return ExecuteNonQuery(q, new[] { new MySqlParameter("@Ma", maDG) }) > 0;
        }

        // ================= MÀN HÌNH 5: LẬP PHIẾU MƯỢN =================
        public DataTable GetSachConTrongKho()
        {
            return ExecuteQuery("SELECT MaSach, TenSach, SoLuong FROM Sach WHERE SoLuong > 0");
        }

        public DataTable GetPhieuMuonAll()
        {
            string q = @"SELECT pm.MaPhieu, pm.MaDocGia, dg.HoTen AS TenDocGia, pm.NgayMuon, pm.HanTra, pm.NgayTraThucTe, pm.TrangThai
                         FROM PhieuMuon pm JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                         ORDER BY pm.NgayMuon DESC";
            return ExecuteQuery(q);
        }

        public bool LapPhieuMuon(string maPhieu, string maDG, string maNV, DateTime hanTra, List<ChiTietMuonDTO> gioSach, out string error)
        {
            error = "";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // 1. Kiểm tra thẻ độc giả còn hạn
                    MySqlCommand cmdCheck = new MySqlCommand("SELECT NgayHetHan FROM DocGia WHERE MaDocGia=@MaDG", conn, trans);
                    cmdCheck.Parameters.AddWithValue("@MaDG", maDG);
                    object res = cmdCheck.ExecuteScalar();
                    if (res == null || Convert.ToDateTime(res).Date < DateTime.Now.Date)
                    {
                        trans.Rollback();
                        error = "Độc giả không tồn tại hoặc Thẻ đã hết hạn!";
                        return false;
                    }

                    // 2. Thêm Phiếu Mượn
                    string qPM = "INSERT INTO PhieuMuon (MaPhieu, MaDocGia, MaNV, NgayMuon, HanTra, TrangThai) VALUES (@MaPM, @MaDG, @MaNV, NOW(), @HanTra, 'Đang mượn')";
                    MySqlCommand cmdPM = new MySqlCommand(qPM, conn, trans);
                    cmdPM.Parameters.AddWithValue("@MaPM", maPhieu);
                    cmdPM.Parameters.AddWithValue("@MaDG", maDG);
                    cmdPM.Parameters.AddWithValue("@MaNV", maNV);
                    cmdPM.Parameters.AddWithValue("@HanTra", hanTra);
                    cmdPM.ExecuteNonQuery();

                    // 3. Thêm Chi tiết & Trừ tồn kho bảng Sach (cột SoLuong)
                    foreach (var item in gioSach)
                    {
                        MySqlCommand cmdKho = new MySqlCommand("SELECT SoLuong FROM Sach WHERE MaSach=@MaSach", conn, trans);
                        cmdKho.Parameters.AddWithValue("@MaSach", item.MaSach);
                        int ton = Convert.ToInt32(cmdKho.ExecuteScalar());
                        if (ton < item.SoLuongMuon)
                        {
                            trans.Rollback();
                            error = $"Sách [{item.TenSach}] không đủ trong kho (Còn: {ton})!";
                            return false;
                        }

                        string qCT = "INSERT INTO ChiTietPhieuMuon (MaPhieu, MaSach, SoLuongMuon) VALUES (@MaPM, @MaSach, @SL)";
                        MySqlCommand cmdCT = new MySqlCommand(qCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaPM", maPhieu);
                        cmdCT.Parameters.AddWithValue("@MaSach", item.MaSach);
                        cmdCT.Parameters.AddWithValue("@SL", item.SoLuongMuon);
                        cmdCT.ExecuteNonQuery();

                        string qTru = "UPDATE Sach SET SoLuong = SoLuong - @SL WHERE MaSach = @MaSach";
                        MySqlCommand cmdTru = new MySqlCommand(qTru, conn, trans);
                        cmdTru.Parameters.AddWithValue("@SL", item.SoLuongMuon);
                        cmdTru.Parameters.AddWithValue("@MaSach", item.MaSach);
                        cmdTru.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    error = ex.Message;
                    return false;
                }
            }
        }

        // ================= MÀN HÌNH 6: QUẢN LÝ TRẢ SÁCH =================
        public DataTable GetPhieuDangMuon()
        {
            string q = @"SELECT pm.MaPhieu, pm.MaDocGia, dg.HoTen AS TenDocGia, pm.NgayMuon, pm.HanTra, pm.TrangThai
                         FROM PhieuMuon pm JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                         WHERE pm.TrangThai = 'Đang mượn'";
            return ExecuteQuery(q);
        }

        public DataTable GetChiTietPhieu(string maPhieu)
        {
            string q = @"SELECT ct.MaSach, s.TenSach, ct.SoLuongMuon, ct.TinhTrangKhiTra
                         FROM ChiTietPhieuMuon ct JOIN Sach s ON ct.MaSach = s.MaSach
                         WHERE ct.MaPhieu = @MaPM";
            return ExecuteQuery(q, new[] { new MySqlParameter("@MaPM", maPhieu) });
        }

        public bool XacNhanTraSach(string maPhieu, string tinhTrangTra, out string error)
        {
            error = "";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // 1. Lấy danh sách sách trong phiếu để cộng lại kho
                    DataTable dtCT = new DataTable();
                    MySqlCommand cmdGet = new MySqlCommand("SELECT MaSach, SoLuongMuon FROM ChiTietPhieuMuon WHERE MaPhieu=@MaPM", conn, trans);
                    cmdGet.Parameters.AddWithValue("@MaPM", maPhieu);
                    new MySqlDataAdapter(cmdGet).Fill(dtCT);

                    // Chỉ cộng lại kho nếu sách không bị mất
                    if (!tinhTrangTra.ToLower().Contains("mất"))
                    {
                        foreach (DataRow r in dtCT.Rows)
                        {
                            MySqlCommand cmdCong = new MySqlCommand("UPDATE Sach SET SoLuong = SoLuong + @SL WHERE MaSach = @MaSach", conn, trans);
                            cmdCong.Parameters.AddWithValue("@SL", Convert.ToInt32(r["SoLuongMuon"]));
                            cmdCong.Parameters.AddWithValue("@MaSach", r["MaSach"].ToString());
                            cmdCong.ExecuteNonQuery();
                        }
                    }

                    // 2. Cập nhật Chi tiết & Phiếu mượn
                    MySqlCommand cmdCT = new MySqlCommand("UPDATE ChiTietPhieuMuon SET TinhTrangKhiTra=@TT WHERE MaPhieu=@MaPM", conn, trans);
                    cmdCT.Parameters.AddWithValue("@TT", tinhTrangTra);
                    cmdCT.Parameters.AddWithValue("@MaPM", maPhieu);
                    cmdCT.ExecuteNonQuery();

                    MySqlCommand cmdPM = new MySqlCommand("UPDATE PhieuMuon SET NgayTraThucTe=NOW(), TrangThai='Đã trả' WHERE MaPhieu=@MaPM", conn, trans);
                    cmdPM.Parameters.AddWithValue("@MaPM", maPhieu);
                    cmdPM.ExecuteNonQuery();

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    error = ex.Message;
                    return false;
                }
            }
        }
    }
}