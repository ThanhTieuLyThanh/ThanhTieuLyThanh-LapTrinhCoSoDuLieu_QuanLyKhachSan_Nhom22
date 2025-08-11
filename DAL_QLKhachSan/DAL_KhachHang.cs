using DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLKhachSan
{
    public class DAL_KhachHang
    {
        DBConnect db = new DBConnect();

        public DataTable GetKhachHang()
        {
            string query = "SELECT * FROM KhachHang";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public int ThemKhachHang(KhachHang kh)
        {
            int maKH = 0;
            SqlConnection conn = db.conn;

            try
            {
                string query = "INSERT INTO KhachHang (HoTen, CMND, SoDienThoai, DiaChi, QuocTich) " +
                               "OUTPUT INSERTED.MaKH VALUES (@hoTen, @cmnd, @sdt, @diaChi, @quocTich)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@hoTen", kh.KH_HoTen);
                cmd.Parameters.AddWithValue("@cmnd", kh.KH_CMND);
                cmd.Parameters.AddWithValue("@sdt", kh.KH_SDT);
                cmd.Parameters.AddWithValue("@diaChi", kh.KH_DiaChi);
                cmd.Parameters.AddWithValue("@quocTich", kh.KH_QuocTich);

                conn.Open();
                maKH = (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ThêmKhachHang: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return maKH;
        }

        public bool SuaKhachHang(KhachHang kh)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = "UPDATE KhachHang SET HoTen=@hoTen, CMND=@cmnd, SoDienThoai=@sdt, DiaChi=@diaChi, QuocTich=@quocTich WHERE MaKH=@maKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@hoTen", kh.KH_HoTen);
                cmd.Parameters.AddWithValue("@cmnd", kh.KH_CMND);
                cmd.Parameters.AddWithValue("@sdt", kh.KH_SDT);
                cmd.Parameters.AddWithValue("@diaChi", kh.KH_DiaChi);
                cmd.Parameters.AddWithValue("@quocTich", kh.KH_QuocTich);
                cmd.Parameters.AddWithValue("@maKH", kh.KH_MaKH);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi SuaKhachHang: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public bool XoaKhachHang(int maKH)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = "DELETE FROM KhachHang WHERE MaKH = @maKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maKH", maKH);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi XoaKhachHang: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
    public class DAL_KhachHangPhuThuoc
    {
        DBConnect db = new DBConnect();

        public DataTable GetKhachHangPhuThuoc()
        {
            string query = "SELECT * FROM KhachHangPhuThuoc";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetKhachHangPhuThuocByMaDatPhong(int maDatPhong)
        {
            string query = @"
                SELECT khpt.*
                FROM KhachHangPhuThuoc khpt
                INNER JOIN KhachHangPhuThuoc_DatPhong link ON khpt.MaKHPhuThuoc = link.MaKHPhuThuoc
                WHERE link.MaDatPhong = @maDatPhong";

            SqlCommand cmd = new SqlCommand(query, db.conn);
            cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public int ThemKhachHangPhuThuoc(KhachHangPhuThuoc khpt)
        {
            int maKHPhuThuoc = 0;
            SqlConnection conn = db.conn;

            try
            {
                string query = "INSERT INTO KhachHangPhuThuoc (HoTen, CMND) OUTPUT INSERTED.MaKHPhuThuoc VALUES (@hoTen, @cmnd)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@hoTen", khpt.KHPT_HoTen);
                cmd.Parameters.AddWithValue("@cmnd", khpt.KHPT_CMND);

                conn.Open();
                maKHPhuThuoc = (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ThemKhachHangPhuThuoc: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return maKHPhuThuoc;
        }

        public bool XoaKhachHangPhuThuoc(int maKHPhuThuoc)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = "DELETE FROM KhachHangPhuThuoc WHERE MaKHPhuThuoc = @maKHPhuThuoc";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maKHPhuThuoc", maKHPhuThuoc);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi XoaKhachHangPhuThuoc: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public bool ThemKhachHangPhuThuoc_DatPhong(int maDatPhong, int maKHPhuThuoc)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = "INSERT INTO KhachHangPhuThuoc_DatPhong (MaDatPhong, MaKHPhuThuoc) VALUES (@maDatPhong, @maKHPhuThuoc)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);
                cmd.Parameters.AddWithValue("@maKHPhuThuoc", maKHPhuThuoc);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ThemKhachHangPhuThuoc_DatPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public bool XoaKhachHangPhuThuoc_DatPhong(int maDatPhong, int maKHPhuThuoc)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = "DELETE FROM KhachHangPhuThuoc_DatPhong WHERE MaDatPhong = @maDatPhong AND MaKHPhuThuoc = @maKHPhuThuoc";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);
                cmd.Parameters.AddWithValue("@maKHPhuThuoc", maKHPhuThuoc);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi XoaKhachHangPhuThuoc_DatPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        // Thêm 1 hàm lấy MaKHPhuThuoc theo CMND, nếu chưa có trả về 0
        public int LayMaKHPhuThuocBangCMND(string cmnd)
        {
            int maKHPhuThuoc = 0;
            SqlConnection conn = db.conn;

            try
            {
                string query = "SELECT MaKHPhuThuoc FROM KhachHangPhuThuoc WHERE CMND = @cmnd";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cmnd", cmnd);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    maKHPhuThuoc = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayMaKHPhuThuocBangCMND: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return maKHPhuThuoc;
        }     

    }
    public class DAL_KhachHangLuuTru
    {
        DBConnect db = new DBConnect();
        public DataTable GetDanhSachKhachDangLuuTru()
        {
            string query = @"
        SELECT 
            dp.MaDatPhong,
            p.TenPhong,
            kh.HoTen AS TenKhach,
            kh.CMND
        FROM DatPhong dp
        INNER JOIN ChiTietDatPhong ctdp ON dp.MaDatPhong = ctdp.MaDatPhong
        INNER JOIN Phong p ON ctdp.MaPhong = p.MaPhong
        INNER JOIN KhachHang kh ON dp.MaKH = kh.MaKH
        WHERE dp.TrangThai = N'Đã nhận phòng'

        UNION ALL

        SELECT 
            dp.MaDatPhong,
            p.TenPhong,
            khpt.HoTen AS TenKhach,
            khpt.CMND
        FROM DatPhong dp
        INNER JOIN ChiTietDatPhong ctdp ON dp.MaDatPhong = ctdp.MaDatPhong
        INNER JOIN Phong p ON ctdp.MaPhong = p.MaPhong
        INNER JOIN KhachHangPhuThuoc_DatPhong khptdp ON dp.MaDatPhong = khptdp.MaDatPhong
        INNER JOIN KhachHangPhuThuoc khpt ON khptdp.MaKHPhuThuoc = khpt.MaKHPhuThuoc
        WHERE dp.TrangThai = N'Đã nhận phòng'

        ORDER BY MaDatPhong, TenKhach;
    ";

            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
