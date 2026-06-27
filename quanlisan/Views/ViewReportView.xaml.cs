using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace quanlisan.Views
{
    public partial class ViewReportView : UserControl
    {
        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewReportView()
        {
            InitializeComponent();
            // Mặc định lọc doanh thu trong vòng 30 ngày gần nhất khi vừa mở tab
            dpFromDate.SelectedDate = DateTime.Now.AddDays(-30);
            dpToDate.SelectedDate = DateTime.Now;
            LoadDoanhThu();
        }

        public void LoadDoanhThu()
        {
            if (dpFromDate.SelectedDate == null || dpToDate.SelectedDate == null) return;

            DateTime fromDate = dpFromDate.SelectedDate.Value.Date;
            DateTime toDate = dpToDate.SelectedDate.Value.Date;

            int tongCa = 0;
            string boMonHot = "Chưa có dữ liệu";
            decimal tongDoanhThuGhop = 0;
            List<dynamic> listReportDetails = new List<dynamic>();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();

                // ================= LẤY TỔNG SỐ CA ĐÃ THANH TOÁN HOẶC ĐẶT TRƯỚC =================
                string sqlCount = "SELECT COUNT(*) FROM DatSans WHERE NgayDat >= @From AND NgayDat <= @To AND TrangThai IN ('Approved', 'Completed')";
                using (SqlCommand cmd = new SqlCommand(sqlCount, conn))
                {
                    cmd.Parameters.AddWithValue("@From", fromDate);
                    cmd.Parameters.AddWithValue("@To", toDate);
                    tongCa = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ================= TÌM BỘ MÔN ĐƯỢC THUÊ NHIỀU NHẤT =================
                string sqlHotSport = @"
                    SELECT TOP 1 s.TenBoMon 
                    FROM DatSans d
                    JOIN Pitches p ON d.MaSan = p.Id
                    JOIN PitchTypes pt ON p.PitchTypeId = pt.Id
                    JOIN Sports s ON pt.SportId = s.Id
                    WHERE d.NgayDat >= @From AND d.NgayDat <= @To AND d.TrangThai IN ('Approved', 'Completed')
                    GROUP BY s.TenBoMon
                    ORDER BY COUNT(d.Id) DESC";

                using (SqlCommand cmdHot = new SqlCommand(sqlHotSport, conn))
                {
                    cmdHot.Parameters.AddWithValue("@From", fromDate);
                    cmdHot.Parameters.AddWithValue("@To", toDate);
                    object resHot = cmdHot.ExecuteScalar();
                    if (resHot != null) boMonHot = resHot.ToString();
                }

                // ================= TRÍCH XUẤT DOANH THU CHI TIẾT TỪNG CA (FIX LỖI ÂM TIỀN) =================
                string sqlDetails = @"
                    SELECT 
                        d.Id,
                        d.NgayDat,
                        d.TenKhachHang,
                        p.TenSan,
                        d.GioBatDau,
                        d.GioKetThuc,
                        d.TongTienSan,
                        ISNULL((SELECT SUM(SoLuong * GiaThoiDiemBan) FROM BookingServices WHERE BookingId = d.Id), 0) AS TienDichVu
                    FROM DatSans d
                    JOIN Pitches p ON d.MaSan = p.Id
                    WHERE d.NgayDat >= @From AND d.NgayDat <= @To AND d.TrangThai IN ('Approved', 'Completed')
                    ORDER BY d.NgayDat DESC, d.GioBatDau DESC";

                using (SqlCommand cmdDetails = new SqlCommand(sqlDetails, conn))
                {
                    cmdDetails.Parameters.AddWithValue("@From", fromDate);
                    cmdDetails.Parameters.AddWithValue("@To", toDate);

                    using (SqlDataReader r = cmdDetails.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DateTime ngay = Convert.ToDateTime(r["NgayDat"]);
                            string khach = r["TenKhachHang"].ToString();
                            string san = r["TenSan"].ToString();
                            TimeSpan bd = (TimeSpan)r["GioBatDau"];
                            TimeSpan kt = (TimeSpan)r["GioKetThuc"];

                            // Lấy tiền sân trực tiếp (Do C# lúc tạo phiếu đã bảo vệ chống âm tiền rồi)
                            decimal tienSan = Convert.ToDecimal(r["TongTienSan"]);
                            decimal tienDv = Convert.ToDecimal(r["TienDichVu"]);
                            decimal tongCongCa = tienSan + tienDv;

                            tongDoanhThuGhop += tongCongCa;

                            listReportDetails.Add(new
                            {
                                NgayDat = ngay,
                                TenKhachHang = string.IsNullOrEmpty(khach) ? "Khách vãng lai" : khach,
                                TenSan = san,
                                KhungGio = $"{bd:hh\\:mm} - {kt:hh\\:mm}",
                                TongTienSan = tienSan,
                                TienDichVu = tienDv,
                                TongDoanhThuCa = tongCongCa
                            });
                        }
                    }
                }
            }

            // Đổ dữ liệu lên các thẻ chỉ số KPIs và DataGrid giao diện
            lblTongCa.Text = $"{tongCa} Ca";
            lblBoMonHot.Text = boMonHot;
            lblTongDoanhThu.Text = $"{tongDoanhThuGhop:N0} đ";
            dgReport.ItemsSource = listReportDetails;
        }

        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            LoadDoanhThu();
        }
    }
}