using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class LoaiPhong
    {
        private int lp_MaLoai;
        private string lp_TenLoai;
        private int lp_SoNguoiToiDa;

        public int LP_MaLoai { get => lp_MaLoai; set => lp_MaLoai = value; }
        public string LP_TenLoai { get => lp_TenLoai; set => lp_TenLoai = value; }
        public int LP_SoNguoiToiDa { get => lp_SoNguoiToiDa; set => lp_SoNguoiToiDa = value; }

        public LoaiPhong()
        {
            this.lp_TenLoai = "";
            this.lp_SoNguoiToiDa = 0;
        }

        public LoaiPhong(string tenLoai, int soNguoi)
        {
            this.lp_TenLoai = tenLoai;
            this.lp_SoNguoiToiDa = soNguoi;
        }
    }
}
