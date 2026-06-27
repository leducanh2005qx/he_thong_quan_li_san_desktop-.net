using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using quanlisan.Models;

namespace quanlisan.Views
{
    public partial class BookingDetailWindow : Window
    {
        private readonly int _bookingId;
        private decimal _tienSan = 0;
        private decimal _tienCoc = 0;
        private decimal _tienDichVu = 0;
        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public BookingDetailWindow(int bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;
            LoadBookingInfo();
            LoadComboBoxServices();
            LoadOrderedServices();
        }

        private void LoadBookingInfo()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TenKhachHang, NgayDat, GioBatDau, GioKetThuc, TongTienSan, TienCoc FROM DatSans WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", _bookingId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtInfo.Text = $"Khách hàng: {r["TenKhachHang"]} - Ngày: {Convert.ToDateTime(r["NgayDat"]):dd/MM/yyyy} - Khung giờ: {((TimeSpan)r["GioBatDau"]):hh\\:mm} đến {((TimeSpan)r["GioKetThuc"]):hh\\:mm}";
                            _tienSan = Convert.ToDecimal(r["TongTienSan"]);
                            _tienCoc = Convert.ToDecimal(r["TienCoc"]);
                            txtTienSan.Text = $"{_tienSan:N0} đ";
                            txtTienCoc.Text = $"- {_tienCoc:N0} đ";
                        }
                    }
                }
            }
        }

        private void LoadComboBoxServices()
        {
            List<ServiceItem> list = new List<ServiceItem>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenDichVu, GiaTien FROM Services", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(new ServiceItem { Id = Convert.ToInt32(r["Id"]), TenDichVu = r["TenDichVu"].ToString(), GiaTien = Convert.ToDecimal(r["GiaTien"]) });
                }
            }
            cboServices.ItemsSource = list;
        }

        private void LoadOrderedServices()
        {
            _tienDichVu = 0;
            List<dynamic> list = new List<dynamic>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT s.TenDichVu, bs.SoLuong, bs.GiaThoiDiemBan FROM BookingServices bs JOIN Services s ON bs.ServiceId = s.Id WHERE bs.BookingId = @BId", conn))
                {
                    cmd.Parameters.AddWithValue("@BId", _bookingId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int sl = Convert.ToInt32(r["SoLuong"]);
                            decimal gia = Convert.ToDecimal(r["GiaThoiDiemBan"]);
                            decimal thanhTien = sl * gia;
                            _tienDichVu += thanhTien;
                            list.Add(new { TenDichVu = r["TenDichVu"].ToString(), SoLuong = sl, GiaThoiDiemBan = gia, ThanhTien = thanhTien });
                        }
                    }
                }
            }
            dgOrderedServices.ItemsSource = list;
            txtTienDichVu.Text = $"{_tienDichVu:N0} đ";

            decimal tongPhaiThu = (_tienSan + _tienDichVu) - _tienCoc;
            txtTongPhaiThu.Text = $"{tongPhaiThu:N0} đ";
        }

        private void btnAddService_Click(object sender, RoutedEventArgs e)
        {
            if (cboServices.SelectedItem == null || !int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ và số lượng!", "Lỗi"); return;
            }
            var selectedSvc = cboServices.SelectedItem as ServiceItem;

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO BookingServices (BookingId, ServiceId, SoLuong, GiaThoiDiemBan) VALUES (@BId, @SId, @Sl, @Gia)", conn))
                {
                    cmd.Parameters.AddWithValue("@BId", _bookingId);
                    cmd.Parameters.AddWithValue("@SId", selectedSvc.Id);
                    cmd.Parameters.AddWithValue("@Sl", sl);
                    cmd.Parameters.AddWithValue("@Gia", selectedSvc.GiaTien);
                    cmd.ExecuteNonQuery();
                }
            }
            txtSoLuong.Text = "1";
            LoadOrderedServices();
        }

        private void btnCancelBooking_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn hủy ca đặt này?", "Hủy Ca", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM DatSans WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }
                this.DialogResult = true; this.Close();
            }
        }

        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Xác nhận thanh toán và hoàn tất trả sân?", "Thanh Toán", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    // Chuyển trạng thái ca thành Đã Hoàn Thành (không hiển thị trên lưới nữa)
                    using (SqlCommand cmd = new SqlCommand("UPDATE DatSans SET TrangThai = 'Completed' WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thanh toán thành công!", "Hoàn tất");
                this.DialogResult = true; this.Close();
            }
        }
    }
}