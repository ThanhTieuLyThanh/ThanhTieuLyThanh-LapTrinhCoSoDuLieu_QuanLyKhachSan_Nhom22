using System;
using BUS_QLKhachSan;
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
    public partial class GUI_ThongKeDoanhThu : Form
    {
        BUS_BaoCaoThongKe busThongKe = new BUS_BaoCaoThongKe();
        public GUI_ThongKeDoanhThu()
        {
            InitializeComponent();
        }
        private void GUI_ThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            cboTieuChi.Items.AddRange(new string[] { "Ngày", "Tháng", "Năm" });
            cboTieuChi.SelectedIndex = 0;
            dtpNgay.Value = DateTime.Today;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string tieuChi = cboTieuChi.SelectedItem.ToString();
            DateTime ngayChon = dtpNgay.Value;

            decimal tongTien = 0;
            DataTable dt = null;

            if (tieuChi == "Ngày")
            {
                dt = busThongKe.LayChiTietThanhToanTheo(ngayChon, "Ngày");
                DataTable tong = busThongKe.LayDoanhThuTheoNgay(ngayChon);
                if (tong.Rows.Count > 0 && tong.Rows[0]["TongTien"] != DBNull.Value)
                    tongTien = Convert.ToDecimal(tong.Rows[0]["TongTien"]);
            }
            else if (tieuChi == "Tháng")
            {
                dt = busThongKe.LayChiTietThanhToanTheo(ngayChon, "Tháng");
                DataTable tong = busThongKe.LayDoanhThuTheoThang(ngayChon.Month, ngayChon.Year);
                if (tong.Rows.Count > 0 && tong.Rows[0]["TongTien"] != DBNull.Value)
                    tongTien = Convert.ToDecimal(tong.Rows[0]["TongTien"]);
            }
            else if (tieuChi == "Năm")
            {
                dt = busThongKe.LayChiTietThanhToanTheo(ngayChon, "Năm");
                DataTable tong = busThongKe.LayDoanhThuTheoNam(ngayChon.Year);
                if (tong.Rows.Count > 0 && tong.Rows[0]["TongTien"] != DBNull.Value)
                    tongTien = Convert.ToDecimal(tong.Rows[0]["TongTien"]);
            }

            lblTongTien.Text = $"{tongTien:N0} VNĐ";
            dgvDoanhThu.DataSource = dt;
        }

        private void dgvDoanhThu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
