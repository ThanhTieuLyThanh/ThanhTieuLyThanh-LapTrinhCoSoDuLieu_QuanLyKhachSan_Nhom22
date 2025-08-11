using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class ChiTietDatPhong
    {
        private int ctdp_MaDatPhong;
        private int ctdp_MaPhong;

        public int CTDP_MaDatPhong { get => ctdp_MaDatPhong; set => ctdp_MaDatPhong = value; }
        public int CTDP_MaPhong { get => ctdp_MaPhong; set => ctdp_MaPhong = value; }

        public ChiTietDatPhong() { }

        public ChiTietDatPhong(int maDatPhong, int maPhong)
        {
            ctdp_MaDatPhong = maDatPhong;
            ctdp_MaPhong = maPhong;
        }
    }
}
