using System;

namespace HeThongQuanLyDatSan.Data.Models
{
    public class SanBong
    {
        public string Id { get; set; }
        public string TenSan { get; set; }
        public string LoaiSan { get; set; }
        public decimal GiaThueTheoGio { get; set; }
        public string TrangThai { get; set; }
    }
}