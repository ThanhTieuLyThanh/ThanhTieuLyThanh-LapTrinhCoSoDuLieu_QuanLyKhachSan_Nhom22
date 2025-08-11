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
    public class DAL_GiaPhong
    {
        DBConnect dBConnect = new DBConnect();

        public DAL_GiaPhong()
        {
        }

        public DataTable GetGiaPhong()
        {
            DataTable dtGiaPhong = new DataTable();
            string query = @"
        SELECT gp.MaGia, gp.MaLoai, lp.TenLoai, gp.Gia, gp.TuNgay, gp.DenNgay
        FROM GiaPhongTheoMua gp
        JOIN LoaiPhong lp ON gp.MaLoai = lp.MaLoai";
            SqlDataAdapter da = new SqlDataAdapter(query, dBConnect.conn);
            da.Fill(dtGiaPhong);
            return dtGiaPhong;
        }
        public DataTable LoadLoaiPhong()
        {
            DataTable dtLoaiPhong = new DataTable();
            string query = "SELECT MaLoai, TenLoai FROM LoaiPhong";
            SqlDataAdapter da = new SqlDataAdapter(query, dBConnect.conn);
            da.Fill(dtLoaiPhong);
            return dtLoaiPhong;
        }


        public DataTable ThemGiaPhong(GiaPhong gia)
        {
            DataTable dtGia = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = string.Format(
                    "INSERT INTO GiaPhongTheoMua (MaLoai, Gia, TuNgay, DenNgay) " +
                    "VALUES ({0}, {1}, '{2}', '{3}')",
                    gia.GP_MaLoai,
                    gia.GP_Gia.ToString().Replace(",", "."), // đảm bảo định dạng số
                    gia.GP_TuNgay.ToString("yyyy-MM-dd"),
                    gia.GP_DenNgay.ToString("yyyy-MM-dd"));

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm giá phòng: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            dtGia = GetGiaPhong();
            return dtGia;
        }

        public bool SuaGiaPhong(GiaPhong gia)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = string.Format(
                    "UPDATE GiaPhongTheoMua SET MaLoai = {0}, Gia = {1}, TuNgay = '{2}', DenNgay = '{3}' " +
                    "WHERE MaGia = {4}",
                    gia.GP_MaLoai,
                    gia.GP_Gia.ToString().Replace(",", "."),
                    gia.GP_TuNgay.ToString("yyyy-MM-dd"),
                    gia.GP_DenNgay.ToString("yyyy-MM-dd"),
                    gia.GP_MaGia);

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa giá phòng: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public bool XoaGiaPhong(int maGia)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = $"DELETE FROM GiaPhongTheoMua WHERE MaGia = {maGia}";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa giá phòng: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
