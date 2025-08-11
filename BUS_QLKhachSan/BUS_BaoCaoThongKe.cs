using DAL_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLKhachSan
{
    public class BUS_BaoCaoThongKe
    {
        DAL_BaoCaoThongKe dal = new DAL_BaoCaoThongKe();

        public DataTable LaySoDonTheoNgay(DateTime ngay) => dal.ThongKeDonTheoNgay(ngay);
        public DataTable LayTrangThaiDon() => dal.ThongKeTrangThai();
        public DataTable LayDoanhThuTheoNgay(DateTime ngay) => dal.ThongKeDoanhThuTheoNgay(ngay);
        public DataTable LayDoanhThuTheoThang(int thang, int nam) => dal.ThongKeDoanhThuTheoThang(thang, nam);
        public DataTable LayTongKhachHang() => dal.GetTongKhachHang();
        public DataTable LayTop5KhachHang() => dal.TopKhachHangNhieuDon();
        public DataTable LayThongKeNhanVien() => dal.ThongKeNhanVienDatPhong();

        public DataTable LayThongKeDonDatPhong(string tieuChi, DateTime ngay)
        {
            return dal.ThongKeDonDatPhong(tieuChi, ngay);
        }
        public DataTable LayDoanhThuTheoNam(int nam) => dal.ThongKeDoanhThuTheoNam(nam);

        public DataTable LayChiTietThanhToanTheo(DateTime ngay, string loai)
        {
            return dal.ChiTietThanhToanTheo(ngay, loai);
        }

    }
}
