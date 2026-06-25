using System;

namespace quanlisan.Models
{
    public class ReportModel
    {
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public string KhungGio { get; set; } = string.Empty;
        public decimal ThanhTien { get; set; }
    }
}