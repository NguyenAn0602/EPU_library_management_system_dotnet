using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmLogin : Form
    {
        private Label lblTitle, lblUsername, lblPassword;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;

        private TaiKhoanBUS bus = new TaiKhoanBUS();

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmLogin
            // 
            this.ClientSize = new System.Drawing.Size(1041, 244);
            this.Name = "frmLogin";
            this.ResumeLayout(false);

        }

        public frmLogin()
        {
            TaoGiaoDienTuDong();
        }

        private void TaoGiaoDienTuDong()
        {
            this.Text = "Đăng nhập - Hệ Thống Thư Viện";
            this.Size = new Size(400, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "ĐĂNG NHẬP THƯ VIỆN EPU",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(85, 20),
                AutoSize = true
            };

            lblUsername = new Label { Text = "Tên đăng nhập:", Location = new Point(35, 70), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(145, 67), Size = new Size(195, 25) };

            lblPassword = new Label { Text = "Mật khẩu:", Location = new Point(35, 110), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(145, 107), Size = new Size(195, 25), PasswordChar = '*' };

            btnLogin = new Button
            {
                Text = "Đăng nhập",
                Font = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(145, 150),
                Size = new Size(110, 32),
                Cursor = Cursors.Hand
            };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var result = bus.XuLyDangNhap(username, password);

            if (result.IsSuccess)
            {
                MessageBox.Show($"Đăng nhập thành công!\nPhiên làm việc: {UserSession.TenDangNhap}\nQuyền: {UserSession.Role}",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Mở Màn hình 2 (frmDanhMuc)
                frmDanhMuc mainForm = new frmDanhMuc();
                this.Hide();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}