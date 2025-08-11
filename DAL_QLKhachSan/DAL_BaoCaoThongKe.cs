using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLKhachSan
{
    public class DAL_BaoCaoThongKe
    {
        DBConnect db = new DBConnect();

        public DataTable ThongKeDonTheoNgay(DateTime ngay)
        {
            string query = $@"
                SELECT COUNT(*) AS SoLuong
                FROM DatPhong
                WHERE CONVERT(date, NgayDat) = '{ngay:yyyy-MM-dd}'";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThongKeTrangThai()
        {
            string query = @"
                SELECT TrangThai, COUNT(*) AS SoLuong
                FROM DatPhong
                GROUP BY TrangThai";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThongKeDoanhThuTheoNgay(DateTime ngay)
        {
            string query = $@"
                SELECT SUM(TongTien) AS TongTien
                FROM ThanhToan
                WHERE CONVERT(date, NgayThanhToan) = '{ngay:yyyy-MM-dd}'";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThongKeDoanhThuTheoThang(int thang, int nam)
        {
            string query = $@"
                SELECT SUM(TongTien) AS TongTien
                FROM ThanhToan
                WHERE MONTH(NgayThanhToan) = {thang} AND YEAR(NgayThanhToan) = {nam}";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetTongKhachHang()
        {
            string query = "SELECT COUNT(*) AS SoLuong FROM KhachHang";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TopKhachHangNhieuDon()
        {
            string query = @"
                SELECT kh.HoTen AS Ten, COUNT(dp.MaDatPhong) AS SoLuong
                FROM DatPhong dp
                JOIN KhachHang kh ON dp.MaKH = kh.MaKH
                GROUP BY kh.HoTen
                ORDER BY SoLuong DESC
                OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThongKeNhanVienDatPhong()
        {
            string query = @"
                SELECT nv.HoTen AS Ten, COUNT(dp.MaDatPhong) AS SoLuong
                FROM DatPhong dp
                JOIN NhanVien nv ON dp.MaNV = nv.MaNV
                GROUP BY nv.HoTen";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable ThongKeDonDatPhong(string tieuChi, DateTime ngayChon)
        {
            string dieuKien = "";
            if (tieuChi == "Ngày")
                dieuKien = $"DAY(NgayDat) = {ngayChon.Day} AND MONTH(NgayDat) = {ngayChon.Month} AND YEAR(NgayDat) = {ngayChon.Year}";
            else if (tieuChi == "Tháng")
                dieuKien = $"MONTH(NgayDat) = {ngayChon.Month} AND YEAR(NgayDat) = {ngayChon.Year}";
            else if (tieuChi == "Năm")
                dieuKien = $"YEAR(NgayDat) = {ngayChon.Year}";

            string query = $@"
        SELECT MaDatPhong, NgayDat, NgayDen, NgayDi, TrangThai
        FROM DatPhong
        WHERE {dieuKien}";

            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable ThongKeDoanhThuTheoNam(int nam)
        {
            string query = $@"
        SELECT SUM(TongTien) AS TongTien
        FROM ThanhToan
        WHERE YEAR(NgayThanhToan) = {nam}";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ChiTietThanhToanTheo(DateTime ngay, string loai)
        {
            string dieuKien = "";

            if (loai == "Ngày")
                dieuKien = $"CONVERT(date, NgayThanhToan) = '{ngay:yyyy-MM-dd}'";
            else if (loai == "Tháng")
                dieuKien = $"MONTH(NgayThanhToan) = {ngay.Month} AND YEAR(NgayThanhToan) = {ngay.Year}";
            else if (loai == "Năm")
                dieuKien = $"YEAR(NgayThanhToan) = {ngay.Year}";

            string query = $@"
        SELECT tt.MaThanhToan, tt.MaDatPhong, tt.NgayThanhToan, tt.TongTien, tt.HinhThuc
        FROM ThanhToan tt
        WHERE {dieuKien}";

            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

    }

}
