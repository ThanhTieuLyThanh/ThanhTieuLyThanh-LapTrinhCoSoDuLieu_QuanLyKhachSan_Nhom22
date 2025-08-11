namespace GUI_QLKhachSan
{
    partial class GUI_QuanLyDatPhong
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
            this.btThoat = new System.Windows.Forms.Button();
            this.btnHuyDatPhong = new System.Windows.Forms.Button();
            this.btnTaoDatPhong = new System.Windows.Forms.Button();
            this.dgvDatPhong = new System.Windows.Forms.DataGridView();
            this.txtNhanPhong = new System.Windows.Forms.Button();
            this.btnTraPhong = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.cboTrangThaiLoc = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // btThoat
            // 
            this.btThoat.Location = new System.Drawing.Point(1108, 472);
            this.btThoat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btThoat.Name = "btThoat";
            this.btThoat.Size = new System.Drawing.Size(112, 35);
            this.btThoat.TabIndex = 31;
            this.btThoat.Text = "Thoát";
            this.btThoat.UseVisualStyleBackColor = true;
            this.btThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnHuyDatPhong
            // 
            this.btnHuyDatPhong.Location = new System.Drawing.Point(232, 472);
            this.btnHuyDatPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHuyDatPhong.Name = "btnHuyDatPhong";
            this.btnHuyDatPhong.Size = new System.Drawing.Size(112, 35);
            this.btnHuyDatPhong.TabIndex = 32;
            this.btnHuyDatPhong.Text = "Hủy đơn";
            this.btnHuyDatPhong.UseVisualStyleBackColor = true;
            this.btnHuyDatPhong.Click += new System.EventHandler(this.btnHuyDatPhong_Click);
            // 
            // btnTaoDatPhong
            // 
            this.btnTaoDatPhong.Location = new System.Drawing.Point(13, 472);
            this.btnTaoDatPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTaoDatPhong.Name = "btnTaoDatPhong";
            this.btnTaoDatPhong.Size = new System.Drawing.Size(112, 35);
            this.btnTaoDatPhong.TabIndex = 34;
            this.btnTaoDatPhong.Text = "Tạo đơn";
            this.btnTaoDatPhong.UseVisualStyleBackColor = true;
            this.btnTaoDatPhong.Click += new System.EventHandler(this.btnTaoDatPhong_Click);
            // 
            // dgvDatPhong
            // 
            this.dgvDatPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatPhong.Location = new System.Drawing.Point(13, 69);
            this.dgvDatPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDatPhong.Name = "dgvDatPhong";
            this.dgvDatPhong.RowHeadersWidth = 62;
            this.dgvDatPhong.Size = new System.Drawing.Size(1211, 391);
            this.dgvDatPhong.TabIndex = 30;
            this.dgvDatPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatPhong_CellClick);
            this.dgvDatPhong.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDatPhong_CellFormatting);
            // 
            // txtNhanPhong
            // 
            this.txtNhanPhong.Location = new System.Drawing.Point(451, 472);
            this.txtNhanPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNhanPhong.Name = "txtNhanPhong";
            this.txtNhanPhong.Size = new System.Drawing.Size(112, 35);
            this.txtNhanPhong.TabIndex = 32;
            this.txtNhanPhong.Text = "Nhận phòng";
            this.txtNhanPhong.UseVisualStyleBackColor = true;
            this.txtNhanPhong.Click += new System.EventHandler(this.btnNhanPhong_Click);
            // 
            // btnTraPhong
            // 
            this.btnTraPhong.Location = new System.Drawing.Point(670, 472);
            this.btnTraPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTraPhong.Name = "btnTraPhong";
            this.btnTraPhong.Size = new System.Drawing.Size(112, 35);
            this.btnTraPhong.TabIndex = 32;
            this.btnTraPhong.Text = "Trả phòng";
            this.btnTraPhong.UseVisualStyleBackColor = true;
            this.btnTraPhong.Click += new System.EventHandler(this.btnTraPhong_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(443, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 46);
            this.label1.TabIndex = 35;
            this.label1.Text = "Quản lý đặt phòng";
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.Location = new System.Drawing.Point(889, 472);
            this.btnInHoaDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(112, 35);
            this.btnInHoaDon.TabIndex = 31;
            this.btnInHoaDon.Text = "In hóa đơn";
            this.btnInHoaDon.UseVisualStyleBackColor = true;
            this.btnInHoaDon.Click += new System.EventHandler(this.btnInHoaDon_Click);
            // 
            // cboTrangThaiLoc
            // 
            this.cboTrangThaiLoc.FormattingEnabled = true;
            this.cboTrangThaiLoc.Location = new System.Drawing.Point(911, 33);
            this.cboTrangThaiLoc.Name = "cboTrangThaiLoc";
            this.cboTrangThaiLoc.Size = new System.Drawing.Size(314, 28);
            this.cboTrangThaiLoc.TabIndex = 37;
            this.cboTrangThaiLoc.SelectedIndexChanged += new System.EventHandler(this.cboTrangThaiLoc_SelectedIndexChanged);
            // 
            // GUI_QuanLyDatPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1237, 514);
            this.Controls.Add(this.cboTrangThaiLoc);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnInHoaDon);
            this.Controls.Add(this.btThoat);
            this.Controls.Add(this.btnTraPhong);
            this.Controls.Add(this.txtNhanPhong);
            this.Controls.Add(this.btnHuyDatPhong);
            this.Controls.Add(this.btnTaoDatPhong);
            this.Controls.Add(this.dgvDatPhong);
            this.Name = "GUI_QuanLyDatPhong";
            this.Text = "Quản lý đặt phòng";
            this.Load += new System.EventHandler(this.GUI_QuanLyDatPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btThoat;
        private System.Windows.Forms.Button btnHuyDatPhong;
        private System.Windows.Forms.Button btnTaoDatPhong;
        private System.Windows.Forms.DataGridView dgvDatPhong;
        private System.Windows.Forms.Button txtNhanPhong;
        private System.Windows.Forms.Button btnTraPhong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnInHoaDon;
        private System.Windows.Forms.ComboBox cboTrangThaiLoc;
    }
}