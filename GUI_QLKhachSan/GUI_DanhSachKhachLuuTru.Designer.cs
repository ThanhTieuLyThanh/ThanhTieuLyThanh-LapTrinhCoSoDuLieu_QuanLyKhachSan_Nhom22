namespace GUI_QLKhachSan
{
    partial class GUI_DanhSachKhachLuuTru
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUI_DanhSachKhachLuuTru));
            this.label6 = new System.Windows.Forms.Label();
            this.dgvKhachLuuTru = new System.Windows.Forms.DataGridView();
            this.qlksDataSet1 = new DAL_QLKhachSan.QLKSDataSet();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachLuuTru)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qlksDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label6.Location = new System.Drawing.Point(260, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(194, 32);
            this.label6.TabIndex = 63;
            this.label6.Text = "Khách lưu trú";
            // 
            // dgvKhachLuuTru
            // 
            this.dgvKhachLuuTru.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhachLuuTru.Location = new System.Drawing.Point(59, 86);
            this.dgvKhachLuuTru.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvKhachLuuTru.Name = "dgvKhachLuuTru";
            this.dgvKhachLuuTru.RowHeadersWidth = 62;
            this.dgvKhachLuuTru.Size = new System.Drawing.Size(626, 437);
            this.dgvKhachLuuTru.TabIndex = 50;
            // 
            // qlksDataSet1
            // 
            this.qlksDataSet1.DataSetName = "QLKSDataSet";
            this.qlksDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(181, 52);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(231, 26);
            this.txtTimKiem.TabIndex = 64;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 29);
            this.label3.TabIndex = 67;
            this.label3.Text = "Tìm kiếm";
            // 
            // GUI_DanhSachKhachLuuTru
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 537);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvKhachLuuTru);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Name = "GUI_DanhSachKhachLuuTru";
            this.Text = "GUI_DanhSachKhachLuuTru";
            this.Load += new System.EventHandler(this.GUI_DanhSachKhachLuuTru_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachLuuTru)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qlksDataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DAL_QLKhachSan.QLKSDataSet qlksDataSet1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvKhachLuuTru;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label label3;
    }
}