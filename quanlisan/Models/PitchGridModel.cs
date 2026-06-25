using System;
using System.Collections.Generic;

namespace quanlisan.Models
{
    public class PitchGridModel
    {
        public string MaSan { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public string ThongTinSan { get; set; } = string.Empty;

        public List<string> CellColors { get; set; } = new List<string>();
    }
}