namespace GUI_QLKhachSan
{
    partial class GUI_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUI_Main));
            this.lblChao = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLDatPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLLoaiPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLGiaPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKháchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLKhachLuuTru = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKeDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKeDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKeKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKeNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblChao
            // 
            this.lblChao.AutoSize = true;
            this.lblChao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblChao.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChao.Location = new System.Drawing.Point(224, 68);
            this.lblChao.Name = "lblChao";
            this.lblChao.Size = new System.Drawing.Size(94, 37);
            this.lblChao.TabIndex = 0;
            this.lblChao.Text = "Chào";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýToolStripMenuItem,
            this.quảnLýKháchToolStripMenuItem,
            this.mnuQLNV,
            this.mnuThongKe,
            this.hệThốngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1263, 33);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLDatPhong,
            this.mnuQLLoaiPhong,
            this.mnuQLGiaPhong,
            this.mnuQLPhong});
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(147, 29);
            this.quảnLýToolStripMenuItem.Text = "Quản lý phòng";
            // 
            // mnuQLDatPhong
            // 
            this.mnuQLDatPhong.Name = "mnuQLDatPhong";
            this.mnuQLDatPhong.Size = new System.Drawing.Size(266, 34);
            this.mnuQLDatPhong.Text = "Quản lý đặt phòng";
            this.mnuQLDatPhong.Click += new System.EventHandler(this.mnuQLDatPhong_Click);
            // 
            // mnuQLLoaiPhong
            // 
            this.mnuQLLoaiPhong.Name = "mnuQLLoaiPhong";
            this.mnuQLLoaiPhong.Size = new System.Drawing.Size(266, 34);
            this.mnuQLLoaiPhong.Text = "Quản lý loại phòng";
            this.mnuQLLoaiPhong.Click += new System.EventHandler(this.mnuQLLoaiPhong_Click);
            // 
            // mnuQLGiaPhong
            // 
            this.mnuQLGiaPhong.Name = "mnuQLGiaPhong";
            this.mnuQLGiaPhong.Size = new System.Drawing.Size(266, 34);
            this.mnuQLGiaPhong.Text = "Quản lý giá phòng";
            this.mnuQLGiaPhong.Click += new System.EventHandler(this.mnuQLGiaPhong_Click);
            // 
            // mnuQLPhong
            // 
            this.mnuQLPhong.Name = "mnuQLPhong";
            this.mnuQLPhong.Size = new System.Drawing.Size(266, 34);
            this.mnuQLPhong.Text = "Quản lý phòng";
            this.mnuQLPhong.Click += new System.EventHandler(this.mnuQLPhong_Click);
            // 
            // quảnLýKháchToolStripMenuItem
            // 
            this.quảnLýKháchToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLKhachHang,
            this.mnuQLKhachLuuTru});
            this.quảnLýKháchToolStripMenuItem.Name = "quảnLýKháchToolStripMenuItem";
            this.quảnLýKháchToolStripMenuItem.Size = new System.Drawing.Size(140, 29);
            this.quảnLýKháchToolStripMenuItem.Text = "Quản lý khách";
            // 
            // mnuQLKhachHang
            // 
            this.mnuQLKhachHang.Name = "mnuQLKhachHang";
            this.mnuQLKhachHang.Size = new System.Drawing.Size(295, 34);
            this.mnuQLKhachHang.Text = "Khách hàng đặt phòng";
            this.mnuQLKhachHang.Click += new System.EventHandler(this.mnuQLKhachHang_Click);
            // 
            // mnuQLKhachLuuTru
            // 
            this.mnuQLKhachLuuTru.Name = "mnuQLKhachLuuTru";
            this.mnuQLKhachLuuTru.Size = new System.Drawing.Size(295, 34);
            this.mnuQLKhachLuuTru.Text = "Khách lưu trú";
            this.mnuQLKhachLuuTru.Click += new System.EventHandler(this.mnuQLKhachLuuTru_Click);
            // 
            // mnuQLNV
            // 
            this.mnuQLNV.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLNhanVien,
            this.mnuQLTaiKhoan});
            this.mnuQLNV.Name = "mnuQLNV";
            this.mnuQLNV.Size = new System.Drawing.Size(170, 29);
            this.mnuQLNV.Text = "Quản lý nhân viên";
            // 
            // mnuQLNhanVien
            // 
            this.mnuQLNhanVien.Name = "mnuQLNhanVien";
            this.mnuQLNhanVien.Size = new System.Drawing.Size(270, 34);
            this.mnuQLNhanVien.Text = "Nhân viên";
            this.mnuQLNhanVien.Click += new System.EventHandler(this.mnuQLNhanVien_Click);
            // 
            // mnuQLTaiKhoan
            // 
            this.mnuQLTaiKhoan.Name = "mnuQLTaiKhoan";
            this.mnuQLTaiKhoan.Size = new System.Drawing.Size(270, 34);
            this.mnuQLTaiKhoan.Text = "Tài khoản";
            this.mnuQLTaiKhoan.Click += new System.EventHandler(this.mnuQLTaiKhoan_Click);
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThongKeDon,
            this.mnuThongKeDoanhThu,
            this.mnuThongKeKhachHang,
            this.mnuThongKeNhanVien});
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(171, 29);
            this.mnuThongKe.Text = "Thống kê báo cáo";
            // 
            // mnuThongKeDon
            // 
            this.mnuThongKeDon.Name = "mnuThongKeDon";
            this.mnuThongKeDon.Size = new System.Drawing.Size(284, 34);
            this.mnuThongKeDon.Text = "Thống kê đơn";
            this.mnuThongKeDon.Click += new System.EventHandler(this.mnuThongKeDon_Click);
            // 
            // mnuThongKeDoanhThu
            // 
            this.mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            this.mnuThongKeDoanhThu.Size = new System.Drawing.Size(284, 34);
            this.mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            this.mnuThongKeDoanhThu.Click += new System.EventHandler(this.mnuThongKeDoanhThu_Click);
            // 
            // mnuThongKeKhachHang
            // 
            this.mnuThongKeKhachHang.Name = "mnuThongKeKhachHang";
            this.mnuThongKeKhachHang.Size = new System.Drawing.Size(284, 34);
            this.mnuThongKeKhachHang.Text = "Thống kê khách hàng";
            this.mnuThongKeKhachHang.Click += new System.EventHandler(this.mnuThongKeKhachHang_Click);
            // 
            // mnuThongKeNhanVien
            // 
            this.mnuThongKeNhanVien.Name = "mnuThongKeNhanVien";
            this.mnuThongKeNhanVien.Size = new System.Drawing.Size(284, 34);
            this.mnuThongKeNhanVien.Text = "Thống kê nhân viên";
            this.mnuThongKeNhanVien.Click += new System.EventHandler(this.mnuThongKeNhanVien_Click);
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangXuat,
            this.mnuDoiMatKhau});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(103, 29);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(270, 34);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuDoiMatKhau
            // 
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(270, 34);
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            // 
            // GUI_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::GUI_QLKhachSan.Properties.Resources.bgTiuLee2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1263, 725);
            this.Controls.Add(this.lblChao);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "GUI_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GUI_Main";
            this.Load += new System.EventHandler(this.GUI_Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblChao;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQLPhong;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQLDatPhong;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuQLGiaPhong;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeDon;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeDoanhThu;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuQLLoaiPhong;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem quảnLýKháchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuQLKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuQLKhachLuuTru;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNV;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuQLTaiKhoan;
    }
}