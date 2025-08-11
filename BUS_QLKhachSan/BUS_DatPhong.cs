using DAL_QLKhachSan;
using DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLKhachSan
{
    public class BUS_DatPhong
    {
        DAL_DatPhong dalDP = new DAL_DatPhong();

        public int TaoDatPhong(DatPhong dp, ChiTietDatPhong ct)
        {
            int maDatPhong = dalDP.InsertDatPhong(dp);
            if (maDatPhong > 0)
            {
                ct.CTDP_MaDatPhong = maDatPhong;
                bool result = dalDP.InsertChiTietDatPhong(ct);
                return result ? maDatPhong : 0;
            }
            return 0;
        }

        public DataTable LayPhongTrong(DateTime ngayDen, DateTime ngayDi)
        {
            return dalDP.GetPhongTrong(ngayDen, ngayDi);
        }
        public DataTable LoadDanhSachDatPhong(string query)
        {
            return dalDP.GetDanhSachDatPhong(query);
        }

        public bool HuyDatPhong(int maDP)
        {
            return dalDP.HuyDatPhong(maDP);
        }
        public bool NhanPhong(int maDP)
        {
            return dalDP.NhanPhong(maDP);
        }
        public bool TraPhong(int maDP)
        {
            return dalDP.TraPhong(maDP);
        }
        public DataTable LayPhongTrongTheoLoai(DateTime den, DateTime di, int maLoai)
        {
            return dalDP.GetPhongTrongTheoLoai(den, di, maLoai);
        }
        public DataTable LayChiTietHoaDon(int maDP)
        {
            return dalDP.LayChiTietHoaDon(maDP);
        }
    }
}
