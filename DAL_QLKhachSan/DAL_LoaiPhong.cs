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
    public class DAL_LoaiPhong
    {
        DBConnect db = new DBConnect();

        public DataTable GetLoaiPhong()
        {
            string query = "SELECT * FROM LoaiPhong";
            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThemLoaiPhong(LoaiPhong lp)
        {
            try
            {
                string query = string.Format("INSERT INTO LoaiPhong (TenLoai, SoNguoiToiDa) VALUES (N'{0}', {1})",
                    lp.LP_TenLoai, lp.LP_SoNguoiToiDa);
                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm loại phòng: " + ex.Message);
            }
            finally
            {
                db.conn.Close();
            }

            return GetLoaiPhong();
        }

        public bool SuaLoaiPhong(LoaiPhong lp)
        {
            bool result = false;
            try
            {
                string query = string.Format("UPDATE LoaiPhong SET TenLoai = N'{0}', SoNguoiToiDa = {1} WHERE MaLoai = {2}",
                    lp.LP_TenLoai, lp.LP_SoNguoiToiDa, lp.LP_MaLoai);
                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật loại phòng: " + ex.Message);
            }
            finally
            {
                db.conn.Close();
            }
            return result;
        }

        public bool XoaLoaiPhong(int maLoai)
        {
            bool result = false;
            try
            {
                string query = $"DELETE FROM LoaiPhong WHERE MaLoai = {maLoai}";
                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa loại phòng: " + ex.Message);
            }
            finally
            {
                db.conn.Close();
            }
            return result;
        }
    }
}
