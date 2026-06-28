using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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

        // Danh sách gốc từ bảng Services dùng để tìm kiếm nhanh bộ lọc
        private List<ServiceItem> _allDoUong = new List<ServiceItem>();
        private List<ServiceItem> _allDoThue = new List<ServiceItem>();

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
            _allDoUong.Clear();
            _allDoThue.Clear();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenDichVu, GiaTien FROM Services", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var item = new ServiceItem
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            TenDichVu = r["TenDichVu"].ToString(),
                            GiaTien = Convert.ToDecimal(r["GiaTien"])
                        };

                        string nameLower = item.TenDichVu.ToLower();
                        if (nameLower.Contains("vợt") || nameLower.Contains("bóng") || nameLower.Contains("áo") || nameLower.Contains("giày") || nameLower.Contains("thuê") || nameLower.Contains("lưới") || nameLower.Contains("bib"))
                        {
                            _allDoThue.Add(item);
                        }
                        else
                        {
                            _allDoUong.Add(item);
                        }
                    }
                }
            }
            cboDoUong.ItemsSource = new List<ServiceItem>(_allDoUong);
            cboDoThue.ItemsSource = new List<ServiceItem>(_allDoThue);
        }

        private void LoadOrderedServices()
        {
            _tienDichVu = 0;
            List<OrderedServiceItem> list = new List<OrderedServiceItem>();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                // ĐÃ SỬA: Bổ sung ISNULL(s.GiaDenBu, 0) để lấy giá đền bù từ kho lên tính toán
                string query = @"SELECT bs.Id, s.TenDichVu, bs.SoLuong, bs.GiaThoiDiemBan, 
                                        ISNULL(bs.TrangThai, 0) as TrangThai, 
                                        ISNULL(s.GiaDenBu, 0) as GiaDenBu 
                                 FROM BookingServices bs 
                                 JOIN Services s ON bs.ServiceId = s.Id 
                                 WHERE bs.BookingId = @BId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BId", _bookingId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["Id"]);
                            int sl = Convert.ToInt32(r["SoLuong"]);
                            decimal gia = Convert.ToDecimal(r["GiaThoiDiemBan"]);
                            int slHong = Convert.ToInt32(r["TrangThai"]); // Số lượng hỏng đồ
                            decimal giaDenBu = Convert.ToDecimal(r["GiaDenBu"]); // Giá đền bù cấu hình trong kho

                            // ĐÃ SỬA: Tính tiền chuẩn xác = Tiền gốc mượn đồ + (Số lượng hỏng * Đơn giá phạt đền bù)
                            decimal thanhTien = (sl * gia) + (slHong * giaDenBu);
                            _tienDichVu += thanhTien;

                            list.Add(new OrderedServiceItem
                            {
                                Id = id,
                                TenDichVu = r["TenDichVu"].ToString(),
                                SoLuong = sl,
                                GiaThoiDiemBan = gia,
                                TrangThaiHongHoc = slHong,
                                ThanhTien = thanhTien
                            });
                        }
                    }
                }
            }

            dgOrderedServices.ItemsSource = list;
            txtTienDichVu.Text = $"{_tienDichVu:N0} đ";

            // LOGIC BẪY CHỐNG TIỀN CỌC ÂM ĐỔI MÀU XANH/ĐỎ
            decimal tongPhaiThu = (_tienSan + _tienDichVu) - _tienCoc;

            if (tongPhaiThu >= 0)
            {
                lblTitlePhaiThu.Text = "TỔNG PHẢI THU:";
                txtTongPhaiThu.Text = $"{tongPhaiThu:N0} đ";
                txtTongPhaiThu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C"));
            }
            else
            {
                lblTitlePhaiThu.Text = "TIỀN TRẢ LẠI KHÁCH:";
                txtTongPhaiThu.Text = $"{Math.Abs(tongPhaiThu):N0} đ";
                txtTongPhaiThu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ECC71"));
            }
        }

        // BIẾN THIÊN TÌM KIẾM ĐỒ UỐNG REAL-TIME
        private void txtTimKiemDoUong_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtTimKiemDoUong.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filter))
            {
                cboDoUong.ItemsSource = new List<ServiceItem>(_allDoUong);
            }
            else
            {
                var filtered = _allDoUong.FindAll(x => x.TenDichVu.ToLower().Contains(filter));
                cboDoUong.ItemsSource = filtered;
            }
            if (cboDoUong.Items.Count > 0) cboDoUong.SelectedIndex = 0;
        }

        // BIẾN THIÊN TÌM KIẾM ĐỒ THUÊ REAL-TIME
        private void txtTimKiemDoThue_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtTimKiemDoThue.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filter))
            {
                cboDoThue.ItemsSource = new List<ServiceItem>(_allDoThue);
            }
            else
            {
                var filtered = _allDoThue.FindAll(x => x.TenDichVu.ToLower().Contains(filter));
                cboDoThue.ItemsSource = filtered;
            }
            if (cboDoThue.Items.Count > 0) cboDoThue.SelectedIndex = 0;
        }

        // ĐIỀU KHIỂN BỘ NÚT SỐ LƯỢNG CHO KHỐI THÊM MỚI
        private void btnGiamSoLuong_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtSoLuongDoUong.Text, out int sl) && sl > 1)
                txtSoLuongDoUong.Text = (sl - 1).ToString();
        }

        private void btnTangSoLuong_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtSoLuongDoUong.Text, out int sl))
                txtSoLuongDoUong.Text = (sl + 1).ToString();
        }

        private void btnGiamSoLuongThue_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtSoLuongDoThue.Text, out int sl) && sl > 1)
                txtSoLuongDoThue.Text = (sl - 1).ToString();
        }

        private void btnTangSoLuongThue_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtSoLuongDoThue.Text, out int sl))
                txtSoLuongDoThue.Text = (sl + 1).ToString();
        }

        // NÚT BẤM THÊM ĐỒ UỐNG
        private void btnAddDoUong_Click(object sender, RoutedEventArgs e)
        {
            if (cboDoUong.SelectedItem == null || !int.TryParse(txtSoLuongDoUong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Vui lòng chọn đồ uống!", "Thông báo"); return;
            }
            var selectedSvc = cboDoUong.SelectedItem as ServiceItem;
            ExecuteInsertService(selectedSvc.Id, sl, selectedSvc.GiaTien);
            txtSoLuongDoUong.Text = "1";
            txtTimKiemDoUong.Clear();
        }

        // NÚT BẤM THÊM ĐỒ THUÊ
        private void btnAddDoThue_Click(object sender, RoutedEventArgs e)
        {
            if (cboDoThue.SelectedItem == null || !int.TryParse(txtSoLuongDoThue.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Vui lòng chọn trang thiết bị thuê!", "Thông báo"); return;
            }
            var selectedSvc = cboDoThue.SelectedItem as ServiceItem;
            ExecuteInsertService(selectedSvc.Id, sl, selectedSvc.GiaTien);
            txtSoLuongDoThue.Text = "1";
            txtTimKiemDoThue.Clear();
        }

        private void ExecuteInsertService(int serviceId, int soLuong, decimal giaGoc)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string checkSql = "SELECT Id, SoLuong FROM BookingServices WHERE BookingId = @BId AND ServiceId = @SId AND ISNULL(TrangThai, 0) = 0";
                using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@BId", _bookingId);
                    cmdCheck.Parameters.AddWithValue("@SId", serviceId);
                    using (SqlDataReader r = cmdCheck.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            int currentId = Convert.ToInt32(r["Id"]);
                            int newSl = Convert.ToInt32(r["SoLuong"]) + soLuong;
                            r.Close();

                            using (SqlCommand cmdUp = new SqlCommand("UPDATE BookingServices SET SoLuong = @Sl WHERE Id = @Id", conn))
                            {
                                cmdUp.Parameters.AddWithValue("@Sl", newSl);
                                cmdUp.Parameters.AddWithValue("@Id", currentId);
                                cmdUp.ExecuteNonQuery();
                            }
                            LoadOrderedServices();
                            return;
                        }
                    }
                }

                using (SqlCommand cmd = new SqlCommand("INSERT INTO BookingServices (BookingId, ServiceId, SoLuong, GiaThoiDiemBan, TrangThai) VALUES (@BId, @SId, @Sl, @Gia, 0)", conn))
                {
                    cmd.Parameters.AddWithValue("@BId", _bookingId);
                    cmd.Parameters.AddWithValue("@SId", serviceId);
                    cmd.Parameters.AddWithValue("@Sl", soLuong);
                    cmd.Parameters.AddWithValue("@Gia", giaGoc);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrderedServices();
        }

        // ======================================================================
        // ĐIỀU KHIỂN TĂNG / GIẢM SỐ LƯỢNG TRÊN LƯỚI (LỖI 2: GIẢM VỀ 0 -> TỰ XÓA)
        // ======================================================================
        private void btnGiamSoLuongTrenLuoi_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is OrderedServiceItem item)
            {
                if (item.SoLuong > 1)
                {
                    int newSl = item.SoLuong - 1;
                    // Bẫy lỗi: Khi giảm số lượng mượn, nếu SL hỏng đang cao hơn thì phải co SL hỏng bằng SL mượn mới
                    int newSlHong = item.TrangThaiHongHoc;
                    if (newSlHong > newSl) newSlHong = newSl;

                    UpdateServiceQuantityAndDamage(item.Id, newSl, newSlHong);
                }
                else
                {
                    // Nếu số lượng bằng 1 mà cố tình ấn nút giảm tiếp (về 0) -> Xóa hẳn dòng dịch vụ
                    ExecuteDeleteRow(item.Id);
                }
            }
        }

        private void btnTangSoLuongTrenLuoi_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is OrderedServiceItem item)
            {
                UpdateServiceQuantityAndDamage(item.Id, item.SoLuong + 1, item.TrangThaiHongHoc);
            }
        }

        private void UpdateServiceQuantityAndDamage(int id, int updatedSl, int updatedSlHong)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE BookingServices SET SoLuong = @Sl, TrangThai = @TrangThai WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Sl", updatedSl);
                    cmd.Parameters.AddWithValue("@TrangThai", updatedSlHong);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrderedServices();
        }

        // ======================================================================
        // ĐIỀU KHIỂN TĂNG / GIẢM SỐ LƯỢNG HỎNG TRÊN LƯỚI 
        // ======================================================================
        private void btnGiamSlHong_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is OrderedServiceItem item && item.TrangThaiHongHoc > 0)
            {
                UpdateDamageOnly(item.Id, item.TrangThaiHongHoc - 1);
            }
        }

        private void btnTangSlHong_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is OrderedServiceItem item)
            {
                // Bẫy điều kiện: Số lượng đồ báo hỏng không được vượt quá số lượng đồ đã mượn
                if (item.TrangThaiHongHoc < item.SoLuong)
                {
                    UpdateDamageOnly(item.Id, item.TrangThaiHongHoc + 1);
                }
                else
                {
                    MessageBox.Show("Số lượng đồ hỏng không thể vượt quá số lượng mượn hiện tại trong bill!", "Lưu ý", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void UpdateDamageOnly(int id, int updatedSlHong)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE BookingServices SET TrangThai = @TrangThai WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", updatedSlHong);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrderedServices();
        }

        // ======================================================================
        // LỆNH XÓA DỊCH VỤ TRỰC TIẾP TRÊN LƯỚI 
        // ======================================================================
        private void btnXoaDichVuTrenLuoi_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is OrderedServiceItem item)
            {
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa bỏ hoàn toàn dịch vụ [{item.TenDichVu}] ra khỏi ca đặt này?", "Xác nhận xóa món", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    ExecuteDeleteRow(item.Id);
                }
            }
        }

        private void ExecuteDeleteRow(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM BookingServices WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrderedServices();
        }

        // CÁC NÚT TÁC VỤ HỦY CA VÀ THANH TOÁN QUYẾT TOÁN CUỐI CÙNG 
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

    // Class Model cấu trúc dữ liệu mapping dữ liệu trực quan lên các cột DataGrid
    public class OrderedServiceItem
    {
        public int Id { get; set; }
        public string TenDichVu { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaThoiDiemBan { get; set; }
        public int TrangThaiHongHoc { get; set; }
        public decimal ThanhTien { get; set; }
    }
}