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
    public class BUS_Phong
    {
        DAL_Phong dAL_Phong = new DAL_Phong();

        public DataTable GetPhong()
        {
            return dAL_Phong.GetPhong();
        }

        public DataTable ThemPhong(Phong p)
        {
            return dAL_Phong.ThemPhong(p);
        }

        public bool SuaPhong(Phong p)
        {
            return dAL_Phong.SuaPhong(p);
        }

        public bool XoaPhong(int maPhong)
        {
            return dAL_Phong.XoaPhong(maPhong);
        }
        public bool CapNhatTinhTrang(int maPhong, string tinhTrang)
        {
            return dAL_Phong.CapNhatTinhTrang(maPhong, tinhTrang);
        }
    }
}
