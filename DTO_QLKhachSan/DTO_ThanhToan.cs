using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    using System;

    namespace DTO_QLKhachSan
    {
        public class ThanhToan
        {
            private int tT_MaThanhToan;
            private int tT_MaDatPhong;
            private DateTime tT_NgayThanhToan;
            private decimal tT_TongTien;
            private decimal tT_TienPhong;
            private string tT_HinhThuc;

            private decimal tT_TienDichVu; // mới
            private decimal tT_TienPhat;   // mới

            public int TT_MaThanhToan { get => tT_MaThanhToan; set => tT_MaThanhToan = value; }
            public int TT_MaDatPhong { get => tT_MaDatPhong; set => tT_MaDatPhong = value; }
            public DateTime TT_NgayThanhToan { get => tT_NgayThanhToan; set => tT_NgayThanhToan = value; }
            public decimal TT_TongTien { get => tT_TongTien; set => tT_TongTien = value; }
            private decimal TT_TienPhong { get => tT_TienPhong; set => tT_TienPhong = value; }
            public string TT_HinhThuc { get => tT_HinhThuc; set => tT_HinhThuc = value; }

            public decimal TT_TienDichVu { get => tT_TienDichVu; set => tT_TienDichVu = value; } // property mới
            public decimal TT_TienPhat { get => tT_TienPhat; set => tT_TienPhat = value; }       // property mới

            public ThanhToan()
            {
                this.tT_MaDatPhong = 0;
                this.tT_NgayThanhToan = DateTime.Now;
                this.tT_TienPhong = 0;
                this.tT_TongTien = 0;
                this.tT_HinhThuc = "";
                this.tT_TienDichVu = 0;
                this.tT_TienPhat = 0;
            }

            public ThanhToan(int maDatPhong, DateTime ngayThanhToan, decimal tongTien, string hinhThuc)
            {
                this.tT_MaDatPhong = maDatPhong;
                this.tT_NgayThanhToan = ngayThanhToan;
                this.tT_TongTien = tongTien;
                this.tT_HinhThuc = hinhThuc;
                this.tT_TienDichVu = 0;
                this.tT_TienPhat = 0;
            }

            public ThanhToan(int maDatPhong, DateTime ngayThanhToan, decimal tongTien, decimal tienPhong , string hinhThuc, decimal tienDV, decimal tienPhat)
            {
                this.tT_MaDatPhong = maDatPhong;
                this.tT_NgayThanhToan = ngayThanhToan;
                this.tT_TongTien = tongTien;
                this.tT_TienPhong = tienPhong;
                this.tT_HinhThuc = hinhThuc;
                this.tT_TienDichVu = tienDV;
                this.tT_TienPhat = tienPhat;
            }
        }
    }

}
