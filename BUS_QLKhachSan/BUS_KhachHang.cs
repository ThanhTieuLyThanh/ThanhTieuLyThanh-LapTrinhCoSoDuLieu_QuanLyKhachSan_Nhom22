using DAL_QLKhachSan;
using DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLKhachSan
{
    public class BUS_KhachHang
    {
        DAL_KhachHang dalKH = new DAL_KhachHang();

        public DataTable LayKhachHang()
        {
            return dalKH.GetKhachHang();
        }

        public int ThemKhachHang(KhachHang kh)
        {
            return dalKH.ThemKhachHang(kh);
        }

        public bool SuaKhachHang(KhachHang kh)
        {
            return dalKH.SuaKhachHang(kh);
        }

        public bool XoaKhachHang(int maKH)
        {
            return dalKH.XoaKhachHang(maKH);
        }
    }

    public class BUS_KhachHangPhuThuoc
    {
        DAL_KhachHangPhuThuoc dalKHPT = new DAL_KhachHangPhuThuoc();

        public DataTable LayKhachHangPhuThuoc()
        {
            return dalKHPT.GetKhachHangPhuThuoc();
        }

        public DataTable LayKhachHangPhuThuocTheoMaDatPhong(int maDatPhong)
        {
            return dalKHPT.GetKhachHangPhuThuocByMaDatPhong(maDatPhong);
        }

        public int ThemKhachHangPhuThuoc(KhachHangPhuThuoc khpt)
        {
            return dalKHPT.ThemKhachHangPhuThuoc(khpt);
        }

        public bool XoaKhachHangPhuThuoc(int maKHPhuThuoc)
        {
            return dalKHPT.XoaKhachHangPhuThuoc(maKHPhuThuoc);
        }

        public bool ThemKhachHangPhuThuoc_DatPhong(int maDatPhong, int maKHPhuThuoc)
        {
            return dalKHPT.ThemKhachHangPhuThuoc_DatPhong(maDatPhong, maKHPhuThuoc);
        }

        public bool XoaKhachHangPhuThuoc_DatPhong(int maDatPhong, int maKHPhuThuoc)
        {
            return dalKHPT.XoaKhachHangPhuThuoc_DatPhong(maDatPhong, maKHPhuThuoc);
        }
        public int LayMaKHPhuThuocBangCMND(string cmnd)
        {
            return dalKHPT.LayMaKHPhuThuocBangCMND(cmnd);
        }
        
    }
    public class BUS_KhachLuuTru
    {
        DAL_KhachHangLuuTru dalKHLT = new DAL_KhachHangLuuTru();
        public DataTable GetDanhSachKhachDangLuuTru()
        {
            return dalKHLT.GetDanhSachKhachDangLuuTru();
        }
    }
}
