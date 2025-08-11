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
    public class DAL_Phong
    {
        DBConnect db = new DBConnect();

        public DataTable GetPhong()
        {
            string query = @"SELECT p.MaPhong, p.TenPhong, l.TenLoai, p.TinhTrang, p.MoTa, p.MaLoai
                            FROM Phong p
                            JOIN LoaiPhong l ON p.MaLoai = l.MaLoai
                            ORDER BY 
                                TRY_CAST(p.TenPhong AS INT)";

            SqlDataAdapter da = new SqlDataAdapter(query, db.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable ThemPhong(Phong p)
        {
            try
            {
                string query = string.Format(
                    "INSERT INTO Phong (TenPhong, MaLoai, TinhTrang, MoTa) VALUES (N'{0}', {1}, N'{2}', N'{3}')",
                    p.P_TenPhong, p.P_MaLoai, p.P_TinhTrang, p.P_MoTa);

                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { db.conn.Close(); }

            return GetPhong();
        }

        public bool SuaPhong(Phong p)
        {
            bool kq = false;
            try
            {
                string query = string.Format(
                    "UPDATE Phong SET TenPhong = N'{0}', MaLoai = {1}, TinhTrang = N'{2}', MoTa = N'{3}' WHERE MaPhong = {4}",
                    p.P_TenPhong, p.P_MaLoai, p.P_TinhTrang, p.P_MoTa, p.P_MaPhong);

                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                int rows = cmd.ExecuteNonQuery();
                kq = rows > 0;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { db.conn.Close(); }

            return kq;
        }

        public bool XoaPhong(int maPhong)
        {
            bool kq = false;
            try
            {
                string query = "DELETE FROM Phong WHERE MaPhong = " + maPhong;
                SqlCommand cmd = new SqlCommand(query, db.conn);
                db.conn.Open();
                int rows = cmd.ExecuteNonQuery();
                kq = rows > 0;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { db.conn.Close(); }

            return kq;
        }
        public bool CapNhatTinhTrang(int maPhong, string tinhTrang)
        {
            bool result = false;

            try
            {
                string query = "UPDATE Phong SET TinhTrang = @tinhTrang WHERE MaPhong = @maPhong";
                SqlCommand cmd = new SqlCommand(query, db.conn);
                cmd.Parameters.AddWithValue("@tinhTrang", tinhTrang);
                cmd.Parameters.AddWithValue("@maPhong", maPhong);

                db.conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi CapNhatTinhTrang: " + ex.Message);
            }
            finally
            {
                db.conn.Close();
            }

            return result;
        }

    }
}
