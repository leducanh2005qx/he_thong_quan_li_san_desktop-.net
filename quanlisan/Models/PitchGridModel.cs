using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace quanlisan.Models
{
    public class PitchGridModel : INotifyPropertyChanged
    {
        public string MaSan { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public string ThongTinSan { get; set; } = string.Empty;

        public List<string> CellColors { get; set; } = new List<string>();
        public List<string> CellStatuses { get; set; } = new List<string>();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Hàm ép DataGrid phải tô màu ngay lập tức
        public void UpdateCellColor(int index, string hexColor)
        {
            if (index >= 0 && index < CellColors.Count)
            {
                CellColors[index] = hexColor;
                // Thông báo cho UI biết mảng màu đã thay đổi để vẽ lại
                OnPropertyChanged(nameof(CellColors));
            }
        }
    }
}