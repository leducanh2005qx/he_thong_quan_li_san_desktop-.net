using System;
using System.Windows;
using System.Windows.Media;
using quanlisan.Views;

namespace quanlisan
{
    public partial class MainWindow : Window
    {
        private ViewPitchView _viewPitchView;

        public MainWindow()
        {
            InitializeComponent();
            _viewPitchView = new ViewPitchView();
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

        private void ResetButtonColors()
        {
            btnSanBong.Background = Brushes.Transparent;
            btnSanBong.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECF0F1"));
        }

        private void MenuChuaPhatTrien_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tính năng thuộc phân hệ quản lý mở rộng v3.0!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}