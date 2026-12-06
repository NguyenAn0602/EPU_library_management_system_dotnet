
namespace QuanLyThuVien.GUI
{
    partial class frmMuonTraSach
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvDocGia = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGiaHan = new System.Windows.Forms.Button();
            this.btnXoaDG = new System.Windows.Forms.Button();
            this.btnSuaDG = new System.Windows.Forms.Button();
            this.btnThemDG = new System.Windows.Forms.Button();
            this.dtpNgayHetHan = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayCap = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMaDG = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvLichSuMuon = new System.Windows.Forms.DataGridView();
            this.dgvGioSach = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnLuuPhieuMuon = new System.Windows.Forms.Button();
            this.btnThemSachGio = new System.Windows.Forms.Button();
            this.nmSoLuongMuon = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.cboSach = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.dtpHanTra = new System.Windows.Forms.DateTimePicker();
            this.cboDocGia = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnChuyenManCuoi = new System.Windows.Forms.Button();
            this.dgvChiTietTra = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnXacNhanTra = new System.Windows.Forms.Button();
            this.cboTinhTrangTra = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.lblTrangThaiHan = new System.Windows.Forms.Label();
            this.lblSoNgayMuon = new System.Windows.Forms.Label();
            this.dgvPhieuDangMuon = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocGia)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuMuon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioSach)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmSoLuongMuon)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietTra)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuDangMuon)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(851, 448);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvDocGia);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(843, 420);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Quản lý Độc giả";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvDocGia
            // 
            this.dgvDocGia.AllowUserToAddRows = false;
            this.dgvDocGia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDocGia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocGia.Location = new System.Drawing.Point(3, 145);
            this.dgvDocGia.Name = "dgvDocGia";
            this.dgvDocGia.ReadOnly = true;
            this.dgvDocGia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocGia.Size = new System.Drawing.Size(837, 272);
            this.dgvDocGia.TabIndex = 5;
            this.dgvDocGia.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocGia_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnGiaHan);
            this.groupBox1.Controls.Add(this.btnXoaDG);
            this.groupBox1.Controls.Add(this.btnSuaDG);
            this.groupBox1.Controls.Add(this.btnThemDG);
            this.groupBox1.Controls.Add(this.dtpNgayHetHan);
            this.groupBox1.Controls.Add(this.dtpNgayCap);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.dtpNgaySinh);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtMaDG);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.txtSDT);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtHoTen);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(837, 142);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin Độc giả && Trạng thái Thẻ";
            // 
            // btnGiaHan
            // 
            this.btnGiaHan.Location = new System.Drawing.Point(470, 101);
            this.btnGiaHan.Name = "btnGiaHan";
            this.btnGiaHan.Size = new System.Drawing.Size(134, 23);
            this.btnGiaHan.TabIndex = 17;
            this.btnGiaHan.Text = "Gia hạn thẻ (+1 năm)";
            this.btnGiaHan.UseVisualStyleBackColor = true;
            this.btnGiaHan.Click += new System.EventHandler(this.btnGiaHan_Click);
            // 
            // btnXoaDG
            // 
            this.btnXoaDG.Location = new System.Drawing.Point(316, 101);
            this.btnXoaDG.Name = "btnXoaDG";
            this.btnXoaDG.Size = new System.Drawing.Size(134, 23);
            this.btnXoaDG.TabIndex = 16;
            this.btnXoaDG.Text = "Xóa độc giả";
            this.btnXoaDG.UseVisualStyleBackColor = true;
            this.btnXoaDG.Click += new System.EventHandler(this.btnXoaDG_Click);
            // 
            // btnSuaDG
            // 
            this.btnSuaDG.Location = new System.Drawing.Point(162, 101);
            this.btnSuaDG.Name = "btnSuaDG";
            this.btnSuaDG.Size = new System.Drawing.Size(134, 23);
            this.btnSuaDG.TabIndex = 15;
            this.btnSuaDG.Text = "Sửa độc giả";
            this.btnSuaDG.UseVisualStyleBackColor = true;
            this.btnSuaDG.Click += new System.EventHandler(this.btnSuaDG_Click);
            // 
            // btnThemDG
            // 
            this.btnThemDG.Location = new System.Drawing.Point(9, 101);
            this.btnThemDG.Name = "btnThemDG";
            this.btnThemDG.Size = new System.Drawing.Size(134, 23);
            this.btnThemDG.TabIndex = 14;
            this.btnThemDG.Text = "Thêm độc giả";
            this.btnThemDG.UseVisualStyleBackColor = true;
            this.btnThemDG.Click += new System.EventHandler(this.btnThemDG_Click);
            // 
            // dtpNgayHetHan
            // 
            this.dtpNgayHetHan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayHetHan.Location = new System.Drawing.Point(490, 47);
            this.dtpNgayHetHan.Name = "dtpNgayHetHan";
            this.dtpNgayHetHan.Size = new System.Drawing.Size(114, 21);
            this.dtpNgayHetHan.TabIndex = 13;
            this.dtpNgayHetHan.ValueChanged += new System.EventHandler(this.dtpNgayHetHan_ValueChanged);
            // 
            // dtpNgayCap
            // 
            this.dtpNgayCap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayCap.Location = new System.Drawing.Point(490, 20);
            this.dtpNgayCap.Name = "dtpNgayCap";
            this.dtpNgayCap.Size = new System.Drawing.Size(114, 21);
            this.dtpNgayCap.TabIndex = 12;
            this.dtpNgayCap.ValueChanged += new System.EventHandler(this.dtpNgayCap_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(403, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 15);
            this.label7.TabIndex = 11;
            this.label7.Text = "Ngày hết hạn:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgaySinh.Location = new System.Drawing.Point(73, 74);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(130, 21);
            this.dtpNgaySinh.TabIndex = 8;
            this.dtpNgaySinh.ValueChanged += new System.EventHandler(this.dtpNgaySinh_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(403, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "Ngày cấp thẻ:";
            // 
            // txtMaDG
            // 
            this.txtMaDG.Location = new System.Drawing.Point(73, 20);
            this.txtMaDG.Name = "txtMaDG";
            this.txtMaDG.Size = new System.Drawing.Size(130, 21);
            this.txtMaDG.TabIndex = 0;
            this.txtMaDG.TextChanged += new System.EventHandler(this.txtMaDG_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(209, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(257, 47);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(140, 21);
            this.txtEmail.TabIndex = 3;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(257, 20);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(140, 21);
            this.txtSDT.TabIndex = 2;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Mã độc giả:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(209, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "SĐT:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(73, 47);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(130, 21);
            this.txtHoTen.TabIndex = 1;
            this.txtHoTen.TextChanged += new System.EventHandler(this.txtHoTen_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Họ và tên:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Ngày sinh:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvLichSuMuon);
            this.tabPage2.Controls.Add(this.dgvGioSach);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(843, 420);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Lập Phiếu Mượn";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvLichSuMuon
            // 
            this.dgvLichSuMuon.AllowUserToAddRows = false;
            this.dgvLichSuMuon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSuMuon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSuMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSuMuon.Location = new System.Drawing.Point(3, 274);
            this.dgvLichSuMuon.Name = "dgvLichSuMuon";
            this.dgvLichSuMuon.ReadOnly = true;
            this.dgvLichSuMuon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichSuMuon.Size = new System.Drawing.Size(837, 143);
            this.dgvLichSuMuon.TabIndex = 2;
            this.dgvLichSuMuon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // dgvGioSach
            // 
            this.dgvGioSach.AllowUserToAddRows = false;
            this.dgvGioSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGioSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvGioSach.Location = new System.Drawing.Point(3, 114);
            this.dgvGioSach.Name = "dgvGioSach";
            this.dgvGioSach.ReadOnly = true;
            this.dgvGioSach.Size = new System.Drawing.Size(837, 160);
            this.dgvGioSach.TabIndex = 1;
            this.dgvGioSach.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGioSach_CellContentClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnLuuPhieuMuon);
            this.groupBox2.Controls.Add(this.btnThemSachGio);
            this.groupBox2.Controls.Add(this.nmSoLuongMuon);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.cboSach);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.dtpHanTra);
            this.groupBox2.Controls.Add(this.cboDocGia);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtMaPhieu);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(837, 111);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin Phiếu Mượn && Chọn Sách";
            // 
            // btnLuuPhieuMuon
            // 
            this.btnLuuPhieuMuon.BackColor = System.Drawing.Color.Orange;
            this.btnLuuPhieuMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuPhieuMuon.Location = new System.Drawing.Point(546, 16);
            this.btnLuuPhieuMuon.Name = "btnLuuPhieuMuon";
            this.btnLuuPhieuMuon.Size = new System.Drawing.Size(204, 54);
            this.btnLuuPhieuMuon.TabIndex = 7;
            this.btnLuuPhieuMuon.Text = "LƯU PHIẾU MƯỢN";
            this.btnLuuPhieuMuon.UseVisualStyleBackColor = false;
            this.btnLuuPhieuMuon.Click += new System.EventHandler(this.btnLuuPhieuMuon_Click);
            // 
            // btnThemSachGio
            // 
            this.btnThemSachGio.Location = new System.Drawing.Point(445, 47);
            this.btnThemSachGio.Name = "btnThemSachGio";
            this.btnThemSachGio.Size = new System.Drawing.Size(95, 23);
            this.btnThemSachGio.TabIndex = 6;
            this.btnThemSachGio.Text = "Thêm vào giỏ";
            this.btnThemSachGio.UseVisualStyleBackColor = true;
            this.btnThemSachGio.Click += new System.EventHandler(this.btnThemSachGio_Click);
            // 
            // nmSoLuongMuon
            // 
            this.nmSoLuongMuon.Location = new System.Drawing.Point(277, 49);
            this.nmSoLuongMuon.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nmSoLuongMuon.Name = "nmSoLuongMuon";
            this.nmSoLuongMuon.Size = new System.Drawing.Size(162, 21);
            this.nmSoLuongMuon.TabIndex = 5;
            this.nmSoLuongMuon.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nmSoLuongMuon.ValueChanged += new System.EventHandler(this.nmSoLuongMuon_ValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(211, 50);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(59, 15);
            this.label12.TabIndex = 4;
            this.label12.Text = "Số lượng:";
            // 
            // cboSach
            // 
            this.cboSach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSach.FormattingEnabled = true;
            this.cboSach.Location = new System.Drawing.Point(277, 18);
            this.cboSach.Name = "cboSach";
            this.cboSach.Size = new System.Drawing.Size(162, 23);
            this.cboSach.TabIndex = 4;
            this.cboSach.SelectedIndexChanged += new System.EventHandler(this.cboSach_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(211, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 15);
            this.label11.TabIndex = 3;
            this.label11.Text = "Chọn sách:";
            // 
            // dtpHanTra
            // 
            this.dtpHanTra.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHanTra.Location = new System.Drawing.Point(64, 76);
            this.dtpHanTra.Name = "dtpHanTra";
            this.dtpHanTra.Size = new System.Drawing.Size(141, 21);
            this.dtpHanTra.TabIndex = 3;
            this.dtpHanTra.ValueChanged += new System.EventHandler(this.dtpHanTra_ValueChanged);
            // 
            // cboDocGia
            // 
            this.cboDocGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocGia.FormattingEnabled = true;
            this.cboDocGia.Location = new System.Drawing.Point(64, 47);
            this.cboDocGia.Name = "cboDocGia";
            this.cboDocGia.Size = new System.Drawing.Size(141, 23);
            this.cboDocGia.TabIndex = 2;
            this.cboDocGia.SelectedIndexChanged += new System.EventHandler(this.cboDocGia_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 81);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 15);
            this.label10.TabIndex = 2;
            this.label10.Text = "Hạn trả:";
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(64, 20);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(141, 21);
            this.txtMaPhieu.TabIndex = 1;
            this.txtMaPhieu.TextChanged += new System.EventHandler(this.txtMaPhieu_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 15);
            this.label8.TabIndex = 0;
            this.label8.Text = "Mã phiếu:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 50);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 15);
            this.label9.TabIndex = 1;
            this.label9.Text = "Độc giả:";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnChuyenManCuoi);
            this.tabPage3.Controls.Add(this.dgvChiTietTra);
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Controls.Add(this.dgvPhieuDangMuon);
            this.tabPage3.Location = new System.Drawing.Point(4, 24);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(843, 420);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Quản lý Trả Sách";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnChuyenManCuoi
            // 
            this.btnChuyenManCuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChuyenManCuoi.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnChuyenManCuoi.Location = new System.Drawing.Point(609, 387);
            this.btnChuyenManCuoi.Name = "btnChuyenManCuoi";
            this.btnChuyenManCuoi.Size = new System.Drawing.Size(225, 30);
            this.btnChuyenManCuoi.TabIndex = 5;
            this.btnChuyenManCuoi.Text = "Chuyển sang Quản lý vi phạm (Màn 7)";
            this.btnChuyenManCuoi.UseVisualStyleBackColor = false;
            this.btnChuyenManCuoi.Click += new System.EventHandler(this.btnChuyenManCuoi_Click);
            // 
            // dgvChiTietTra
            // 
            this.dgvChiTietTra.AllowUserToAddRows = false;
            this.dgvChiTietTra.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChiTietTra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietTra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietTra.Location = new System.Drawing.Point(0, 265);
            this.dgvChiTietTra.Name = "dgvChiTietTra";
            this.dgvChiTietTra.ReadOnly = true;
            this.dgvChiTietTra.Size = new System.Drawing.Size(843, 116);
            this.dgvChiTietTra.TabIndex = 2;
            this.dgvChiTietTra.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietTra_CellContentClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnXacNhanTra);
            this.groupBox3.Controls.Add(this.cboTinhTrangTra);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.lblTrangThaiHan);
            this.groupBox3.Controls.Add(this.lblSoNgayMuon);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(0, 199);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(843, 66);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Thông tin Trả sách && Tính ngày mượn";
            // 
            // btnXacNhanTra
            // 
            this.btnXacNhanTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhanTra.Location = new System.Drawing.Point(528, 20);
            this.btnXacNhanTra.Name = "btnXacNhanTra";
            this.btnXacNhanTra.Size = new System.Drawing.Size(306, 39);
            this.btnXacNhanTra.TabIndex = 4;
            this.btnXacNhanTra.Text = "XÁC NHẬN TRẢ SÁCH";
            this.btnXacNhanTra.UseVisualStyleBackColor = true;
            this.btnXacNhanTra.Click += new System.EventHandler(this.btnXacNhanTra_Click);
            // 
            // cboTinhTrangTra
            // 
            this.cboTinhTrangTra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTinhTrangTra.FormattingEnabled = true;
            this.cboTinhTrangTra.Location = new System.Drawing.Point(273, 20);
            this.cboTinhTrangTra.Name = "cboTinhTrangTra";
            this.cboTinhTrangTra.Size = new System.Drawing.Size(121, 23);
            this.cboTinhTrangTra.TabIndex = 3;
            this.cboTinhTrangTra.SelectedIndexChanged += new System.EventHandler(this.cboTinhTrangTra_SelectedIndexChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(173, 23);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(94, 15);
            this.label15.TabIndex = 2;
            this.label15.Text = "Tình trạng sách:";
            // 
            // lblTrangThaiHan
            // 
            this.lblTrangThaiHan.AutoSize = true;
            this.lblTrangThaiHan.Location = new System.Drawing.Point(8, 44);
            this.lblTrangThaiHan.Name = "lblTrangThaiHan";
            this.lblTrangThaiHan.Size = new System.Drawing.Size(76, 15);
            this.lblTrangThaiHan.TabIndex = 1;
            this.lblTrangThaiHan.Text = "Tình trạng: --";
            this.lblTrangThaiHan.Click += new System.EventHandler(this.lblTrangThaiHan_Click);
            // 
            // lblSoNgayMuon
            // 
            this.lblSoNgayMuon.AutoSize = true;
            this.lblSoNgayMuon.Location = new System.Drawing.Point(8, 23);
            this.lblSoNgayMuon.Name = "lblSoNgayMuon";
            this.lblSoNgayMuon.Size = new System.Drawing.Size(145, 15);
            this.lblSoNgayMuon.TabIndex = 0;
            this.lblSoNgayMuon.Text = "Số ngày đã mượn: 0 ngày";
            this.lblSoNgayMuon.Click += new System.EventHandler(this.lblSoNgayMuon_Click);
            // 
            // dgvPhieuDangMuon
            // 
            this.dgvPhieuDangMuon.AllowUserToAddRows = false;
            this.dgvPhieuDangMuon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuDangMuon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuDangMuon.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPhieuDangMuon.Location = new System.Drawing.Point(0, 0);
            this.dgvPhieuDangMuon.Name = "dgvPhieuDangMuon";
            this.dgvPhieuDangMuon.ReadOnly = true;
            this.dgvPhieuDangMuon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuDangMuon.Size = new System.Drawing.Size(843, 199);
            this.dgvPhieuDangMuon.TabIndex = 0;
            this.dgvPhieuDangMuon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuDangMuon_CellContentClick);
            // 
            // frmMuonTraSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 448);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMuonTraSach";
            this.Text = "Quản lý Độc giả - Mượn & Trả Sách";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocGia)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuMuon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioSach)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmSoLuongMuon)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietTra)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuDangMuon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        protected System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvDocGia;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnGiaHan;
        private System.Windows.Forms.Button btnXoaDG;
        private System.Windows.Forms.Button btnSuaDG;
        private System.Windows.Forms.Button btnThemDG;
        private System.Windows.Forms.DateTimePicker dtpNgayHetHan;
        private System.Windows.Forms.DateTimePicker dtpNgayCap;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMaDG;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvLichSuMuon;
        private System.Windows.Forms.DataGridView dgvGioSach;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnLuuPhieuMuon;
        private System.Windows.Forms.Button btnThemSachGio;
        private System.Windows.Forms.NumericUpDown nmSoLuongMuon;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cboSach;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtpHanTra;
        private System.Windows.Forms.ComboBox cboDocGia;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvChiTietTra;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnXacNhanTra;
        private System.Windows.Forms.ComboBox cboTinhTrangTra;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblTrangThaiHan;
        private System.Windows.Forms.Label lblSoNgayMuon;
        private System.Windows.Forms.DataGridView dgvPhieuDangMuon;
        private System.Windows.Forms.Button btnChuyenManCuoi;
    }
}