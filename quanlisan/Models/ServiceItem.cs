using System;

namespace quanlisan.Models
{
    public class ServiceItem
    {
        public int Id { get; set; }
        public string TenDichVu { get; set; } = string.Empty;
        public decimal GiaTien { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public int SoLuongChon { get; set; } = 0;
    }
}