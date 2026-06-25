using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using HeThongQuanLyDatSan.Data.Models;

namespace quanlisan.Views
{
    public partial class ViewCategoryView : UserControl
    {
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewCategoryView()
        {
            InitializeComponent();
            LoadDataBoMon();
            LoadDataLoaiSan();
            LoadGridPitches();
        }

        private void LoadDataBoMon()
        {
            List<object> list = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenBoMon FROM Sports", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new { Id = Convert.ToInt32(reader["Id"]), TenBoMon = reader["TenBoMon"].ToString() });
                }
            }
            cboChonMon.ItemsSource = list;
        }

        private void LoadDataLoaiSan()
        {
            List<object> list = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenLoaiSan FROM PitchTypes", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new { Id = Convert.ToInt32(reader["Id"]), TenLoaiSan = reader["TenLoaiSan"].ToString() });
                }
            }
            cboLoaiSanMoi.ItemsSource = list;
        }

        private void LoadGridPitches()
        {
            List<SanBong> list = new List<SanBong>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT p.Id, p.TenSan, pt.TenLoaiSan, pt.GiaThueTheoGio, s.TenBoMon
                                 FROM Pitches p JOIN PitchTypes pt ON p.PitchTypeId = pt.Id JOIN Sports s ON pt.SportId = s.Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SanBong
                        {
                            Id = reader["Id"].ToString() ?? "",
                            TenSan = reader["TenSan"].ToString() ?? "",
                            TenBoMon = reader["TenBoMon"].ToString() ?? "",
                            TenLoaiSan = reader["TenLoaiSan"].ToString() ?? "",
                            GiaThueTheoGio = Convert.ToDecimal(reader["GiaThueTheoGio"])
                        });
                    }
                }
            }
            dgPitches.ItemsSource = list;
        }

        private void btnSaveMon_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenMonMoi.Text)) return;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Sports (TenBoMon) VALUES (@Ten)", conn))
                {
                    cmd.Parameters.AddWithValue("@Ten", txtTenMonMoi.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Đã thêm Bộ môn mới!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            txtTenMonMoi.Clear();
            LoadDataBoMon();
        }

        private void btnSaveLoaiSan_Click(object sender, RoutedEventArgs e)
        {
            if (cboChonMon.SelectedValue == null || string.IsNullOrWhiteSpace(txtTenLoaiMoi.Text) || !decimal.TryParse(txtGiaMoi.Text, out decimal gia))
            {
                MessageBox.Show("Điền đầy đủ tên loại và giá trị bằng số!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO PitchTypes (SportId, TenLoaiSan, GiaThueTheoGio) VALUES (@SportId, @Ten, @Gia)", conn))
                {
                    cmd.Parameters.AddWithValue("@SportId", cboChonMon.SelectedValue);
                    cmd.Parameters.AddWithValue("@Ten", txtTenLoaiMoi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Thiết lập giá thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            txtTenLoaiMoi.Clear(); txtGiaMoi.Clear();
            LoadDataLoaiSan();
        }

        private void btnSavePitch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanMoi.Text) || cboLoaiSanMoi.SelectedValue == null) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Pitches (Id, PitchTypeId, TenSan) VALUES (@Id, @TypeId, @Name)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", txtMaSanMoi.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@TypeId", cboLoaiSanMoi.SelectedValue);
                        cmd.Parameters.AddWithValue("@Name", txtTenSanMoi.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadGridPitches();
                txtMaSanMoi.Clear(); txtTenSanMoi.Clear();
            }
            catch { MessageBox.Show("Mã sân bị trùng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void btnDeletePitch_Click(object sender, RoutedEventArgs e)
        {
            if (dgPitches.SelectedItem is SanBong selected)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Pitches WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadGridPitches();
            }
        }
    }
}