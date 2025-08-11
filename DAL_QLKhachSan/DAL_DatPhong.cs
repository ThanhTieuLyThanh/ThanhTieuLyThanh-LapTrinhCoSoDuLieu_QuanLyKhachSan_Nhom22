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
    public class DAL_DatPhong
    {
        DBConnect dBConnect = new DBConnect();

        public int InsertDatPhong(DatPhong dp)
        {
            int maDP = 0;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "INSERT INTO DatPhong (NgayDat, NgayDen, NgayDi, MaNV, MaKH, TrangThai) " +
                               "OUTPUT INSERTED.MaDatPhong " +
                               "VALUES (@ngayDat, @ngayDen, @ngayDi, @maNV, @maKH, @trangThai)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ngayDat", dp.DP_NgayDat);
                cmd.Parameters.AddWithValue("@ngayDen", dp.DP_NgayDen);
                cmd.Parameters.AddWithValue("@ngayDi", dp.DP_NgayDi);
                cmd.Parameters.AddWithValue("@maNV", dp.DP_MaNV);
                cmd.Parameters.AddWithValue("@maKH", dp.DP_MaKH); // thêm dòng này
                cmd.Parameters.AddWithValue("@trangThai", dp.DP_TrangThai);

                conn.Open();
                maDP = (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi InsertDatPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return maDP;
        }


        public bool InsertChiTietDatPhong(ChiTietDatPhong ct)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = "INSERT INTO ChiTietDatPhong (MaDatPhong, MaPhong) VALUES (@maDatPhong, @maPhong)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maDatPhong", ct.CTDP_MaDatPhong);
                cmd.Parameters.AddWithValue("@maPhong", ct.CTDP_MaPhong);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                result = rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi InsertChiTietDatPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public DataTable GetPhongTrong(DateTime ngayDen, DateTime ngayDi)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = @"
        SELECT * FROM Phong
        WHERE MaPhong NOT IN (
            SELECT ct.MaPhong
            FROM DatPhong dp
            JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
            WHERE dp.TrangThai NOT IN (N'Đã hủy', N'Đã trả phòng')
              AND (
                  (@ngayDen < dp.NgayDi AND @ngayDi > dp.NgayDen)
              )
        )";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ngayDen", ngayDen);
                cmd.Parameters.AddWithValue("@ngayDi", ngayDi);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi GetPhongTrong: " + ex.Message);
            }

            return dt;
        }

        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(query, dBConnect.conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ExecuteQuery: " + ex.Message);
            }
            return dt;
        }
        public bool HuyDatPhong(int maDP)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                conn.Open();

                // 1. Cập nhật trạng thái đơn đặt phòng thành 'Đã hủy'
                string query1 = "UPDATE DatPhong SET TrangThai = N'Đã hủy' WHERE MaDatPhong = @maDP";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@maDP", maDP);
                cmd1.ExecuteNonQuery();

                // 2. Lấy danh sách MaPhong từ ChiTietDatPhong
                string query2 = "SELECT MaPhong FROM ChiTietDatPhong WHERE MaDatPhong = @maDP";
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@maDP", maDP);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd2);
                DataTable dtPhong = new DataTable();
                adapter.Fill(dtPhong);

                // 3. Cập nhật tình trạng phòng về 'Trống'
                foreach (DataRow row in dtPhong.Rows)
                {
                    int maPhong = Convert.ToInt32(row["MaPhong"]);
                    string updatePhong = "UPDATE Phong SET TinhTrang = N'Trống' WHERE MaPhong = @maPhong";
                    SqlCommand cmdUpdate = new SqlCommand(updatePhong, conn);
                    cmdUpdate.Parameters.AddWithValue("@maPhong", maPhong);
                    cmdUpdate.ExecuteNonQuery();
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi HuyDatPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        public DataTable GetDanhSachDatPhong(string query)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lấy danh sách đặt phòng: " + ex.Message);
            }

            return dt;
        }
        public bool NhanPhong(int maDP)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                conn.Open();

                // 1. Cập nhật trạng thái đơn đặt phòng
                string query1 = "UPDATE DatPhong SET TrangThai = N'Đã nhận phòng' WHERE MaDatPhong = @maDP";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@maDP", maDP);
                cmd1.ExecuteNonQuery();

                // 2. Lấy các phòng liên quan trong chi tiết đặt phòng
                string query2 = "SELECT MaPhong FROM ChiTietDatPhong WHERE MaDatPhong = @maDP";
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@maDP", maDP);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd2);
                DataTable dtPhong = new DataTable();
                adapter.Fill(dtPhong);

                // 3. Cập nhật trạng thái từng phòng thành "Đang sử dụng"
                foreach (DataRow row in dtPhong.Rows)
                {
                    int maPhong = Convert.ToInt32(row["MaPhong"]);
                    string updatePhong = "UPDATE Phong SET TinhTrang = N'Đang sử dụng' WHERE MaPhong = @maPhong";
                    SqlCommand cmdUpdate = new SqlCommand(updatePhong, conn);
                    cmdUpdate.Parameters.AddWithValue("@maPhong", maPhong);
                    cmdUpdate.ExecuteNonQuery();
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi NhanPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
        public bool TraPhong(int maDP)
        {
            bool result = false;
            SqlConnection conn = dBConnect.conn;

            try
            {
                conn.Open();

                // 1. Cập nhật trạng thái đơn đặt phòng
                string query1 = "UPDATE DatPhong SET TrangThai = N'Đã trả phòng' WHERE MaDatPhong = @maDP";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@maDP", maDP);
                cmd1.ExecuteNonQuery();

                // 2. Lấy các phòng thuộc đơn
                string query2 = "SELECT MaPhong FROM ChiTietDatPhong WHERE MaDatPhong = @maDP";
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@maDP", maDP);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd2);
                DataTable dtPhong = new DataTable();
                adapter.Fill(dtPhong);

                // 3. Cập nhật trạng thái phòng về "Trống"
                foreach (DataRow row in dtPhong.Rows)
                {
                    int maPhong = Convert.ToInt32(row["MaPhong"]);
                    string updatePhong = "UPDATE Phong SET TinhTrang = N'Trống' WHERE MaPhong = @maPhong";
                    SqlCommand cmdUpdate = new SqlCommand(updatePhong, conn);
                    cmdUpdate.Parameters.AddWithValue("@maPhong", maPhong);
                    cmdUpdate.ExecuteNonQuery();
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi TraPhong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
        public DataTable GetPhongTrongTheoLoai(DateTime ngayDen, DateTime ngayDi, int maLoai)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = dBConnect.conn;

            try
            {
                string query = @"
            SELECT * FROM Phong
            WHERE MaLoai = @maLoai AND MaPhong NOT IN (
                SELECT ct.MaPhong
                FROM DatPhong dp
                JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
                WHERE dp.TrangThai NOT IN (N'Đã hủy', N'Đã trả phòng')
                  AND (
                      (@ngayDen < dp.NgayDi AND @ngayDi > dp.NgayDen)
                  )
            )";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ngayDen", ngayDen);
                cmd.Parameters.AddWithValue("@ngayDi", ngayDi);
                cmd.Parameters.AddWithValue("@maLoai", maLoai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi GetPhongTrongTheoLoai: " + ex.Message);
            }

            return dt;
        }
        //public DataTable LayChiTietHoaDon(int maDatPhong)
        //{
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("Ten", typeof(string));
        //    dt.Columns.Add("SoLuong", typeof(int));
        //    dt.Columns.Add("DonGia", typeof(decimal));
        //    dt.Columns.Add("ThanhTien", typeof(decimal));

        //    DataTable dtDV = new DataTable();
        //    string queryDV = @"
        //SELECT dv.MaDV, dv.TenDV, ct.SoLuong, dv.DonGia, (ct.SoLuong * dv.DonGia) AS ThanhTien
        //FROM ChiTietDichVu ct
        //JOIN DichVu dv ON ct.MaDV = dv.MaDV
        //WHERE ct.MaDatPhong = @maDP";

        //    SqlConnection conn = dBConnect.conn; // dBConnect giống DAL_DatPhong của bạn
        //    try
        //    {
        //        using (SqlCommand cmd = new SqlCommand(queryDV, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@maDP", maDatPhong);
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dtDV);
        //        }

        //        foreach (DataRow r in dtDV.Rows)
        //        {
        //            DataRow nr = dt.NewRow();
        //            nr["Ten"] = r["TenDV"].ToString();
        //            nr["SoLuong"] = Convert.ToInt32(r["SoLuong"]);
        //            nr["DonGia"] = Convert.ToDecimal(r["DonGia"]);
        //            nr["ThanhTien"] = Convert.ToDecimal(r["ThanhTien"]);
        //            dt.Rows.Add(nr);
        //        }

        //        // gọi DAL_ThanhToan để lấy tiền phòng (nếu TinhTienPhong ở DAL_ThanhToan)
        //        DAL_ThanhToan dalTT = new DAL_ThanhToan();
        //        decimal tienPhong = dalTT.TinhTienPhong(maDatPhong);

        //        DataRow rowPhong = dt.NewRow();
        //        rowPhong["Ten"] = "Tiền phòng";
        //        rowPhong["SoLuong"] = 1;
        //        rowPhong["DonGia"] = tienPhong;
        //        rowPhong["ThanhTien"] = tienPhong;
        //        dt.Rows.Add(rowPhong);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Lỗi LayChiTietHoaDon (DAL_DatPhong): " + ex.Message);
        //    }

        //    return dt;
        //}
        public DataTable LayChiTietHoaDon(int maDatPhong)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Ten", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            DataTable dtDV = new DataTable();
            string queryDV = @"
SELECT dv.MaDV, dv.TenDV, ct.SoLuong, dv.DonGia, (ct.SoLuong * dv.DonGia) AS ThanhTien
FROM ChiTietDichVu ct
JOIN DichVu dv ON ct.MaDV = dv.MaDV
WHERE ct.MaDatPhong = @maDP";

            SqlConnection conn = dBConnect.conn;
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                // Lấy dịch vụ đã dùng
                using (SqlCommand cmd = new SqlCommand(queryDV, conn))
                {
                    cmd.Parameters.AddWithValue("@maDP", maDatPhong);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtDV);
                }

                foreach (DataRow r in dtDV.Rows)
                {
                    DataRow nr = dt.NewRow();
                    nr["Ten"] = r["TenDV"].ToString();
                    nr["SoLuong"] = Convert.ToInt32(r["SoLuong"]);
                    nr["DonGia"] = Convert.ToDecimal(r["DonGia"]);
                    nr["ThanhTien"] = Convert.ToDecimal(r["ThanhTien"]);
                    dt.Rows.Add(nr);
                }

                // Lấy tiền phòng (từ DAL_ThanhToan)
                DAL_ThanhToan dalTT = new DAL_ThanhToan();
                decimal tienPhong = dalTT.TinhTienPhong(maDatPhong);

                DataRow rowPhong = dt.NewRow();
                rowPhong["Ten"] = "Tiền phòng";
                rowPhong["SoLuong"] = 1;
                rowPhong["DonGia"] = tienPhong;
                rowPhong["ThanhTien"] = tienPhong;
                dt.Rows.Add(rowPhong);

                // Lấy tiền phạt từ bảng ThanhToan
                decimal tienPhat = 0;
                string queryTienPhat = "SELECT TienPhat FROM ThanhToan WHERE MaDatPhong = @maDP";

                using (SqlCommand cmdPhat = new SqlCommand(queryTienPhat, conn))
                {
                    cmdPhat.Parameters.AddWithValue("@maDP", maDatPhong);
                    object result = cmdPhat.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        tienPhat = Convert.ToDecimal(result);
                }

                if (tienPhat > 0)
                {
                    DataRow rowPhat = dt.NewRow();
                    rowPhat["Ten"] = "Tiền phạt";
                    rowPhat["SoLuong"] = 1;
                    rowPhat["DonGia"] = tienPhat;
                    rowPhat["ThanhTien"] = tienPhat;
                    dt.Rows.Add(rowPhat);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayChiTietHoaDon (DAL_DatPhong): " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return dt;
        }


    }
}
