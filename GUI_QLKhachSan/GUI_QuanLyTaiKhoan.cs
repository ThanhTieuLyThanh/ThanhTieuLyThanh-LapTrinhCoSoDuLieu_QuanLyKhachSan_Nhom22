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
    public partial class GUI_QuanLyTaiKhoan : Form
    {

        private BUS_TaiKhoan busTaiKhoan = new BUS_TaiKhoan();
        private DataTable dtGoc;
        private BUS_TaiKhoan busTK = new BUS_TaiKhoan();
        private string selectedTenDangNhap = "";

        public GUI_QuanLyTaiKhoan()
        {
            InitializeComponent();
            txtTenDangNhap.ReadOnly = true;
        }

        private void GUI_QuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadTaiKhoan();
        }

        private void LoadTaiKhoan()
        {
            dtGoc = busTaiKhoan.LayDanhSachTaiKhoan();
            dgvTaiKhoan.DataSource = dtGoc;
            if (dgvTaiKhoan.Columns.Contains("TenDangNhap"))
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvTaiKhoan.Columns.Contains("MatKhau"))
                dgvTaiKhoan.Columns["MatKhau"].HeaderText = "Mật khẩu";
            if (dgvTaiKhoan.Columns.Contains("VaiTro"))
                dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
        }
        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTaiKhoan.Rows.Count)
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
                selectedTenDangNhap = row.Cells["TenDangNhap"].Value.ToString();
                txtTenDangNhap.Text = selectedTenDangNhap;
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString();
                txtVaiTro.Text = row.Cells["VaiTro"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            GUI_TaoTaiKhoan tao = new GUI_TaoTaiKhoan();
            tao.ShowDialog();
            LoadTaiKhoan();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedTenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (busTK.XoaTaiKhoan(selectedTenDangNhap))
                {
                    MessageBox.Show("Xóa tài khoản thành công.");
                    LoadTaiKhoan();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại.");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtVaiTro.Text))
            {
                MessageBox.Show("Vui lòng chọn và nhập đầy đủ thông tin.");
                return;
            }

            TaiKhoan tk = new TaiKhoan();
            tk.TenDangNhap = txtTenDangNhap.Text;
            tk.MatKhau = txtMatKhau.Text; 
            tk.VaiTro = txtVaiTro.Text;

            if (busTK.SuaTaiKhoan(tk))
            {
                MessageBox.Show("Cập nhật tài khoản thành công.");
                LoadTaiKhoan();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại.");
            }
        }
        private void ClearForm()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtVaiTro.Clear();
            txtVaiTro.Clear();
            selectedTenDangNhap = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();
            if (dtGoc == null) return;
            DataView dv = dtGoc.DefaultView;
            dv.RowFilter = $"TenDangNhap LIKE '%{keyword}%' OR VaiTro LIKE '%{keyword}%'";
            dgvTaiKhoan.DataSource = dv;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}
