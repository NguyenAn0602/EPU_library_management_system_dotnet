using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace QuanLyThuVien.GUI
{
    public partial class frmQuanLyNhanVien : Form
    {
        private readonly NhanVienBUS bus =
            new NhanVienBUS();

        public frmQuanLyNhanVien()
        {
            InitializeComponent();

            // Tao nut chuyen sang man hinh 8 (Xu ly vi pham)
            Button btnManHinh8 = new Button();
            btnManHinh8.Text = "Xử lý vi phạm >>";
            btnManHinh8.Size = new System.Drawing.Size(140, 32);
            btnManHinh8.Location = new System.Drawing.Point(685, 15);
            btnManHinh8.Click += (s, e) =>
            {
                frmXuLyViPham frm = new frmXuLyViPham();
                frm.Show();
            };
            this.Controls.Add(btnManHinh8);

            // Gan su kien cho cac nut
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTimKiem.Click += btnTimKiem_Click;

            // Su kien chon dong trong bang
            dgvNhanVien.CellClick +=
                dgvNhanVien_CellClick;
        }

        // GIU NGUYEN HAM LOAD CUA BAN
        private void frmQuanLyNhanVien_Load(
            object sender, EventArgs e)
        {
            // Gioi tinh
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(
                new object[] { "Nam", "Nữ", "Khác" });

            // Vai tro
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(
                new object[] { "Quản lý", "Thủ thư" });

            cboGioiTinh.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboVaiTro.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboGioiTinh.SelectedIndex = 0;
            cboVaiTro.SelectedIndex = 1;

            txtMaNV.ReadOnly = true;
            txtMatKhau.UseSystemPasswordChar = true;

            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.AutoGenerateColumns = true;
            dgvNhanVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadNhanVien();
        }

        // 1. Load danh sach nhan vien
        private void LoadNhanVien(string tuKhoa = "")
        {
            try
            {
                dgvNhanVien.DataSource =
                    bus.LayDanhSach(tuKhoa);

                // An cac cot khong can thiet
                AnCot("TrangThaiTaiKhoan");

                // Dat tieu de tieng Viet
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi tai danh sach: " + ex.Message);
            }
        }

        private void AnCot(string tenCot)
        {
            if (dgvNhanVien.Columns.Contains(tenCot))
                dgvNhanVien.Columns[tenCot].Visible = false;
        }

        private void DoiTenCot(
            string tenCot, string tieuDe)
        {
            if (dgvNhanVien.Columns.Contains(tenCot))
                dgvNhanVien.Columns[tenCot].HeaderText =
                    tieuDe;
        }

        // 2. Lay thong tin tu cac control
        private NhanVienDTO LayThongTin()
        {
            int maNV = 0;
            int.TryParse(txtMaNV.Text, out maNV);

            // Chuyen gia tri giao dien sang SQL
            string gioiTinh = "Nam";

            if (cboGioiTinh.Text == "Nữ")
                gioiTinh = "Nu";
            else if (cboGioiTinh.Text == "Khác")
                gioiTinh = "Khac";

            string vaiTro =
                cboVaiTro.Text == "Quản lý"
                    ? "QuanLy"
                    : "ThuThu";

            return new NhanVienDTO
            {
                MaNV = maNV,
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = gioiTinh,
                SoDienThoai =
                    txtSoDienThoai.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                TrangThai = chkHoatDong.Checked,
                TenDangNhap =
                    txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                VaiTro = vaiTro
            };
        }

        // 3. Nut Them
        private void btnThem_Click(
            object sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = LayThongTin();

                if (bus.ThemNhanVien(nv))
                {
                    MessageBox.Show(
                        "Them nhan vien thanh cong!");

                    LoadNhanVien();
                    XoaThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Khong the them: " + ex.Message);
            }
        }

        // 4. Nut Sua
        private void btnSua_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show(
                    "Hay chon nhan vien can sua!");
                return;
            }

            try
            {
                NhanVienDTO nv = LayThongTin();

                if (bus.SuaNhanVien(nv))
                {
                    MessageBox.Show(
                        "Cap nhat thanh cong!");

                    LoadNhanVien();
                    XoaThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Khong the sua: " + ex.Message);
            }
        }

        // 5. Nut Xoa nhan vien
        private void btnXoa_Click(
            object sender, EventArgs e)
        {
            int maNV;

            if (!int.TryParse(txtMaNV.Text, out maNV))
            {
                MessageBox.Show(
                    "Hay chon nhan vien can xoa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Ban co chac muon xoa nhan vien ["
                    + txtHoTen.Text + "] khong?",
                "Xac nhan xoa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (bus.XoaNhanVien(maNV))
                {
                    MessageBox.Show(
                        "Xoa nhan vien thanh cong!");

                    LoadNhanVien();
                    XoaThongTin();
                }
                else
                {
                    MessageBox.Show(
                        "Khong tim thay nhan vien de xoa!");
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "Khong the xoa nhan vien nay vi da phat sinh phieu muon hoac phieu vi pham!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi xoa nhan vien: " + ex.Message);
            }
        }

        // 6. Nut Lam Moi
        private void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            XoaThongTin();
            txtTimKiem.Clear();
            LoadNhanVien();
        }

        // 7. Nut Tim Kiem
        private void btnTimKiem_Click(
            object sender, EventArgs e)
        {
            LoadNhanVien(txtTimKiem.Text.Trim());
        }

        // 8. Chon dong DataGridView
        private void dgvNhanVien_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvNhanVien.Rows[e.RowIndex];

            txtMaNV.Text =
                DocGiaTri(row, "MaNV");

            txtHoTen.Text =
                DocGiaTri(row, "HoTen");

            txtSoDienThoai.Text =
                DocGiaTri(row, "SoDienThoai");

            txtEmail.Text =
                DocGiaTri(row, "Email");

            txtDiaChi.Text =
                DocGiaTri(row, "DiaChi");

            txtTenDangNhap.Text =
                DocGiaTri(row, "TenDangNhap");

            // Khong hien thi mat khau cu
            txtMatKhau.Clear();

            string gt = DocGiaTri(row, "GioiTinh");

            if (gt == "Nu")
                cboGioiTinh.SelectedItem = "Nữ";
            else if (gt == "Khac")
                cboGioiTinh.SelectedItem = "Khác";
            else
                cboGioiTinh.SelectedItem = "Nam";

            string vt = DocGiaTri(row, "VaiTro");

            if (vt == "QuanLy")
                cboVaiTro.SelectedItem = "Quản lý";
            else
                cboVaiTro.SelectedItem = "Thủ thư";

            object ngaySinh =
                row.Cells["NgaySinh"].Value;

            if (ngaySinh != null &&
                ngaySinh != DBNull.Value)
            {
                dtpNgaySinh.Value =
                    Convert.ToDateTime(ngaySinh);
            }
            else
            {
                dtpNgaySinh.Value = DateTime.Today;
            }

            object trangThai =
                row.Cells["TrangThai"].Value;

            chkHoatDong.Checked =
                trangThai != DBNull.Value &&
                Convert.ToBoolean(trangThai);
        }

        // Ham doc gia tri an toan
        private string DocGiaTri(
            DataGridViewRow row, string tenCot)
        {
            object value = row.Cells[tenCot].Value;

            if (value == null || value == DBNull.Value)
                return "";

            return Convert.ToString(value);
        }

        // 9. Xoa du lieu tren cac o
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

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            if (cboVaiTro.Items.Count > 0)
                cboVaiTro.SelectedIndex = 1;

            chkHoatDong.Checked = true;
            dgvNhanVien.ClearSelection();

            txtHoTen.Focus();
        }

        private void grpThongTin_Enter(object sender, EventArgs e)
        {

        }
    }
}