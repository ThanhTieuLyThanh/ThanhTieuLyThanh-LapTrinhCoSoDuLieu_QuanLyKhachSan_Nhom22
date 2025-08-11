namespace GUI_QLKhachSan
{
    partial class GUI_DatPhong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUI_DatPhong));
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.dtpNgayDi = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btThoat = new System.Windows.Forms.Button();
            this.btKiemTraPhong = new System.Windows.Forms.Button();
            this.btDatPhong = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpNgayDen = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.cboPhong = new System.Windows.Forms.ComboBox();
            this.btThemKhachHang = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cboLoaiPhong = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(179, 75);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(293, 28);
            this.cboKhachHang.TabIndex = 46;
            // 
            // dtpNgayDi
            // 
            this.dtpNgayDi.Location = new System.Drawing.Point(179, 202);
            this.dtpNgayDi.Name = "dtpNgayDi";
            this.dtpNgayDi.Size = new System.Drawing.Size(293, 26);
            this.dtpNgayDi.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(66, 202);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 20);
            this.label6.TabIndex = 39;
            this.label6.Text = "Ngày đi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(66, 78);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 20);
            this.label5.TabIndex = 43;
            this.label5.Text = "Khách hàng";
            // 
            // btThoat
            // 
            this.btThoat.Location = new System.Drawing.Point(593, 307);
            this.btThoat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btThoat.Name = "btThoat";
            this.btThoat.Size = new System.Drawing.Size(102, 35);
            this.btThoat.TabIndex = 31;
            this.btThoat.Text = "Thoát";
            this.btThoat.UseVisualStyleBackColor = true;
            this.btThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btKiemTraPhong
            // 
            this.btKiemTraPhong.Location = new System.Drawing.Point(70, 307);
            this.btKiemTraPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btKiemTraPhong.Name = "btKiemTraPhong";
            this.btKiemTraPhong.Size = new System.Drawing.Size(153, 35);
            this.btKiemTraPhong.TabIndex = 33;
            this.btKiemTraPhong.Text = "Lấy phòng trống";
            this.btKiemTraPhong.UseVisualStyleBackColor = true;
            this.btKiemTraPhong.Click += new System.EventHandler(this.btnKiemTraPhong_Click);
            // 
            // btDatPhong
            // 
            this.btDatPhong.Location = new System.Drawing.Point(479, 307);
            this.btDatPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btDatPhong.Name = "btDatPhong";
            this.btDatPhong.Size = new System.Drawing.Size(106, 35);
            this.btDatPhong.TabIndex = 34;
            this.btDatPhong.Text = "Đặt phòng";
            this.btDatPhong.UseVisualStyleBackColor = true;
            this.btDatPhong.Click += new System.EventHandler(this.btnDatPhong_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(66, 164);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 20);
            this.label2.TabIndex = 39;
            this.label2.Text = "Ngày đến";
            // 
            // dtpNgayDen
            // 
            this.dtpNgayDen.Location = new System.Drawing.Point(179, 164);
            this.dtpNgayDen.Name = "dtpNgayDen";
            this.dtpNgayDen.Size = new System.Drawing.Size(293, 26);
            this.dtpNgayDen.TabIndex = 45;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(66, 128);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 20);
            this.label4.TabIndex = 39;
            this.label4.Text = "Ngày đặt";
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Location = new System.Drawing.Point(179, 128);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(293, 26);
            this.dtpNgayDat.TabIndex = 45;
            // 
            // cboPhong
            // 
            this.cboPhong.FormattingEnabled = true;
            this.cboPhong.Location = new System.Drawing.Point(261, 314);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new System.Drawing.Size(211, 28);
            this.cboPhong.TabIndex = 46;
            // 
            // btThemKhachHang
            // 
            this.btThemKhachHang.Location = new System.Drawing.Point(479, 71);
            this.btThemKhachHang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btThemKhachHang.Name = "btThemKhachHang";
            this.btThemKhachHang.Size = new System.Drawing.Size(216, 35);
            this.btThemKhachHang.TabIndex = 31;
            this.btThemKhachHang.Text = "Thêm khách mới";
            this.btThemKhachHang.UseVisualStyleBackColor = true;
            this.btThemKhachHang.Click += new System.EventHandler(this.btThemKhachHang_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(216, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 37);
            this.label1.TabIndex = 47;
            this.label1.Text = "Tạo đơn đặt phòng";
            // 
            // cboLoaiPhong
            // 
            this.cboLoaiPhong.FormattingEnabled = true;
            this.cboLoaiPhong.Location = new System.Drawing.Point(179, 261);
            this.cboLoaiPhong.Name = "cboLoaiPhong";
            this.cboLoaiPhong.Size = new System.Drawing.Size(293, 28);
            this.cboLoaiPhong.TabIndex = 46;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(66, 264);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 20);
            this.label3.TabIndex = 39;
            this.label3.Text = "Loại phòng";
            // 
            // GUI_DatPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 367);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboLoaiPhong);
            this.Controls.Add(this.cboPhong);
            this.Controls.Add(this.cboKhachHang);
            this.Controls.Add(this.dtpNgayDat);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpNgayDen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpNgayDi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btThemKhachHang);
            this.Controls.Add(this.btThoat);
            this.Controls.Add(this.btKiemTraPhong);
            this.Controls.Add(this.btDatPhong);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GUI_DatPhong";
            this.Text = "Tạo đơn đặt phòng";
            this.Load += new System.EventHandler(this.GUI_DatPhong_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.DateTimePicker dtpNgayDi;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btThoat;
        private System.Windows.Forms.Button btKiemTraPhong;
        private System.Windows.Forms.Button btDatPhong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpNgayDen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.ComboBox cboPhong;
        private System.Windows.Forms.Button btThemKhachHang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboLoaiPhong;
        private System.Windows.Forms.Label label3;
    }
}