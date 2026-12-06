using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien.GUI
{
    public partial class frmQuanLyNhanVien : Form
    {
        private readonly NhanVienBUS bus = new NhanVienBUS();

        // Biến lưu kích thước gốc của Form và các Control để tự động co giãn
        private Size kichThuocFormGoc;
        private readonly Dictionary<Control, Rectangle> viTriGoc = new Dictionary<Control, Rectangle>();
        private Button btnManHinh8;

        public frmQuanLyNhanVien()
        {
            InitializeComponent();

            this.FormClosed += (s, e) => Application.Exit();

            // Tạo nút chuyển màn hình 8
            btnManHinh8 = new Button();
            btnManHinh8.Text = "Xử lý vi phạm >>";
            btnManHinh8.Size = new Size(140, 32);
            btnManHinh8.Location = new Point(
                this.ClientSize.Width - btnManHinh8.Width - 25,
                this.ClientSize.Height - btnManHinh8.Height - 12);
            btnManHinh8.Click += (s, e) =>
            {
                this.Hide();
                frmXuLyViPham frm = new frmXuLyViPham();
                frm.ShowDialog();
            };
            this.Controls.Add(btnManHinh8);
            btnManHinh8.BringToFront();

            // Gắn sự kiện
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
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
                if (c == btnManHinh8) continue;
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
                else if (c is TextBox || c is ComboBox || c is DateTimePicker)
                {
                    c.Location = new Point(newX, newY);
                    c.Width = newW;
                }
                else if (c is CheckBox || c is Label)
                {
                    c.Location = new Point(newX, newY);
                }
                else
                {
                    c.Bounds = new Rectangle(newX, newY, newW, newH);
                }
            }

            if (btnManHinh8 != null)
            {
                btnManHinh8.Location = new Point(
                    this.ClientSize.Width - btnManHinh8.Width - lePhai,
                    this.ClientSize.Height - btnManHinh8.Height - 12);
            }
            this.ResumeLayout();
        }

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            // Lưu tọa độ chuẩn sau khi Windows đã scale DPI xong và chạy co giãn ngay
            LuuTrangThaiGoc();
            CoGianGiaoDien();
            this.Resize += (s, ev) => CoGianGiaoDien();

            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "Quản lý", "Thủ thư" });

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;

            cboGioiTinh.SelectedIndex = 0;
            cboVaiTro.SelectedIndex = 1;

            txtMaNV.ReadOnly = true;
            txtMatKhau.UseSystemPasswordChar = true;

            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.AutoGenerateColumns = true;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadNhanVien();
        }

        private void LoadNhanVien(string tuKhoa = "")
        {
            dgvNhanVien.DataSource = bus.LayDanhSach(tuKhoa);

            if (dgvNhanVien.Columns.Contains("TrangThaiTaiKhoan"))
                dgvNhanVien.Columns["TrangThaiTaiKhoan"].Visible = false;

            DoiTenCot("MaNV", "Mã NV");
            DoiTenCot("HoTen", "Họ tên");
            DoiTenCot("NgaySinh", "Ngày sinh");
            DoiTenCot("GioiTinh", "Giới tính");
            DoiTenCot("SoDienThoai", "Điện thoại");
            DoiTenCot("Email", "Email");
            DoiTenCot("DiaChi", "Địa chỉ");
            DoiTenCot("TenDangNhap", "Tài khoản");
            DoiTenCot("VaiTro", "Vai trò");
            DoiTenCot("TrangThai", "Hoạt động");

            dgvNhanVien.ClearSelection();
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvNhanVien.Columns.Contains(tenCot))
                dgvNhanVien.Columns[tenCot].HeaderText = tieuDe;
        }

        private NhanVienDTO LayThongTin()
        {
            int maNV = 0;
            int.TryParse(txtMaNV.Text, out maNV);

            string gioiTinh = "Nam";
            if (cboGioiTinh.Text == "Nữ") gioiTinh = "Nu";
            else if (cboGioiTinh.Text == "Khác") gioiTinh = "Khac";

            string vaiTro = cboVaiTro.Text == "Quản lý" ? "QuanLy" : "ThuThu";

            return new NhanVienDTO
            {
                MaNV = maNV,
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = gioiTinh,
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                TrangThai = chkHoatDong.Checked,
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                VaiTro = vaiTro
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = LayThongTin();
            if (bus.ThemNhanVien(nv))
            {
                MessageBox.Show("Thêm nhân viên thành công!");
                LoadNhanVien();
                XoaThongTin();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = LayThongTin();
            if (bus.SuaNhanVien(nv))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadNhanVien();
                XoaThongTin();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int maNV = int.Parse(txtMaNV.Text);
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên [" + txtHoTen.Text + "] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes && bus.XoaNhanVien(maNV))
            {
                MessageBox.Show("Xóa nhân viên thành công!");
                LoadNhanVien();
                XoaThongTin();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaThongTin();
            txtTimKiem.Clear();
            LoadNhanVien();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadNhanVien(txtTimKiem.Text.Trim());
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

            txtMaNV.Text = DocGiaTri(row, "MaNV");
            txtHoTen.Text = DocGiaTri(row, "HoTen");
            txtSoDienThoai.Text = DocGiaTri(row, "SoDienThoai");
            txtEmail.Text = DocGiaTri(row, "Email");
            txtDiaChi.Text = DocGiaTri(row, "DiaChi");
            txtTenDangNhap.Text = DocGiaTri(row, "TenDangNhap");
            txtMatKhau.Clear();

            string gt = DocGiaTri(row, "GioiTinh");
            if (gt == "Nu") cboGioiTinh.SelectedItem = "Nữ";
            else if (gt == "Khac") cboGioiTinh.SelectedItem = "Khác";
            else cboGioiTinh.SelectedItem = "Nam";

            string vt = DocGiaTri(row, "VaiTro");
            cboVaiTro.SelectedItem = (vt == "QuanLy") ? "Quản lý" : "Thủ thư";

            if (row.Cells["NgaySinh"].Value != DBNull.Value)
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

            chkHoatDong.Checked = Convert.ToBoolean(row.Cells["TrangThai"].Value);
        }

        private string DocGiaTri(DataGridViewRow row, string tenCot)
        {
            object value = row.Cells[tenCot].Value;
            return (value == null || value == DBNull.Value) ? "" : Convert.ToString(value);
        }

        private void XoaThongTin()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            cboGioiTinh.SelectedIndex = 0;
            cboVaiTro.SelectedIndex = 1;
            chkHoatDong.Checked = true;
            dgvNhanVien.ClearSelection();
            txtHoTen.Focus();
        }

        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}