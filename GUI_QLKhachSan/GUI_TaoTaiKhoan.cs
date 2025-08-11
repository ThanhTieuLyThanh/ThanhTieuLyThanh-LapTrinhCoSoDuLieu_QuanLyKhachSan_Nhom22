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
    public partial class GUI_TaoTaiKhoan : Form
    {
        BUS_TaiKhoan busTK = new BUS_TaiKhoan();
        public GUI_TaoTaiKhoan()
        {
            InitializeComponent();
        }

        private void GUI_TaoTaiKhoan_Load(object sender, EventArgs e)
        {
            // Load nhân viên chưa có tài khoản
            cboNhanVien.DataSource = busTK.LayNhanVienChuaCoTaiKhoan();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";

            cboVaiTro.Items.Add("Quản lý");
            cboVaiTro.Items.Add("Lễ tân");
            cboVaiTro.SelectedIndex = 0;
        }

        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin.");
                return;
            }

            TaiKhoan tk = new TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text,
                MatKhau = txtMatKhau.Text,
                MaNV = Convert.ToInt32(cboNhanVien.SelectedValue),
                VaiTro = cboVaiTro.SelectedItem.ToString()
            };

            try
            {
                if (busTK.TaoTaiKhoan(tk))
                {
                    MessageBox.Show("Tạo tài khoản thành công!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tạo tài khoản thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
