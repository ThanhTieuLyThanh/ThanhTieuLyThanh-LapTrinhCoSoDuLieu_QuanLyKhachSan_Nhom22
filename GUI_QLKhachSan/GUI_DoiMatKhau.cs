using BUS_QLKhachSan;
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
    public partial class GUI_DoiMatKhau : Form
    {
        BUS_TaiKhoan busTK = new BUS_TaiKhoan();
        private TaiKhoan taiKhoanDangNhap;

        public GUI_DoiMatKhau(TaiKhoan tk)
        {
            InitializeComponent();
            this.taiKhoanDangNhap = tk;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string mkCu = txtMKCu.Text.Trim();
            string mkMoi = txtMKMoi.Text.Trim();
            string mkNhapLai = txtNhapLaiMKMoi.Text.Trim();

            if (mkMoi != mkNhapLai)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!");
                return;
            }

            if (busTK.DoiMatKhau(taiKhoanDangNhap.TenDangNhap, mkCu, mkMoi))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai mật khẩu cũ hoặc có lỗi xảy ra!");
            }
        }

    }
}
