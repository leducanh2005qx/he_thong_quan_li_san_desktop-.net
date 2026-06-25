using System;

namespace quanlisan.Models
{
    public class PitchGridModel
    {
        public string MaSan { get; set; }
        public string TenSan { get; set; }
        public string LoaiSan { get; set; }
        public decimal GiaThueTheoGio { get; set; }
        public string TrangThai { get; set; } // "SÂN TRỐNG" hoặc "ĐANG ĐÁ"
        public string MauSacTrangThai { get; set; } // "#2ECC71" hoặc "#E74C3C"
    }
}