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

namespace GUI_QLKhachSan
{
    public partial class GUI_ThongKeNhanVien : Form
    {
        BUS_BaoCaoThongKe busThongKe = new BUS_BaoCaoThongKe();
        public GUI_ThongKeNhanVien()
        {
            InitializeComponent();
        }

        private void GUI_ThongKeNhanVien_Load(object sender, EventArgs e)
        {
            LoadThongKeNhanVien();
        }

        private void LoadThongKeNhanVien()
        {
            DataTable dt = busThongKe.LayThongKeNhanVien();

            dgvNhanVien.DataSource = dt;
            dgvNhanVien.Columns["Ten"].HeaderText = "Nhân viên";
            dgvNhanVien.Columns["SoLuong"].HeaderText = "Số đơn đặt";
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

  
    }
}
