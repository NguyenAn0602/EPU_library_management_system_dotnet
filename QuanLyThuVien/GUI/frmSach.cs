using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmSach : Form
    {
        // Khai báo các thành phần giao diện
        private Label lblTitle, lblMa, lblTen, lblTL, lblTG, lblNam, lblSL, lblTim;
        private TextBox txtMaSach, txtTenSach, txtTacGia, txtNamXB, txtSoLuong, txtTimKiem;
        private ComboBox cboTheLoai;
        private Button btnThem, btnSua, btnXoa, btnTimKiem, btnLamMoi, btnChuyenMuonTra;
        private DataGridView dgvSach;

        // Khởi tạo các lớp nghiệp vụ
        private SachBUS busSach = new SachBUS();
        private TheLoaiBUS busTL = new TheLoaiBUS();

        public frmSach()
        {
            TaoGiaoDienTuDong();
            LoadComboBoxData();
            LoadData();
        }

        private void TaoGiaoDienTuDong()
        {
            this.Text = "Màn hình 3: Quản Lý Kho Sách";
            this.Size = new Size(680, 565);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Tiêu đề Form
            lblTitle = new Label
            {
                Text = "QUẢN LÝ KHO SÁCH THƯ VIỆN",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(200, 15),
                AutoSize = true
            };

            // Dòng 1: Mã sách & Tên sách
            lblMa = new Label { Text = "Mã Sách:", Location = new Point(30, 55), AutoSize = true };
            txtMaSach = new TextBox { Location = new Point(110, 52), Size = new Size(150, 22) };

            lblTen = new Label { Text = "Tên Sách:", Location = new Point(280, 55), AutoSize = true };
            txtTenSach = new TextBox { Location = new Point(360, 52), Size = new Size(270, 22) };

            // Dòng 2: Thể loại & Tác giả
            lblTL = new Label { Text = "Thể Loại:", Location = new Point(30, 90), AutoSize = true };
            cboTheLoai = new ComboBox { Location = new Point(110, 87), Size = new Size(150, 22), DropDownStyle = ComboBoxStyle.DropDownList };

            lblTG = new Label { Text = "Tác Giả:", Location = new Point(280, 90), AutoSize = true };
            txtTacGia = new TextBox { Location = new Point(360, 87), Size = new Size(270, 22) };

            // Dòng 3: Năm XB, Số lượng
            lblNam = new Label { Text = "Năm XB:", Location = new Point(30, 125), AutoSize = true };
            txtNamXB = new TextBox { Location = new Point(110, 122), Size = new Size(80, 22) };

            lblSL = new Label { Text = "Số Lượng:", Location = new Point(205, 125), AutoSize = true };
            txtSoLuong = new TextBox { Location = new Point(275, 122), Size = new Size(60, 22) };

            // Các nút chức năng: Thêm, Sửa, Xóa, Làm mới
            btnThem = new Button
            {
                Text = "Thêm",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(355, 120),
                Size = new Size(65, 28),
                Cursor = Cursors.Hand
            };
            btnThem.Click += BtnThem_Click;

            btnSua = new Button
            {
                Text = "Sửa",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(425, 120),
                Size = new Size(65, 28),
                BackColor = Color.LightYellow,
                Cursor = Cursors.Hand
            };
            btnSua.Click += BtnSua_Click;

            btnXoa = new Button
            {
                Text = "Xóa",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(495, 120),
                Size = new Size(65, 28),
                BackColor = Color.MistyRose,
                Cursor = Cursors.Hand
            };
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi = new Button
            {
                Text = "Làm mới",
                Font = new Font("Arial", 9, FontStyle.Regular),
                Location = new Point(565, 120),
                Size = new Size(65, 28),
                Cursor = Cursors.Hand
            };
            btnLamMoi.Click += (s, e) => XoaForm();

            // Khung Tìm kiếm
            lblTim = new Label { Text = "Tìm kiếm:", Location = new Point(30, 168), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtTimKiem = new TextBox { Location = new Point(110, 165), Size = new Size(250, 22) };

            btnTimKiem = new Button { Text = "Tìm", Location = new Point(370, 163), Size = new Size(70, 26), Cursor = Cursors.Hand };
            btnTimKiem.Click += (s, e) =>
            {
                dgvSach.DataSource = busSach.Search(txtTimKiem.Text.Trim());
            };

            // Bảng hiển thị danh sách Sách
            dgvSach = new DataGridView
            {
                Location = new Point(30, 200),
                Size = new Size(600, 250),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvSach.CellClick += DgvSach_CellClick;

            // Nút chuyển tiếp sang Màn hình 4-5-6 (Quản lý Độc giả & Mượn - Trả sách)
            btnChuyenMuonTra = new Button
            {
                Text = "Chuyển Sang Quản Lý Mượn Trả (Màn 4-6) >>",
                Font = new Font("Arial", 9.5f, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                Location = new Point(280, 465),
                Size = new Size(350, 35),
                Cursor = Cursors.Hand
            };
            btnChuyenMuonTra.Click += (s, e) =>
            {
                frmMuonTraSach f = new frmMuonTraSach();
                this.Hide();
                f.ShowDialog();
                this.Show();
            };

            // Thêm tất cả control vào Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMa); this.Controls.Add(txtMaSach);
            this.Controls.Add(lblTen); this.Controls.Add(txtTenSach);
            this.Controls.Add(lblTL); this.Controls.Add(cboTheLoai);
            this.Controls.Add(lblTG); this.Controls.Add(txtTacGia);
            this.Controls.Add(lblNam); this.Controls.Add(txtNamXB);
            this.Controls.Add(lblSL); this.Controls.Add(txtSoLuong);
            this.Controls.Add(btnThem); this.Controls.Add(btnSua); this.Controls.Add(btnXoa); this.Controls.Add(btnLamMoi);
            this.Controls.Add(lblTim); this.Controls.Add(txtTimKiem); this.Controls.Add(btnTimKiem);
            this.Controls.Add(dgvSach);
            this.Controls.Add(btnChuyenMuonTra);
        }

        // Tải danh sách thể loại lên ComboBox
        private void LoadComboBoxData()
        {
            cboTheLoai.DataSource = busTL.GetList();
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";
        }

        // Tải danh sách sách lên DataGridView
        private void LoadData()
        {
            dgvSach.DataSource = busSach.GetList();
        }

        // Điền dữ liệu lên các ô nhập khi click vào một dòng trên bảng
        private void DgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSach.Rows[e.RowIndex].Cells["MaSach"].Value != null)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtTacGia.Text = row.Cells["TacGia"].Value?.ToString();
                txtNamXB.Text = row.Cells["NamXuatBan"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();

                if (row.Cells["MaTheLoai"].Value != null)
                    cboTheLoai.SelectedValue = row.Cells["MaTheLoai"].Value.ToString();

                txtMaSach.ReadOnly = true; // Khóa ô Mã sách khi đang chọn sửa/xóa
            }
        }

        // Xử lý nút Thêm
        private void BtnThem_Click(object sender, EventArgs e)
        {
            SachDTO s = LayDuLieuTuForm();
            var res = busSach.Them(s);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success)
            {
                XoaForm();
                LoadData();
            }
        }

        // Xử lý nút Sửa
        private void BtnSua_Click(object sender, EventArgs e)
        {
            SachDTO s = LayDuLieuTuForm();
            var res = busSach.Sua(s);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success)
            {
                XoaForm();
                LoadData();
            }
        }

        // Xử lý nút Xóa
        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaSach.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn cuốn sách cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sách có mã '{ma}' không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = busSach.Xoa(ma);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success)
                {
                    XoaForm();
                    LoadData();
                }
            }
        }

        // Xóa trắng các ô nhập
        private void XoaForm()
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtTacGia.Text = "";
            txtNamXB.Text = "";
            txtSoLuong.Text = "";
            txtTimKiem.Text = "";
            txtMaSach.ReadOnly = false;
        }

        // Đóng gói dữ liệu từ giao diện vào đối tượng DTO
        private SachDTO LayDuLieuTuForm()
        {
            return new SachDTO
            {
                MaSach = txtMaSach.Text.Trim(),
                TenSach = txtTenSach.Text.Trim(),
                MaTheLoai = cboTheLoai.SelectedValue?.ToString(),
                MaNXB = "NXB01",
                TacGia = txtTacGia.Text.Trim(),
                NamXuatBan = int.TryParse(txtNamXB.Text, out int n) ? n : 2024,
                SoLuong = int.TryParse(txtSoLuong.Text, out int sl) ? sl : 1
            };
        }
    }
}