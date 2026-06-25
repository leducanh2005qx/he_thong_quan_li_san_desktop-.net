using System;
using System.Data.SqlClient;
using System.Windows;

namespace quanlisan.Views
{
    public partial class BookingWindow : Window
    {
        private readonly DateTime _targetDate;
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public BookingWindow(string maSan, string tenSan, string thongTinGia, DateTime targetDate, string gioBD, string gioKT)
        {
            InitializeComponent();
            _targetDate = targetDate;

            txtMaSan.Text = maSan;
            if (string.IsNullOrEmpty(tenSan) || tenSan == "Sân Đang Chọn") LoadTenSanById(maSan);
            else txtTenSan.Text = tenSan;

            txtGioBatDau.Text = gioBD;
            txtGioKetThuc.Text = gioKT;
            lblNgayXem.Text = $"Ngày xử lý lịch: {targetDate:dd/MM/yyyy}";
        }

        private void LoadTenSanById(string maSan)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT TenSan FROM Pitches WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", maSan);
                    txtTenSan.Text = cmd.ExecuteScalar()?.ToString() ?? "Sân không xác định";
                }
            }
        }

        private bool KiemTraTrungLich(string gioBD, string gioKT)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string checkQuery = @"
                    SELECT COUNT(*) FROM DatSans 
                    WHERE MaSan = @MaSan  AND NgayDat = @NgayDat AND TrangThai = 'Approved'
                      AND NOT (
                          CAST(GioKetThuc AS TIME) <= CAST(@GioBD AS TIME)
                          OR 
                          CAST(GioBatDau AS TIME) >= CAST(@GioKT AS TIME)
                      )";

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSan", txtMaSan.Text);
                    cmd.Parameters.AddWithValue("@NgayDat", _targetDate.Date);
                    cmd.Parameters.AddWithValue("@GioBD", gioBD);
                    cmd.Parameters.AddWithValue("@GioKT", gioKT);

                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        private void ExecutionInsert(string loaiLich, string name, string phone)
        {
            string gioBD = txtGioBatDau.Text.Trim();
            string gioKT = txtGioKetThuc.Text.Trim();

            if (KiemTraTrungLich(gioBD, gioKT))
            {
                MessageBox.Show("Khung giờ này đã bị giao cắt với một lịch đặt hoặc lịch khóa trước đó của sân!", "Xung Đột Lịch Trình", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO DatSans (MaSan, TenKhachHang, SoDienThoai, GioBatDau, GioKetThuc, NgayDat, LoaiLịch) 
                                VALUES (@MaSan, @Ten, @Phone, @GioBD, @GioKT, @Ngay, @Loai)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSan", txtMaSan.Text);
                    cmd.Parameters.AddWithValue("@Ten", string.IsNullOrEmpty(name) ? (object)DBNull.Value : name);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                    cmd.Parameters.AddWithValue("@GioBD", gioBD);
                    cmd.Parameters.AddWithValue("@GioKT", gioKT);
                    cmd.Parameters.AddWithValue("@Ngay", _targetDate.Date);
                    cmd.Parameters.AddWithValue("@Loai", loaiLich);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Ghi nhận lịch thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }

        private void btnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng điền tên khách báo thuê ca!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ExecutionInsert("Booked", txtTenKhachHang.Text.Trim(), txtSoDienThoai.Text.Trim());
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn muốn KHÓA khung giờ này (Nghỉ/Bảo trì)?", "Xác nhận khóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                ExecutionInsert("Locked", "", "");
            }
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}