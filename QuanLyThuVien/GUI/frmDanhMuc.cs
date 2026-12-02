using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;

namespace QuanLyThuVien.GUI
{
    public partial class frmDanhMuc : Form
    {
        // 1. Controls Thể loại
        private Label lblTitleTheLoai, lblMaTheLoai, lblTenTheLoai;
        private TextBox txtMaTheLoai, txtTenTheLoai;
        private Button btnThemTL, btnSuaTL, btnXoaTL;
        private DataGridView dgvTheLoai;

        // 2. Controls Nhà xuất bản
        private Label lblTitleNXB, lblMaNXB, lblTenNXB;
        private TextBox txtMaNXB, txtTenNXB;
        private Button btnThemNXB, btnSuaNXB, btnXoaNXB;
        private DataGridView dgvNXB;

        // 3. Nút chuyển màn 3
        private Button btnChuyenSangMan3;

        private TheLoaiBUS busTheLoai = new TheLoaiBUS();
        private NhaXuatBanBUS busNXB = new NhaXuatBanBUS();

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitleTheLoai = new Label();
            this.lblMaTheLoai = new Label();
            this.lblTenTheLoai = new Label();
            this.txtMaTheLoai = new TextBox();
            this.txtTenTheLoai = new TextBox();
            this.btnThemTL = new Button();
            this.btnSuaTL = new Button();
            this.btnXoaTL = new Button();
            this.dgvTheLoai = new DataGridView();

            this.lblTitleNXB = new Label();
            this.lblMaNXB = new Label();
            this.lblTenNXB = new Label();
            this.txtMaNXB = new TextBox();
            this.txtTenNXB = new TextBox();
            this.btnThemNXB = new Button();
            this.btnSuaNXB = new Button();
            this.btnXoaNXB = new Button();
            this.dgvNXB = new DataGridView();

            this.btnChuyenSangMan3 = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTheLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNXB)).BeginInit();
            this.SuspendLayout();

            // ==================== KHU VỰC 1: THỂ LOẠI ====================
            this.lblTitleTheLoai.AutoSize = true;
            this.lblTitleTheLoai.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.lblTitleTheLoai.ForeColor = Color.DarkBlue;
            this.lblTitleTheLoai.Location = new Point(20, 12);
            this.lblTitleTheLoai.Text = "1. QUẢN LÝ THỂ LOẠI SÁCH";

            this.lblMaTheLoai.AutoSize = true;
            this.lblMaTheLoai.Location = new Point(20, 45);
            this.lblMaTheLoai.Text = "Mã thể loại:";

            this.txtMaTheLoai.Location = new Point(95, 42);
            this.txtMaTheLoai.Size = new Size(120, 22);

            this.lblTenTheLoai.AutoSize = true;
            this.lblTenTheLoai.Location = new Point(230, 45);
            this.lblTenTheLoai.Text = "Tên thể loại:";

            this.txtTenTheLoai.Location = new Point(310, 42);
            this.txtTenTheLoai.Size = new Size(170, 22);

            this.btnThemTL.Location = new Point(495, 40);
            this.btnThemTL.Size = new Size(75, 26);
            this.btnThemTL.Text = "Thêm";
            this.btnThemTL.Click += new EventHandler(this.btnThemTL_Click);

            this.btnSuaTL.Location = new Point(580, 40);
            this.btnSuaTL.Size = new Size(75, 26);
            this.btnSuaTL.Text = "Sửa";
            this.btnSuaTL.Click += new EventHandler(this.btnSuaTL_Click);

            this.btnXoaTL.Location = new Point(665, 40);
            this.btnXoaTL.Size = new Size(75, 26);
            this.btnXoaTL.Text = "Xóa";
            this.btnXoaTL.Click += new EventHandler(this.btnXoaTL_Click);

            this.dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheLoai.Location = new Point(20, 75);
            this.dgvTheLoai.Size = new Size(720, 130);
            this.dgvTheLoai.CellClick += new DataGridViewCellEventHandler(this.dgvTheLoai_CellClick);

            // ==================== KHU VỰC 2: NHÀ XUẤT BẢN ====================
            this.lblTitleNXB.AutoSize = true;
            this.lblTitleNXB.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.lblTitleNXB.ForeColor = Color.DarkBlue;
            this.lblTitleNXB.Location = new Point(20, 222);
            this.lblTitleNXB.Text = "2. QUẢN LÝ NHÀ XUẤT BẢN";

            this.lblMaNXB.AutoSize = true;
            this.lblMaNXB.Location = new Point(20, 255);
            this.lblMaNXB.Text = "Mã NXB:";

            this.txtMaNXB.Location = new Point(95, 252);
            this.txtMaNXB.Size = new Size(120, 22);

            this.lblTenNXB.AutoSize = true;
            this.lblTenNXB.Location = new Point(230, 255);
            this.lblTenNXB.Text = "Tên NXB:";

            this.txtTenNXB.Location = new Point(310, 252);
            this.txtTenNXB.Size = new Size(170, 22);

            this.btnThemNXB.Location = new Point(495, 250);
            this.btnThemNXB.Size = new Size(75, 26);
            this.btnThemNXB.Text = "Thêm";
            this.btnThemNXB.Click += new EventHandler(this.btnThemNXB_Click);

            this.btnSuaNXB.Location = new Point(580, 250);
            this.btnSuaNXB.Size = new Size(75, 26);
            this.btnSuaNXB.Text = "Sửa";
            this.btnSuaNXB.Click += new EventHandler(this.btnSuaNXB_Click);

            this.btnXoaNXB.Location = new Point(665, 250);
            this.btnXoaNXB.Size = new Size(75, 26);
            this.btnXoaNXB.Text = "Xóa";
            this.btnXoaNXB.Click += new EventHandler(this.btnXoaNXB_Click);

            this.dgvNXB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNXB.Location = new Point(20, 285);
            this.dgvNXB.Size = new Size(720, 130);
            this.dgvNXB.CellClick += new DataGridViewCellEventHandler(this.dgvNXB_CellClick);

            // ==================== NÚT CHUYỂN MÀN HÌNH ====================
            this.btnChuyenSangMan3.BackColor = Color.LightSkyBlue;
            this.btnChuyenSangMan3.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnChuyenSangMan3.Location = new Point(370, 430);
            this.btnChuyenSangMan3.Size = new Size(370, 38);
            this.btnChuyenSangMan3.Text = "Tiếp theo: Sang Quản Lý Sách (Màn 3) >>";
            this.btnChuyenSangMan3.UseVisualStyleBackColor = false;
            this.btnChuyenSangMan3.Click += new EventHandler(this.btnChuyenSangMan3_Click);

            // Settings Form
            this.ClientSize = new Size(760, 485);
            this.Controls.Add(this.lblTitleTheLoai);
            this.Controls.Add(this.lblMaTheLoai);
            this.Controls.Add(this.txtMaTheLoai);
            this.Controls.Add(this.lblTenTheLoai);
            this.Controls.Add(this.txtTenTheLoai);
            this.Controls.Add(this.btnThemTL);
            this.Controls.Add(this.btnSuaTL);
            this.Controls.Add(this.btnXoaTL);
            this.Controls.Add(this.dgvTheLoai);

            this.Controls.Add(this.lblTitleNXB);
            this.Controls.Add(this.lblMaNXB);
            this.Controls.Add(this.txtMaNXB);
            this.Controls.Add(this.lblTenNXB);
            this.Controls.Add(this.txtTenNXB);
            this.Controls.Add(this.btnThemNXB);
            this.Controls.Add(this.btnSuaNXB);
            this.Controls.Add(this.btnXoaNXB);
            this.Controls.Add(this.dgvNXB);

            this.Controls.Add(this.btnChuyenSangMan3);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmDanhMuc";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Màn hình 2: Quản lý Thể loại & Nhà xuất bản";
            this.Load += new EventHandler(this.frmDanhMuc_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvTheLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNXB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            LoadDataTheLoai();
            LoadDataNXB();
        }

        private void LoadDataTheLoai()
        {
            try
            {
                dgvTheLoai.DataSource = null;
                dgvTheLoai.DataSource = busTheLoai.LayDanhSachTheLoai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách Thể loại: " + ex.Message, "Lỗi");
            }
        }

        private void LoadDataNXB()
        {
            try
            {
                dgvNXB.DataSource = null;
                dgvNXB.DataSource = busNXB.LayDanhSachNhaXuatBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách NXB: " + ex.Message, "Lỗi");
            }
        }

        // ==================== THAO TÁC THỂ LOẠI ====================
        private void btnThemTL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTheLoai.Text) || string.IsNullOrWhiteSpace(txtTenTheLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên thể loại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (busTheLoai.ThemTheLoai(txtMaTheLoai.Text.Trim(), txtTenTheLoai.Text.Trim()))
                {
                    MessageBox.Show("Thêm thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataTheLoai();
                    txtMaTheLoai.Clear();
                    txtTenTheLoai.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaTL_Click(object sender, EventArgs e)
        {
            try
            {
                if (busTheLoai.SuaTheLoai(txtMaTheLoai.Text.Trim(), txtTenTheLoai.Text.Trim()))
                {
                    MessageBox.Show("Cập nhật thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataTheLoai();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaTL_Click(object sender, EventArgs e)
        {
            try
            {
                if (busTheLoai.XoaTheLoai(txtMaTheLoai.Text.Trim()))
                {
                    MessageBox.Show("Xóa thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataTheLoai();
                    txtMaTheLoai.Clear();
                    txtTenTheLoai.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTheLoai.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvTheLoai.Rows[e.RowIndex];
                txtMaTheLoai.Text = row.Cells[0].Value.ToString();
                txtTenTheLoai.Text = row.Cells[1].Value?.ToString();
            }
        }

        // ==================== THAO TÁC NHÀ XUẤT BẢN ====================
        private void btnThemNXB_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNXB.Text) || string.IsNullOrWhiteSpace(txtTenNXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên NXB!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (busNXB.ThemNhaXuatBan(txtMaNXB.Text.Trim(), txtTenNXB.Text.Trim()))
                {
                    MessageBox.Show("Thêm Nhà xuất bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataNXB();
                    txtMaNXB.Clear();
                    txtTenNXB.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaNXB_Click(object sender, EventArgs e)
        {
            try
            {
                if (busNXB.SuaNhaXuatBan(txtMaNXB.Text.Trim(), txtTenNXB.Text.Trim()))
                {
                    MessageBox.Show("Cập nhật NXB thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataNXB();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNXB_Click(object sender, EventArgs e)
        {
            try
            {
                if (busNXB.XoaNhaXuatBan(txtMaNXB.Text.Trim()))
                {
                    MessageBox.Show("Xóa NXB thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataNXB();
                    txtMaNXB.Clear();
                    txtTenNXB.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNXB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNXB.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvNXB.Rows[e.RowIndex];
                txtMaNXB.Text = row.Cells[0].Value.ToString();
                txtTenNXB.Text = row.Cells[1].Value?.ToString();
            }
        }

        // ==================== CHUYỂN SANG MÀN HÌNH 3 ====================
        private void btnChuyenSangMan3_Click(object sender, EventArgs e)
        {
            frmSach f = new frmSach();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}