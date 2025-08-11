using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class GiaPhong
    {
        private int gp_MaGia;
        private int gp_MaLoai;
        private decimal gp_Gia;
        private DateTime gp_TuNgay;
        private DateTime gp_DenNgay;

        public int GP_MaGia { get => gp_MaGia; set => gp_MaGia = value; }
        public int GP_MaLoai { get => gp_MaLoai; set => gp_MaLoai = value; }
        public decimal GP_Gia { get => gp_Gia; set => gp_Gia = value; }
        public DateTime GP_TuNgay { get => gp_TuNgay; set => gp_TuNgay = value; }
        public DateTime GP_DenNgay { get => gp_DenNgay; set => gp_DenNgay = value; }

        public GiaPhong() { }

        public GiaPhong(int maLoai, decimal gia, DateTime tuNgay, DateTime denNgay)
        {
            this.gp_MaLoai = maLoai;
            this.gp_Gia = gia;
            this.gp_TuNgay = tuNgay;
            this.gp_DenNgay = denNgay;
        }
    }
}
