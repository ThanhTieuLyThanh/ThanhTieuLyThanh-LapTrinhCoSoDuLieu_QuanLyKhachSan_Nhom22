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
    public class BUS_GiaPhong
    {
        DAL_GiaPhong dalGiaPhong = new DAL_GiaPhong();

        public DataTable LayDanhSachGiaPhong()
        {
            return dalGiaPhong.GetGiaPhong();
        }
        public DataTable LayLoaiPhong()
        {
            return dalGiaPhong.LoadLoaiPhong();
        }

        public DataTable ThemGia(GiaPhong gp)
        {
            return dalGiaPhong.ThemGiaPhong(gp);
        }

        public bool SuaGia(GiaPhong gp)
        {
            return dalGiaPhong.SuaGiaPhong(gp);
        }

        public bool XoaGia(int maGia)
        {
            return dalGiaPhong.XoaGiaPhong(maGia);
        }
    }
}
