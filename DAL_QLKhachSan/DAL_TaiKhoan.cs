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
    public class DAL_TaiKhoan
    {
        DBConnect dBConnect = new DBConnect();

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            TaiKhoan tk = null;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @ten AND MatKhau = @mk";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tenDangNhap);
                cmd.Parameters.AddWithValue("@mk", matKhau);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    tk = new TaiKhoan
                    {
                        TenDangNhap = reader["TenDangNhap"].ToString(),
                        MatKhau = reader["MatKhau"].ToString(),
                        MaNV = Convert.ToInt32(reader["MaNV"]),
                        VaiTro = reader["VaiTro"].ToString()
                    };
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đăng nhập: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tk;
        }

        public bool TaoTaiKhoan(TaiKhoan tk)
        {
            bool kq = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, VaiTro) VALUES (@ten, @mk, @maNV, @vaiTro)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@mk", tk.MatKhau);
                cmd.Parameters.AddWithValue("@maNV", tk.MaNV);
                cmd.Parameters.AddWithValue("@vaiTro", tk.VaiTro);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                kq = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tạo tài khoản: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return kq;
        }

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "SELECT MaNV, HoTen FROM NhanVien WHERE MaNV NOT IN (SELECT MaNV FROM TaiKhoan)";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lấy nhân viên chưa có tài khoản: " + ex.Message);
            }

            return dt;
        }
        public DataTable LayTatCaTaiKhoan()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "SELECT TenDangNhap, MatKhau, MaNV, VaiTro FROM TaiKhoan"; // thêm MatKhau
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayTatCaTaiKhoan: " + ex.Message);
            }

            return dt;
        }



        public bool XoaTaiKhoan(string tenDangNhap)
        {
            SqlConnection conn = dBConnect.conn;
            bool result = false;

            try
            {
                string query = "DELETE FROM TaiKhoan WHERE TenDangNhap = @ten";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tenDangNhap);
                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi XoaTaiKhoan: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public bool SuaTaiKhoan(TaiKhoan tk)
        {
            SqlConnection conn = dBConnect.conn;
            bool result = false;

            try
            {
                string query = "UPDATE TaiKhoan SET MatKhau = @mk, VaiTro = @vt WHERE TenDangNhap = @ten";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@mk", tk.MatKhau);
                cmd.Parameters.AddWithValue("@vt", tk.VaiTro);
                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi SuaTaiKhoan: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            SqlConnection conn = dBConnect.conn;
            bool result = false;

            try
            {
                string query = @"
            UPDATE TaiKhoan 
            SET MatKhau = @matKhauMoi 
            WHERE TenDangNhap = @ten AND MatKhau = @matKhauCu";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", tenDangNhap);
                cmd.Parameters.AddWithValue("@matKhauCu", matKhauCu);
                cmd.Parameters.AddWithValue("@matKhauMoi", matKhauMoi);

                conn.Open();
                result = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đổi mật khẩu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }


    }
}
