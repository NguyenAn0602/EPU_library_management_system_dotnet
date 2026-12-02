using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using QuanLyThuVien.BUS;

namespace QuanLyThuVien.GUI
{
    public partial class frmSach : Form
    {
        private Label lblTitle, lblMaSach, lblTenSach, lblTheLoai, lblNXB, lblTacGia, lblNamXB, lblSoLuong;
        private TextBox txtMaSach, txtTenSach, txtTacGia, txtNamXB, txtSoLuong;
        private ComboBox cbTheLoai, cbNXB;
        private DataGridView dgvSach;
        private Button btnThem, btnSua, btnXoa, btnChuyenMuonTra;

        private SachBUS busSach = new SachBUS();
        private TheLoaiBUS busTheLoai = new TheLoaiBUS();
        private NhaXuatBanBUS busNXB = new NhaXuatBanBUS();

        public frmSach()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblMaSach = new Label();
            this.lblTenSach = new Label();
            this.lblTheLoai = new Label();
            this.lblNXB = new Label();
            this.lblTacGia = new Label();
            this.lblNamXB = new Label();
            this.lblSoLuong = new Label();

            this.txtMaSach = new TextBox();
            this.txtTenSach = new TextBox();
            this.txtTacGia = new TextBox();
            this.txtNamXB = new TextBox();
            this.txtSoLuong = new TextBox();

            this.cbTheLoai = new ComboBox();
            this.cbNXB = new ComboBox();

            this.dgvSach = new DataGridView();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnChuyenMuonTra = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).BeginInit();
            this.SuspendLayout();

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(260, 15);
            this.lblTitle.Text = "QUẢN LÝ THÔNG TIN SÁCH";

            // Dòng 1: Mã sách & Tên sách & Tác giả
            this.lblMaSach.AutoSize = true;
            this.lblMaSach.Location = new Point(30, 60);
            this.lblMaSach.Text = "Mã sách:";
            this.txtMaSach.Location = new Point(100, 57);
            this.txtMaSach.Size = new Size(130, 22);

            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Location = new Point(250, 60);
            this.lblTenSach.Text = "Tên sách:";
            this.txtTenSach.Location = new Point(320, 57);
            this.txtTenSach.Size = new Size(200, 22);

            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Location = new Point(540, 60);
            this.lblTacGia.Text = "Tác giả:";
            this.txtTacGia.Location = new Point(600, 57);
            this.txtTacGia.Size = new Size(130, 22);

            // Dòng 2: Thể loại & NXB & Năm XB & Số lượng
            this.lblTheLoai.AutoSize = true;
            this.lblTheLoai.Location = new Point(30, 100);
            this.lblTheLoai.Text = "Thể loại:";
            this.cbTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbTheLoai.Location = new Point(100, 97);
            this.cbTheLoai.Size = new Size(130, 22);

            this.lblNXB.AutoSize = true;
            this.lblNXB.Location = new Point(250, 100);
            this.lblNXB.Text = "NXB:";
            this.cbNXB.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbNXB.Location = new Point(320, 97);
            this.cbNXB.Size = new Size(130, 22);

            this.lblNamXB.AutoSize = true;
            this.lblNamXB.Location = new Point(470, 100);
            this.lblNamXB.Text = "Năm XB:";
            this.txtNamXB.Location = new Point(530, 97);
            this.txtNamXB.Size = new Size(60, 22);

            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new Point(605, 100);
            this.lblSoLuong.Text = "SL:";
            this.txtSoLuong.Location = new Point(635, 97);
            this.txtSoLuong.Size = new Size(95, 22);

            // Nút bấm
            this.btnThem.Location = new Point(470, 135);
            this.btnThem.Size = new Size(80, 30);
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new EventHandler(this.btnThem_Click);

            this.btnSua.Location = new Point(555, 135);
            this.btnSua.Size = new Size(80, 30);
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new Point(640, 135);
            this.btnXoa.Size = new Size(80, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new EventHandler(this.btnXoa_Click);

            // DataGridView
            this.dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSach.Location = new Point(30, 180);
            this.dgvSach.Size = new Size(700, 210);
            this.dgvSach.CellClick += new DataGridViewCellEventHandler(this.dgvSach_CellClick);

            // Nút chuyển màn hình 4-6
            this.btnChuyenMuonTra.BackColor = Color.LightSkyBlue;
            this.btnChuyenMuonTra.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnChuyenMuonTra.Location = new Point(380, 405);
            this.btnChuyenMuonTra.Size = new Size(350, 40);
            this.btnChuyenMuonTra.Text = "Chuyển Sang Quản Lý Mượn Trả (Màn 4-6) >>";
            this.btnChuyenMuonTra.UseVisualStyleBackColor = false;
            this.btnChuyenMuonTra.Click += new EventHandler(this.btnChuyenMuonTra_Click);

            // Form Settings
            this.ClientSize = new Size(760, 460);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMaSach);
            this.Controls.Add(this.txtMaSach);
            this.Controls.Add(this.lblTenSach);
            this.Controls.Add(this.txtTenSach);
            this.Controls.Add(this.lblTacGia);
            this.Controls.Add(this.txtTacGia);

            this.Controls.Add(this.lblTheLoai);
            this.Controls.Add(this.cbTheLoai);
            this.Controls.Add(this.lblNXB);
            this.Controls.Add(this.cbNXB);
            this.Controls.Add(this.lblNamXB);
            this.Controls.Add(this.txtNamXB);
            this.Controls.Add(this.lblSoLuong);
            this.Controls.Add(this.txtSoLuong);

            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.dgvSach);
            this.Controls.Add(this.btnChuyenMuonTra);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSach";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Màn hình 3: Quản lý Sách";
            this.Load += new EventHandler(this.frmSach_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void frmSach_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadDataSach();
        }

        private void LoadComboBoxes()
        {
            try
            {
                cbTheLoai.DataSource = busTheLoai.LayDanhSachTheLoai();
                cbTheLoai.DisplayMember = "Tên Thể Loại";
                cbTheLoai.ValueMember = "Mã Thể Loại";

                cbNXB.DataSource = busNXB.LayDanhSachNhaXuatBan();
                cbNXB.DisplayMember = "Tên NXB";
                cbNXB.ValueMember = "Mã NXB";
            }
            catch { }
        }

        private void LoadDataSach()
        {
            try
            {
                dgvSach.DataSource = null;
                dgvSach.DataSource = busSach.LayDanhSachSach();
                if (dgvSach.Columns["MaTheLoai"] != null) dgvSach.Columns["MaTheLoai"].Visible = false;
                if (dgvSach.Columns["MaNXB"] != null) dgvSach.Columns["MaNXB"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách Sách: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) || string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã sách và Tên sách!", "Cảnh báo");
                return;
            }
            try
            {
                int namXB = int.TryParse(txtNamXB.Text, out int n) ? n : DateTime.Now.Year;
                int soLuong = int.TryParse(txtSoLuong.Text, out int sl) ? sl : 0;
                string maTL = cbTheLoai.SelectedValue?.ToString() ?? "";
                string maNXB = cbNXB.SelectedValue?.ToString() ?? "";

                if (busSach.ThemSach(txtMaSach.Text.Trim(), txtTenSach.Text.Trim(), maTL, maNXB, namXB, soLuong, txtTacGia.Text.Trim()))
                {
                    MessageBox.Show("Thêm sách mới thành công!", "Thông báo");
                    LoadDataSach();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sách: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                int namXB = int.TryParse(txtNamXB.Text, out int n) ? n : DateTime.Now.Year;
                int soLuong = int.TryParse(txtSoLuong.Text, out int sl) ? sl : 0;
                string maTL = cbTheLoai.SelectedValue?.ToString() ?? "";
                string maNXB = cbNXB.SelectedValue?.ToString() ?? "";

                if (busSach.SuaSach(txtMaSach.Text.Trim(), txtTenSach.Text.Trim(), maTL, maNXB, namXB, soLuong, txtTacGia.Text.Trim()))
                {
                    MessageBox.Show("Cập nhật thông tin sách thành công!", "Thông báo");
                    LoadDataSach();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sách: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (busSach.XoaSach(txtMaSach.Text.Trim()))
                {
                    MessageBox.Show("Xóa sách thành công!", "Thông báo");
                    LoadDataSach();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sách: " + ex.Message);
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSach.Rows[e.RowIndex].Cells["Mã Sách"].Value != null)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["Mã Sách"].Value?.ToString();
                txtTenSach.Text = row.Cells["Tên Sách"].Value?.ToString();
                txtTacGia.Text = row.Cells["Tác Giả"].Value?.ToString();
                txtNamXB.Text = row.Cells["Năm XB"].Value?.ToString();
                txtSoLuong.Text = row.Cells["Số Lượng"].Value?.ToString();

                if (row.Cells["MaTheLoai"].Value != null) cbTheLoai.SelectedValue = row.Cells["MaTheLoai"].Value.ToString();
                if (row.Cells["MaNXB"].Value != null) cbNXB.SelectedValue = row.Cells["MaNXB"].Value.ToString();
            }
        }

        private void ClearInput()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTacGia.Clear();
            txtNamXB.Clear();
            txtSoLuong.Clear();
        }

        private void btnChuyenMuonTra_Click(object sender, EventArgs e)
        {
            try
            {
                QuanLyThuVien.GUI.frmMuonTraSach f = new QuanLyThuVien.GUI.frmMuonTraSach();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở màn hình Mượn Trả: " + ex.Message);
            }
        }
    }
}