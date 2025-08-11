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
    public partial class GUI_DatPhong : Form
    {
        BUS_DatPhong busDP = new BUS_DatPhong();
        BUS_KhachHang busKH = new BUS_KhachHang(); // đã có sẵn hoặc bạn thêm như BUS_NhanVien
        BUS_Phong busPhong = new BUS_Phong();
        BUS_LoaiPhong busLoaiPhong = new BUS_LoaiPhong();
        private TaiKhoan taiKhoanDangNhap;
        public GUI_DatPhong(TaiKhoan tk)
        {
            InitializeComponent();
            this.taiKhoanDangNhap = tk;
        }

        private void GUI_DatPhong_Load(object sender, EventArgs e)
        {
            dtpNgayDat.Value = DateTime.Now;
            dtpNgayDen.MinDate = DateTime.Today;
            dtpNgayDi.MinDate = DateTime.Today.AddDays(1);

            LoadKhachHang();
            LoadLoaiPhong();
        }

        private void LoadKhachHang()
        {
            DataTable dt = busKH.LayKhachHang();
            cboKhachHang.DataSource = dt;
            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "MaKH";
        }
        private void LoadLoaiPhong()
        {
            DataTable dt = busLoaiPhong.GetLoaiPhong(); 
            cboLoaiPhong.DataSource = dt;
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";
        }

        private void btnKiemTraPhong_Click(object sender, EventArgs e)
        {
            DateTime den = dtpNgayDen.Value;
            DateTime di = dtpNgayDi.Value;

            if (den >= di)
            {
                MessageBox.Show("Ngày đi phải sau ngày đến.");
                return;
            }

            if (cboLoaiPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.");
                return;
            }

            int maLoaiPhong = Convert.ToInt32(cboLoaiPhong.SelectedValue);

            DataTable dt = busDP.LayPhongTrongTheoLoai(den, di, maLoaiPhong);
            DataView dv = dt.DefaultView;
            dv.Sort = "TenPhong ASC";

            cboPhong.DataSource = dv;
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            DateTime den = dtpNgayDen.Value;
            DateTime di = dtpNgayDi.Value;

            if (den >= di)
            {
                MessageBox.Show("Ngày đi phải sau ngày đến.");
                return;
            }

            if (cboKhachHang.SelectedIndex == -1 || cboPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ khách hàng và phòng.");
                return;
            }

            DatPhong dp = new DatPhong();
            dp.DP_NgayDat = dtpNgayDat.Value;
            dp.DP_NgayDen = den;
            dp.DP_NgayDi = di;
            dp.DP_MaNV = taiKhoanDangNhap.MaNV;
            dp.DP_TrangThai = "Đặt trước";
            dp.DP_MaKH = Convert.ToInt32(cboKhachHang.SelectedValue);

            ChiTietDatPhong ct = new ChiTietDatPhong();
            ct.CTDP_MaPhong = Convert.ToInt32(cboPhong.SelectedValue);

            int maDatPhong = busDP.TaoDatPhong(dp, ct);

            if (maDatPhong > 0)
            {
                busPhong.CapNhatTinhTrang(ct.CTDP_MaPhong, "Đặt trước");
                MessageBox.Show("Đặt phòng thành công. Mã đặt phòng: " + maDatPhong, "Thành công");
                this.Close();
            }
            else
            {
                MessageBox.Show("Đặt phòng thất bại.", "Lỗi");
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btThemKhachHang_Click(object sender, EventArgs e)
        {
            GUI_QuanLyKhachHang formKH = new GUI_QuanLyKhachHang();
            formKH.ShowDialog(); 

            LoadKhachHang();
        }
    }
}
