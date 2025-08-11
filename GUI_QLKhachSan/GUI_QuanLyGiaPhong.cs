using BUS_QLKhachSan;
using DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QLKhachSan
{
    public partial class GUI_QuanLyGiaPhong : Form
    {
        private BUS_GiaPhong busGiaPhong = new BUS_GiaPhong();
        private DataTable dtGoc;
        private int selectedMaGia = -1;
        public GUI_QuanLyGiaPhong()
        {
            InitializeComponent();
        }

        private void GUI_GiaPhong_Load(object sender, EventArgs e)
        {
            LoadGiaPhong();
            LoadLoaiPhong();
        }

        private void LoadGiaPhong()
        {
            dtGoc = busGiaPhong.LayDanhSachGiaPhong();
            dgvGiaPhong.DataSource = dtGoc;
        }

        private void LoadLoaiPhong()
        {
            cboLoaiPhong.DataSource = busGiaPhong.LayLoaiPhong();
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";
            dgvGiaPhong.Columns["MaGia"].HeaderText = "Mã giá";
            dgvGiaPhong.Columns["MaLoai"].HeaderText = "Mã loại phòng";
            dgvGiaPhong.Columns["TenLoai"].HeaderText = "Loại phòng";
            dgvGiaPhong.Columns["Gia"].HeaderText = "Giá (VNĐ)";
            dgvGiaPhong.Columns["TuNgay"].HeaderText = "Từ ngày";
            dgvGiaPhong.Columns["DenNgay"].HeaderText = "Đến ngày";

        }
        private void dgvGiaPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvGiaPhong.Rows.Count)
            {
                DataGridViewRow row = dgvGiaPhong.Rows[e.RowIndex];
                selectedMaGia = Convert.ToInt32(row.Cells["MaGia"].Value);
                cboLoaiPhong.SelectedValue = row.Cells["MaLoai"].Value;
                txtGia.Text = row.Cells["Gia"].Value.ToString();
                dtpTuNgay.Value = Convert.ToDateTime(row.Cells["TuNgay"].Value);
                dtpDenNgay.Value = Convert.ToDateTime(row.Cells["DenNgay"].Value);
            }
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            GiaPhong gia = new GiaPhong();
            gia.GP_MaLoai = Convert.ToInt32(cboLoaiPhong.SelectedValue);
            gia.GP_Gia = decimal.Parse(txtGia.Text);
            gia.GP_TuNgay = dtpTuNgay.Value;
            gia.GP_DenNgay = dtpDenNgay.Value;

            busGiaPhong.ThemGia(gia);
            LoadGiaPhong();
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaGia == -1)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }

            GiaPhong gia = new GiaPhong();
            gia.GP_MaGia = selectedMaGia;
            gia.GP_MaLoai = Convert.ToInt32(cboLoaiPhong.SelectedValue);
            gia.GP_Gia = decimal.Parse(txtGia.Text);
            gia.GP_TuNgay = dtpTuNgay.Value;
            gia.GP_DenNgay = dtpDenNgay.Value;

            if (busGiaPhong.SuaGia(gia))
            {
                MessageBox.Show("Sửa thành công.");
                LoadGiaPhong();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Sửa thất bại.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedMaGia == -1)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            if (busGiaPhong.XoaGia(selectedMaGia))
            {
                MessageBox.Show("Xóa thành công.");
                LoadGiaPhong();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Xóa thất bại.");
            }
        }

        private void ClearForm()
        {
            selectedMaGia = -1;
            cboLoaiPhong.SelectedIndex = 0;
            txtGia.Clear();
            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
