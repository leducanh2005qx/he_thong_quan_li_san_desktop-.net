using System;

namespace HeThongQuanLyDatSan.Data.Models
{
    public class SanBong
    {
        public string Id { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public string TenBoMon { get; set; } = string.Empty;
        public string TenLoaiSan { get; set; } = string.Empty;
        public decimal GiaThueTheoGio { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string BoMon { get; set; } = string.Empty;
    }
}