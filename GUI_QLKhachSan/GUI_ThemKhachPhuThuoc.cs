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
    public partial class GUI_ThemKhachPhuThuoc : Form
    {
        private int maDatPhong;
        private BUS_KhachHangPhuThuoc busKhachPhuThuoc = new BUS_KhachHangPhuThuoc();
        private List<GroupBox> groupBoxes = new List<GroupBox>();
        public GUI_ThemKhachPhuThuoc(int maDatPhong)
        {
            InitializeComponent();
            this.maDatPhong = maDatPhong;
        }

    

        private void GUI_ThemKhachPhuThuoc_Load(object sender, EventArgs e)
        {
            LoadSoLuongComboBox();

            TaoGroupBoxesNhapLieu(5);
            HienThiGroupBoxes(0);
        }
        private void LoadSoLuongComboBox()
        {
            cboSoLuong.Items.Clear();
            for (int i = 0; i <= 5; i++)
                cboSoLuong.Items.Add(i);
            cboSoLuong.SelectedIndex = 0;
        }

        private void TaoGroupBoxesNhapLieu(int max)
        {
            panelNhapLieu.Controls.Clear();
            groupBoxes.Clear();

            for (int i = 0; i < max; i++)
            {
                GroupBox gb = new GroupBox();
                gb.Text = $"Khách phụ thuộc {i + 1}";
                gb.Width = panelNhapLieu.Width - 25;
                gb.Height = 90;  // tăng chiều cao để chứa 2 dòng nhập
                gb.Top = i * (gb.Height + 5);
                gb.Left = 5;

                Label lblHoTen = new Label() { Text = "Họ tên:", Left = 10, Top = 20, Width = 50 };
                TextBox txtHoTen = new TextBox() { Name = $"txtHoTen_{i}", Left = 70, Top = 17, Width = 250 };

                Label lblCMND = new Label() { Text = "CMND:", Left = 10, Top = 50, Width = 50 };
                TextBox txtCMND = new TextBox() { Name = $"txtCMND_{i}", Left = 70, Top = 47, Width = 250 };

                gb.Controls.Add(lblHoTen);
                gb.Controls.Add(txtHoTen);
                gb.Controls.Add(lblCMND);
                gb.Controls.Add(txtCMND);

                panelNhapLieu.Controls.Add(gb);
                groupBoxes.Add(gb);

                gb.Visible = false;
            }
        }


        private void HienThiGroupBoxes(int soLuong)
        {
            for (int i = 0; i < groupBoxes.Count; i++)
            {
                groupBoxes[i].Visible = i < soLuong;
            }
        }

        private void cboSoLuong_SelectedIndexChanged(object sender, EventArgs e)
        {
            int soLuong = cboSoLuong.SelectedIndex;
            HienThiGroupBoxes(soLuong);
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            int soLuong = cboSoLuong.SelectedIndex;
            if (soLuong == 0)
            {
                // Không có khách phụ thuộc, đóng luôn
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            List<KhachHangPhuThuoc> dsKhachPhuThuocMoi = new List<KhachHangPhuThuoc>();
            HashSet<string> cmndSet = new HashSet<string>();

            for (int i = 0; i < soLuong; i++)
            {
                TextBox txtHoTen = groupBoxes[i].Controls[$"txtHoTen_{i}"] as TextBox;
                TextBox txtCMND = groupBoxes[i].Controls[$"txtCMND_{i}"] as TextBox;

                string hoTen = txtHoTen?.Text.Trim();
                string cmnd = txtCMND?.Text.Trim();

                if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(cmnd))
                {
                    MessageBox.Show($"Vui lòng nhập đầy đủ Họ tên và CMND cho khách phụ thuộc {i + 1}.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmndSet.Contains(cmnd))
                {
                    MessageBox.Show($"CMND '{cmnd}' bị trùng trong danh sách khách phụ thuộc.", "Lỗi trùng CMND", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cmndSet.Add(cmnd);

                KhachHangPhuThuoc khpt = new KhachHangPhuThuoc()
                {
                    KHPT_MaKHPhuThuoc = 0,
                    KHPT_HoTen = hoTen,
                    KHPT_CMND = cmnd
                };

                dsKhachPhuThuocMoi.Add(khpt);
            }

            foreach (var khpt in dsKhachPhuThuocMoi)
            {
                int maKHPhuThuoc = busKhachPhuThuoc.LayMaKHPhuThuocBangCMND(khpt.KHPT_CMND);
                if (maKHPhuThuoc == 0)
                {
                    maKHPhuThuoc = busKhachPhuThuoc.ThemKhachHangPhuThuoc(khpt);
                }

                if (maKHPhuThuoc > 0)
                {
                    busKhachPhuThuoc.ThemKhachHangPhuThuoc_DatPhong(maDatPhong, maKHPhuThuoc);
                }
            }

            MessageBox.Show("Lưu khách phụ thuộc thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
