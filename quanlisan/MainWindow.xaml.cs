using System;
using System.Windows;
using System.Windows.Media;
using quanlisan.Views;

namespace quanlisan
{
    public partial class MainWindow : Window
    {
        // Khai báo các màn hình UserControl
        private ViewPitchView _viewPitchView;
        private ViewCategoryView _viewCategoryView;
        private ViewReportView _viewReportView;
        private ViewServiceView _viewServiceView; // Trang Dịch vụ mới

        public MainWindow()
        {
            InitializeComponent();

            // Khởi tạo các màn hình con trong bộ nhớ
            _viewPitchView = new ViewPitchView();
            _viewCategoryView = new ViewCategoryView();
            _viewReportView = new ViewReportView();
            _viewServiceView = new ViewServiceView();

            // Mặc định lúc mở app lên sẽ hiển thị màn hình Timeline
            MainContentArea.Content = _viewPitchView;
        }

        private void btnSanBong_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnSanBong.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnSanBong.Foreground = Brushes.White;

            MainContentArea.Content = _viewPitchView;
            _viewPitchView.LoadTimelineData(); // Tự động làm mới lưới sân khi quay lại
        }

        private void btnDanhMuc_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnDanhMuc.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnDanhMuc.Foreground = Brushes.White;

            MainContentArea.Content = _viewCategoryView;
        }

        // SỰ KIỆN GỌI MÀN HÌNH QUẢN LÝ DỊCH VỤ POS
        private void btnDichVu_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnDichVu.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnDichVu.Foreground = Brushes.White;

            MainContentArea.Content = _viewServiceView;
            _viewServiceView.LoadData(); // Tự động làm mới danh sách dịch vụ
        }

        private void btnDoanhThu_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnDoanhThu.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnDoanhThu.Foreground = Brushes.White;

            MainContentArea.Content = _viewReportView;
            _viewReportView.LoadDoanhThu(); // Tự động làm mới số liệu báo cáo
        }

        private void ResetButtonColors()
        {
            // Trả toàn bộ nút về màu xám trong suốt khi không được chọn
            btnSanBong.Background = Brushes.Transparent;
            btnSanBong.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));

            btnDanhMuc.Background = Brushes.Transparent;
            btnDanhMuc.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));

            btnDichVu.Background = Brushes.Transparent;
            btnDichVu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));

            btnDoanhThu.Background = Brushes.Transparent;
            btnDoanhThu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
        }
    }
}