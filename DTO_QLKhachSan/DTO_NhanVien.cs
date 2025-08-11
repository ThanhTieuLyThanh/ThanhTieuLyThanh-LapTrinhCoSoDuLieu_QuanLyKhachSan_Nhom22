using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class NhanVien
    {
        private int nV_ID;
        private string nV_HoTen;
        private DateTime nV_NgaySinh;
        private string nV_GioiTinh;
        private string nV_SoDienThoai;
        private string nV_CMND;
        private string nV_DiaChi;

        public int NV_ID { get => nV_ID; set => nV_ID = value; }
        public string NV_HoTen { get => nV_HoTen; set => nV_HoTen = value; }
        public DateTime NV_NgaySinh { get => nV_NgaySinh; set => nV_NgaySinh = value; }
        public string NV_GioiTinh { get => nV_GioiTinh; set => nV_GioiTinh = value; }
        public string NV_SoDienThoai { get => nV_SoDienThoai; set => nV_SoDienThoai = value; }
        public string NV_CMND { get => nV_CMND; set => nV_CMND = value; }
        public string NV_DiaChi { get => nV_DiaChi; set => nV_DiaChi = value; }

        public NhanVien(string hoTen, DateTime ngaySinh, string gioiTinh, string sdt, string cmnd, string diaChi)
        {
            this.nV_HoTen = hoTen;
            this.nV_NgaySinh = ngaySinh;
            this.nV_GioiTinh = gioiTinh;
            this.nV_SoDienThoai = sdt;
            this.nV_CMND = cmnd;
            this.nV_DiaChi = diaChi;
        }

        public NhanVien()
        {
            this.nV_HoTen = "";
            this.nV_NgaySinh = DateTime.MinValue;
            this.nV_GioiTinh = "";
            this.nV_SoDienThoai = "";
            this.nV_CMND = "";
            this.nV_DiaChi = "";
        }
    }
}
