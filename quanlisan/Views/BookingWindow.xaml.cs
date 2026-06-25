using System;
using System.Data.SqlClient;
using System.Windows;

namespace quanlisan.Views
{
    public partial class BookingWindow : Window
    {
        private readonly string _maSan;
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HeThongQuanLyDatSanDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public BookingWindow(string maSan, string tenSan, string loaiSan, string giaTien)
        {
            InitializeComponent();
            _maSan = maSan;
            txtTenSan.Text = tenSan;
            txtLoaiSan.Text = loaiSan;
            txtGiaSan.Text = giaTien;
        }

        private void btnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng báo đặt sân!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại của khách!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO DatSans (MaSan, TenKhachHang, SoDienThoai, GioBatDau, GioKetThuc, NgayDat, TrangThai) 
                                    VALUES (@MaSan, @TenKhachHang, @SoDienThoai, @GioBatDau, @GioKetThuc, @NgayDat, @TrangThai)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSan", _maSan);
                        cmd.Parameters.AddWithValue("@TenKhachHang", txtTenKhachHang.Text.Trim());
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@GioBatDau", txtGioBatDau.Text.Trim());
                        cmd.Parameters.AddWithValue("@GioKetThuc", txtGioKetThuc.Text.Trim());
                        cmd.Parameters.AddWithValue("@NgayDat", DateTime.Now.Date);
                        cmd.Parameters.AddWithValue("@TrangThai", "Approved");

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã ghi nhận lịch đặt sân thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi dữ liệu SQL: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}