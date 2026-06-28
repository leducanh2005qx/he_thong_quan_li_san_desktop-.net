using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;

namespace quanlisan.Views
{
    public partial class ViewBillDetailWindow : Window
    {
        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewBillDetailWindow(int bookingId, string tenKhach, decimal tongTienCa)
        {
            InitializeComponent();
            lblHeader.Text = $"CHI TIẾT HÓA ĐƠN - KHÁCH: {tenKhach.ToUpper()}";
            LoadBookingHeaderInfo(bookingId);
            LoadBillDetails(bookingId);
        }

        private void LoadBookingHeaderInfo(int bookingId)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = @"SELECT p.TenSan, d.GioBatDau, d.GioKetThuc 
                               FROM DatSans d
                               JOIN Pitches p ON d.MaSan = p.Id
                               WHERE d.Id = @BId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@BId", bookingId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblTenSan.Text = r["TenSan"].ToString();
                            TimeSpan bd = (TimeSpan)r["GioBatDau"];
                            TimeSpan kt = (TimeSpan)r["GioKetThuc"];
                            lblKhungGio.Text = $"{bd:hh\\:mm} - {kt:hh\\:mm}";
                        }
                    }
                }
            }
        }

        private void LoadBillDetails(int bookingId)
        {
            List<BillDetailViewModel> details = new List<BillDetailViewModel>();

            decimal tienSan = 0;
            decimal tienDoUong = 0;
            decimal tienThueDo = 0;
            decimal tienPhatHong = 0;

            // Lấy tiền sân trực tiếp từ bảng DatSans trước
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sqlSan = "SELECT TongTienSan FROM DatSans WHERE Id = @BId";
                using (SqlCommand cmdSan = new SqlCommand(sqlSan, conn))
                {
                    cmdSan.Parameters.AddWithValue("@BId", bookingId);
                    object res = cmdSan.ExecuteScalar();
                    if (res != null) tienSan = Convert.ToDecimal(res);
                }

                // Lấy chi tiết các dịch vụ sử dụng trong ca đá
                string sqlService = @"SELECT s.TenDichVu, s.LoaiDichVu, bs.SoLuong, 
                                             ISNULL(bs.TrangThai, 0) as SlHong, 
                                             bs.GiaThoiDiemBan, ISNULL(s.GiaDenBu, 0) as GiaDenBu
                                      FROM BookingServices bs
                                      JOIN Services s ON bs.ServiceId = s.Id
                                      WHERE bs.BookingId = @BId";

                using (SqlCommand cmdService = new SqlCommand(sqlService, conn))
                {
                    cmdService.Parameters.AddWithValue("@BId", bookingId);
                    using (SqlDataReader r = cmdService.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string tenDichVu = r["TenDichVu"].ToString();
                            string maLoai = r["LoaiDichVu"].ToString();
                            int sl = Convert.ToInt32(r["SoLuong"]);
                            decimal giaGoc = Convert.ToDecimal(r["GiaThoiDiemBan"]);
                            int slHong = Convert.ToInt32(r["SlHong"]);
                            decimal giaDenBu = Convert.ToDecimal(r["GiaDenBu"]);

                            decimal thanhTienThueBan = sl * giaGoc;
                            decimal thanhTienPhat = slHong * giaDenBu;
                            decimal thanhTienDong = thanhTienThueBan + thanhTienPhat;

                            string tenLoaiHienThi = "";

                            if (maLoai == "ThueDo")
                            {
                                tenLoaiHienThi = "Thuê Thiết Bị";
                                tienThueDo += thanhTienThueBan;
                                tienPhatHong += thanhTienPhat;
                            }
                            else
                            {
                                tenLoaiHienThi = "Đồ Bán Lẻ";
                                tienDoUong += thanhTienThueBan; // Đồ uống chỉ tính tiền bán lẻ
                            }

                            details.Add(new BillDetailViewModel
                            {
                                TenDichVu = tenDichVu,
                                TenLoaiDichVu = tenLoaiHienThi,
                                SoLuong = sl,
                                SlHong = slHong,
                                DonGiaGoc = giaGoc,
                                ThanhTien = thanhTienDong
                            });
                        }
                    }
                }
            }

            // Gán dữ liệu cho lưới
            dgBillDetails.ItemsSource = details;

            // Đổ số liệu chi tiết lên các thẻ thông báo ở đáy Pop-up
            lblTienSan.Text = $"{tienSan:N0} đ";
            lblTienDoUong.Text = $"{tienDoUong:N0} đ";
            lblTienThue.Text = $"{tienThueDo:N0} đ";
            lblTienPhat.Text = $"{tienPhatHong:N0} đ";

            decimal tongGop = tienSan + tienDoUong + tienThueDo + tienPhatHong;
            lblTongGiaTri.Text = $"Tổng Doanh Thu Ca (Gộp): {tongGop:N0} đ";
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class BillDetailViewModel
    {
        public string TenDichVu { get; set; }
        public string TenLoaiDichVu { get; set; }
        public int SoLuong { get; set; }
        public int SlHong { get; set; }
        public decimal DonGiaGoc { get; set; }
        public decimal ThanhTien { get; set; }
    }
}