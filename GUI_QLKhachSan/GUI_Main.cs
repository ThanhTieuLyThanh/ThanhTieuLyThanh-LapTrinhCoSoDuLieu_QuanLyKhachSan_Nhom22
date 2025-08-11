using DTO_QLKhachSan;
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
    public partial class GUI_Main : Form
    {
        private TaiKhoan taiKhoanDangNhap;
        public GUI_Main(TaiKhoan tk)
        {
            InitializeComponent();
            this.taiKhoanDangNhap = tk;
        }

        private void GUI_Main_Load(object sender, EventArgs e)
        {
            lblChao.Text = $"Xin chào: {taiKhoanDangNhap.TenDangNhap} ({taiKhoanDangNhap.VaiTro})";

            // Ẩn menu cho lễ tân
            if (taiKhoanDangNhap.VaiTro == "Lễ tân")
            {
                mnuQLNV.Visible = false;
                mnuQLTaiKhoan.Visible = false;
                mnuQLGiaPhong.Visible = false;
                mnuQLLoaiPhong.Visible = false;
                mnuThongKe.Visible = false;
            }

        }

        private void mnuQLPhong_Click(object sender, EventArgs e)
        {
            GUI_Phong formQLDP = new GUI_Phong();
            //formQLDP.MdiParent = this;
            formQLDP.Show();
            //formQLDP.ShowDialog();
        }

        private void mnuQLDatPhong_Click(object sender, EventArgs e)
        {
            GUI_QuanLyDatPhong form = new GUI_QuanLyDatPhong(taiKhoanDangNhap);
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }

        private void mnuQLKhachHang_Click(object sender, EventArgs e)
        {
            GUI_QuanLyKhachHang form = new GUI_QuanLyKhachHang();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }

        private void mnuQLNhanVien_Click(object sender, EventArgs e)
        {
            GUI_QuanLyNhanVien form = new GUI_QuanLyNhanVien();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }

        private void mnuQLTaiKhoan_Click(object sender, EventArgs e)
        {
            GUI_QuanLyTaiKhoan form = new GUI_QuanLyTaiKhoan();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            GUI_DoiMatKhau form = new GUI_DoiMatKhau(taiKhoanDangNhap);
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuQLGiaPhong_Click(object sender, EventArgs e)
        {
            GUI_QuanLyGiaPhong form = new GUI_QuanLyGiaPhong();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuQLLoaiPhong_Click(object sender, EventArgs e)
        {
            GUI_LoaiPhong form = new GUI_LoaiPhong();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuThongKeDon_Click(object sender, EventArgs e)
        {
            GUI_ThongKeDon form = new GUI_ThongKeDon();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            GUI_ThongKeDoanhThu form = new GUI_ThongKeDoanhThu();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuThongKeKhachHang_Click(object sender, EventArgs e)
        {
            GUI_ThongKeKhachHang form = new GUI_ThongKeKhachHang();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuThongKeNhanVien_Click(object sender, EventArgs e)
        {
            GUI_ThongKeNhanVien form = new GUI_ThongKeNhanVien();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void mnuQLKhachLuuTru_Click(object sender, EventArgs e)
        {
            GUI_DanhSachKhachLuuTru form = new GUI_DanhSachKhachLuuTru();
            //form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }
    }
}
