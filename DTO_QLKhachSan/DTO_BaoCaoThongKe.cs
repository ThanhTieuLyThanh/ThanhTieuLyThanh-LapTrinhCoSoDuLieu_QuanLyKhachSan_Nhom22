using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class BaoCaoThongKe
    {
        private string ten;
        private int soLuong;
        private decimal tongTien;

        public string Ten { get => ten; set => ten = value; }
        public int SoLuong { get => soLuong; set => soLuong = value; }
        public decimal TongTien { get => tongTien; set => tongTien = value; }

        public BaoCaoThongKe() { }

        public BaoCaoThongKe(string ten, int soLuong, decimal tongTien)
        {
            this.ten = ten;
            this.soLuong = soLuong;
            this.tongTien = tongTien;
        }
    }
}
