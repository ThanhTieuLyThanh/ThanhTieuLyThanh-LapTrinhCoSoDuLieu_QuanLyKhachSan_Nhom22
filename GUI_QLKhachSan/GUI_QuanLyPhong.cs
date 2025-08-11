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
    public partial class GUI_Phong : Form
    {
        BUS_Phong busPhong = new BUS_Phong();
        BUS_LoaiPhong busLoai = new BUS_LoaiPhong();
        int maPhong = 0;
        private DataTable dtPhongGoc;

        public GUI_Phong()
        {
            InitializeComponent();
        }

        private void GUI_Phong_Load(object sender, EventArgs e)
        {
            LoadPhong();
            LoadLoaiPhong();
            LoadTinhTrang();
        }

        private void LoadPhong()
        {
            dtPhongGoc = busPhong.GetPhong(); // lưu bảng gốc
            dgvPhong.DataSource = dtPhongGoc;

            if (dgvPhong.Columns.Contains("MaLoai"))
                dgvPhong.Columns["MaLoai"].Visible = false;
        }

        private void LoadLoaiPhong()
        {
            DataTable dt = busLoai.GetLoaiPhong();
            cboLoaiPhong.DataSource = dt;
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";
            if (dgvPhong.Columns.Contains("MaPhong"))
                dgvPhong.Columns["MaPhong"].HeaderText = "Mã phòng";
            if (dgvPhong.Columns.Contains("TenPhong"))
                dgvPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
            if (dgvPhong.Columns.Contains("TenLoai"))
                dgvPhong.Columns["TenLoai"].HeaderText = "Loại phòng";
            if (dgvPhong.Columns.Contains("TinhTrang"))
                dgvPhong.Columns["TinhTrang"].HeaderText = "Tình trạng";
            if (dgvPhong.Columns.Contains("MoTa"))
                dgvPhong.Columns["MoTa"].HeaderText = "Mô tả";
 
            if (dgvPhong.Columns.Contains("MaLoai"))
                dgvPhong.Columns["MaLoai"].Visible = false;
        }

        private void LoadTinhTrang()
        {
            cboTinhTrang.Items.Clear();
            cboTinhTrang.Items.Add("Trống");
            cboTinhTrang.Items.Add("Đang sử dụng");
            cboTinhTrang.Items.Add("Đặt trước");
            cboTinhTrang.Items.Add("Bảo trì");
            cboTinhTrang.SelectedIndex = 0;
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvPhong.Rows.Count)
            {
                DataGridViewRow row = dgvPhong.Rows[e.RowIndex];
                maPhong = Convert.ToInt32(row.Cells["MaPhong"].Value);
                txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
                cboLoaiPhong.SelectedValue = Convert.ToInt32(row.Cells["MaLoai"].Value);
                cboTinhTrang.Text = row.Cells["TinhTrang"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text) ||
                string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phòng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Phong p = new Phong();
            p.P_TenPhong = txtTenPhong.Text;
            p.P_MoTa = txtMoTa.Text;
            p.P_MaLoai = (int)cboLoaiPhong.SelectedValue;
            p.P_TinhTrang = cboTinhTrang.Text;

            dgvPhong.DataSource = busPhong.ThemPhong(p);
            MessageBox.Show("Thêm phòng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPhong();
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maPhong == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenPhong.Text) ||
                string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phòng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Phong p = new Phong();
            p.P_MaPhong = maPhong;
            p.P_TenPhong = txtTenPhong.Text;
            p.P_MoTa = txtMoTa.Text;
            p.P_MaLoai = (int)cboLoaiPhong.SelectedValue;
            p.P_TinhTrang = cboTinhTrang.Text;

            if (busPhong.SuaPhong(p))
            {
                MessageBox.Show("Cập nhật phòng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhong();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maPhong == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (busPhong.XoaPhong(maPhong))
                {
                    MessageBox.Show("Xóa phòng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPhong();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không thể xóa. Phòng đang được liên kết với đơn đặt phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtTenPhong.Clear();
            txtMoTa.Clear();
            cboLoaiPhong.SelectedIndex = 0;
            cboTinhTrang.SelectedIndex = 0;
            maPhong = 0;
        }

        private void txtTimPhong_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimPhong.Text.Trim().ToLower();
            if (dtPhongGoc == null) return;

            DataView dv = dtPhongGoc.DefaultView;
            string filter = "";

            foreach (DataColumn col in dtPhongGoc.Columns)
            {
                if (col.DataType == typeof(string) || col.DataType == typeof(int))
                {
                    if (filter != "") filter += " OR ";
                    filter += $"CONVERT([{col.ColumnName}], System.String) LIKE '%{keyword}%'";
                }
            }

            dv.RowFilter = filter;
            dgvPhong.DataSource = dv;
        }
    }
}
