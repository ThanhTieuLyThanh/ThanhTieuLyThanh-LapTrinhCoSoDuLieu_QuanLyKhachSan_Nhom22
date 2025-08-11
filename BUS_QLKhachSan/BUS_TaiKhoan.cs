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
    public class BUS_TaiKhoan
    {
        DAL_TaiKhoan dalTK = new DAL_TaiKhoan();

        public TaiKhoan DangNhap(string ten, string mk)
        {
            return dalTK.DangNhap(ten, mk);
        }

        public bool TaoTaiKhoan(TaiKhoan tk)
        {
            return dalTK.TaoTaiKhoan(tk);
        }

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            return dalTK.LayNhanVienChuaCoTaiKhoan();
        }
        public DataTable LayDanhSachTaiKhoan()
        {
            return dalTK.LayTatCaTaiKhoan();
        }

        public bool XoaTaiKhoan(string tenDangNhap)
        {
            return dalTK.XoaTaiKhoan(tenDangNhap);
        }
        public bool SuaTaiKhoan(TaiKhoan tk)
        {
            return dalTK.SuaTaiKhoan(tk);
        }
        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            return dalTK.DoiMatKhau(tenDangNhap, matKhauCu, matKhauMoi);
        }

    }
}
