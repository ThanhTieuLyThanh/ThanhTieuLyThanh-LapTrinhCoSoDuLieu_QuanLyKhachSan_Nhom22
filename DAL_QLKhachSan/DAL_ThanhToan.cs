using DTO_QLKhachSan.DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLKhachSan
{
    public class DAL_ThanhToan
    {
        DBConnect db = new DBConnect();

        public DataTable GetDanhSachThanhToan()
        {
            string query = @"
        SELECT tt.MaThanhToan, tt.MaDatPhong, tt.NgayThanhToan, 
               tt.TienPhong, tt.TienDichVu, tt.TienPhat, tt.TongTien, tt.HinhThuc,
               kh.HoTen AS TenKhach, nv.HoTen AS TenNhanVien
        FROM ThanhToan tt
        JOIN DatPhong dp ON tt.MaDatPhong = dp.MaDatPhong
        JOIN KhachHang kh ON dp.MaKH = kh.MaKH
        JOIN NhanVien nv ON dp.MaNV = nv.MaNV";

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            da.Fill(dt);
            return dt;
        }


        public decimal TinhTienPhong(int maDatPhong)
        {
            decimal tongTien = 0;

            string query = @"
        SELECT dp.NgayDen, dp.NgayDi, lp.MaLoai
        FROM DatPhong dp
        JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
        JOIN Phong p ON ct.MaPhong = p.MaPhong
        JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai
        WHERE dp.MaDatPhong = @maDatPhong";

            SqlConnection conn = db.conn;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    DateTime ngayDen = reader.GetDateTime(0);
                    DateTime ngayDi = reader.GetDateTime(1);
                    int maLoai = reader.GetInt32(2);
                    reader.Close();

                    for (DateTime ngay = ngayDen; ngay < ngayDi; ngay = ngay.AddDays(1))
                    {
                        decimal giaTheoNgay = LayGiaTheoNgay(maLoai, ngay, conn);
                        tongTien += giaTheoNgay;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tính tổng tiền: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tongTien;
        }
        private decimal LayGiaTheoNgay(int maLoai, DateTime ngay, SqlConnection conn)
        {
            decimal gia = 0;

            string query1 = @"
        SELECT TOP 1 Gia
        FROM GiaPhongTheoMua
        WHERE MaLoai = @maLoai AND @ngay BETWEEN TuNgay AND DenNgay
        ORDER BY DATEDIFF(DAY, TuNgay, DenNgay) ASC";

            using (SqlCommand cmd1 = new SqlCommand(query1, conn))
            {
                cmd1.Parameters.AddWithValue("@maLoai", maLoai);
                cmd1.Parameters.AddWithValue("@ngay", ngay);

                object result = cmd1.ExecuteScalar();
                if (result != null)
                {
                    gia = Convert.ToDecimal(result);
                    return gia;
                }
            }

            string query2 = @"
        SELECT TOP 1 Gia
        FROM GiaPhongTheoMua
        WHERE MaLoai = @maLoai AND TuNgay <= '1900-01-01' AND DenNgay >= '9999-12-31'";

            using (SqlCommand cmd2 = new SqlCommand(query2, conn))
            {
                cmd2.Parameters.AddWithValue("@maLoai", maLoai);

                object result = cmd2.ExecuteScalar();
                if (result != null)
                {
                    gia = Convert.ToDecimal(result);
                }
            }

            return gia;
        }

        //public bool ThemThanhToan(ThanhToan tt)
        //{
        //    bool result = false;

        //    SqlConnection conn = db.conn;

        //    try
        //    {
        //        string query = @"INSERT INTO ThanhToan (MaDatPhong, NgayThanhToan, TongTien, HinhThuc)
        //                         VALUES (@maDP, @ngay, @tongTien, @hinhThuc)";
        //        SqlCommand cmd = new SqlCommand(query, conn);
        //        cmd.Parameters.AddWithValue("@maDP", tt.TT_MaDatPhong);
        //        cmd.Parameters.AddWithValue("@ngay", tt.TT_NgayThanhToan);
        //        cmd.Parameters.AddWithValue("@tongTien", tt.TT_TongTien);
        //        cmd.Parameters.AddWithValue("@hinhThuc", tt.TT_HinhThuc);

        //        conn.Open();
        //        int rows = cmd.ExecuteNonQuery();
        //        result = rows > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Lỗi ThemThanhToan: " + ex.Message);
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }

        //    return result;
        //}

        public decimal LayTienDichVu(int maDatPhong)
        {
            decimal tongDV = 0;
            string query = @"
        SELECT SUM(dv.DonGia * ct.SoLuong) AS TongTienDichVu
        FROM ChiTietDichVu ct
        JOIN DichVu dv ON ct.MaDV = dv.MaDV
        WHERE ct.MaDatPhong = @maDatPhong";

            SqlConnection conn = db.conn;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    tongDV = Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayTienDichVu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tongDV;
        }

        public decimal LayTienPhatTrePhong(int maDatPhong)
        {
            decimal tienPhat = 0;
            string query = @"
        SELECT TienPhat
        FROM PhuThuPhong
        WHERE MaDatPhong = @maDatPhong";

            SqlConnection conn = db.conn;
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    tienPhat = Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayTienPhatTrePhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tienPhat;
        }

        public bool ThemThanhToan(ThanhToan tt)
        {
            bool result = false;
            SqlConnection conn = db.conn;

            try
            {
                string query = @"INSERT INTO ThanhToan (MaDatPhong, NgayThanhToan, TongTien, HinhThuc, TienDichVu, TienPhat)
                         VALUES (@maDP, @ngay, @tongTien, @hinhThuc, @tienDV, @tienPhat)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maDP", tt.TT_MaDatPhong);
                cmd.Parameters.AddWithValue("@ngay", tt.TT_NgayThanhToan);
                cmd.Parameters.AddWithValue("@tongTien", tt.TT_TongTien);
                cmd.Parameters.AddWithValue("@hinhThuc", tt.TT_HinhThuc);
                cmd.Parameters.AddWithValue("@tienDV", tt.TT_TienDichVu);
                cmd.Parameters.AddWithValue("@tienPhat", tt.TT_TienPhat);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ThemThanhToan: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
        public void ThemChiTietDichVu(int maDatPhong, List<(int MaDV, int SoLuong)> danhSach)
        {
            SqlConnection conn = db.conn;

            try
            {
                conn.Open();

                foreach (var item in danhSach)
                {
                    if (item.SoLuong <= 0) continue;

                    string query = @"
                INSERT INTO ChiTietDichVu (MaDatPhong, MaDV, SoLuong)
                VALUES (@maDP, @maDV, @soLuong)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@maDP", maDatPhong);
                    cmd.Parameters.AddWithValue("@maDV", item.MaDV);
                    cmd.Parameters.AddWithValue("@soLuong", item.SoLuong);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ThemChiTietDichVu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable LayDanhSachDichVu()
        {
            string query = "SELECT MaDV, TenDV, DonGia FROM DichVu";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        //public decimal LayTienPhat(int maDatPhong)
        //{
        //    decimal tienPhat = 0;
        //    SqlConnection conn = db.conn;

        //    try
        //    {
        //        conn.Open();

        //        // Lấy ngayDi và maLoai theo kiểu đọc DataReader như hàm TinhTienPhong
        //        string query = @"
        //    SELECT dp.NgayDi, lp.MaLoai
        //    FROM DatPhong dp
        //    JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
        //    JOIN Phong p ON ct.MaPhong = p.MaPhong
        //    JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai
        //    WHERE dp.MaDatPhong = @maDatPhong";

        //        SqlCommand cmd = new SqlCommand(query, conn);
        //        cmd.Parameters.AddWithValue("@maDatPhong", maDatPhong);

        //        DateTime ngayDi = DateTime.MinValue;
        //        int maLoai = 0;

        //        using (SqlDataReader reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                ngayDi = reader.GetDateTime(0);
        //                maLoai = reader.GetInt32(1);
        //            }
        //            else
        //            {
        //                // Không tìm thấy dữ liệu => không phạt
        //                return 0;
        //            }
        //        }

        //        // Tính checkout chuẩn 12h trưa
        //        DateTime checkoutChuan = new DateTime(ngayDi.Year, ngayDi.Month, ngayDi.Day, 12, 0, 0);

        //        // Lấy ngày hiện tại
        //        DateTime ngayHienTai = DateTime.Now;

        //        // Lấy giá phòng theo ngày hiện tại
        //        decimal giaPhongNgay = LayGiaTheoNgay(maLoai, ngayHienTai.Date, conn);

        //        // Tính số giờ trễ
        //        int soGioTre = (int)(ngayHienTai - checkoutChuan).TotalHours;

        //        if (soGioTre <= 0)
        //            tienPhat = 0;
        //        else if (soGioTre <= 2)
        //            tienPhat = giaPhongNgay * 0.2m;
        //        else if (soGioTre <= 5)
        //            tienPhat = giaPhongNgay * 0.5m;
        //        else if (soGioTre < 24)
        //            tienPhat = giaPhongNgay;
        //        else
        //        {
        //            int soNgayPhat = (int)Math.Ceiling(soGioTre / 24.0);
        //            if (soNgayPhat > 365) soNgayPhat = 365;
        //            tienPhat = giaPhongNgay * soNgayPhat;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Lỗi LayTienPhat: " + ex.Message);
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }

        //    return tienPhat;
        //}

        public DataTable LayNgayDiVaGia(int maDatPhong)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = db.conn;

            try
            {
                string query = @"
            SELECT TOP 1 dp.NgayDi, g.Gia
            FROM DatPhong dp
            JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
            JOIN Phong p ON ct.MaPhong = p.MaPhong
            JOIN GiaPhongTheoMua g ON p.MaLoai = g.MaLoai
            WHERE dp.MaDatPhong = @maDP
              AND CAST(GETDATE() AS DATE) BETWEEN g.TuNgay AND g.DenNgay
            ORDER BY g.TuNgay DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maDP", maDatPhong);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    // Nếu không có giá theo mùa, lấy giá mặc định
                    query = @"
                SELECT TOP 1 dp.NgayDi, g.Gia
                FROM DatPhong dp
                JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
                JOIN Phong p ON ct.MaPhong = p.MaPhong
                JOIN GiaPhongTheoMua g ON p.MaLoai = g.MaLoai
                WHERE dp.MaDatPhong = @maDP
                  AND g.TuNgay <= '1900-01-01' AND g.DenNgay >= '9999-12-31'";

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@maDP", maDatPhong);

                    dt.Clear();
                    da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayNgayDiVaGia: " + ex.Message);
            }

            return dt;
        }



    }
}
