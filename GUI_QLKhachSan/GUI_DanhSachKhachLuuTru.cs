using BUS_QLKhachSan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace GUI_QLKhachSan
{
    public partial class GUI_DanhSachKhachLuuTru : Form
    {
        BUS_KhachLuuTru bus = new BUS_KhachLuuTru();
        private DataTable dtKhachLuuTru;
        public GUI_DanhSachKhachLuuTru()
        {
            InitializeComponent();
        }

        private void GUI_DanhSachKhachLuuTru_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvKhachLuuTru.DataSource = bus.GetDanhSachKhachDangLuuTru();

            dgvKhachLuuTru.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            dgvKhachLuuTru.Columns["TenPhong"].HeaderText = "Tên phòng";
            dgvKhachLuuTru.Columns["TenKhach"].HeaderText = "Tên khách";
            dgvKhachLuuTru.Columns["CMND"].HeaderText = "CMND";

            dgvKhachLuuTru.AutoResizeColumns();
        }
        private void LoadData()
        {
            dtKhachLuuTru = bus.GetDanhSachKhachDangLuuTru();
            dgvKhachLuuTru.DataSource = dtKhachLuuTru;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string filter = txtTimKiem.Text.Trim().Replace("'", "''"); // tránh lỗi dấu nháy đơn

            if (string.IsNullOrEmpty(filter))
            {
                dgvKhachLuuTru.DataSource = dtKhachLuuTru;
            }
            else
            {
                DataView dv = new DataView(dtKhachLuuTru);
                // Lọc theo tên hoặc CMND có chứa chuỗi nhập
                dv.RowFilter = $"TenKhach LIKE '%{filter}%' OR CMND LIKE '%{filter}%'  OR TenPhong LIKE '%{filter}%'";
                dgvKhachLuuTru.DataSource = dv;
            }
        }
        //private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string phong = cboPhong.SelectedItem?.ToString();

        //    if (phong == "Tất cả" || string.IsNullOrEmpty(phong))
        //    {
        //        dgvKhachLuuTru.DataSource = dtKhachLuuTru;
        //    }
        //    else
        //    {
        //        DataView dv = new DataView(dtKhachLuuTru);
        //        dv.RowFilter = $"TenPhong = '{phong.Replace("'", "''")}'";
        //        dgvKhachLuuTru.DataSource = dv;
        //    }
        //}


    }
}
