using BUS_QLKhachSan;
using DTO_QLKhachSan;
using DTO_QLKhachSan.DTO_QLKhachSan;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QLKhachSan
{
    public partial class GUI_QuanLyDatPhong : Form
    {
        BUS_DatPhong busDatPhong = new BUS_DatPhong();
        private int maDatPhongSelected = 0;
        private TaiKhoan taiKhoanDangNhap;
        private BUS_ThanhToan busThanhToan = new BUS_ThanhToan();
        private DataTable dtDatPhongGoc;
        
        public GUI_QuanLyDatPhong(TaiKhoan tk)
        {
            InitializeComponent();
            this.taiKhoanDangNhap = tk;
        }
        private void GUI_QuanLyDatPhong_Load(object sender, EventArgs e)
        {
            LoadDanhSachDatPhong();
            LoadComboBoxTrangThaiLoc();
        }

        private void LoadDanhSachDatPhong()
        {
            string query = @"
        SELECT 
            dp.MaDatPhong, dp.NgayDat, dp.NgayDen, dp.NgayDi, dp.TrangThai, 
            nv.HoTen AS NhanVien, kh.HoTen AS KhachHang, p.TenPhong,
            ISNULL(tt.TongTien, NULL) AS TongTien,
            CASE WHEN tt.MaThanhToan IS NOT NULL THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END AS TrangThaiThanhToan
        FROM DatPhong dp
        LEFT JOIN NhanVien nv ON dp.MaNV = nv.MaNV
        LEFT JOIN KhachHang kh ON dp.MaKH = kh.MaKH
        LEFT JOIN ChiTietDatPhong ct ON dp.MaDatPhong = ct.MaDatPhong
        LEFT JOIN Phong p ON ct.MaPhong = p.MaPhong
        LEFT JOIN ThanhToan tt ON dp.MaDatPhong = tt.MaDatPhong";

            dtDatPhongGoc = busDatPhong.LoadDanhSachDatPhong(query);

            foreach (DataRow row in dtDatPhongGoc.Rows)
            {
                if (row["TongTien"] == DBNull.Value)
                {
                    int maDP = Convert.ToInt32(row["MaDatPhong"]);
                    decimal tongTien = busThanhToan.TinhTienPhong(maDP); 
                    row["TongTien"] = tongTien;
                }
            }

            DataView dv = dtDatPhongGoc.DefaultView;
            dv.Sort = "NgayDi DESC";

            dgvDatPhong.AutoGenerateColumns = true;
            dgvDatPhong.DataSource = dv;

            if (dgvDatPhong.Columns["MaDatPhong"] != null)
                dgvDatPhong.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            if (dgvDatPhong.Columns["NgayDat"] != null)
                dgvDatPhong.Columns["NgayDat"].HeaderText = "Ngày đặt";
            if (dgvDatPhong.Columns["NgayDen"] != null)
                dgvDatPhong.Columns["NgayDen"].HeaderText = "Ngày đến";
            if (dgvDatPhong.Columns["NgayDi"] != null)
                dgvDatPhong.Columns["NgayDi"].HeaderText = "Ngày đi";
            if (dgvDatPhong.Columns["TrangThai"] != null)
                dgvDatPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvDatPhong.Columns["NhanVien"] != null)
                dgvDatPhong.Columns["NhanVien"].HeaderText = "Nhân viên";
            if (dgvDatPhong.Columns["KhachHang"] != null)
                dgvDatPhong.Columns["KhachHang"].HeaderText = "Khách hàng";
            if (dgvDatPhong.Columns["TenPhong"] != null)
                dgvDatPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
            if (dgvDatPhong.Columns["TongTien"] != null)
                dgvDatPhong.Columns["TongTien"].HeaderText = "Tổng tiền";
            if (dgvDatPhong.Columns["TrangThaiThanhToan"] != null)
                dgvDatPhong.Columns["TrangThaiThanhToan"].HeaderText = "Thanh toán";
        }



        private void btnTaoDatPhong_Click(object sender, EventArgs e)
        {
            GUI_DatPhong formDatPhong = new GUI_DatPhong(taiKhoanDangNhap);
            formDatPhong.ShowDialog();
            LoadDanhSachDatPhong();
        }


        private void dgvDatPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDatPhong.Rows.Count)
            {
                maDatPhongSelected = Convert.ToInt32(dgvDatPhong.Rows[e.RowIndex].Cells["MaDatPhong"].Value);
            }
        }
        //private void dgvDatPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        //{
        //    if (dgvDatPhong.Rows[e.RowIndex].DataBoundItem == null) return;

        //    DataGridViewRow row = dgvDatPhong.Rows[e.RowIndex];
        //    string trangThai = row.Cells["TrangThai"].Value?.ToString();

        //    if (trangThai == "Đặt trước")
        //    {
        //        row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
        //    }
        //    else if (trangThai == "Đã nhận phòng")
        //    {
        //        row.DefaultCellStyle.BackColor = Color.LightGreen;
        //    }

        //    if (dgvDatPhong.Columns[e.ColumnIndex].Name == "TrangThaiThanhToan" &&
        //        e.Value?.ToString() == "Chưa thanh toán")
        //    {
        //        e.CellStyle.ForeColor = Color.Red;
        //        e.CellStyle.Font = new Font(dgvDatPhong.Font, FontStyle.Italic);
        //    }
        //}

        private void dgvDatPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDatPhong.Rows[e.RowIndex].DataBoundItem == null) return;

            DataGridViewRow row = dgvDatPhong.Rows[e.RowIndex];
            string trangThai = row.Cells["TrangThai"].Value?.ToString();

            DateTime fakeNow = new DateTime(2025, 8, 10, 12, 0, 0); // giả lập thời gian test

            bool quaHan = false;
            if (trangThai == "Đã nhận phòng")
            {
                object ngayDiObj = row.Cells["NgayDi"].Value;
                if (ngayDiObj != null && ngayDiObj != DBNull.Value)
                {
                    DateTime ngayDi = Convert.ToDateTime(ngayDiObj);
                    DateTime gioTraPhong = ngayDi.Date.AddHours(12); // 12h trưa ngày đi


                    if (DateTime.Now >= gioTraPhong) 
                    {
                        quaHan = true;
                    }
                }
            }

            if (quaHan)
            {
                e.CellStyle.BackColor = Color.LightCoral;
                e.CellStyle.ForeColor = Color.White;
            }
            else if (trangThai == "Đặt trước")
            {
                e.CellStyle.BackColor = Color.LightGoldenrodYellow;
                e.CellStyle.ForeColor = Color.Black;
            }
            else if (trangThai == "Đã nhận phòng")
            {
                e.CellStyle.BackColor = Color.LightGreen;
                e.CellStyle.ForeColor = Color.Black;
            }
            else
            {
                e.CellStyle.BackColor = dgvDatPhong.DefaultCellStyle.BackColor;
                e.CellStyle.ForeColor = dgvDatPhong.DefaultCellStyle.ForeColor;
            }

            // Để giữ màu khi chọn dòng
            e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;

            // Màu cho trạng thái thanh toán cột "TrangThaiThanhToan"
            if (dgvDatPhong.Columns[e.ColumnIndex].Name == "TrangThaiThanhToan" &&
                e.Value?.ToString() == "Chưa thanh toán")
            {
                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.Font = new Font(dgvDatPhong.Font, FontStyle.Italic);
            }
        }

        private void btnHuyDatPhong_Click(object sender, EventArgs e)
        {
            if (dgvDatPhong.SelectedRows.Count > 0)
            {
                int maDP = Convert.ToInt32(dgvDatPhong.SelectedRows[0].Cells["MaDatPhong"].Value);
                string trangThai = dgvDatPhong.SelectedRows[0].Cells["TrangThai"].Value.ToString();

                if (trangThai != "Đặt trước")
                {
                    MessageBox.Show("Chỉ có thể hủy đơn khi trạng thái là 'Đặt trước'.", "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đơn đặt phòng này?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (busDatPhong.HuyDatPhong(maDP))
                    {
                        MessageBox.Show("Hủy đặt phòng thành công!");
                        LoadDanhSachDatPhong();
                    }
                    else
                    {
                        MessageBox.Show("Hủy không thành công!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần hủy.");
            }
        }
        //private void btnNhanPhong_Click(object sender, EventArgs e)
        //{
        //    if (dgvDatPhong.SelectedRows.Count > 0)
        //    {
        //        int maDP = Convert.ToInt32(dgvDatPhong.SelectedRows[0].Cells["MaDatPhong"].Value);
        //        string trangThai = dgvDatPhong.SelectedRows[0].Cells["TrangThai"].Value.ToString();

        //        if (trangThai == "Đặt trước")
        //        {
        //            DialogResult result = MessageBox.Show("Xác nhận nhận phòng?", "Check-in", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //            if (result == DialogResult.Yes)
        //            {
        //                if (busDatPhong.NhanPhong(maDP))
        //                {
        //                    MessageBox.Show("Nhận phòng thành công!");
        //                    LoadDanhSachDatPhong();
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Nhận phòng thất bại.");
        //                }
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("Chỉ có thể nhận các đơn đang ở trạng thái 'Đặt trước'.");
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Vui lòng chọn đơn đặt phòng để nhận.");
        //    }
        //}
        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            if (dgvDatPhong.SelectedRows.Count > 0)
            {
                int maDP = Convert.ToInt32(dgvDatPhong.SelectedRows[0].Cells["MaDatPhong"].Value);
                string trangThai = dgvDatPhong.SelectedRows[0].Cells["TrangThai"].Value.ToString();

                if (trangThai == "Đặt trước")
                {
                    DialogResult result = MessageBox.Show("Xác nhận nhận phòng?", "Check-in", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (busDatPhong.NhanPhong(maDP))
                        {
                            MessageBox.Show("Nhận phòng thành công!");

                            // Mở form thêm khách phụ thuộc, truyền maDatPhong
                            GUI_ThemKhachPhuThuoc formThemKhachPhuThuoc = new GUI_ThemKhachPhuThuoc(maDP);
                            formThemKhachPhuThuoc.ShowDialog();

                            LoadDanhSachDatPhong();
                        }
                        else
                        {
                            MessageBox.Show("Nhận phòng thất bại.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Chỉ có thể nhận các đơn đang ở trạng thái 'Đặt trước'.");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng để nhận.");
            }
        }

        private void btnTraPhong_Click(object sender, EventArgs e)
        {
            if (dgvDatPhong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần trả phòng.");
                return;
            }

            int maDP = Convert.ToInt32(dgvDatPhong.SelectedRows[0].Cells["MaDatPhong"].Value);
            string trangThai = dgvDatPhong.SelectedRows[0].Cells["TrangThai"].Value.ToString();
            string trangThaiThanhToan = dgvDatPhong.SelectedRows[0].Cells["TrangThaiThanhToan"].Value.ToString();

            if (trangThai != "Đã nhận phòng")
            {
                MessageBox.Show("Chỉ có thể trả phòng khi trạng thái là 'Đã nhận phòng'.");
                return;
            }

            DialogResult result = MessageBox.Show("Xác nhận trả phòng?", "Check-out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            if (trangThaiThanhToan == "Đã thanh toán")
            {
                if (busDatPhong.TraPhong(maDP))
                {
                    MessageBox.Show("Trả phòng thành công.");
                    LoadDanhSachDatPhong();
                }
                else
                {
                    MessageBox.Show("Trả phòng thất bại.");
                }
            }
            else
            {
                decimal tongTien = busThanhToan.TinhTienPhong(maDP); 

                GUI_ThanhToan frmTT = new GUI_ThanhToan(maDP, tongTien);
                frmTT.ShowDialog();

                if (frmTT.ThanhToanThanhCong)
                {
                    busDatPhong.TraPhong(maDP);
                    LoadDanhSachDatPhong();
                }
            }
        }
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (maDatPhongSelected == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần in hóa đơn.");
                return;
            }

            DataRowView row = (DataRowView)dgvDatPhong.CurrentRow.DataBoundItem;
            string trangThai = row["TrangThai"].ToString();
            string trangThaiTT = row["TrangThaiThanhToan"].ToString();

            // Ngăn chặn in nếu đơn ở trạng thái "Đặt trước" hoặc "Đã hủy"
            if (trangThai == "Đặt trước" || trangThai == "Đã hủy")
            {
                MessageBox.Show("Chỉ có thể in hóa đơn hoặc phiếu tạm tính cho các đơn đã nhận hoặc đã trả phòng.",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (trangThaiTT != "Đã thanh toán")
            {
                DialogResult result = MessageBox.Show(
                    "Đơn này chưa thanh toán. Bạn có muốn in phiếu tạm tính không?",
                    "Chưa thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    InHoaDonPDF(maDatPhongSelected, row, laTamTinh: true);
                }

                return;
            }

            // Nếu đã thanh toán và trạng thái phù hợp thì in hóa đơn thật
            InHoaDonPDF(maDatPhongSelected, row, laTamTinh: false);
        }
        private void InHoaDonPDF(int maDatPhong, DataRowView row, bool laTamTinh = false)
        {
            string thuMuc = @"D:\KhachSanTiuLee";
            if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);

            string tenFile = (laTamTinh ? $"PhieuTamTinh_{maDatPhong}" : $"HoaDon_{maDatPhong}") + $"_{DateTime.Now.Ticks}.pdf";
            string duongDan = Path.Combine(thuMuc, tenFile);

            using (PdfWriter writer = new PdfWriter(duongDan))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                string fontPath = Path.Combine(Application.StartupPath, "Resources", "arial.ttf");
                PdfFont font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H, true);
                doc.SetFont(font);

                // Tiêu đề
                doc.Add(new Paragraph("KHÁCH SẠN TIULEE")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16));
                doc.Add(new Paragraph(laTamTinh ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(14)
                    .SetBold());

                doc.Add(new Paragraph("\nMã đặt phòng: " + maDatPhong));
                doc.Add(new Paragraph("Khách hàng: " + row["KhachHang"]));
                doc.Add(new Paragraph("Phòng: " + row["TenPhong"]));
                doc.Add(new Paragraph("Ngày đến: " + Convert.ToDateTime(row["NgayDen"]).ToString("dd/MM/yyyy")));
                doc.Add(new Paragraph("Ngày đi: " + Convert.ToDateTime(row["NgayDi"]).ToString("dd/MM/yyyy")));
                doc.Add(new Paragraph("Nhân viên xử lý: " + row["NhanVien"]));
                doc.Add(new Paragraph("\n"));

                // 📌 Lấy dữ liệu chi tiết dịch vụ & phòng
                DataTable dtChiTiet = busDatPhong.LayChiTietHoaDon(maDatPhong);

                // 📌 Tạo bảng
                Table table = new Table(4).UseAllAvailableWidth();
                table.AddHeaderCell("Tên dịch vụ / Phòng");
                table.AddHeaderCell("Số lượng");
                table.AddHeaderCell("Đơn giá");
                table.AddHeaderCell("Thành tiền");

                decimal tongTien = 0;
                foreach (DataRow dr in dtChiTiet.Rows)
                {
                    table.AddCell(dr["Ten"].ToString());
                    table.AddCell(dr["SoLuong"].ToString());
                    table.AddCell(Convert.ToDecimal(dr["DonGia"]).ToString("N0") + " VNĐ");
                    table.AddCell(Convert.ToDecimal(dr["ThanhTien"]).ToString("N0") + " VNĐ");

                    tongTien += Convert.ToDecimal(dr["ThanhTien"]);
                }

                doc.Add(table);

                // 📌 Tổng cộng
                doc.Add(new Paragraph("\nTổng cộng: " + tongTien.ToString("N0") + " VNĐ")
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetBold());

                doc.Add(new Paragraph($"\nNgày {(laTamTinh ? "lập phiếu" : "xuất hóa đơn")}: {DateTime.Now:dd/MM/yyyy}"));

                doc.Add(new Paragraph(laTamTinh ? "\n(*) Đây là phiếu tạm tính. Không có giá trị thanh toán." : "\nXin cảm ơn quý khách!")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(12));
            }

            MessageBox.Show($"Tệp {(laTamTinh ? "phiếu tạm tính" : "hóa đơn")} đã lưu tại: {duongDan}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            System.Diagnostics.Process.Start("explorer.exe", duongDan);
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
        private void LoadComboBoxTrangThaiLoc()
        {
            cboTrangThaiLoc.Items.Clear();
            cboTrangThaiLoc.Items.Add("Tất cả");
            cboTrangThaiLoc.Items.Add("Đặt trước");
            cboTrangThaiLoc.Items.Add("Đã nhận phòng");
            cboTrangThaiLoc.Items.Add("Đã trả phòng");
            cboTrangThaiLoc.Items.Add("Đã hủy");
            cboTrangThaiLoc.SelectedIndex = 0;
        }
        private void cboTrangThaiLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dtDatPhongGoc == null) return;

            string trangThai = cboTrangThaiLoc.SelectedItem.ToString();
            DataView dv = dtDatPhongGoc.DefaultView;

            if (trangThai == "Tất cả")
                dv.RowFilter = "";
            else
                dv.RowFilter = $"TrangThai = '{trangThai}'";

            dv.Sort = "NgayDi DESC";
            dgvDatPhong.DataSource = dv;
        }

    }
}
