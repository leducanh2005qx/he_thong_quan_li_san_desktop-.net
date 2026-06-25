using System;
using System.Windows;
using System.Windows.Media;
using quanlisan.Views;

namespace quanlisan
{
    public partial class MainWindow : Window
    {
        // Khởi tạo sẵn thực thể UserControl sơ đồ lưới sân
        private ViewPitchView _viewPitchView;

        public MainWindow()
        {
            InitializeComponent();

            // Khởi tạo view trạng thái sân thực tế
            _viewPitchView = new ViewPitchView();

            // Mặc định mở ứng dụng lên sẽ nạp ngay màn hình sơ đồ sân vào vùng hiển thị chính
            MainContentArea.Content = _viewPitchView;
        }

        // Sự kiện khi nhấn nút "Trạng Thái Sân Thực Tế"
        private void btnSanBong_Click(object sender, RoutedEventArgs e)
        {
            // Đổi màu làm nổi bật nút đang chọn
            ResetButtonColors();
            btnSanBong.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnSanBong.Foreground = Brushes.White;

            // Nạp lại View vào Content Area và ép tải lại trạng thái từ SQL Server
            MainContentArea.Content = _viewPitchView;
            _viewPitchView.LoadPitchGrid();
        }

        // Hàm hỗ trợ reset màu các nút menu về trạng thái ban đầu
        private void ResetButtonColors()
        {
            btnSanBong.Background = Brushes.Transparent;
            btnSanBong.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));

            btnDoanhThu.Background = Brushes.Transparent;
            btnDoanhThu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
        }

        // Sự kiện xử lý các tính năng phụ chưa làm để tránh crash hệ thống
        private void MenuChuaPhatTrien_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tính năng này nằm trong phân hệ quản lý mở rộng, hiện tại hệ thống tập trung biểu diễn luồng nghiệp vụ 'Trạng thái sân thực tế và đặt ca hộ' theo yêu cầu trọng tâm của Thầy!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}