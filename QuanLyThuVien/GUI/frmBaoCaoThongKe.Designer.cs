namespace QuanLyThuVien.GUI
{
    partial class frmBaoCaoThongKe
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpTongLuotMuon = new System.Windows.Forms.GroupBox();
            this.grpQuaHan = new System.Windows.Forms.GroupBox();
            this.grpTienPhat = new System.Windows.Forms.GroupBox();
            this.lblTongLuotMuon = new System.Windows.Forms.Label();
            this.lblSoSachQuaHan = new System.Windows.Forms.Label();
            this.lblTongTienPhat = new System.Windows.Forms.Label();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.lblTopSach = new System.Windows.Forms.Label();
            this.dgvTopSach = new System.Windows.Forms.DataGridView();
            this.lblQuaHan = new System.Windows.Forms.Label();
            this.dgvQuaHan = new System.Windows.Forms.DataGridView();
            this.grpTongLuotMuon.SuspendLayout();
            this.grpQuaHan.SuspendLayout();
            this.grpTienPhat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(20, 20);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(550, 48);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO THỐNG KÊ THƯ VIỆN";
            // 
            // grpTongLuotMuon
            // 
            this.grpTongLuotMuon.Controls.Add(this.lblTongLuotMuon);
            this.grpTongLuotMuon.Location = new System.Drawing.Point(20, 75);
            this.grpTongLuotMuon.Name = "grpTongLuotMuon";
            this.grpTongLuotMuon.Size = new System.Drawing.Size(360, 115);
            this.grpTongLuotMuon.TabIndex = 1;
            this.grpTongLuotMuon.TabStop = false;
            this.grpTongLuotMuon.Text = "Tổng số sách đã mượn";
            // 
            // grpQuaHan
            // 
            this.grpQuaHan.Controls.Add(this.lblSoSachQuaHan);
            this.grpQuaHan.Location = new System.Drawing.Point(400, 75);
            this.grpQuaHan.Name = "grpQuaHan";
            this.grpQuaHan.Size = new System.Drawing.Size(360, 115);
            this.grpQuaHan.TabIndex = 2;
            this.grpQuaHan.TabStop = false;
            this.grpQuaHan.Text = "Sách thuộc phiếu quá hạn";
            // 
            // grpTienPhat
            // 
            this.grpTienPhat.Controls.Add(this.lblTongTienPhat);
            this.grpTienPhat.Location = new System.Drawing.Point(780, 75);
            this.grpTienPhat.Name = "grpTienPhat";
            this.grpTienPhat.Size = new System.Drawing.Size(360, 115);
            this.grpTienPhat.TabIndex = 3;
            this.grpTienPhat.TabStop = false;
            this.grpTienPhat.Text = "Tổng tiền phạt đã thu";
            // 
            // lblTongLuotMuon
            // 
            this.lblTongLuotMuon.AutoSize = true;
            this.lblTongLuotMuon.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongLuotMuon.Location = new System.Drawing.Point(20, 38);
            this.lblTongLuotMuon.Name = "lblTongLuotMuon";
            this.lblTongLuotMuon.Size = new System.Drawing.Size(50, 60);
            this.lblTongLuotMuon.TabIndex = 0;
            this.lblTongLuotMuon.Text = "0";
            this.lblTongLuotMuon.Click += new System.EventHandler(this.lblTongLuotMuon_Click);
            // 
            // lblSoSachQuaHan
            // 
            this.lblSoSachQuaHan.AutoSize = true;
            this.lblSoSachQuaHan.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoSachQuaHan.Location = new System.Drawing.Point(20, 38);
            this.lblSoSachQuaHan.Name = "lblSoSachQuaHan";
            this.lblSoSachQuaHan.Size = new System.Drawing.Size(50, 60);
            this.lblSoSachQuaHan.TabIndex = 0;
            this.lblSoSachQuaHan.Text = "0";
            // 
            // lblTongTienPhat
            // 
            this.lblTongTienPhat.AutoSize = true;
            this.lblTongTienPhat.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTienPhat.Location = new System.Drawing.Point(20, 38);
            this.lblTongTienPhat.Name = "lblTongTienPhat";
            this.lblTongTienPhat.Size = new System.Drawing.Size(158, 60);
            this.lblTongTienPhat.TabIndex = 0;
            this.lblTongTienPhat.Text = "0 VNĐ";
            // 
            // btnThongKe
            // 
            this.btnThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongKe.Location = new System.Drawing.Point(20, 215);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(180, 40);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Làm mới thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            // 
            // lblTopSach
            // 
            this.lblTopSach.AutoSize = true;
            this.lblTopSach.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopSach.Location = new System.Drawing.Point(20, 285);
            this.lblTopSach.Name = "lblTopSach";
            this.lblTopSach.Size = new System.Drawing.Size(430, 30);
            this.lblTopSach.TabIndex = 5;
            this.lblTopSach.Text = "TOP 5 SÁCH ĐƯỢC MƯỢN NHIỀU NHẤT";
            // 
            // dgvTopSach
            // 
            this.dgvTopSach.AllowUserToAddRows = false;
            this.dgvTopSach.AllowUserToDeleteRows = false;
            this.dgvTopSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopSach.Location = new System.Drawing.Point(20, 320);
            this.dgvTopSach.MultiSelect = false;
            this.dgvTopSach.Name = "dgvTopSach";
            this.dgvTopSach.ReadOnly = true;
            this.dgvTopSach.RowHeadersVisible = false;
            this.dgvTopSach.RowHeadersWidth = 62;
            this.dgvTopSach.RowTemplate.Height = 28;
            this.dgvTopSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopSach.Size = new System.Drawing.Size(540, 400);
            this.dgvTopSach.TabIndex = 6;
            // 
            // lblQuaHan
            // 
            this.lblQuaHan.AutoSize = true;
            this.lblQuaHan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuaHan.Location = new System.Drawing.Point(600, 285);
            this.lblQuaHan.Name = "lblQuaHan";
            this.lblQuaHan.Size = new System.Drawing.Size(348, 30);
            this.lblQuaHan.TabIndex = 7;
            this.lblQuaHan.Text = "DANH SÁCH ĐỘC GIẢ QUÁ HẠN";
            // 
            // dgvQuaHan
            // 
            this.dgvQuaHan.AllowUserToAddRows = false;
            this.dgvQuaHan.AllowUserToDeleteRows = false;
            this.dgvQuaHan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuaHan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuaHan.Location = new System.Drawing.Point(600, 320);
            this.dgvQuaHan.MultiSelect = false;
            this.dgvQuaHan.Name = "dgvQuaHan";
            this.dgvQuaHan.ReadOnly = true;
            this.dgvQuaHan.RowHeadersVisible = false;
            this.dgvQuaHan.RowHeadersWidth = 62;
            this.dgvQuaHan.RowTemplate.Height = 28;
            this.dgvQuaHan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuaHan.Size = new System.Drawing.Size(540, 400);
            this.dgvQuaHan.TabIndex = 8;
            // 
            // frmBaoCaoThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1158, 744);
            this.Controls.Add(this.dgvQuaHan);
            this.Controls.Add(this.lblQuaHan);
            this.Controls.Add(this.dgvTopSach);
            this.Controls.Add(this.lblTopSach);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.grpTienPhat);
            this.Controls.Add(this.grpQuaHan);
            this.Controls.Add(this.grpTongLuotMuon);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmBaoCaoThongKe";
            this.Text = "BÁO CÁO THỐNG KÊ THƯ VIỆN";
            this.Load += new System.EventHandler(this.frmBaoCaoThongKe_Load);
            this.grpTongLuotMuon.ResumeLayout(false);
            this.grpTongLuotMuon.PerformLayout();
            this.grpQuaHan.ResumeLayout(false);
            this.grpQuaHan.PerformLayout();
            this.grpTienPhat.ResumeLayout(false);
            this.grpTienPhat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuaHan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpTongLuotMuon;
        private System.Windows.Forms.GroupBox grpQuaHan;
        private System.Windows.Forms.GroupBox grpTienPhat;
        private System.Windows.Forms.Label lblTongLuotMuon;
        private System.Windows.Forms.Label lblSoSachQuaHan;
        private System.Windows.Forms.Label lblTongTienPhat;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Label lblTopSach;
        private System.Windows.Forms.DataGridView dgvTopSach;
        private System.Windows.Forms.Label lblQuaHan;
        private System.Windows.Forms.DataGridView dgvQuaHan;
    }
}