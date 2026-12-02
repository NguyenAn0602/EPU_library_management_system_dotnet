using System;
using System.Collections.Generic;
using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class MuonTraBUS
    {
        private MuonTraDAL dal = new MuonTraDAL();

        public DataTable GetAllDocGia() => dal.GetAllDocGia();
        public bool ThemDocGia(DocGiaDTO dg) => dal.ThemDocGia(dg);
        public bool SuaDocGia(DocGiaDTO dg) => dal.SuaDocGia(dg);
        public bool XoaDocGia(string maDG) => dal.XoaDocGia(maDG);
        public bool GiaHanThe(string maDG) => dal.GiaHanThe(maDG);

        public DataTable GetSachConTrongKho() => dal.GetSachConTrongKho();
        public DataTable GetPhieuMuonAll() => dal.GetPhieuMuonAll();
        public bool LapPhieuMuon(string maPhieu, string maDG, string maNV, DateTime hanTra, List<ChiTietMuonDTO> gioSach, out string error)
            => dal.LapPhieuMuon(maPhieu, maDG, maNV, hanTra, gioSach, out error);

        public DataTable GetPhieuDangMuon() => dal.GetPhieuDangMuon();
        public DataTable GetChiTietPhieu(string maPhieu) => dal.GetChiTietPhieu(maPhieu);
        public bool XacNhanTraSach(string maPhieu, string tinhTrangTra, out string error)
            => dal.XacNhanTraSach(maPhieu, tinhTrangTra, out error);
    }
}