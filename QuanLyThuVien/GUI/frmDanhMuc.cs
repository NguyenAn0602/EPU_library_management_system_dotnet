using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmDanhMuc : Form
    {
        private Label lblTitle, lblMa, lblTen;
        private TextBox txtMaTL, txtTenTL;
        private Button btnThemTL;
        private Button btnSangManHinhSach; // Khai báo nút chuyển màn hình
        private DataGridView dgvTheLoai;

        private TheLoaiBUS busTL = new TheLoaiBUS();

        public frmDanhMuc()
        {
            TaoGiaoDienTuDong();
            LoadData();
        }

        private void TaoGiaoDienTuDong()
        {
            this.Text = "Màn hình 2: Quản lý Thể Loại Sách";
            this.Size = new Size(520, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Tiêu đề
            lblTitle = new Label
            {
                Text = "QUẢN LÝ THỂ LOẠI SÁCH",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(140, 15),
                AutoSize = true
            };

            // Mã thể loại
            lblMa = new Label { Text = "Mã Thể Loại:", Location = new Point(30, 55), AutoSize = true };
            txtMaTL = new TextBox { Location = new Point(130, 52), Size = new Size(150, 22) };

            // Tên thể loại
            lblTen = new Label { Text = "Tên Thể Loại:", Location = new Point(30, 90), AutoSize = true };
            txtTenTL = new TextBox { Location = new Point(130, 87), Size = new Size(200, 22) };

            // Nút Thêm thể loại
            btnThemTL = new Button
            {
                Text = "Thêm Thể Loại",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(345, 84),
                Size = new Size(120, 28),
                Cursor = Cursors.Hand
            };
            btnThemTL.Click += BtnThemTL_Click;

            // Bảng DataGridView hiển thị danh sách
            dgvTheLoai = new DataGridView
            {
                Location = new Point(30, 130),
                Size = new Size(435, 180),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            // Nút Chuyển sang Màn hình Sách (Đặt xuống dưới bảng DataGridView, Y = 325)
            btnSangManHinhSach = new Button
            {
                Text = "Chuyển Sang Quản Lý Sách (Màn 3) >>",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(155, 325),
                Size = new Size(310, 32),
                BackColor = Color.LightSkyBlue,
                Cursor = Cursors.Hand
            };
            btnSangManHinhSach.Click += (s, e) =>
            {
                frmSach fSach = new frmSach();
                this.Hide();
                fSach.ShowDialog();
                this.Close();
            };

            // Thêm các thành phần vào Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMa);
            this.Controls.Add(txtMaTL);
            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenTL);
            this.Controls.Add(btnThemTL);
            this.Controls.Add(dgvTheLoai);
            this.Controls.Add(btnSangManHinhSach);
        }

        private void LoadData()
        {
            dgvTheLoai.DataSource = busTL.GetList();
        }

        private void BtnThemTL_Click(object sender, EventArgs e)
        {
            TheLoaiDTO tl = new TheLoaiDTO(txtMaTL.Text.Trim(), txtTenTL.Text.Trim());

            var result = busTL.Them(tl);

            MessageBox.Show(result.Message, "Thông báo", MessageBoxButtons.OK,
                            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                txtMaTL.Clear();
                txtTenTL.Clear();
                LoadData();
            }
        }
    }
}