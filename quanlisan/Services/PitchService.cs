using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using quanlisan.Models;

namespace quanlisan.Services
{
    public class PitchService
    {
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<PitchGridModel> GetPitchesTimeline(DateTime date, string sportFilter = "")
        {
            List<PitchGridModel> list = new List<PitchGridModel>();

            string query = @"
                SELECT p.Id, p.TenSan, pt.TenLoaiSan, pt.GiaThueTheoGio, s.TenBoMon
                FROM Pitches p
                INNER JOIN PitchTypes pt ON p.PitchTypeId = pt.Id
                INNER JOIN Sports s ON pt.SportId = s.Id
                WHERE p.TrangThai = 'Available'";

            if (!string.IsNullOrEmpty(sportFilter))
            {
                query += " AND s.TenBoMon = @SportName";
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                List<PitchGridModel> tempPitches = new List<PitchGridModel>();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(sportFilter))
                        cmd.Parameters.AddWithValue("@SportName", sportFilter);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var model = new PitchGridModel
                            {
                                MaSan = reader["Id"].ToString() ?? "",
                                TenSan = reader["TenSan"].ToString() ?? "",
                                ThongTinSan = $"{reader["TenLoaiSan"]} - {Convert.ToDecimal(reader["GiaThueTheoGio"]):N0}đ/h"
                            };

                            // Khởi tạo trạng thái mặc định (Trắng / Trống) cho 38 block thời gian (mỗi block 30 phút)
                            for (int i = 0; i < 38; i++)
                            {
                                model.CellColors.Add("White");
                                model.CellStatuses.Add("Available");
                            }
                            tempPitches.Add(model);
                        }
                    }
                }

                // CÂU LỆNH TRUY VẤN LỊCH ĐẶT CHUẨN XÁC TỪNG MỐC GIỜ
                string queryBooking = @"
                    SELECT MaSan, GioBatDau, GioKetThuc, LoaiLịch 
                    FROM DatSans 
                    WHERE NgayDat = @SelectedDate AND TrangThai = 'Approved'";

                using (SqlCommand cmdBook = new SqlCommand(queryBooking, conn))
                {
                    cmdBook.Parameters.AddWithValue("@SelectedDate", date.Date);
                    using (SqlDataReader readerBook = cmdBook.ExecuteReader())
                    {
                        while (readerBook.Read())
                        {
                            string maSan = readerBook["MaSan"].ToString() ?? "";
                            TimeSpan tuGio = (TimeSpan)readerBook["GioBatDau"];
                            TimeSpan denGio = (TimeSpan)readerBook["GioKetThuc"];
                            string loaiLich = readerBook["LoaiLịch"].ToString() ?? "";

                            var pitch = tempPitches.Find(p => p.MaSan == maSan);
                            if (pitch != null)
                            {
                                string color = "White";
                                if (loaiLich == "Locked") color = "#7F8C8D"; // Xám - Bảo trì
                                else if (loaiLich == "Fixed") color = "#2980B9"; // Xanh dương - Cố định
                                else if (loaiLich == "Booked") color = "#E74C3C"; // Đỏ - Khách lẻ đặt

                                // Đảm bảo fill màu và trạng thái ngầm khớp tuyệt đối từng ô 30 phút
                                FillColorsAndStatuses(pitch, tuGio, denGio, color, loaiLich);
                            }
                        }
                    }
                }
                list.AddRange(tempPitches);
            }
            return list;
        }

        private void FillColorsAndStatuses(PitchGridModel pitch, TimeSpan start, TimeSpan end, string color, string status)
        {
            TimeSpan baseTime = TimeSpan.FromHours(5); // Biểu đồ bắt đầu từ 05:00 sáng

            for (int i = 0; i < 38; i++)
            {
                TimeSpan currentBlockStart = baseTime + TimeSpan.FromMinutes(i * 30);
                TimeSpan currentBlockEnd = currentBlockStart + TimeSpan.FromMinutes(30);

                // THUẬT TOÁN ĐỒNG BỘ: Chỉ cần mốc giờ đặt nằm giao cắt với ô timeline là bôi màu
                if (currentBlockStart < end && currentBlockEnd > start)
                {
                    pitch.CellColors[i] = color;
                    pitch.CellStatuses[i] = status;
                }
            }
        }
    }
}