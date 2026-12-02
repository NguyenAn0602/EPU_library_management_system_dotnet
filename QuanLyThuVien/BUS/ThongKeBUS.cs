
using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL dal =
            new ThongKeDAL();

        // 1. Lay thong ke tong quan
        public ThongKeDTO LayTongQuan()
        {
            return dal.LayTongQuan();
        }

        // 2. Lay Top 5 sach muon nhieu
        public DataTable LayTopSach()
        {
            return dal.LayTopSach();
        }

        // 3. Lay danh sach doc gia qua han
        public DataTable LayDocGiaQuaHan()
        {
            return dal.LayDocGiaQuaHan();
        }
    }
}
