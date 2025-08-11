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
    public partial class GUI_ThongKeDon : Form
    {
        BUS_BaoCaoThongKe busThongKe = new BUS_BaoCaoThongKe();
        public GUI_ThongKeDon()
        {
            InitializeComponent();
        }

        private void GUI_ThongKeDonDatPhong_Load(object sender, EventArgs e)
        {
            cboTieuChi.Items.AddRange(new string[] { "Ngày", "Tháng", "Năm" });
            cboTieuChi.SelectedIndex = 0;
            dtpNgay.Value = DateTime.Now;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string tieuChi = cboTieuChi.SelectedItem.ToString();
            DateTime ngayChon = dtpNgay.Value;

            DataTable dt = busThongKe.LayThongKeDonDatPhong(tieuChi, ngayChon);
            dgvDonDatPhong.DataSource = dt;

            int tong = dt.Rows.Count;
            int huy = dt.AsEnumerable().Count(r => r["TrangThai"].ToString() == "Đã hủy");
            int tra = dt.AsEnumerable().Count(r => r["TrangThai"].ToString() == "Đã trả phòng");
            int o = dt.AsEnumerable().Count(r => r["TrangThai"].ToString() == "Đã nhận phòng");

            lblTongSoDon.Text = $"Tổng số đơn: {tong}";
            lblHuy.Text = $"Đơn đã hủy: {huy}";
            lblTraPhong.Text = $"Đơn đã trả phòng: {tra}";
            lblDangO.Text = $"Đơn đang ở: {o}";
        }

        private void dgvDonDatPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
