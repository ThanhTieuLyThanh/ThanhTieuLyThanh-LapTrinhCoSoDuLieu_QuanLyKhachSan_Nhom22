using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class KhachHang
    {
        private int kh_MaKH;
        private string kh_HoTen;
        private string kh_CMND;
        private string kh_SDT;
        private string kh_DiaChi;
        private string kh_QuocTich;

        public int KH_MaKH { get => kh_MaKH; set => kh_MaKH = value; }
        public string KH_HoTen { get => kh_HoTen; set => kh_HoTen = value; }
        public string KH_CMND { get => kh_CMND; set => kh_CMND = value; }
        public string KH_SDT { get => kh_SDT; set => kh_SDT = value; }
        public string KH_DiaChi { get => kh_DiaChi; set => kh_DiaChi = value; }
        public string KH_QuocTich { get => kh_QuocTich; set => kh_QuocTich = value; }

        public KhachHang() { }

        public KhachHang(string hoTen, string cmnd, string sdt, string diaChi, string quocTich)
        {
            this.kh_HoTen = hoTen;
            this.kh_CMND = cmnd;
            this.kh_SDT = sdt;
            this.kh_DiaChi = diaChi;
            this.kh_QuocTich = quocTich;
        }
    }
    public class KhachHangPhuThuoc
    {
        private int khpt_MaKHPhuThuoc;
        private string khpt_HoTen;
        private string khpt_CMND;

        public int KHPT_MaKHPhuThuoc { get => khpt_MaKHPhuThuoc; set => khpt_MaKHPhuThuoc = value; }
        public string KHPT_HoTen { get => khpt_HoTen; set => khpt_HoTen = value; }
        public string KHPT_CMND { get => khpt_CMND; set => khpt_CMND = value; }

        public KhachHangPhuThuoc() { }

        public KhachHangPhuThuoc(string hoTen, string cmnd)
        {
            this.khpt_HoTen = hoTen;
            this.khpt_CMND = cmnd;
        }
    }
}
