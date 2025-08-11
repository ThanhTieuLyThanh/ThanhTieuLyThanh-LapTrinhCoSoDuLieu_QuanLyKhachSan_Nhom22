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
    public partial class GUI_ThongKeKhachHang : Form
    {
        BUS_BaoCaoThongKe busThongKe = new BUS_BaoCaoThongKe();

        public GUI_ThongKeKhachHang()
        {
            InitializeComponent();
        }

        private void GUI_ThongKeKhachHang_Load(object sender, EventArgs e)
        {
            LoadTongKhachHang();
            LoadTopKhachHang();
        }

        private void LoadTongKhachHang()
        {
            DataTable dt = busThongKe.LayTongKhachHang();
            if (dt.Rows.Count > 0 && dt.Rows[0]["SoLuong"] != DBNull.Value)
            {
                lblTongKhachHang.Text = dt.Rows[0]["SoLuong"].ToString();
            }
        }

        private void LoadTopKhachHang()
        {
            dgvTopKhachHang.DataSource = busThongKe.LayTop5KhachHang();
        }
    }
}
