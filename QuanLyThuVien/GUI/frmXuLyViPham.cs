using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmXuLyViPham : Form
    {
        private readonly ViPhamBUS bus = new ViPhamBUS();
        private string maDangChon = "";
        private bool dangNapDuLieu = false;

        // Biến lưu kích thước gốc để tự động co giãn
        private Size kichThuocFormGoc;
        private readonly Dictionary<Control, Rectangle> viTriGoc = new Dictionary<Control, Rectangle>();
        private Button btnManHinh9;

        public frmXuLyViPham()
        {
            InitializeComponent();

            this.FormClosed += (s, e) => Application.Exit();

            // Tạo nút chuyển sang Form 9
            btnManHinh9 = new Button();
            btnManHinh9.Text = "Báo cáo thống kê >>";
            btnManHinh9.Size = new Size(155, 32);
            btnManHinh9.Location = new Point(
                this.ClientSize.Width - btnManHinh9.Width - 25,
                this.ClientSize.Height - btnManHinh9.Height - 12);
            btnManHinh9.Click += (s, e) =>
            {
                this.Hide();
                frmBaoCaoThongKe frm = new frmBaoCaoThongKe();
                frm.ShowDialog();
            };
            this.Controls.Add(btnManHinh9);
            btnManHinh9.BringToFront();

            Load += frmXuLyViPham_Load;
            cboMaPhieu.SelectedIndexChanged += cboMaPhieu_SelectedIndexChanged;
            cboLoaiViPham.SelectedIndexChanged += cboLoaiViPham_SelectedIndexChanged;
            btnTinhPhat.Click += btnTinhPhat_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnDaDong.Click += btnDaDong_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvViPham.CellClick += dgvViPham_CellClick;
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
                if (c == btnManHinh9) continue;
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

                if (c is GroupBox)
                {
                    c.Location = new Point(newX, newY);
                    c.Size = new Size(this.ClientSize.Width - newX - lePhai, newH);
                }
                else if (c is DataGridView)
                {
                    c.Location = new Point(newX, newY);
                    int chieuCaoBang = this.ClientSize.Height - newY - 55;
                    c.Size = new Size(this.ClientSize.Width - newX - lePhai, Math.Max(100, chieuCaoBang));
                }
                else if (c is TextBox || c is ComboBox)
                {
                    c.Location = new Point(newX, newY);
                    c.Width = newW;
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

            if (btnManHinh9 != null)
            {
                btnManHinh9.Location = new Point(
                    this.ClientSize.Width - btnManHinh9.Width - lePhai,
                    this.ClientSize.Height - btnManHinh9.Height - 12);
            }
            this.ResumeLayout();
        }

        private void frmXuLyViPham_Load(object sender, EventArgs e)
        {
            LuuTrangThaiGoc();
            CoGianGiaoDien();
            this.Resize += (s, ev) => CoGianGiaoDien();

            dangNapDuLieu = true;

            cboLoaiViPham.Items.Clear();
            cboLoaiViPham.Items.AddRange(new object[] { "Quá hạn", "Mất sách", "Hư hỏng" });
            cboLoaiViPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiViPham.SelectedIndex = 0;

            cboMaPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaSach.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNV.DropDownStyle = ComboBoxStyle.DropDownList;

            cboMaPhieu.DisplayMember = "HienThi";
            cboMaPhieu.ValueMember = "MaPhieu";
            cboMaPhieu.DataSource = bus.LayPhieuMuon();

            cboMaNV.DisplayMember = "HienThi";
            cboMaNV.ValueMember = "MaNV";
            cboMaNV.DataSource = bus.LayNhanVien();

            dgvViPham.ReadOnly = true;
            dgvViPham.AllowUserToAddRows = false;
            dgvViPham.MultiSelect = false;
            dgvViPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViPham.AutoGenerateColumns = true;
            dgvViPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txtMaViPham.ReadOnly = true;
            txtSoNgayQuaHan.ReadOnly = true;
            txtTrangThaiThanhToan.ReadOnly = true;
            txtNgayThanhToan.ReadOnly = true;

            dangNapDuLieu = false;

            NapSachTheoPhieu();
            TaiDanhSach();
            LamMoiNhap();
        }

        private string GiaTriChon(ComboBox cbo)
        {
            if (cbo.SelectedValue == null || cbo.SelectedValue is DataRowView)
                return "";
            return Convert.ToString(cbo.SelectedValue);
        }

        private void NapSachTheoPhieu()
        {
            string maPhieu = GiaTriChon(cboMaPhieu);
            cboMaSach.DataSource = null;

            if (!string.IsNullOrEmpty(maPhieu))
            {
                cboMaSach.DisplayMember = "HienThi";
                cboMaSach.ValueMember = "MaSach";
                cboMaSach.DataSource = bus.LaySachTheoPhieu(maPhieu);
            }
        }

        private void cboMaPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;

            NapSachTheoPhieu();
            string maPhieu = GiaTriChon(cboMaPhieu);

            if (!string.IsNullOrEmpty(maPhieu))
            {
                int soNgay = bus.TinhSoNgayQuaHan(maPhieu);
                txtSoNgayQuaHan.Text = soNgay.ToString();

                if (cboLoaiViPham.Text == "Quá hạn")
                {
                    decimal tienPhat = soNgay * ViPhamBUS.MucPhatQuaHanMoiNgay;
                    txtTienPhat.Text = tienPhat.ToString("0.##");
                }
            }
        }

        private void cboLoaiViPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;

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

        private void TaiDanhSach(string tuKhoa = "")
        {
            dgvViPham.DataSource = bus.LayDanhSach(tuKhoa);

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
            DoiTenCot("TrangThaiThanhToan", "Thanh toán");
            DoiTenCot("NgayThanhToan", "Ngày thanh toán");

            foreach (DataGridViewRow row in dgvViPham.Rows)
            {
                string tt = GiaTriDong(row, "TrangThaiThanhToan");
                row.DefaultCellStyle.BackColor = (tt == "Đã thanh toán")
                    ? Color.FromArgb(212, 239, 223)
                    : Color.FromArgb(250, 219, 216);
            }

            dgvViPham.ClearSelection();
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvViPham.Columns.Contains(tenCot))
                dgvViPham.Columns[tenCot].HeaderText = tieuDe;
        }

        private void LamMoiNhap()
        {
            dangNapDuLieu = true;
            maDangChon = "";

            cboMaPhieu.Enabled = true;
            cboMaSach.Enabled = true;
            btnSua.Enabled = true;
            btnDaDong.Enabled = true;

            if (cboMaPhieu.Items.Count > 0) cboMaPhieu.SelectedIndex = 0;
            if (cboLoaiViPham.Items.Count > 0) cboLoaiViPham.SelectedIndex = 0;
            if (cboMaNV.Items.Count > 0) cboMaNV.SelectedIndex = 0;

            txtTienPhat.ReadOnly = true;
            txtTienPhat.Text = "0";
            txtMoTa.Clear();
            txtTrangThaiThanhToan.Text = "Chưa thanh toán";
            txtNgayThanhToan.Clear();

            dangNapDuLieu = false;

            NapSachTheoPhieu();
            txtMaViPham.Text = bus.TaoMaMoi();

            string maPhieu = GiaTriChon(cboMaPhieu);
            if (!string.IsNullOrEmpty(maPhieu))
            {
                int soNgay = bus.TinhSoNgayQuaHan(maPhieu);
                txtSoNgayQuaHan.Text = soNgay.ToString();
                txtTienPhat.Text = (soNgay * ViPhamBUS.MucPhatQuaHanMoiNgay).ToString("0.##");
            }

            dgvViPham.ClearSelection();
        }

        private ViPhamDTO LayDuLieu()
        {
            return new ViPhamDTO
            {
                MaViPham = txtMaViPham.Text.Trim(),
                MaPhieu = GiaTriChon(cboMaPhieu),
                MaSach = GiaTriChon(cboMaSach),
                MaNV = GiaTriChon(cboMaNV),
                LoaiViPham = cboLoaiViPham.Text,
                MoTa = txtMoTa.Text.Trim(),
                SoNgayQuaHan = int.Parse(txtSoNgayQuaHan.Text),
                TienPhat = decimal.Parse(txtTienPhat.Text)
            };
        }

        private void btnTinhPhat_Click(object sender, EventArgs e)
        {
            string maPhieu = GiaTriChon(cboMaPhieu);
            int soNgay = bus.TinhSoNgayQuaHan(maPhieu);
            txtSoNgayQuaHan.Text = soNgay.ToString();
            txtTienPhat.Text = (soNgay * ViPhamBUS.MucPhatQuaHanMoiNgay).ToString("0.##");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ViPhamDTO vp = LayDuLieu();
            if (bus.Them(vp))
            {
                MessageBox.Show("Thêm vi phạm thành công!");
                TaiDanhSach();
                LamMoiNhap();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ViPhamDTO vp = LayDuLieu();
            vp.MaViPham = maDangChon;

            if (bus.Sua(vp))
            {
                MessageBox.Show("Sửa vi phạm thành công!");
                TaiDanhSach();
                LamMoiNhap();
            }
        }

        private void btnDaDong_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Xác nhận đã thu tiền phạt?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes && bus.XacNhanThanhToan(maDangChon))
            {
                MessageBox.Show("Đã thanh toán thành công!");
                TaiDanhSach();
                LamMoiNhap();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach();
            LamMoiNhap();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text.Trim());
        }

        private string GiaTriDong(DataGridViewRow row, string tenCot)
        {
            object value = row.Cells[tenCot].Value;
            return (value == null || value == DBNull.Value) ? "" : Convert.ToString(value);
        }

        private void dgvViPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvViPham.Rows[e.RowIndex];
            dangNapDuLieu = true;

            maDangChon = GiaTriDong(row, "MaViPham");
            txtMaViPham.Text = maDangChon;
            cboMaPhieu.SelectedValue = GiaTriDong(row, "MaPhieu");

            dangNapDuLieu = false;

            NapSachTheoPhieu();
            cboMaSach.SelectedValue = GiaTriDong(row, "MaSach");
            cboMaNV.SelectedValue = int.Parse(GiaTriDong(row, "MaNV"));
            cboLoaiViPham.SelectedItem = GiaTriDong(row, "LoaiViPham");
            txtMoTa.Text = GiaTriDong(row, "MoTa");
            txtSoNgayQuaHan.Text = GiaTriDong(row, "SoNgayQuaHan");
            txtTienPhat.Text = Convert.ToDecimal(row.Cells["TienPhat"].Value).ToString("0.##");
            txtTrangThaiThanhToan.Text = GiaTriDong(row, "TrangThaiThanhToan");
            txtNgayThanhToan.Text = GiaTriDong(row, "NgayThanhToan");

            cboMaPhieu.Enabled = false;
            cboMaSach.Enabled = false;

            bool chuaThanhToan = txtTrangThaiThanhToan.Text != "Đã thanh toán";
            btnSua.Enabled = chuaThanhToan;
            btnDaDong.Enabled = chuaThanhToan;
            txtTienPhat.ReadOnly = !chuaThanhToan || cboLoaiViPham.Text == "Quá hạn";
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void grpThongTinViPham_Enter(object sender, EventArgs e) { }
    }
}