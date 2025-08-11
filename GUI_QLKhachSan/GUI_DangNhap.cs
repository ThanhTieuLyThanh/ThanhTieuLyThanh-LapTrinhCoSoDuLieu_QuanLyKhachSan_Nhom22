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
    public partial class GUI_DangNhap : Form
    {
        BUS_TaiKhoan busTK = new BUS_TaiKhoan();
        public GUI_DangNhap()
        {
            InitializeComponent();
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            TaiKhoan tk = busTK.DangNhap(ten, mk);

            if (tk != null)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                GUI_Main formMain = new GUI_Main(tk);
                formMain.ShowDialog();
                this.Close();              
            }

            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi");
            }
            

        }

        private void txtTenDangNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMatKhau.Focus();  
            }
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick();
                e.Handled = true;
            }
        }


    }
}
