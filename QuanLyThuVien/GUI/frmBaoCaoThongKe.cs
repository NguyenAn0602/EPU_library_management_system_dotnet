
using System;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmBaoCaoThongKe : Form
    {
        // Khai bao lop BUS
        private readonly ThongKeBUS bus =
            new ThongKeBUS();

        // Constructor
        public frmBaoCaoThongKe()
        {
            InitializeComponent();

            // Gan su kien Form Load
            this.Load -= frmBaoCaoThongKe_Load;
            this.Load += frmBaoCaoThongKe_Load;

            // Gan su kien Button Lam moi
            btnThongKe.Click -= btnThongKe_Click;
            btnThongKe.Click += btnThongKe_Click;
        }

        // 1. HAM FORM LOAD
        // Giu nguyen ham cua ban
        private void frmBaoCaoThongKe_Load(
            object sender, EventArgs e)
        {
            // Cai dat DataGridView
            CaiDatBang();

            // Tai du lieu thong ke
            TaiThongKe();
        }

        // 2. CAI DAT DATAGRIDVIEW
        private void CaiDatBang()
        {
            // Bang Top 5 sach
            dgvTopSach.ReadOnly = true;

            dgvTopSach.AllowUserToAddRows = false;

            dgvTopSach.AllowUserToDeleteRows = false;

            dgvTopSach.MultiSelect = false;

            dgvTopSach.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTopSach.AutoGenerateColumns = true;

            dgvTopSach.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTopSach.RowHeadersVisible = false;

            // Bang doc gia qua han
            dgvQuaHan.ReadOnly = true;

            dgvQuaHan.AllowUserToAddRows = false;

            dgvQuaHan.AllowUserToDeleteRows = false;

            dgvQuaHan.MultiSelect = false;

            dgvQuaHan.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvQuaHan.AutoGenerateColumns = true;

            dgvQuaHan.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgvQuaHan.RowHeadersVisible = false;
        }

        // 3. TAI DU LIEU THONG KE
        private void TaiThongKe()
        {
            try
            {
                // Lay 3 so lieu tong quan
                ThongKeDTO tongQuan =
                    bus.LayTongQuan();

                // Tong so sach da muon
                lblTongLuotMuon.Text =
                    tongQuan.TongSachDaMuon.ToString("N0");

                // So sach thuoc phieu qua han
                lblSoSachQuaHan.Text =
                    tongQuan.SoSachQuaHan.ToString("N0");

                // Tong tien phat da thu
                lblTongTienPhat.Text =
                    tongQuan.TongTienPhatDaThu
                        .ToString("N0") + " VNĐ";

                // Load bang Top 5 sach
                dgvTopSach.DataSource =
                    bus.LayTopSach();

                // Load bang doc gia qua han
                dgvQuaHan.DataSource =
                    bus.LayDocGiaQuaHan();

                // Doi tieu de bang Top Sach
                DoiTenCot(
                    dgvTopSach,
                    "MaSach",
                    "Mã sách");

                DoiTenCot(
                    dgvTopSach,
                    "TenSach",
                    "Tên sách");

                DoiTenCot(
                    dgvTopSach,
                    "TongSoLuongMuon",
                    "Số cuốn đã mượn");

                // Doi tieu de bang Qua Han
                DoiTenCot(
                    dgvQuaHan,
                    "MaPhieu",
                    "Mã phiếu");

                DoiTenCot(
                    dgvQuaHan,
                    "MaDocGia",
                    "Mã độc giả");

                DoiTenCot(
                    dgvQuaHan,
                    "HoTen",
                    "Họ tên độc giả");

                DoiTenCot(
                    dgvQuaHan,
                    "TenSach",
                    "Tên sách");

                DoiTenCot(
                    dgvQuaHan,
                    "SoLuongMuon",
                    "Số lượng mượn");

                DoiTenCot(
                    dgvQuaHan,
                    "HanTra",
                    "Hạn trả");

                DoiTenCot(
                    dgvQuaHan,
                    "SoNgayQuaHan",
                    "Số ngày quá hạn");

                // Dinh dang cot ngay tra
                if (dgvQuaHan.Columns.Contains("HanTra"))
                {
                    dgvQuaHan.Columns["HanTra"]
                        .DefaultCellStyle.Format =
                        "dd/MM/yyyy HH:mm";
                }

                // Dinh dang cot so luong muon
                if (dgvTopSach.Columns.Contains(
                    "TongSoLuongMuon"))
                {
                    dgvTopSach.Columns[
                        "TongSoLuongMuon"]
                        .DefaultCellStyle.Format = "N0";
                }

                // Bo chon cac dong
                dgvTopSach.ClearSelection();
                dgvQuaHan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Khong the tai du lieu thong ke!\n"
                    + ex.Message,
                    "Loi thong ke",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // 4. DOI TEN COT DATAGRIDVIEW
        private void DoiTenCot(
            DataGridView dgv,
            string tenCot,
            string tieuDe)
        {
            if (dgv.Columns.Contains(tenCot))
            {
                dgv.Columns[tenCot].HeaderText =
                    tieuDe;
            }
        }

        // 5. NUT LAM MOI THONG KE
        private void btnThongKe_Click(
            object sender, EventArgs e)
        {
            TaiThongKe();

            // Khong can them SQL o day
            // Vi BUS va DAL da xu ly
        }

        private void lblTongLuotMuon_Click(object sender, EventArgs e)
        {

        }
    }
}
