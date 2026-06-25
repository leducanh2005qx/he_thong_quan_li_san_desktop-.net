using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using quanlisan.Models;

namespace quanlisan.Services
{
    public class PitchService
    {
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HeThongQuanLyDatSanDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<PitchGridModel> GetPitchesForGrid()
        {
            List<PitchGridModel> list = new List<PitchGridModel>();

            string query = @"
                SELECT 
                    s.Id AS MaSan,
                    s.TenSan,
                    s.LoaiSan,
                    s.GiaThueTheoGio,
                    CASE 
                        WHEN ds.Id IS NOT NULL THEN 'Busy'
                        ELSE 'Available'
                    END AS TinhTrangThucTe
                FROM SanBongs s
                LEFT JOIN DatSans ds ON s.Id = ds.MaSan 
                    AND ds.NgayDat = CONVERT(date, GETDATE())
                    AND CONVERT(time, GETDATE()) BETWEEN CONVERT(time, ds.GioBatDau) AND CONVERT(time, ds.GioKetThuc)
                    AND ds.TrangThai = 'Approved'";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string trangThai = reader["TinhTrangThucTe"].ToString();
                            string mauSac = (trangThai == "Busy") ? "#E74C3C" : "#2ECC71";

                            list.Add(new PitchGridModel
                            {
                                MaSan = reader["MaSan"].ToString(),
                                TenSan = reader["TenSan"].ToString(),
                                LoaiSan = reader["LoaiSan"].ToString(),
                                GiaThueTheoGio = Convert.ToDecimal(reader["GiaThueTheoGio"]),
                                TrangThai = (trangThai == "Busy") ? "ĐANG ĐÁ" : "SÂN TRỐNG",
                                MauSacTrangThai = mauSac
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}