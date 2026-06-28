using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using quanlisan.Models;
using quanlisan.Services;

namespace quanlisan.Views
{
    public partial class ViewPitchView : UserControl
    {
        private readonly PitchService _pitchService;
        private string _currentFilter = "";

        // Dùng List int để lưu các vị trí ô đã chọn (thay vì lưu giao diện Border)
        private List<int> _selectedBlockIndices = new List<int>();
        private PitchGridModel _activePitchModel = null;
        private string _activeMaSan = "";
        private decimal _currentGiaTheoGio = 0;

        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewPitchView()
        {
            InitializeComponent();
            _pitchService = new PitchService();
            dpSelectedDate.SelectedDate = DateTime.Now;
            BuildTimelineColumns();
            LoadFilterButtons();
            LoadTimelineData();
        }

        private void BuildTimelineColumns()
        {
            while (dgTimeline.Columns.Count > 2) dgTimeline.Columns.RemoveAt(2);
            TimeSpan baseTime = TimeSpan.FromHours(5);
            for (int i = 0; i < 38; i++)
            {
                TimeSpan t = baseTime + TimeSpan.FromMinutes(i * 30);
                DataGridTemplateColumn col = new DataGridTemplateColumn { Header = t.ToString(@"hh\:mm"), Width = new DataGridLength(50) };
                FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
                borderFactory.SetBinding(Border.BackgroundProperty, new Binding($"CellColors[{i}]"));
                borderFactory.SetValue(Border.BorderThicknessProperty, new Thickness(0.3));
                borderFactory.SetValue(Border.BorderBrushProperty, Brushes.LightGray);
                borderFactory.SetValue(Border.TagProperty, i);
                col.CellTemplate = new DataTemplate { VisualTree = borderFactory };
                dgTimeline.Columns.Add(col);
            }
        }

        public void LoadTimelineData()
        {
            if (dpSelectedDate.SelectedDate == null) return;
            dgTimeline.ItemsSource = null;
            ResetSelection();
            dgTimeline.ItemsSource = _pitchService.GetPitchesTimeline(dpSelectedDate.SelectedDate.Value, _currentFilter);
        }

        private void LoadFilterButtons()
        {
            if (pnlFilterButtons == null) return;
            pnlFilterButtons.Children.Clear();

            Button btnAll = CreateDynamicButton("Tất Cả Sân", "");
            btnAll.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnAll.Foreground = Brushes.White;
            pnlFilterButtons.Children.Add(btnAll);

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TenBoMon FROM Sports", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tenMon = reader["TenBoMon"].ToString() ?? "";
                        string icon = tenMon.ToLower().Contains("bóng đá") ? "⚽ " : tenMon.ToLower().Contains("cầu lông") ? "🏸 " : tenMon.ToLower().Contains("pickleball") ? "🏓 " : tenMon.ToLower().Contains("tennis") ? "🎾 " : "📍 ";
                        pnlFilterButtons.Children.Add(CreateDynamicButton($"{icon}{tenMon}", tenMon));
                    }
                }
            }
        }

        private Button CreateDynamicButton(string text, string filterValue)
        {
            Button btn = new Button { Content = text, Tag = filterValue, Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(0, 0, 8, 5), BorderThickness = new Thickness(0), Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDC3C7")), Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2C3E50")), Cursor = Cursors.Hand };
            btn.Click += DynamicFilter_Click;
            return btn;
        }

        private void DynamicFilter_Click(object sender, RoutedEventArgs e)
        {
            Button clickedBtn = sender as Button;
            if (clickedBtn == null || clickedBtn.Tag == null) return;
            foreach (var child in pnlFilterButtons.Children) { if (child is Button b) { b.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDC3C7")); b.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2C3E50")); } }
            clickedBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            clickedBtn.Foreground = Brushes.White;
            _currentFilter = clickedBtn.Tag.ToString();
            LoadTimelineData();
        }

        private void dgTimeline_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while (dep != null && !(dep is Border)) dep = VisualTreeHelper.GetParent(dep);
            if (dep == null) return;

            Border clickedBorder = dep as Border;
            if (clickedBorder == null || clickedBorder.Tag == null) return;
            int blockIdx = (int)clickedBorder.Tag;

            DataGridRow row = DataGridRow.GetRowContainingElement(clickedBorder);
            if (row == null) return;
            PitchGridModel pitchModel = row.DataContext as PitchGridModel;
            if (pitchModel == null || pitchModel.CellStatuses == null || pitchModel.CellStatuses.Count <= blockIdx) return;

            // ================= 1. XỬ LÝ CLICK VÀO Ô ĐÃ ĐẶT (MỞ TRANG GỌI ĐỒ / THANH TOÁN) =================
            if (pitchModel.CellStatuses[blockIdx] != "Available")
            {
                string status = pitchModel.CellStatuses[blockIdx];
                e.Handled = true;
                if (clickedBorder.IsMouseCaptured) clickedBorder.ReleaseMouseCapture();

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (status == "Locked")
                    {
                        if (MessageBox.Show("Khung giờ này đang bị KHÓA BẢO TRÌ. Bạn có muốn MỞ KHÓA để sân hoạt động bình thường không?", "Xử Lý Mở Khóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            ExecuteDeleteBooking(pitchModel.MaSan, blockIdx);
                    }
                    else
                    {
                        // Truy vấn tìm đúng BookingId (Xử lý mượt cả ca qua đêm)
                        int bookingId = 0;
                        using (SqlConnection conn = new SqlConnection(_connStr))
                        {
                            conn.Open();
                            TimeSpan thoiDiemClick = TimeSpan.FromHours(5) + TimeSpan.FromMinutes(blockIdx * 30);

                            string sql = @"SELECT Id FROM DatSans WHERE MaSan=@MaSan AND NgayDat=@Ngay AND TrangThai='Approved' 
                                           AND ((GioBatDau <= GioKetThuc AND @MocGio >= GioBatDau AND @MocGio < GioKetThuc) 
                                           OR (GioBatDau > GioKetThuc AND (@MocGio >= GioBatDau OR @MocGio < GioKetThuc)))";

                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@MaSan", pitchModel.MaSan);
                                cmd.Parameters.AddWithValue("@Ngay", dpSelectedDate.SelectedDate.Value.Date);
                                cmd.Parameters.AddWithValue("@MocGio", thoiDiemClick);
                                object res = cmd.ExecuteScalar();
                                if (res != null) bookingId = Convert.ToInt32(res);
                            }
                        }

                        if (bookingId > 0)
                        {
                            // Mở trang chi tiết, gọi dịch vụ và thanh toán
                            BookingDetailWindow detailWin = new BookingDetailWindow(bookingId);
                            detailWin.ShowDialog();
                            LoadTimelineData(); // Load lại lưới phòng khi khách vừa trả sân
                        }
                    }
                }), System.Windows.Threading.DispatcherPriority.Background);
                return;
            }

            // ================= 2. THUẬT TOÁN ĐỔI MÀU GỐC & CHẶN CÁCH CA =================
            if (_activePitchModel != null && _activePitchModel.MaSan != pitchModel.MaSan)
            {
                ResetSelection();
            }

            _activePitchModel = pitchModel;
            _activeMaSan = pitchModel.MaSan;
            _currentGiaTheoGio = ExtractPriceFromInfo(pitchModel.ThongTinSan);

            if (_selectedBlockIndices.Contains(blockIdx))
            {
                int minIdx = _selectedBlockIndices.Min();
                int maxIdx = _selectedBlockIndices.Max();

                if (blockIdx == minIdx || blockIdx == maxIdx)
                {
                    _selectedBlockIndices.Remove(blockIdx);
                    pitchModel.UpdateCellColor(blockIdx, "White");
                }
                else
                {
                    MessageBox.Show("Chỉ có thể bỏ chọn từ hai đầu của khoảng thời gian!", "Lưu ý thao tác", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }
            else
            {
                if (_selectedBlockIndices.Count == 0)
                {
                    _selectedBlockIndices.Add(blockIdx);
                    pitchModel.UpdateCellColor(blockIdx, "#3498DB");
                }
                else
                {
                    int minIdx = _selectedBlockIndices.Min();
                    int maxIdx = _selectedBlockIndices.Max();

                    if (blockIdx == minIdx - 1 || blockIdx == maxIdx + 1)
                    {
                        _selectedBlockIndices.Add(blockIdx);
                        pitchModel.UpdateCellColor(blockIdx, "#3498DB");
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn các khung giờ LIỀN KỀ NHAU (không ngắt quãng) để tạo thành một ca đá hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
            }

            if (_selectedBlockIndices.Count == 0) ResetSelection();
            else UpdateSelectionInfo();
        }

        private void ExecuteDeleteBooking(string maSan, int blockIdx)
        {
            TimeSpan thoiDiemClick = TimeSpan.FromHours(5) + TimeSpan.FromMinutes(blockIdx * 30);
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM DatSans WHERE MaSan = @MaSan AND NgayDat = @Ngay AND @MocGio >= GioBatDau AND @MocGio < GioKetThuc", conn))
                {
                    cmd.Parameters.AddWithValue("@MaSan", maSan);
                    cmd.Parameters.AddWithValue("@Ngay", dpSelectedDate.SelectedDate.Value.Date);
                    cmd.Parameters.AddWithValue("@MocGio", thoiDiemClick);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Đã giải phóng khung giờ sân thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadTimelineData();
        }

        private void ResetSelection()
        {
            if (_activePitchModel != null)
            {
                foreach (int idx in _selectedBlockIndices)
                {
                    _activePitchModel.UpdateCellColor(idx, "White");
                }
            }

            _selectedBlockIndices.Clear();
            _activePitchModel = null;
            _activeMaSan = "";
            _currentGiaTheoGio = 0;
            UpdateSelectionInfo();
        }

        private decimal ExtractPriceFromInfo(string info)
        {
            try { return decimal.Parse(info.Split('-')[1].Replace("đ/h", "").Replace(",", "").Replace(".", "").Trim()); } catch { return 0; }
        }

        // ======================================================================
        // ĐÃ SỬA: Hàm tính tiền tạm tính chuẩn Real-time kết nối SQL áp dụng giá động
        // ======================================================================
        private void UpdateSelectionInfo()
        {
            if (_selectedBlockIndices.Count == 0)
            {
                lblSelectionInfo.Text = "Đã chọn: Chưa chọn ô nào";
                return;
            }

            int minIdx = _selectedBlockIndices.Min();

            TimeSpan baseTime = TimeSpan.FromHours(5);
            TimeSpan startTime = baseTime + TimeSpan.FromMinutes(minIdx * 30);

            double totalHours = _selectedBlockIndices.Count * 0.5;
            TimeSpan endTime = startTime + TimeSpan.FromHours(totalHours);

            string sStr = startTime.ToString(@"hh\:mm");
            string eStr = endTime.ToString(@"hh\:mm");

            decimal tongTienTamTinh = 0;

            // Chọc thẳng xuống SQL lấy giá động theo số ô quét thực tế, đồng bộ với Form đặt lịch
            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT dbo.fn_TinhTienSanDong(@NgayDat, @GioBatDau, @SoBlock, @GiaGoc)", conn))
                    {
                        cmd.Parameters.AddWithValue("@NgayDat", dpSelectedDate.SelectedDate.Value.Date);
                        cmd.Parameters.AddWithValue("@GioBatDau", startTime);
                        cmd.Parameters.AddWithValue("@SoBlock", _selectedBlockIndices.Count);
                        cmd.Parameters.AddWithValue("@GiaGoc", _currentGiaTheoGio);

                        conn.Open();
                        var obj = cmd.ExecuteScalar();
                        if (obj != null && obj != DBNull.Value)
                        {
                            tongTienTamTinh = Convert.ToDecimal(obj);
                        }
                    }
                }
            }
            catch
            {
                // Fallback nếu có sự cố SQL kết nối thì tính tạm tính tĩnh để không sập app
                tongTienTamTinh = (decimal)totalHours * _currentGiaTheoGio;
            }

            lblSelectionInfo.Text = $"Đã chọn: {sStr} - {eStr} ({totalHours} giờ) | Tạm tính: {tongTienTamTinh:N0} đ";
        }

        private void btnDatLịchCa_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedBlockIndices.Count == 0 || dpSelectedDate.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng click chuột chọn ô trống trên biểu đồ timeline để tạo ca!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int minIdx = _selectedBlockIndices.Min();

            TimeSpan baseTime = TimeSpan.FromHours(5);
            TimeSpan startTime = baseTime + TimeSpan.FromMinutes(minIdx * 30);
            TimeSpan endTime = startTime + TimeSpan.FromHours(_selectedBlockIndices.Count * 0.5);

            string sStr = startTime.ToString(@"hh\:mm");
            string eStr = endTime.ToString(@"hh\:mm");

            BookingWindow bookingWin = new BookingWindow(
                _activeMaSan,
                "Sân Đang Chọn",
                $"Đơn giá gốc: {_currentGiaTheoGio:N0}đ/h",
                dpSelectedDate.SelectedDate.Value,
                sStr,
                eStr
            );

            bookingWin.ShowDialog();
            LoadTimelineData();
        }

        private void dpSelectedDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) { LoadTimelineData(); }
    }
}   