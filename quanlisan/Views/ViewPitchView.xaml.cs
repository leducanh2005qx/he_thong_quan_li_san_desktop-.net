using quanlisan.Models;
using quanlisan.Services;
using quanlisan.Views;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace quanlisan.Views
{
    public partial class ViewPitchView : UserControl
    {
        private readonly PitchService _pitchService;
        private string _currentFilter = "";

        private static readonly Brush _selectedBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB"));
        private List<Border> _selectedBorders = new List<Border>();
        private string _activeMaSan = "";
        private int _startBlockIdx = -1;
        private int _endBlockIdx = -1;

        private decimal _currentGiaTheoGio = 0;

        public ViewPitchView()
        {
            InitializeComponent();
            _pitchService = new PitchService();
            dpSelectedDate.SelectedDate = DateTime.Now;
            BuildTimelineColumns();
            LoadTimelineData();
        }

        private void BuildTimelineColumns()
        {
            dgTimeline.Columns.Clear();

            dgTimeline.Columns.Add(new DataGridTextColumn { Header = "TÊN SÂN", Binding = new Binding("TenSan"), Width = 110, FontWeight = FontWeights.Bold });
            dgTimeline.Columns.Add(new DataGridTextColumn { Header = "THÔNG TIN CHI TIẾT", Binding = new Binding("ThongTinSan"), Width = 160 });

            TimeSpan baseTime = TimeSpan.FromHours(5);
            for (int i = 0; i < 38; i++)
            {
                TimeSpan t = baseTime + TimeSpan.FromMinutes(i * 30);
                string headerStr = t.ToString(@"hh\:mm");

                DataGridTemplateColumn col = new DataGridTemplateColumn();
                col.Header = headerStr;
                col.Width = new DataGridLength(50);

                FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
                Binding colorBinding = new Binding($"CellColors[{i}]");
                borderFactory.SetBinding(Border.BackgroundProperty, colorBinding);
                borderFactory.SetValue(Border.BorderThicknessProperty, new Thickness(0.3));
                borderFactory.SetValue(Border.BorderBrushProperty, Brushes.LightGray);
                borderFactory.SetValue(Border.TagProperty, i);

                DataTemplate template = new DataTemplate();
                template.VisualTree = borderFactory;
                col.CellTemplate = template;

                dgTimeline.Columns.Add(col);
            }
        }

        public void LoadTimelineData()
        {
            if (dpSelectedDate.SelectedDate == null) return;
            DateTime targetDate = dpSelectedDate.SelectedDate.Value;

            dgTimeline.ItemsSource = null;
            ResetSelection();

            List<PitchGridModel> data = _pitchService.GetPitchesTimeline(targetDate, _currentFilter);
            dgTimeline.ItemsSource = data;
        }

        private void dgTimeline_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is Border))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (dep == null) return;
            Border clickedBorder = (Border)dep;
            if (clickedBorder.Tag == null) return;

            int blockIdx = (int)clickedBorder.Tag;

            DataGridRow row = DataGridRow.GetRowContainingElement(clickedBorder);
            if (row == null) return;
            PitchGridModel pitchModel = row.DataContext as PitchGridModel;
            if (pitchModel == null) return;

            if (pitchModel.CellColors[blockIdx] != "White")
            {
                return;
            }

            if (clickedBorder.Background == _selectedBrush)
            {
                ResetSelection();
                return;
            }

            if (string.IsNullOrEmpty(_activeMaSan))
            {
                _activeMaSan = pitchModel.MaSan;
                _startBlockIdx = _endBlockIdx = blockIdx;
                clickedBorder.Background = _selectedBrush;
                _selectedBorders.Add(clickedBorder);

                _currentGiaTheoGio = ExtractPriceFromInfo(pitchModel.ThongTinSan);
            }
            else
            {
                if (pitchModel.MaSan != _activeMaSan || (blockIdx != _endBlockIdx + 1))
                {
                    ResetSelection();
                    _activeMaSan = pitchModel.MaSan;
                    _startBlockIdx = _endBlockIdx = blockIdx;
                    clickedBorder.Background = _selectedBrush;
                    _selectedBorders.Add(clickedBorder);
                    _currentGiaTheoGio = ExtractPriceFromInfo(pitchModel.ThongTinSan);
                }
                else
                {
                    _endBlockIdx = blockIdx;
                    clickedBorder.Background = _selectedBrush;
                    _selectedBorders.Add(clickedBorder);
                }
            }

            UpdateSelectionInfo();
        }

        private void ResetSelection()
        {
            foreach (var b in _selectedBorders) b.Background = Brushes.White;
            _selectedBorders.Clear();
            _activeMaSan = "";
            _startBlockIdx = -1;
            _endBlockIdx = -1;
            _currentGiaTheoGio = 0;
            UpdateSelectionInfo();
        }

        private decimal ExtractPriceFromInfo(string info)
        {
            try
            {
                if (string.IsNullOrEmpty(info) || !info.Contains("-")) return 0;
                string pricePart = info.Split('-')[1].Replace("đ/h", "").Replace(",", "").Replace(".", "").Trim();
                return decimal.Parse(pricePart);
            }
            catch
            {
                return 0;
            }
        }

        private void UpdateSelectionInfo()
        {
            if (_startBlockIdx == -1)
            {
                lblSelectionInfo.Text = "Đã chọn: Chưa chọn ô nào";
                return;
            }

            TimeSpan baseTime = TimeSpan.FromHours(5);
            TimeSpan startTime = baseTime + TimeSpan.FromMinutes(_startBlockIdx * 30);
            TimeSpan endTime = baseTime + TimeSpan.FromMinutes((_endBlockIdx + 1) * 30);

            int totalBlocks = (_endBlockIdx - _startBlockIdx) + 1;
            double totalHours = totalBlocks * 0.5;

            decimal tongTienTamTinh = (decimal)totalHours * _currentGiaTheoGio;

            // FIX LỖI CS1009
            lblSelectionInfo.Text = $"Đã chọn: {startTime.ToString(@"hh\:mm")} - {endTime.ToString(@"hh\:mm")} ({totalHours} giờ) | Tạm tính: {tongTienTamTinh:N0} đ";
        }

        private void btnDatLịchCa_Click(object sender, RoutedEventArgs e)
        {
            if (_startBlockIdx == -1 || dpSelectedDate.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng click tích chọn ít nhất 1 ô trống trên biểu đồ timeline để tạo khung giờ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TimeSpan baseTime = TimeSpan.FromHours(5);
            TimeSpan startTime = baseTime + TimeSpan.FromMinutes(_startBlockIdx * 30);
            TimeSpan endTime = baseTime + TimeSpan.FromMinutes((_endBlockIdx + 1) * 30);

            BookingWindow bookingWin = new BookingWindow(
                _activeMaSan,
                "Sân Đang Chọn",
                $"Đơn giá gốc: {_currentGiaTheoGio:N0}đ/h",
                dpSelectedDate.SelectedDate.Value,
                startTime.ToString(@"hh\:mm"),
                endTime.ToString(@"hh\:mm")
            );

            bool? result = bookingWin.ShowDialog();
            LoadTimelineData();
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            btnAll.Background = btnBongDa.Background = btnCauLong.Background = btnPickleball.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDC3C7"));
            btnAll.Foreground = btnBongDa.Foreground = btnCauLong.Foreground = btnPickleball.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2C3E50"));

            btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));
            btn.Foreground = Brushes.White;

            if (btn == btnBongDa) _currentFilter = "Bóng Đá";
            else if (btn == btnCauLong) _currentFilter = "Cầu Lông";
            else if (btn == btnPickleball) _currentFilter = "Pickleball";
            else _currentFilter = "";

            LoadTimelineData();
        }

        private void dpSelectedDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadTimelineData();
        }
    }
}