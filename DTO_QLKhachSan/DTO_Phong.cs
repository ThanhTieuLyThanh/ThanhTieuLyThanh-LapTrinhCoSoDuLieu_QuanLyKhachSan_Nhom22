using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class Phong
    {
        private int p_MaPhong;
        private string p_TenPhong;
        private int p_MaLoai;
        private string p_TinhTrang;
        private string p_MoTa;

        public int P_MaPhong { get => p_MaPhong; set => p_MaPhong = value; }
        public string P_TenPhong { get => p_TenPhong; set => p_TenPhong = value; }
        public int P_MaLoai { get => p_MaLoai; set => p_MaLoai = value; }
        public string P_TinhTrang { get => p_TinhTrang; set => p_TinhTrang = value; }
        public string P_MoTa { get => p_MoTa; set => p_MoTa = value; }

        public Phong(string tenPhong, int maLoai, string tinhTrang, string moTa)
        {
            this.p_TenPhong = tenPhong;
            this.p_MaLoai = maLoai;
            this.p_TinhTrang = tinhTrang;
            this.p_MoTa = moTa;
        }

        public Phong()
        {
            this.p_TenPhong = "";
            this.p_MaLoai = 0;
            this.p_TinhTrang = "";
            this.p_MoTa = "";
        }
    }
}
