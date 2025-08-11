namespace GUI_QLKhachSan
{
    partial class GUI_ThongKeDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUI_ThongKeDon));
            this.label1 = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.cboTieuChi = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dgvDonDatPhong = new System.Windows.Forms.DataGridView();
            this.lblTongSoDon = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDangO = new System.Windows.Forms.Label();
            this.lblTraPhong = new System.Windows.Forms.Label();
            this.lblHuy = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatPhong)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(211, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thống kê đơn đặt phòng";
            // 
            // dtpNgay
            // 
            this.dtpNgay.Location = new System.Drawing.Point(51, 67);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(328, 26);
            this.dtpNgay.TabIndex = 1;
            // 
            // cboTieuChi
            // 
            this.cboTieuChi.FormattingEnabled = true;
            this.cboTieuChi.Location = new System.Drawing.Point(481, 67);
            this.cboTieuChi.Name = "cboTieuChi";
            this.cboTieuChi.Size = new System.Drawing.Size(121, 28);
            this.cboTieuChi.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(608, 66);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 28);
            this.button1.TabIndex = 3;
            this.button1.Text = "Thống kê";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // dgvDonDatPhong
            // 
            this.dgvDonDatPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonDatPhong.Location = new System.Drawing.Point(51, 127);
            this.dgvDonDatPhong.Name = "dgvDonDatPhong";
            this.dgvDonDatPhong.RowHeadersWidth = 62;
            this.dgvDonDatPhong.RowTemplate.Height = 28;
            this.dgvDonDatPhong.Size = new System.Drawing.Size(683, 196);
            this.dgvDonDatPhong.TabIndex = 4;
            this.dgvDonDatPhong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonDatPhong_CellContentClick);
            // 
            // lblTongSoDon
            // 
            this.lblTongSoDon.AutoSize = true;
            this.lblTongSoDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoDon.Location = new System.Drawing.Point(51, 374);
            this.lblTongSoDon.Name = "lblTongSoDon";
            this.lblTongSoDon.Size = new System.Drawing.Size(133, 25);
            this.lblTongSoDon.TabIndex = 5;
            this.lblTongSoDon.Text = "Tổng số đơn";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDangO);
            this.groupBox1.Controls.Add(this.lblTraPhong);
            this.groupBox1.Controls.Add(this.lblHuy);
            this.groupBox1.Location = new System.Drawing.Point(247, 338);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(322, 100);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // lblDangO
            // 
            this.lblDangO.AutoSize = true;
            this.lblDangO.Location = new System.Drawing.Point(6, 62);
            this.lblDangO.Name = "lblDangO";
            this.lblDangO.Size = new System.Drawing.Size(61, 20);
            this.lblDangO.TabIndex = 5;
            this.lblDangO.Text = "Đang ở";
            // 
            // lblTraPhong
            // 
            this.lblTraPhong.AutoSize = true;
            this.lblTraPhong.Location = new System.Drawing.Point(6, 42);
            this.lblTraPhong.Name = "lblTraPhong";
            this.lblTraPhong.Size = new System.Drawing.Size(102, 20);
            this.lblTraPhong.TabIndex = 5;
            this.lblTraPhong.Text = "Đã trả phòng";
            // 
            // lblHuy
            // 
            this.lblHuy.AutoSize = true;
            this.lblHuy.Location = new System.Drawing.Point(6, 22);
            this.lblHuy.Name = "lblHuy";
            this.lblHuy.Size = new System.Drawing.Size(37, 20);
            this.lblHuy.TabIndex = 5;
            this.lblHuy.Text = "Hủy";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(395, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Tiêu chí";
            // 
            // GUI_ThongKeDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTongSoDon);
            this.Controls.Add(this.dgvDonDatPhong);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboTieuChi);
            this.Controls.Add(this.dtpNgay);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GUI_ThongKeDon";
            this.Text = "Thống kê đơn đặt phòng";
            this.Load += new System.EventHandler(this.GUI_ThongKeDonDatPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatPhong)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.ComboBox cboTieuChi;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvDonDatPhong;
        private System.Windows.Forms.Label lblTongSoDon;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDangO;
        private System.Windows.Forms.Label lblTraPhong;
        private System.Windows.Forms.Label lblHuy;
        private System.Windows.Forms.Label label2;
    }
}