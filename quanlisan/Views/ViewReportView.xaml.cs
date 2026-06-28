using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

            // Các biến bóc tách dòng tiền chi tiết
            decimal tongTienSan = 0;
            decimal tongTienDoUong = 0;
            decimal tongTienThueDo = 0;
            decimal tongTienDenBu = 0;
            decimal tongDoanhThuGhop = 0;

            List<ReportDetailModel> listReportDetails = new List<ReportDetailModel>();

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

                // ================= TRÍCH XUẤT DOANH THU CHI TIẾT TỪNG CA BÓC TÁCH 3 NGUỒN TIỀN =================
                string sqlDetails = @"
                    SELECT 
                        d.Id,
                        d.NgayDat,
                        d.TenKhachHang,
                        p.TenSan,
                        d.GioBatDau,
                        d.GioKetThuc,
                        d.TongTienSan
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
                            int bookingId = Convert.ToInt32(r["Id"]);
                            DateTime ngay = Convert.ToDateTime(r["NgayDat"]);
                            string khach = r["TenKhachHang"].ToString();
                            string san = r["TenSan"].ToString();
                            TimeSpan bd = (TimeSpan)r["GioBatDau"];
                            TimeSpan kt = (TimeSpan)r["GioKetThuc"];

                            decimal tienSanCa = Convert.ToDecimal(r["TongTienSan"]);
                            tongTienSan += tienSanCa;

                            // Bóc tách chi tiết dịch vụ của ca
                            decimal tienDoUongCa = 0;
                            decimal tienThueDoCa = 0;
                            decimal tienDenBuCa = 0;

                            using (SqlConnection connSub = new SqlConnection(_connStr))
                            {
                                connSub.Open();
                                string sqlSub = @"SELECT bs.SoLuong, bs.GiaThoiDiemBan, ISNULL(bs.TrangThai, 0) as TrangThaiHongHoc, s.LoaiDichVu, ISNULL(s.GiaDenBu, 0) as GiaDenBu 
                                                  FROM BookingServices bs 
                                                  JOIN Services s ON bs.ServiceId = s.Id 
                                                  WHERE bs.BookingId = @BId";
                                using (SqlCommand cmdSub = new SqlCommand(sqlSub, connSub))
                                {
                                    cmdSub.Parameters.AddWithValue("@BId", bookingId);
                                    using (SqlDataReader rSub = cmdSub.ExecuteReader())
                                    {
                                        while (rSub.Read())
                                        {
                                            int sl = Convert.ToInt32(rSub["SoLuong"]);
                                            decimal giaThueBan = Convert.ToDecimal(rSub["GiaThoiDiemBan"]);
                                            int trangThaiHongHoc = Convert.ToInt32(rSub["TrangThaiHongHoc"]);
                                            decimal giaDenBu = Convert.ToDecimal(rSub["GiaDenBu"]);
                                            string loaiDV = rSub["LoaiDichVu"].ToString();

                                            if (loaiDV == "ThueDo")
                                            {
                                                // Tiền thuê = số lượng mượn * đơn giá thuê
                                                decimal tienThueThuan = sl * giaThueBan;
                                                // Tiền đền bù = số lượng hỏng * giá đền bù
                                                decimal tienDenBuThuan = trangThaiHongHoc * giaDenBu;

                                                tienThueDoCa += tienThueThuan;
                                                tienDenBuCa += tienDenBuThuan;

                                                tongTienThueDo += tienThueThuan;
                                                tongTienDenBu += tienDenBuThuan;
                                            }
                                            else
                                            {
                                                decimal tienNuoc = sl * giaThueBan;
                                                tienDoUongCa += tienNuoc;
                                                tongTienDoUong += tienNuoc;
                                            }
                                        }
                                    }
                                }
                            }

                            decimal tongCongCa = tienSanCa + tienDoUongCa + tienThueDoCa + tienDenBuCa;
                            tongDoanhThuGhop += tongCongCa;

                            listReportDetails.Add(new ReportDetailModel
                            {
                                Id = bookingId,
                                NgayDat = ngay,
                                TenKhachHang = string.IsNullOrEmpty(khach) ? "Khách vãng lai" : khach,
                                TenSan = san,
                                KhungGio = $"{bd:hh\\:mm} - {kt:hh\\:mm}",
                                TongTienSan = tienSanCa,
                                TienDoUong = tienDoUongCa,
                                TienThueVaPhat = tienThueDoCa + tienDenBuCa, // Gộp hiển thị trên lưới cột phụ thu
                                TongDoanhThuCa = tongCongCa
                            });
                        }
                    }
                }
            }

            // Đổ dữ liệu lên các thẻ chỉ số KPIs và DataGrid giao diện
            lblTongCa.Text = $"{tongCa} Ca";
            lblBoMonHot.Text = boMonHot;

            // Gán giá trị chi tiết các nguồn tiền
            lblTongTienSan.Text = $"{tongTienSan:N0} đ";
            lblTongTienNuoc.Text = $"{tongTienDoUong:N0} đ";
            lblTongTienThue.Text = $"{tongTienThueDo:N0} đ";
            lblTongTienPhat.Text = $"{tongTienDenBu:N0} đ";

            lblTongDoanhThu.Text = $"{tongDoanhThuGhop:N0} đ";
            dgReport.ItemsSource = listReportDetails;
        }

        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            LoadDoanhThu();
        }

        // ====================================================================
        // SỰ KIỆN NHÁY ĐÚP CHUỘT ĐỂ XEM HÓA ĐƠN CHI TIẾT CỦA CA ĐẤU
        // ====================================================================
        private void dgReport_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgReport.SelectedItem is ReportDetailModel selectedCa)
            {
                ViewBillDetailWindow popUp = new ViewBillDetailWindow(selectedCa.Id, selectedCa.TenKhachHang, selectedCa.TongDoanhThuCa);
                popUp.Owner = Window.GetWindow(this);
                popUp.ShowDialog();
            }
        }
    }

    // Class Model phục vụ hiển thị dữ liệu trên DataGrid
    public class ReportDetailModel
    {
        public int Id { get; set; }
        public DateTime NgayDat { get; set; }
        public string TenKhachHang { get; set; }
        public string TenSan { get; set; }
        public string KhungGio { get; set; }
        public decimal TongTienSan { get; set; }
        public decimal TienDoUong { get; set; }
        public decimal TienThueVaPhat { get; set; }
        public decimal TongDoanhThuCa { get; set; }
    }
}