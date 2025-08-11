using DAL_QLKhachSan;
using DTO_QLKhachSan.DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLKhachSan
{
    public class BUS_ThanhToan
    {
        //DAL_ThanhToan dal = new DAL_ThanhToan();

        //public DataTable LayDanhSachThanhToan()
        //{
        //    return dal.GetDanhSachThanhToan();
        //}

        //public bool ThemThanhToan(ThanhToan tt)
        //{
        //    return dal.ThemThanhToan(tt);
        //}
        //public decimal TinhTienPhong(int maDatPhong)
        //{
        //    return dal.TinhTienPhong(maDatPhong);
        //}
        DAL_ThanhToan dal = new DAL_ThanhToan();

       
        public DataTable LayDanhSachThanhToan()
        {
            return dal.GetDanhSachThanhToan();
        }
        public decimal TinhTienPhong(int maDatPhong)
        {
            return dal.TinhTienPhong(maDatPhong);
        }

        public decimal TinhTienDichVu(int maDatPhong)
        {
            return dal.LayTienDichVu(maDatPhong);
        }

        public decimal TinhTienPhat(int maDatPhong)
        {
            return dal.LayTienPhatTrePhong(maDatPhong);
        }

        public decimal TinhTongTienHoaDon(int maDatPhong)
        {
            decimal tienPhong = TinhTienPhong(maDatPhong);
            decimal tienDV = TinhTienDichVu(maDatPhong);
            decimal tienPhat = TinhTienPhat(maDatPhong);
            return tienPhong + tienDV + tienPhat;
        }

        public bool ThemThanhToan(ThanhToan tt)
        {
            if (tt.TT_TienDichVu == 0)
                tt.TT_TienDichVu = TinhTienDichVu(tt.TT_MaDatPhong);
            if (tt.TT_TienPhat == 0)
                tt.TT_TienPhat = TinhTienPhat(tt.TT_MaDatPhong);

            return dal.ThemThanhToan(tt);
        }
        public void LuuChiTietDichVu(int maDatPhong, List<(int MaDV, int SoLuong)> danhSach)
        {
            dal.ThemChiTietDichVu(maDatPhong, danhSach);
        }
        public DataTable LayDanhSachDichVu()
        {
            return dal.LayDanhSachDichVu();
        }
        //public decimal LayTienPhat(int maDatPhong)
        //{
        //    return dal.LayTienPhat(maDatPhong);
        //}
        public DataTable LayNgayDiVaGia(int maDatPhong)
        {
            return dal.LayNgayDiVaGia(maDatPhong);
        }
    }
}
