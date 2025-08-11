using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class DatPhong
    {
        private int dp_MaDatPhong;
        private DateTime dp_NgayDat;
        private DateTime dp_NgayDen;
        private DateTime dp_NgayDi;
        private int dp_MaNV;
        private int dp_MaKH;
        private string dp_TrangThai;

        public int DP_MaDatPhong { get => dp_MaDatPhong; set => dp_MaDatPhong = value; }
        public DateTime DP_NgayDat { get => dp_NgayDat; set => dp_NgayDat = value; }
        public DateTime DP_NgayDen { get => dp_NgayDen; set => dp_NgayDen = value; }
        public DateTime DP_NgayDi { get => dp_NgayDi; set => dp_NgayDi = value; }
        public int DP_MaNV { get => dp_MaNV; set => dp_MaNV = value; }
        public int DP_MaKH { get => dp_MaKH; set => dp_MaKH = value; }
        public string DP_TrangThai { get => dp_TrangThai; set => dp_TrangThai = value; }

        public DatPhong()
        {
            dp_TrangThai = "";
        }

        public DatPhong(DateTime ngayDat, DateTime ngayDen, DateTime ngayDi, int maNV, int maKH, string trangThai)
        {
            dp_NgayDat = ngayDat;
            dp_NgayDen = ngayDen;
            dp_NgayDi = ngayDi;
            dp_MaNV = maNV;
            dp_MaKH = maKH;
            dp_TrangThai = trangThai;
        }
    }
}
