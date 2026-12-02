using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmXuLyViPham : Form
    {
        private readonly ViPhamBUS bus =
            new ViPhamBUS();

        private string maDangChon = "";
        private bool dangNapDuLieu = false;

        // Constructor
        public frmXuLyViPham()
        {
            InitializeComponent();

            // Tao nut chuyen sang man hinh 9 (Bao cao thong ke)
            Button btnManHinh9 = new Button();
            btnManHinh9.Text = "Báo cáo thống kê >>";
            btnManHinh9.Size = new System.Drawing.Size(155, 32);
            btnManHinh9.Location = new System.Drawing.Point(685, 15);
            btnManHinh9.Click += (s, e) =>
            {
                this.Hide();
                frmBaoCaoThongKe frm = new frmBaoCaoThongKe();
                frm.FormClosed += (s2, e2) => this.Show();
                frm.Show();
            };
            this.Controls.Add(btnManHinh9);

            // Gan su kien khi mo Form (thieu dong nay se mat toan bo du lieu)
            Load -= frmXuLyViPham_Load;
            Load += frmXuLyViPham_Load;

            cboMaPhieu.SelectedIndexChanged -= cboMaPhieu_SelectedIndexChanged;
            cboMaPhieu.SelectedIndexChanged += cboMaPhieu_SelectedIndexChanged;

            btnTinhPhat.Click -= btnTinhPhat_Click;
            btnTinhPhat.Click += btnTinhPhat_Click;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnSua.Click -= btnSua_Click;
            btnSua.Click += btnSua_Click;

            btnDaDong.Click -= btnDaDong_Click;
            btnDaDong.Click += btnDaDong_Click;

            btnLamMoi.Click -= btnLamMoi_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            btnTimKiem.Click -= btnTimKiem_Click;
            btnTimKiem.Click += btnTimKiem_Click;

            dgvViPham.CellClick -= dgvViPham_CellClick;
            dgvViPham.CellClick += dgvViPham_CellClick;
        }

        // 1. Form Load
        private void frmXuLyViPham_Load(
            object sender, EventArgs e)
        {
            try
            {
                dangNapDuLieu = true;

                // ComboBox loai vi pham
                cboLoaiViPham.Items.Clear();

                cboLoaiViPham.Items.AddRange(
                    new object[]
                    {
                        "Quá hạn",
                        "Mất sách",
                        "Hư hỏng"
                    });

                cboLoaiViPham.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cboLoaiViPham.SelectedIndex = 0;

                // Cac ComboBox khac
                cboMaPhieu.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cboMaSach.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cboMaNV.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                // Nap phieu muon
                cboMaPhieu.DisplayMember = "HienThi";
                cboMaPhieu.ValueMember = "MaPhieu";
                cboMaPhieu.DataSource =
                    bus.LayPhieuMuon();

                // Nap nhan vien
                cboMaNV.DisplayMember = "HienThi";
                cboMaNV.ValueMember = "MaNV";
                cboMaNV.DataSource =
                    bus.LayNhanVien();

                // Cai dat DataGridView
                dgvViPham.ReadOnly = true;

                dgvViPham.AllowUserToAddRows = false;

                dgvViPham.MultiSelect = false;

                dgvViPham.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvViPham.AutoGenerateColumns = true;

                dgvViPham.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // TextBox chi doc
                txtMaViPham.ReadOnly = true;
                txtSoNgayQuaHan.ReadOnly = true;
                txtTrangThaiThanhToan.ReadOnly = true;
                txtNgayThanhToan.ReadOnly = true;

                dangNapDuLieu = false;

                NapSachTheoPhieu();
                TaiDanhSach();
                LamMoiNhap();
            }
            catch (Exception ex)
            {
                dangNapDuLieu = false;

                MessageBox.Show(
                    "Loi tai Form: " + ex.Message);
            }
        }

        // 2. Lay ma tu ComboBox
        private string GiaTriChon(ComboBox cbo)
        {
            if (cbo.SelectedValue == null)
                return "";

            if (cbo.SelectedValue is DataRowView)
                return "";

            return Convert.ToString(cbo.SelectedValue);
        }

        // 3. Nap sach theo phieu muon
        private void NapSachTheoPhieu()
        {
            string maPhieu =
                GiaTriChon(cboMaPhieu);

            cboMaSach.DataSource = null;

            if (string.IsNullOrEmpty(maPhieu))
                return;

            DataTable dt =
                bus.LaySachTheoPhieu(maPhieu);

            cboMaSach.DisplayMember = "HienThi";
            cboMaSach.ValueMember = "MaSach";
            cboMaSach.DataSource = dt;
        }

        // 4. Thay doi phieu muon
        private void cboMaPhieu_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (dangNapDuLieu)
                return;

            try
            {
                NapSachTheoPhieu();

                string maPhieu =
                    GiaTriChon(cboMaPhieu);

                if (!string.IsNullOrEmpty(maPhieu))
                {
                    int soNgay =
                        bus.TinhSoNgayQuaHan(maPhieu);

                    txtSoNgayQuaHan.Text =
                        soNgay.ToString();

                    if (cboLoaiViPham.Text == "Quá hạn")
                    {
                        decimal tienPhat =
                            soNgay *
                            ViPhamBUS.MucPhatQuaHanMoiNgay;

                        txtTienPhat.Text =
                            tienPhat.ToString("0.##");
                    }
                }
                else
                {
                    txtSoNgayQuaHan.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi nap sach: " + ex.Message);
            }
        }

        // 4b. Thay doi loai vi pham
        private void cboLoaiViPham_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (dangNapDuLieu)
                return;

            if (cboLoaiViPham.Text == "Quá hạn")
            {
                txtTienPhat.ReadOnly = true;
                btnTinhPhat_Click(sender, e);
            }
            else
            {
                txtTienPhat.ReadOnly = false;
                txtTienPhat.Text = "0";
                txtTienPhat.Focus();
            }
        }

        // 5. Tai danh sach vi pham
        private void TaiDanhSach(string tuKhoa = "")
        {
            dgvViPham.DataSource =
                bus.LayDanhSach(tuKhoa);

            DoiTenCot("MaViPham", "Mã vi phạm");
            DoiTenCot("MaPhieu", "Mã phiếu");
            DoiTenCot("MaSach", "Mã sách");
            DoiTenCot("TenDocGia", "Độc giả");
            DoiTenCot("TenSach", "Tên sách");
            DoiTenCot("MaNV", "Nhân viên");
            DoiTenCot("LoaiViPham", "Loại vi phạm");
            DoiTenCot("MoTa", "Mô tả");
            DoiTenCot("SoNgayQuaHan", "Ngày quá hạn");
            DoiTenCot("TienPhat", "Tiền phạt");
            DoiTenCot("NgayLap", "Ngày lập");
            DoiTenCot(
                "TrangThaiThanhToan",
                "Thanh toán");

            DoiTenCot(
                "NgayThanhToan",
                "Ngày thanh toán");

            // To mau trang thai thanh toan
            foreach (DataGridViewRow row in dgvViPham.Rows)
            {
                string tt =
                    GiaTriDong(row, "TrangThaiThanhToan");

                if (tt == "Đã thanh toán")
                {
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(212, 239, 223);
                }
                else
                {
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(250, 219, 216);
                }
            }

            dgvViPham.ClearSelection();
        }

        // 6. Doi tieu de cot
        private void DoiTenCot(
            string tenCot, string tieuDe)
        {
            if (dgvViPham.Columns.Contains(tenCot))
            {
                dgvViPham.Columns[tenCot].HeaderText =
                    tieuDe;
            }
        }

        // 7. Lam moi thong tin nhap
        private void LamMoiNhap()
        {
            dangNapDuLieu = true;

            maDangChon = "";

            cboMaPhieu.Enabled = true;
            cboMaSach.Enabled = true;
            btnSua.Enabled = true;
            btnDaDong.Enabled = true;

            if (cboMaPhieu.Items.Count > 0)
            {
                cboMaPhieu.SelectedIndex = 0;
            }
            else
            {
                cboMaPhieu.SelectedIndex = -1;
            }

            if (cboLoaiViPham.Items.Count > 0)
                cboLoaiViPham.SelectedIndex = 0;

            if (cboMaNV.Items.Count > 0)
                cboMaNV.SelectedIndex = 0;

            txtTienPhat.ReadOnly = true;
            txtTienPhat.Text = "0";
            txtMoTa.Clear();

            txtTrangThaiThanhToan.Text =
                "Chưa thanh toán";

            txtNgayThanhToan.Clear();

            dangNapDuLieu = false;

            NapSachTheoPhieu();

            // Tao ma vi pham
            txtMaViPham.Text = bus.TaoMaMoi();

            string maPhieu =
                GiaTriChon(cboMaPhieu);

            if (!string.IsNullOrEmpty(maPhieu))
            {
                int soNgay =
                    bus.TinhSoNgayQuaHan(maPhieu);

                txtSoNgayQuaHan.Text =
                    soNgay.ToString();

                decimal tienPhat =
                    soNgay *
                    ViPhamBUS.MucPhatQuaHanMoiNgay;

                txtTienPhat.Text =
                    tienPhat.ToString("0.##");
            }
            else
            {
                txtSoNgayQuaHan.Text = "0";
            }

            dgvViPham.ClearSelection();
        }

        // 8. Lay thong tin tu giao dien
        private ViPhamDTO LayDuLieu()
        {
            int soNgay;
            decimal tienPhat;

            if (!int.TryParse(
                txtSoNgayQuaHan.Text, out soNgay))
            {
                throw new Exception(
                    "So ngay qua han khong hop le!");
            }

            if (!decimal.TryParse(
                txtTienPhat.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out tienPhat))
            {
                throw new Exception(
                    "Tien phat phai la so!");
            }

            ViPhamDTO vp = new ViPhamDTO();

            vp.MaViPham =
                txtMaViPham.Text.Trim();

            vp.MaPhieu =
                GiaTriChon(cboMaPhieu);

            vp.MaSach =
                GiaTriChon(cboMaSach);

            vp.MaNV =
                GiaTriChon(cboMaNV);

            vp.LoaiViPham =
                cboLoaiViPham.Text;

            vp.MoTa =
                txtMoTa.Text.Trim();

            vp.SoNgayQuaHan = soNgay;

            vp.TienPhat = tienPhat;

            return vp;
        }

        // 9. Nut Tinh phat
        private void btnTinhPhat_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (cboLoaiViPham.Text != "Quá hạn")
                {
                    MessageBox.Show(
                        "Muc phat mat/hong sach phai " +
                        "nhap theo quy dinh cua nhom.");

                    return;
                }

                string maPhieu =
                    GiaTriChon(cboMaPhieu);

                if (string.IsNullOrEmpty(maPhieu))
                {
                    MessageBox.Show(
                        "Vui long chon phieu muon!");
                    return;
                }

                int soNgay =
                    bus.TinhSoNgayQuaHan(maPhieu);

                txtSoNgayQuaHan.Text =
                    soNgay.ToString();

                decimal tienPhat =
                    soNgay *
                    ViPhamBUS.MucPhatQuaHanMoiNgay;

                txtTienPhat.Text =
                    tienPhat.ToString("0.##");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi tinh phat: " + ex.Message);
            }
        }

        // 10. Nut Them
        private void btnThem_Click(
            object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show(
                    "Hay nhan Lam moi truoc khi them!");
                return;
            }

            try
            {
                ViPhamDTO vp = LayDuLieu();

                if (bus.Them(vp))
                {
                    MessageBox.Show(
                        "Them vi pham thanh cong!");

                    TaiDanhSach();
                    LamMoiNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi them vi pham: " + ex.Message);
            }
        }

        // 11. Nut Sua
        private void btnSua_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show(
                    "Vui long chon vi pham can sua!");
                return;
            }

            if (txtTrangThaiThanhToan.Text ==
                "Đã thanh toán")
            {
                MessageBox.Show(
                    "Vi pham da thanh toan " +
                    "khong duoc sua!");
                return;
            }

            try
            {
                ViPhamDTO vp = LayDuLieu();

                vp.MaViPham = maDangChon;

                if (bus.Sua(vp))
                {
                    MessageBox.Show(
                        "Sua vi pham thanh cong!");

                    TaiDanhSach();
                    LamMoiNhap();
                }
                else
                {
                    MessageBox.Show(
                        "Khong co thay doi hoac " +
                        "vi pham da thanh toan!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi sua vi pham: " + ex.Message);
            }
        }

        // 12. Nut Da dong tien
        private void btnDaDong_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show(
                    "Vui long chon vi pham!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Xac nhan da thu tien phat?",
                "Xac nhan thanh toan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (bus.XacNhanThanhToan(maDangChon))
                {
                    MessageBox.Show(
                        "Da thanh toan thanh cong!");

                    TaiDanhSach();
                    LamMoiNhap();
                }
                else
                {
                    MessageBox.Show(
                        "Vi pham da thanh toan " +
                        "hoac khong ton tai!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi thanh toan: " + ex.Message);
            }
        }

        // 13. Nut Lam moi
        private void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            try
            {
                txtTimKiem.Clear();

                TaiDanhSach();
                LamMoiNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi lam moi: " + ex.Message);
            }
        }

        // 14. Nut Tim kiem
        private void btnTimKiem_Click(
            object sender, EventArgs e)
        {
            try
            {
                string tuKhoa =
                    txtTimKiem.Text.Trim();

                TaiDanhSach(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi tim kiem: " + ex.Message);
            }
        }

        // 15. Ham doc gia tri DataGridView
        private string GiaTriDong(
            DataGridViewRow row,
            string tenCot)
        {
            object value =
                row.Cells[tenCot].Value;

            if (value == null ||
                value == DBNull.Value)
            {
                return "";
            }

            return Convert.ToString(value);
        }

        // 16. Chon dong trong DataGridView
        private void dgvViPham_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dgvViPham.Rows[e.RowIndex];

                dangNapDuLieu = true;

                maDangChon =
                    GiaTriDong(row, "MaViPham");

                txtMaViPham.Text = maDangChon;

                cboMaPhieu.SelectedValue =
                    GiaTriDong(row, "MaPhieu");

                dangNapDuLieu = false;

                // Nap sach cua phieu dang chon
                NapSachTheoPhieu();

                cboMaSach.SelectedValue =
                    GiaTriDong(row, "MaSach");

                int maNVChon;
                if (int.TryParse(
                    GiaTriDong(row, "MaNV"),
                    out maNVChon))
                {
                    cboMaNV.SelectedValue = maNVChon;
                }

                cboLoaiViPham.SelectedItem =
                    GiaTriDong(row, "LoaiViPham");

                txtMoTa.Text =
                    GiaTriDong(row, "MoTa");

                txtSoNgayQuaHan.Text =
                    GiaTriDong(row, "SoNgayQuaHan");

                decimal tienPhat =
                    Convert.ToDecimal(
                        row.Cells["TienPhat"].Value);

                txtTienPhat.Text =
                    tienPhat.ToString("0.##");

                txtTrangThaiThanhToan.Text =
                    GiaTriDong(
                        row,
                        "TrangThaiThanhToan");

                txtNgayThanhToan.Text =
                    GiaTriDong(
                        row,
                        "NgayThanhToan");

                // Khong cho thay doi phieu/sach khi sua
                cboMaPhieu.Enabled = false;
                cboMaSach.Enabled = false;

                // Khoa nut Sua & Da dong neu da thanh toan
                bool chuaThanhToan =
                    txtTrangThaiThanhToan.Text != "Đã thanh toán";

                btnSua.Enabled = chuaThanhToan;
                btnDaDong.Enabled = chuaThanhToan;
                txtTienPhat.ReadOnly =
                    !chuaThanhToan || cboLoaiViPham.Text == "Quá hạn";
            }
            catch (Exception ex)
            {
                dangNapDuLieu = false;

                MessageBox.Show(
                    "Loi chon dong: " + ex.Message);
            }
        }

        // 17. GIU NGUYEN HAM LABEL2 CUA BAN
        private void label2_Click(
            object sender, EventArgs e)
        {

        }
    }
}