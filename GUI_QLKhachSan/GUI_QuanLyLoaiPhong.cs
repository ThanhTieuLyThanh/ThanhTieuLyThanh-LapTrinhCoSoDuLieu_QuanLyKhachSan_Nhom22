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
    public partial class GUI_LoaiPhong : Form
    {
        BUS_LoaiPhong busLoaiPhong = new BUS_LoaiPhong();
        int maLoai = 0;
        public GUI_LoaiPhong()
        {
            InitializeComponent();
        }
        private void GUI_LoaiPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
        }

        private void LoadLoaiPhong()
        {
            dgvLoaiPhong.DataSource = busLoaiPhong.GetLoaiPhong();
            dgvLoaiPhong.Columns["MaLoai"].HeaderText = "Mã loại";
            dgvLoaiPhong.Columns["TenLoai"].HeaderText = "Tên loại phòng";
            dgvLoaiPhong.Columns["SoNguoiToiDa"].HeaderText = "Số người tối đa";
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvLoaiPhong.Rows.Count)
            {
                DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];
                maLoai = Convert.ToInt32(row.Cells["MaLoai"].Value);
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
                txtSoNguoi.Text = row.Cells["SoNguoiToiDa"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text) || string.IsNullOrWhiteSpace(txtSoNguoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoNguoi.Text, out int soNguoi) || soNguoi <= 0)
            {
                MessageBox.Show("Số người phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoaiPhong lp = new LoaiPhong();
            lp.LP_TenLoai = txtTenLoai.Text;
            lp.LP_SoNguoiToiDa = soNguoi;

            dgvLoaiPhong.DataSource = busLoaiPhong.ThemLoaiPhong(lp);
            MessageBox.Show("Thêm loại phòng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maLoai == 0)
            {
                MessageBox.Show("Vui lòng chọn loại phòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoai.Text) || string.IsNullOrWhiteSpace(txtSoNguoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoNguoi.Text, out int soNguoi) || soNguoi <= 0)
            {
                MessageBox.Show("Số người phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoaiPhong lp = new LoaiPhong();
            lp.LP_MaLoai = maLoai;
            lp.LP_TenLoai = txtTenLoai.Text;
            lp.LP_SoNguoiToiDa = soNguoi;

            if (busLoaiPhong.SuaLoaiPhong(lp))
            {
                MessageBox.Show("Cập nhật thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoaiPhong();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maLoai == 0)
            {
                MessageBox.Show("Vui lòng chọn loại phòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa loại phòng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busLoaiPhong.XoaLoaiPhong(maLoai))
                {
                    MessageBox.Show("Xóa thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLoaiPhong();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại. Loại phòng có thể đang được sử dụng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtTenLoai.Clear();
            txtSoNguoi.Clear();
            maLoai = 0;
        }
    }
}
