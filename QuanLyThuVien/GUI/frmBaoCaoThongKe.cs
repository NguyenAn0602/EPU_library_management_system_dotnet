using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmBaoCaoThongKe : Form
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();

        // Biến lưu kích thước gốc để tự động co giãn
        private Size kichThuocFormGoc;
        private readonly Dictionary<Control, Rectangle> viTriGoc = new Dictionary<Control, Rectangle>();

        public frmBaoCaoThongKe()
        {
            InitializeComponent();

            this.FormClosed += (s, e) => Application.Exit();

            this.Load += frmBaoCaoThongKe_Load;
            btnThongKe.Click += btnThongKe_Click;
        }

        private void LuuTrangThaiGoc()
        {
            kichThuocFormGoc = this.ClientSize;
            viTriGoc.Clear();
            LuuControlDeQuy(this);
        }

        private void LuuControlDeQuy(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                viTriGoc[c] = new Rectangle(c.Location, c.Size);
                if (c.HasChildren)
                    LuuControlDeQuy(c);
            }
        }

        private void CoGianGiaoDien()
        {
            if (kichThuocFormGoc.Width == 0 || kichThuocFormGoc.Height == 0) return;

            float tyLeX = (float)this.ClientSize.Width / kichThuocFormGoc.Width;
            float tyLeY = (float)this.ClientSize.Height / kichThuocFormGoc.Height;
            int lePhai = 25;

            this.SuspendLayout();
            foreach (var item in viTriGoc)
            {
                Control c = item.Key;
                Rectangle rect = item.Value;

                int newX = (int)Math.Round(rect.X * tyLeX);
                int newY = (int)Math.Round(rect.Y * tyLeY);
                int newW = (int)Math.Round(rect.Width * tyLeX);
                int newH = (int)Math.Round(rect.Height * tyLeY);

                if (c == dgvQuaHan)
                {
                    c.Location = new Point(newX, newY);
                    c.Size = new Size(this.ClientSize.Width - newX - lePhai, newH);
                }
                else if (c is Label)
                {
                    c.Location = new Point(newX, newY);
                }
                else
                {
                    c.Bounds = new Rectangle(newX, newY, newW, newH);
                }
            }
            this.ResumeLayout();
        }

        private void frmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            LuuTrangThaiGoc();
            CoGianGiaoDien();
            this.Resize += (s, ev) => CoGianGiaoDien();

            CaiDatBang();
            TaiThongKe();
        }

        private void CaiDatBang()
        {
            // Bảng Top 5 sách mượn nhiều nhất
            dgvTopSach.ReadOnly = true;
            dgvTopSach.AllowUserToAddRows = false;
            dgvTopSach.AllowUserToDeleteRows = false;
            dgvTopSach.MultiSelect = false;
            dgvTopSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopSach.AutoGenerateColumns = true;
            dgvTopSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopSach.RowHeadersVisible = false;

            // Bảng Danh sách độc giả quá hạn
            dgvQuaHan.ReadOnly = true;
            dgvQuaHan.AllowUserToAddRows = false;
            dgvQuaHan.AllowUserToDeleteRows = false;
            dgvQuaHan.MultiSelect = false;
            dgvQuaHan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuaHan.AutoGenerateColumns = true;
            dgvQuaHan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuaHan.RowHeadersVisible = false;
        }

        private void TaiThongKe()
        {
            ThongKeDTO tongQuan = bus.LayTongQuan();
            lblTongLuotMuon.Text = tongQuan.TongSachDaMuon.ToString("N0");
            lblSoSachQuaHan.Text = tongQuan.SoSachQuaHan.ToString("N0");
            lblTongTienPhat.Text = tongQuan.TongTienPhatDaThu.ToString("N0") + " VNĐ";

            dgvTopSach.DataSource = bus.LayTopSach();
            dgvQuaHan.DataSource = bus.LayDocGiaQuaHan();

            DoiTenCot(dgvTopSach, "MaSach", "Mã sách");
            DoiTenCot(dgvTopSach, "TenSach", "Tên sách");
            DoiTenCot(dgvTopSach, "TongSoLuongMuon", "Số cuốn đã mượn");

            DoiTenCot(dgvQuaHan, "MaPhieu", "Mã phiếu");
            DoiTenCot(dgvQuaHan, "MaDocGia", "Mã độc giả");
            DoiTenCot(dgvQuaHan, "HoTen", "Họ tên độc giả");
            DoiTenCot(dgvQuaHan, "TenSach", "Tên sách");
            DoiTenCot(dgvQuaHan, "SoLuongMuon", "Số lượng mượn");
            DoiTenCot(dgvQuaHan, "HanTra", "Hạn trả");
            DoiTenCot(dgvQuaHan, "SoNgayQuaHan", "Số ngày quá hạn");

            if (dgvQuaHan.Columns.Contains("HanTra"))
                dgvQuaHan.Columns["HanTra"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            if (dgvTopSach.Columns.Contains("TongSoLuongMuon"))
                dgvTopSach.Columns["TongSoLuongMuon"].DefaultCellStyle.Format = "N0";

            dgvTopSach.ClearSelection();
            dgvQuaHan.ClearSelection();
        }

        private void DoiTenCot(DataGridView dgv, string tenCot, string tieuDe)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].HeaderText = tieuDe;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            TaiThongKe();
        }

        private void lblTongLuotMuon_Click(object sender, EventArgs e) { }
    }
}