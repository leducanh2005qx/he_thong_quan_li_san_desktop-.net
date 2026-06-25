using System;
using System.Windows;
using System.Windows.Media;
using quanlisan.Views;

namespace quanlisan
{
    public partial class MainWindow : Window
    {
        private ViewPitchView _viewPitchView;
        private ViewCategoryView _viewCategoryView;
        private ViewReportView _viewReportView; // Khai báo thêm màn hình Doanh thu

        public MainWindow()
        {
            InitializeComponent();
            _viewPitchView = new ViewPitchView();
            _viewCategoryView = new ViewCategoryView();
            _viewReportView = new ViewReportView();

            MainContentArea.Content = _viewPitchView;
        }

        private void btnSanBong_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnSanBong.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnSanBong.Foreground = Brushes.White;
            MainContentArea.Content = _viewPitchView;
            _viewPitchView.LoadTimelineData();
        }

        private void btnDanhMuc_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnDanhMuc.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnDanhMuc.Foreground = Brushes.White;
            MainContentArea.Content = _viewCategoryView; // Nạp màn hình Thêm sửa xóa
        }

        private void btnDoanhThu_Click(object sender, RoutedEventArgs e)
        {
            ResetButtonColors();
            btnDoanhThu.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btnDoanhThu.Foreground = Brushes.White;
            MainContentArea.Content = _viewReportView; // Nạp màn hình Doanh thu
            _viewReportView.LoadDoanhThu();
        }

        private void ResetButtonColors()
        {
            btnSanBong.Background = Brushes.Transparent;
            btnSanBong.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
            btnDanhMuc.Background = Brushes.Transparent;
            btnDanhMuc.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
            btnDoanhThu.Background = Brushes.Transparent;
            btnDoanhThu.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
        }
    }
}