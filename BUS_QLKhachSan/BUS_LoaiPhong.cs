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
    public class BUS_LoaiPhong
    {
        DAL_LoaiPhong dalLoai = new DAL_LoaiPhong();

        public DataTable GetLoaiPhong()
        {
            return dalLoai.GetLoaiPhong();
        }

        public DataTable ThemLoaiPhong(LoaiPhong lp)
        {
            return dalLoai.ThemLoaiPhong(lp);
        }

        public bool SuaLoaiPhong(LoaiPhong lp)
        {
            return dalLoai.SuaLoaiPhong(lp);
        }

        public bool XoaLoaiPhong(int maLoai)
        {
            return dalLoai.XoaLoaiPhong(maLoai);
        }
    }
}
