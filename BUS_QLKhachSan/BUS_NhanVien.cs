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
    public class BUS_NhanVien
    {
        DAL_NhanVien dAL_NhanVien = new DAL_NhanVien();

        public DataTable GetNhanVien()
        {
            return dAL_NhanVien.getNhanVien();
        }

        public DataTable ThemNhanVien(NhanVien nv)
        {
            return dAL_NhanVien.ThemNhanVien(nv);
        }

        public bool SuaNhanVien(NhanVien nv)
        {
            return dAL_NhanVien.SuaNhanVien(nv);
        }
        public bool XoaNhanVien(int maNV)
        {
            return dAL_NhanVien.XoaNhanVien(maNV);
        }

    }
}
