using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using quanlisan.Models;

namespace quanlisan.Views
{
    public partial class ViewReportView : UserControl
    {
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewReportView()
        {
            InitializeComponent();
            dpTuNgay.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpDenNgay.SelectedDate = DateTime.Now;
        }

        public void LoadDoanhThu()
        {
            if (dpTuNgay.SelectedDate == null || dpDenNgay.SelectedDate == null) return;

            List<ReportModel> list = new List<ReportModel>();
            decimal tongDoanhThu = 0;
            int tongCa = 0;
            Dictionary<string, int> thongKeMon = new Dictionary<string, int>();

            string query = @"
                SELECT d.TenKhachHang, p.TenSan, d.NgayDat, d.GioBatDau, d.GioKetThuc, pt.GiaThueTheoGio, s.TenBoMon
                FROM DatSans d
                JOIN Pitches p ON d.MaSan = p.Id
                JOIN PitchTypes pt ON p.PitchTypeId = pt.Id
                JOIN Sports s ON pt.SportId = s.Id
                WHERE d.LoaiLịch = 'Booked' AND d.NgayDat BETWEEN @TuNgay AND @DenNgay";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", dpTuNgay.SelectedDate.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dpDenNgay.SelectedDate.Value.Date);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TimeSpan tuGio = (TimeSpan)reader["GioBatDau"];
                            TimeSpan denGio = (TimeSpan)reader["GioKetThuc"];
                            double soGio = denGio.Subtract(tuGio).TotalHours;
                            decimal tien = (decimal)soGio * Convert.ToDecimal(reader["GiaThueTheoGio"]);
                            string tenBoMon = reader["TenBoMon"].ToString() ?? "";

                            list.Add(new ReportModel
                            {
                                TenKhachHang = reader["TenKhachHang"].ToString() ?? "Khách Lẻ",
                                TenSan = $"[{tenBoMon}] {reader["TenSan"]}",
                                NgayDat = Convert.ToDateTime(reader["NgayDat"]),
                                KhungGio = $"{tuGio:hh\\:mm} - {denGio:hh\\:mm}",
                                ThanhTien = tien
                            });

                            tongDoanhThu += tien;
                            tongCa++;
                            if (thongKeMon.ContainsKey(tenBoMon)) thongKeMon[tenBoMon]++;
                            else thongKeMon.Add(tenBoMon, 1);
                        }
                    }
                }
            }

            dgDoanhThu.ItemsSource = list.OrderByDescending(x => x.NgayDat).ToList();

            // Cập nhật lên các thẻ Dashboard
            txtTongDoanhThu.Text = $"{tongDoanhThu:N0} đ";
            txtTongCa.Text = tongCa.ToString();
            txtMonHot.Text = thongKeMon.Count > 0 ? thongKeMon.OrderByDescending(x => x.Value).First().Key : "Trống";
        }

        private void btnLoc_Click(object sender, RoutedEventArgs e) { LoadDoanhThu(); }
    }
}