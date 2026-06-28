using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace quanlisan.Views
{
    public partial class BookingWindow : Window
    {
        private string _maSan;
        private DateTime _ngayDat;
        private decimal _giaGocTheoGio;
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public BookingWindow(string maSan, string tenSan, string giaInfo, DateTime ngayDat, string gioBD, string gioKT)
        {
            InitializeComponent();
            _maSan = maSan;
            _ngayDat = ngayDat;

            txtHeaderSan.Text = $"SÂN: {maSan} - {tenSan}";
            txtHeaderGia.Text = $"Ngày đá: {ngayDat:dd/MM/yyyy} | Khung giờ: {gioBD} - {gioKT}";
            txtGioBatDau.Text = gioBD;
            txtGioKetThuc.Text = gioKT;

            _giaGocTheoGio = ExtractPrice(giaInfo);
            TinhToanTongTienRealTime();
        }

        private decimal ExtractPrice(string text)
        {
            try
            {
                return decimal.Parse(text.Replace("Đơn giá gốc:", "").Replace("đ/h", "").Replace(",", "").Replace(".", "").Trim());
            }
            catch
            {
                return 300000;
            }
        }

        // ======================================================================
        // MỚI THÊM: Hàm chọc xuống SQL lấy giá động (Giữ nguyên cấu trúc cũ, nếu lỗi tự fallback về giá tĩnh)
        // ======================================================================
        private decimal LayTienSanGiaDong(DateTime ngayDat, TimeSpan t1, TimeSpan t2, decimal giaGoc)
        {
            double tongGio = (t2 - t1).TotalHours;
            if (tongGio < 0) tongGio += 24;
            int soBlock = (int)Math.Ceiling(tongGio * 2);

            decimal ketQua = (decimal)tongGio * giaGoc;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT dbo.fn_TinhTienSanDong(@NgayDat, @GioBatDau, @SoBlock, @GiaGoc)", conn))
                    {
                        cmd.Parameters.AddWithValue("@NgayDat", ngayDat.Date);
                        cmd.Parameters.AddWithValue("@GioBatDau", t1);
                        cmd.Parameters.AddWithValue("@SoBlock", soBlock);
                        cmd.Parameters.AddWithValue("@GiaGoc", giaGoc);

                        conn.Open();
                        var obj = cmd.ExecuteScalar();
                        if (obj != null && obj != DBNull.Value)
                        {
                            ketQua = Convert.ToDecimal(obj);
                        }
                    }
                }
            }
            catch { } // Lỗi mạng thì vẫn trả về giá gốc tính tĩnh, không bị sập phần mềm
            return ketQua;
        }

        private void TinhToanTongTienRealTime()
        {
            if (txtGioBatDau == null || txtGioKetThuc == null || string.IsNullOrEmpty(txtGioBatDau.Text) || string.IsNullOrEmpty(txtGioKetThuc.Text))
                return;

            if (!TimeSpan.TryParse(txtGioBatDau.Text, out TimeSpan t1) || !TimeSpan.TryParse(txtGioKetThuc.Text, out TimeSpan t2))
                return;

            double tongGio = (t2 - t1).TotalHours;

            // XỬ LÝ CHỐNG ÂM TIỀN KHI CA ĐÁ VẮT QUA NỬA ĐÊM
            if (tongGio < 0)
            {
                tongGio += 24;
            }

            if (tongGio <= 0) return;

            // ĐÃ SỬA CHỖ NÀY: Gọi hàm SQL thay cho phép nhân tĩnh
            decimal tienSan = LayTienSanGiaDong(_ngayDat, t1, t2, _giaGocTheoGio);

            // Tính chiết khấu hợp đồng
            if (cboLoaiLich.SelectedIndex == 1)
                tienSan *= 0.9m;
            else if (cboLoaiLich.SelectedIndex == 2)
                tienSan *= 0.8m;
            else if (cboLoaiLich.SelectedIndex == 3)
                tienSan = 0;

            txtTongTien.Text = $"{tienSan:N0} đ";
        }

        private void txtSoDienThoai_TextChanged(object sender, TextChangedEventArgs e)
        {
            string sdt = txtSoDienThoai.Text.Trim();
            if (sdt.Length >= 9)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT TenKhachHang FROM Customers WHERE PhoneNumber = @Sdt", conn))
                    {
                        cmd.Parameters.AddWithValue("@Sdt", sdt);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            txtTenKhachHang.Text = result.ToString();
                    }
                }
            }
        }

        private void cboLoaiLich_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboLoaiLich.SelectedIndex == 3)
            {
                txtTenKhachHang.Text = "NỘI BỘ KHÓA SÂN";
                txtSoDienThoai.Text = "N/A";
                txtTenKhachHang.IsEnabled = txtSoDienThoai.IsEnabled = false;

                // Ẩn ô tiền cọc khi khóa sân
                if (txtTienCoc != null)
                {
                    txtTienCoc.Text = "0";
                    txtTienCoc.IsEnabled = false;
                }
            }
            else if (txtTenKhachHang != null)
            {
                txtTenKhachHang.IsEnabled = txtSoDienThoai.IsEnabled = true;
                if (txtTienCoc != null) txtTienCoc.IsEnabled = true;

                if (txtTenKhachHang.Text == "NỘI BỘ KHÓA SÂN") txtTenKhachHang.Clear();
                if (txtSoDienThoai.Text == "N/A") txtSoDienThoai.Clear();
            }
            TinhToanTongTienRealTime();
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text) && cboLoaiLich.SelectedIndex != 3)
            {
                MessageBox.Show("Vui lòng điền tên khách hàng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TimeSpan.TryParse(txtGioBatDau.Text, out TimeSpan t1) || !TimeSpan.TryParse(txtGioKetThuc.Text, out TimeSpan t2))
            {
                MessageBox.Show("Khung giờ không đúng định dạng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ĐỌC TIỀN CỌC TRƯỚC KHI LƯU
            if (!decimal.TryParse(txtTienCoc.Text, out decimal tienCoc))
            {
                tienCoc = 0;
            }

            // Chặn đặt sân trong quá khứ
            DateTime thoiDiemDatCa = _ngayDat.Date.Add(t1);
            if (thoiDiemDatCa < DateTime.Now)
            {
                MessageBox.Show("Không thể thực hiện thao tác đặt lịch/khóa ca cho khung giờ trong quá khứ!", "Cảnh Báo Lịch Trình", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Đồng bộ thông tin khách hàng vào CRM
            if (cboLoaiLich.SelectedIndex != 3)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"IF NOT EXISTS (SELECT 1 FROM Customers WHERE PhoneNumber = @Sdt) INSERT INTO Customers (PhoneNumber, TenKhachHang) VALUES (@Sdt, @Ten) ELSE UPDATE Customers SET TenKhachHang = @Ten WHERE PhoneNumber = @Sdt", conn))
                    {
                        cmd.Parameters.AddWithValue("@Sdt", txtSoDienThoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@Ten", txtTenKhachHang.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            int soTuanLap = cboLoaiLich.SelectedIndex == 1 ? 4 : cboLoaiLich.SelectedIndex == 2 ? 52 : 1;
            string loaiLichStr = cboLoaiLich.SelectedIndex == 3 ? "Locked" : cboLoaiLich.SelectedIndex == 0 ? "Booked" : "Fixed";
            string chuoiId = Guid.NewGuid().ToString();

            double tongGio = (t2 - t1).TotalHours;
            if (tongGio < 0) tongGio += 24;

            // ĐÃ SỬA CHỖ NÀY: Gọi hàm SQL thay cho phép nhân tĩnh khi lưu database
            decimal tienSanMoiCa = LayTienSanGiaDong(_ngayDat, t1, t2, _giaGocTheoGio);

            if (loaiLichStr == "Fixed" && soTuanLap == 4) tienSanMoiCa *= 0.9m;
            if (loaiLichStr == "Fixed" && soTuanLap == 52) tienSanMoiCa *= 0.8m;
            if (loaiLichStr == "Locked") tienSanMoiCa = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                for (int i = 0; i < soTuanLap; i++)
                {
                    DateTime ngayChay = _ngayDat.AddDays(i * 7);

                    // Kiểm tra trùng lịch dưới SQL
                    string checkSql = "SELECT COUNT(*) FROM DatSans WHERE MaSan = @MaSan AND NgayDat = @Ngay AND TrangThai = 'Approved' AND ((@GioBD >= GioBatDau AND @GioBD < GioKetThuc) OR (@GioKT > GioBatDau AND @GioKT <= GioKetThuc))";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaSan", _maSan);
                        cmdCheck.Parameters.AddWithValue("@Ngay", ngayChay.Date);
                        cmdCheck.Parameters.AddWithValue("@GioBD", t1);
                        cmdCheck.Parameters.AddWithValue("@GioKT", t2);

                        if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show($"Trùng lịch ngày {ngayChay:dd/MM/yyyy}! Hệ thống tự động bỏ qua ca này.", "Trùng Lịch", MessageBoxButton.OK, MessageBoxImage.Warning);
                            continue;
                        }
                    }

                    // Lưu Tiền Cọc vào Database
                    string insSql = "INSERT INTO DatSans (MaSan, TenKhachHang, SoDienThoai, NgayDat, GioBatDau, GioKetThuc, LoaiLịch, TongTienSan, TienCoc, ChuoiLichId) VALUES (@MaSan, @Ten, @Sdt, @Ngay, @GioBD, @GioKT, @Loai, @Tien, @Coc, @ChuoiId)";
                    using (SqlCommand cmdIns = new SqlCommand(insSql, conn))
                    {
                        cmdIns.Parameters.AddWithValue("@MaSan", _maSan);
                        cmdIns.Parameters.AddWithValue("@Ten", txtTenKhachHang.Text.Trim());
                        cmdIns.Parameters.AddWithValue("@Sdt", txtSoDienThoai.Text.Trim());
                        cmdIns.Parameters.AddWithValue("@Ngay", ngayChay.Date);
                        cmdIns.Parameters.AddWithValue("@GioBD", t1);
                        cmdIns.Parameters.AddWithValue("@GioKT", t2);
                        cmdIns.Parameters.AddWithValue("@Loai", loaiLichStr);
                        cmdIns.Parameters.AddWithValue("@Tien", tienSanMoiCa);
                        cmdIns.Parameters.AddWithValue("@Coc", tienCoc);
                        cmdIns.Parameters.AddWithValue("@ChuoiId", loaiLichStr == "Fixed" ? chuoiId : (object)DBNull.Value);

                        cmdIns.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("Đã đồng bộ lưu lịch lên hệ thống cơ sở dữ liệu thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }
    }
}