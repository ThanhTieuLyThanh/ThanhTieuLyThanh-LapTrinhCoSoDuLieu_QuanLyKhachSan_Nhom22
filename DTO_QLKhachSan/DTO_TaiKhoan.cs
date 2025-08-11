using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachSan
{
    public class TaiKhoan
    {
        private string tenDangNhap;
        private string matKhau;
        private int maNV;
        private string vaiTro;

        public string TenDangNhap { get => tenDangNhap; set => tenDangNhap = value; }
        public string MatKhau { get => matKhau; set => matKhau = value; }
        public int MaNV { get => maNV; set => maNV = value; }
        public string VaiTro { get => vaiTro; set => vaiTro = value; }

        public TaiKhoan() { }

        public TaiKhoan(string tenDangNhap, string matKhau, int maNV, string vaiTro)
        {
            this.tenDangNhap = tenDangNhap;
            this.matKhau = matKhau;
            this.maNV = maNV;
            this.vaiTro = vaiTro;
        }
    }
}
