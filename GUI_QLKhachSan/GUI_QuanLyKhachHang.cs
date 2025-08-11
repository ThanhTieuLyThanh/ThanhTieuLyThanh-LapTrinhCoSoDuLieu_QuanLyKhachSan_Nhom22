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
    public partial class GUI_QuanLyKhachHang : Form
    {
        BUS_KhachHang busKH = new BUS_KhachHang();
        int maKH = 0;
        private DataTable dtKhachHangGoc;

        public GUI_QuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void GUI_KhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void LoadKhachHang()
        {
            dtKhachHangGoc = busKH.LayKhachHang();
            dgvKhachHang.DataSource = dtKhachHangGoc;
            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhachHang.Columns["CMND"].HeaderText = "CMND";
            dgvKhachHang.Columns["SoDienThoai"].HeaderText = "SĐT";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvKhachHang.Columns["QuocTich"].HeaderText = "Quốc tịch";
        }


        private void ClearForm()
        {
            txtHoTen.Clear();
            txtCMND.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtQuocTich.Clear();
            maKH = 0;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvKhachHang.Rows.Count)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                maKH = Convert.ToInt32(row.Cells["MaKH"].Value);
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtCMND.Text = row.Cells["CMND"].Value.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtQuocTich.Text = row.Cells["QuocTich"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtCMND.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            KhachHang kh = new KhachHang()
            {
                KH_HoTen = txtHoTen.Text,
                KH_CMND = txtCMND.Text,
                KH_SDT = txtSDT.Text,
                KH_DiaChi = txtDiaChi.Text,
                KH_QuocTich = txtQuocTich.Text
            };

            int id = busKH.ThemKhachHang(kh);
            if (id > 0)
            {
                MessageBox.Show("Thêm thành công!");
                LoadKhachHang();
                ClearForm();
            }
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maKH == 0)
            {
                MessageBox.Show("Chọn khách hàng cần sửa.");
                return;
            }

            KhachHang kh = new KhachHang()
            {
                KH_MaKH = maKH,
                KH_HoTen = txtHoTen.Text,
                KH_CMND = txtCMND.Text,
                KH_SDT = txtSDT.Text,
                KH_DiaChi = txtDiaChi.Text,
                KH_QuocTich = txtQuocTich.Text
            };

            if (busKH.SuaKhachHang(kh))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadKhachHang();
                ClearForm();
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maKH == 0)
            {
                MessageBox.Show("Chọn khách hàng cần xóa.");
                return;
            }

            if (busKH.XoaKhachHang(maKH))
            {
                MessageBox.Show("Xóa thành công!");
                LoadKhachHang();
                ClearForm();
            }
            else
                MessageBox.Show("Xóa thất bại!");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtTimKhachHang_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKhachHang.Text.Trim().ToLower();
            if (dtKhachHangGoc == null) return;

            DataView dv = dtKhachHangGoc.DefaultView;
            string filter = "";

            foreach (DataColumn col in dtKhachHangGoc.Columns)
            {
                if (col.DataType == typeof(string) || col.DataType == typeof(int))
                {
                    if (filter != "") filter += " OR ";
                    filter += $"CONVERT([{col.ColumnName}], System.String) LIKE '%{keyword}%'";
                }
            }

            dv.RowFilter = filter;
            dgvKhachHang.DataSource = dv;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
