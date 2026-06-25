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
                                MaSan = reader["Id"].ToString(),
                                TenSan = reader["TenSan"].ToString(),
                                ThongTinSan = $"{reader["TenLoaiSan"]} - {Convert.ToDecimal(reader["GiaThueTheoGio"]):N0}đ/h"
                            };
                            for (int i = 0; i < 38; i++) model.CellColors.Add("White");
                            tempPitches.Add(model);
                        }
                    }
                }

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
                            string maSan = readerBook["MaSan"].ToString();
                            TimeSpan tuGio = (TimeSpan)readerBook["GioBatDau"];
                            TimeSpan denGio = (TimeSpan)readerBook["GioKetThuc"];
                            string loaiLich = readerBook["LoaiLịch"].ToString();

                            var pitch = tempPitches.Find(p => p.MaSan == maSan);
                            if (pitch != null)
                            {
                                string color = (loaiLich == "Locked") ? "#7F8C8D" : "#E74C3C";
                                FillColorsForTimeSpan(pitch.CellColors, tuGio, denGio, color);
                            }
                        }
                    }
                }
                list.AddRange(tempPitches);
            }
            return list;
        }

        private void FillColorsForTimeSpan(List<string> cellColors, TimeSpan start, TimeSpan end, string color)
        {
            TimeSpan baseTime = TimeSpan.FromHours(5);
            for (int i = 0; i < 38; i++)
            {
                TimeSpan currentBlockStart = baseTime + TimeSpan.FromMinutes(i * 30);
                TimeSpan currentBlockEnd = currentBlockStart + TimeSpan.FromMinutes(30);

                if (currentBlockStart >= start && currentBlockEnd <= end)
                {
                    cellColors[i] = color;
                }
            }
        }
    }
}