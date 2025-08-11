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
    public partial class GUI_QuanLyNhanVien : Form
    {
        BUS_NhanVien busNV = new BUS_NhanVien();
        int maNV = 0;
        private DataTable dtNhanVienGoc;
        public GUI_QuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void GUI_NhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.SelectedIndex = 0;
        }

        private void LoadNhanVien()
        {
            dtNhanVienGoc = busNV.GetNhanVien();
            dgvNhanVien.DataSource = dtNhanVienGoc;
            dgvNhanVien.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dgvNhanVien.Columns["CMND"].HeaderText = "CMND";
            dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
            
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNhanVien.Rows.Count)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                txtTen.Text = row.Cells["HoTen"].Value.ToString();
                txtCMND.Text = row.Cells["CMND"].Value.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtCMND.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien nv = new NhanVien();
            nv.NV_HoTen = txtTen.Text;
            nv.NV_CMND = txtCMND.Text;
            nv.NV_GioiTinh = cboGioiTinh.Text;
            nv.NV_SoDienThoai = txtSDT.Text;
            nv.NV_DiaChi = txtDiaChi.Text;
            nv.NV_NgaySinh = dtpNgaySinh.Value;

            dgvNhanVien.DataSource = busNV.ThemNhanVien(nv);
            MessageBox.Show("Thêm nhân viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maNV == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtCMND.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien nv = new NhanVien();
            nv.NV_ID = maNV;
            nv.NV_HoTen = txtTen.Text;
            nv.NV_CMND = txtCMND.Text;
            nv.NV_GioiTinh = cboGioiTinh.Text;
            nv.NV_SoDienThoai = txtSDT.Text;
            nv.NV_DiaChi = txtDiaChi.Text;
            nv.NV_NgaySinh = dtpNgaySinh.Value;

            if (busNV.SuaNhanVien(nv))
            {
                MessageBox.Show("Cập nhật thông tin nhân viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhanVien();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maNV == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (busNV.XoaNhanVien(maNV))
                {
                    MessageBox.Show("Xóa thành công.");
                    LoadNhanVien();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại. Nhân viên có thể đang được liên kết với tài khoản hoặc dữ liệu khác.");
                }
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtTen.Clear();
            txtCMND.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Now;
            maNV = 0;
        }
        private void txtTimNhanVien_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimNhanVien.Text.Trim().ToLower();
            if (dtNhanVienGoc == null) return;

            DataView dv = dtNhanVienGoc.DefaultView;
            string filter = "";

            foreach (DataColumn col in dtNhanVienGoc.Columns)
            {
                if (col.DataType == typeof(string) || col.DataType == typeof(int))
                {
                    if (filter != "") filter += " OR ";
                    filter += $"CONVERT([{col.ColumnName}], System.String) LIKE '%{keyword}%'";
                }
            }

            dv.RowFilter = filter;
            dgvNhanVien.DataSource = dv;
        }

    }
}
