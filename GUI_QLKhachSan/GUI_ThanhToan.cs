using BUS_QLKhachSan;
using DTO_QLKhachSan.DTO_QLKhachSan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QLKhachSan
{
    public partial class GUI_ThanhToan : Form
    {
        private int maDatPhong;
        private decimal tongTien;
        private decimal tienPhong;
        private decimal tienPhat = 0;
        private DateTime checkoutChuan;
        private decimal giaPhongNgay = 0;
        public bool ThanhToanThanhCong { get; private set; } = false;
        BUS_ThanhToan busThanhToan = new BUS_ThanhToan();
        public GUI_ThanhToan(int maDatPhong, decimal tienPhong)
        {
            InitializeComponent();
            this.maDatPhong = maDatPhong;
            this.tienPhong = tienPhong;
            this.tongTien = tienPhong;
            LayCheckoutChuan();

        }

        private void GUI_ThanhToan_Load(object sender, EventArgs e)
        {
            tienPhat = 0;
            LoadDanhSachDichVu();
            CapNhatTongTien();
            lblTienPhat.Text = "Tiền phạt: 0 VND";

            dtpNgayThanhToan.Value = DateTime.Now;
            cboHinhThuc.Items.AddRange(new string[] { "Tiền mặt", "Thẻ", "Chuyển khoản", "MoMo" });
            cboHinhThuc.SelectedIndex = 0;
            dtpNgayThanhToan.Value = DateTime.Now;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string hinhThuc = cboHinhThuc.SelectedItem.ToString();

            if (hinhThuc == "MoMo")
            {
                string link = TaoLinkThanhToanMoMo(maDatPhong, tongTien);
                if (!string.IsNullOrEmpty(link))
                {
                    MessageBox.Show("Link MoMo: " + link); 
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = link,
                        UseShellExecute = true
                    });
                    MessageBox.Show("Vui lòng hoàn tất thanh toán MoMo trong trình duyệt...", "MoMo", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể tạo link thanh toán MoMo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

           
            ThanhToan tt = new ThanhToan
            {
                TT_MaDatPhong = maDatPhong,
                TT_NgayThanhToan = dtpNgayThanhToan.Value,
                TT_TongTien = tongTien,
                TT_HinhThuc = hinhThuc,
                TT_TienDichVu = tongTien - tienPhong - tienPhat,
                TT_TienPhat = tienPhat
            };
            List<(int MaDV, int SoLuong)> dsDichVu = new List<(int, int)>();
            foreach (DataGridViewRow row in dgvDichVu.Rows)
            {
                int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                if (soLuong > 0)
                {
                    int maDV = Convert.ToInt32(row.Cells["MaDV"].Value);
                    dsDichVu.Add((maDV, soLuong));
                }
            }
            busThanhToan.LuuChiTietDichVu(maDatPhong, dsDichVu);

            if (busThanhToan.ThemThanhToan(tt))
            {
                ThanhToanThanhCong = true;
                MessageBox.Show("Thanh toán thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Thanh toán thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private string TaoLinkThanhToanMoMo(int maDP, decimal tongTien)
        {
            try
            {
                string endpoint = "https://test-payment.momo.vn/v2/gateway/api/create";
                string partnerCode = "MOMO";
                string accessKey = "F8BBA842ECF85";
                string secretKey = "K951B6PE1waDMi640xX08PD3vg6EkVlz";
                string returnUrl = "https://momo.vn/return";
                string notifyUrl = "https://momo.vn/notify";

                string orderId = Guid.NewGuid().ToString();
                string requestId = Guid.NewGuid().ToString();
                string orderInfo = $"Thanh toán đơn #{maDP}";
                string amount = ((int)tongTien).ToString();
                string requestType = "captureWallet";
                string extraData = "";

                string rawHash = $"accessKey={accessKey}&amount={amount}&extraData={extraData}&ipnUrl={notifyUrl}&orderId={orderId}&orderInfo={orderInfo}&partnerCode={partnerCode}&redirectUrl={returnUrl}&requestId={requestId}&requestType={requestType}";
                string signature = CreateHmacSHA256(rawHash, secretKey);

                var data = new
                {
                    partnerCode,
                    accessKey,
                    requestId,
                    amount,
                    orderId,
                    orderInfo,
                    redirectUrl = returnUrl,
                    ipnUrl = notifyUrl,
                    extraData,
                    requestType,
                    signature,
                    lang = "vi"
                };

                using (var client = new HttpClient())
                {
                    var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
                    var response = client.PostAsync(endpoint, content).Result;
                    var json = response.Content.ReadAsStringAsync().Result;


                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    return result.payUrl != null ? (string)result.payUrl : null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo link MoMo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private string CreateHmacSHA256(string message, string secret)
        {
            byte[] key = Encoding.UTF8.GetBytes(secret);
            byte[] msg = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(key))
            {
                byte[] hash = hmac.ComputeHash(msg);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }


        private void LoadDanhSachDichVu()
        {
            // Tạo bảng dữ liệu để gán cho DataGridView
            DataTable dt = new DataTable();
            dt.Columns.Add("MaDV", typeof(int));
            dt.Columns.Add("TenDV", typeof(string));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            // Lấy từ BUS
            DataTable source = busThanhToan.LayDanhSachDichVu();

            foreach (DataRow row in source.Rows)
            {
                DataRow newRow = dt.NewRow();
                newRow["MaDV"] = row["MaDV"];
                newRow["TenDV"] = row["TenDV"];
                newRow["DonGia"] = row["DonGia"];
                newRow["SoLuong"] = 0;         // mặc định
                newRow["ThanhTien"] = 0;       // tự tính
                dt.Rows.Add(newRow);
            }

            dgvDichVu.DataSource = dt;
            dgvDichVu.Columns["MaDV"].Visible = false;
            dgvDichVu.Columns["SoLuong"].ReadOnly = false;
            dgvDichVu.Columns["ThanhTien"].ReadOnly = true;

            dgvDichVu.CellEndEdit += dgvDichVu_CellEndEdit;
        }

        private void dgvDichVu_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDichVu.Columns["SoLuong"].Index)
            {
                foreach (DataGridViewRow row in dgvDichVu.Rows)
                {
                    try
                    {
                        int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        row.Cells["ThanhTien"].Value = soLuong * donGia;
                    }
                    catch
                    {
                        row.Cells["SoLuong"].Value = 0;
                        row.Cells["ThanhTien"].Value = 0;
                    }
                }

                CapNhatTongTien();
            }
        }

        private void LayCheckoutChuan()
        {
            // mặc định an toàn
            checkoutChuan = DateTime.Now;

            try
            {
                DataTable dt = busThanhToan.LayNgayDiVaGia(maDatPhong);
                if (dt != null && dt.Rows.Count > 0)
                {
                    // parse NgayDi
                    DateTime ngayDi;
                    if (DateTime.TryParse(dt.Rows[0]["NgayDi"].ToString(), out ngayDi))
                    {
                        checkoutChuan = new DateTime(ngayDi.Year, ngayDi.Month, ngayDi.Day, 12, 0, 0); // 12:00 trưa
                    }

                    // nếu DAL trả về cột "Gia" (giá 1 ngày), lưu lại để tính phạt bằng giá/ngày
                    if (dt.Columns.Contains("Gia") && dt.Rows[0]["Gia"] != DBNull.Value)
                    {
                        decimal g;
                        if (decimal.TryParse(dt.Rows[0]["Gia"].ToString(), out g))
                            giaPhongNgay = g;
                    }
                }
                else
                {
                    // không tìm thấy dữ liệu: giữ checkoutChuan = DateTime.Now (không phạt)
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi LayCheckoutChuan: " + ex.Message);
                checkoutChuan = DateTime.Now;
            }
        }

        private void dtpNgayThanhToan_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayThanhToan = dtpNgayThanhToan.Value;
            if (ngayThanhToan == DateTime.MinValue)
                ngayThanhToan = DateTime.Now;

            // Nếu checkoutChuan chưa được khởi tạo đúng thì coi như không trễ
            if (checkoutChuan == DateTime.MinValue)
                checkoutChuan = DateTime.Now;

            TimeSpan tre = ngayThanhToan - checkoutChuan;

            // Dùng giá/ngày nếu có, còn không dùng tienPhong (nhưng lý tưởng là giá/ngày)
            decimal giaTinhPhat = giaPhongNgay > 0 ? giaPhongNgay : tienPhong;

            // Nếu giaTinhPhat là tổng tiền toàn kì lưu trú thì KHÔNG tốt — nên tính lại ở DAL nếu cần

            if (tre.TotalHours <= 0)
            {
                tienPhat = 0;
            }
            else if (tre.TotalHours <= 2)
            {
                tienPhat = giaTinhPhat * 0.2m;
            }
            else if (tre.TotalHours <= 5)
            {
                tienPhat = giaTinhPhat * 0.5m;
            }
            else if (tre.TotalHours < 24)
            {
                tienPhat = giaTinhPhat;
            }
            else
            {
                int soNgayPhat = (int)Math.Ceiling(tre.TotalHours / 24.0);
                // Giới hạn an toàn (ví dụ 365 ngày)
                if (soNgayPhat > 365) soNgayPhat = 365;
                tienPhat = giaTinhPhat * soNgayPhat;
            }

            lblTienPhat.Text = "Tiền phạt: " + tienPhat.ToString("N0") + " VND";
            CapNhatTongTien();
        }




        private void CapNhatTongTien()
        {
            decimal tongDV = 0;
            foreach (DataGridViewRow row in dgvDichVu.Rows)
            {
                tongDV += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            }

            decimal tong = tienPhong + tongDV + tienPhat;

            lblTienPhong.Text = tienPhong.ToString("N0") + " VND";
            lblTienPhat.Text = tienPhat.ToString("N0") + " VND";
            lblTienDV.Text = tongDV.ToString("N0") + " VND";
            lblTongThanhToan.Text = tong.ToString("N0") + " VND";

            this.tongTien = tong;
        }

     
    }
}
