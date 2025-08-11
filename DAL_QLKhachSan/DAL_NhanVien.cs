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
    public class DAL_NhanVien
    {
        DBConnect dBConnect = new DBConnect();

        public DAL_NhanVien()
        {
        }

        public DataTable getNhanVien()
        {
            DataTable dtNhanVien = new DataTable();
            string query = "SELECT * FROM NhanVien";
            SqlDataAdapter da = new SqlDataAdapter(query, dBConnect.conn);
            da.Fill(dtNhanVien);
            return dtNhanVien;
        }

        public DataTable ThemNhanVien(NhanVien nv)
        {
            DataTable dtNhanVien = new DataTable();
            SqlConnection conn = new SqlConnection();

            try
            {
                conn = dBConnect.conn;
                string query = string.Format(
                    "INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, CMND, DiaChi) " +
                    "VALUES (N'{0}', '{1}', N'{2}', '{3}', '{4}', N'{5}')",
                    nv.NV_HoTen,
                    nv.NV_NgaySinh.ToString("yyyy-MM-dd"),
                    nv.NV_GioiTinh,
                    nv.NV_SoDienThoai,
                    nv.NV_CMND,
                    nv.NV_DiaChi);

                SqlCommand sqlCommand = new SqlCommand(query, conn);
                conn.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // Có thể log lỗi nếu cần
            }
            finally
            {
                conn.Close();
            }

            dtNhanVien = getNhanVien(); // Trả lại danh sách sau khi thêm
            return dtNhanVien;
        }

        public bool SuaNhanVien(NhanVien nv)
        {
            bool kq = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = string.Format(
                    "UPDATE NhanVien SET HoTen = N'{0}', NgaySinh = '{1}', GioiTinh = N'{2}', SoDienThoai = '{3}', CMND = '{4}', DiaChi = N'{5}' " +
                    "WHERE MaNV = {6}",
                    nv.NV_HoTen,
                    nv.NV_NgaySinh.ToString("yyyy-MM-dd"),
                    nv.NV_GioiTinh,
                    nv.NV_SoDienThoai,
                    nv.NV_CMND,
                    nv.NV_DiaChi,
                    nv.NV_ID);

                SqlCommand sqlCommand = new SqlCommand(query, conn);
                conn.Open();

                int rows = sqlCommand.ExecuteNonQuery();
                if (rows > 0)
                {
                    kq = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi sửa nhân viên: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return kq;
        }
        public bool XoaNhanVien(int maNV)
        {
            bool kq = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = $"DELETE FROM NhanVien WHERE MaNV = {maNV}";
                SqlCommand sqlCommand = new SqlCommand(query, conn);
                conn.Open();
                int rows = sqlCommand.ExecuteNonQuery();
                if (rows > 0)
                {
                    kq = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa nhân viên: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return kq;
        }
    }
}
