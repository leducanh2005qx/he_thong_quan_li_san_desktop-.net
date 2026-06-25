using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using quanlisan.Models;
using quanlisan.Services;

namespace quanlisan.Views
{
    public partial class ViewPitchView : UserControl
    {
        private readonly PitchService _pitchService;

        public ViewPitchView()
        {
            InitializeComponent();
            _pitchService = new PitchService();
            LoadPitchGrid();
        }

        public void LoadPitchGrid()
        {
            try
            {
                List<PitchGridModel> data = _pitchService.GetPitchesForGrid();
                lstPitches.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi bốc dữ liệu sân từ SQL Server: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Đổi sang xử lý MouseDown kiểm tra ClickCount = 2 để tương thích 100% với XAML mới
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                Border border = sender as Border;
                if (border != null)
                {
                    PitchGridModel selectedPitch = border.DataContext as PitchGridModel;
                    if (selectedPitch != null)
                    {
                        if (selectedPitch.MauSacTrangThai == "#E74C3C")
                        {
                            MessageBox.Show("Sân này hiện đang bận. Vui lòng chọn ca hoặc sân trống khác!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        BookingWindow bookingWin = new BookingWindow(
                            selectedPitch.MaSan,
                            selectedPitch.TenSan,
                            selectedPitch.LoaiSan,
                            selectedPitch.GiaThueTheoGio.ToString()
                        );

                        bool? result = bookingWin.ShowDialog();
                        LoadPitchGrid();
                    }
                }
            }
        }
    }
}