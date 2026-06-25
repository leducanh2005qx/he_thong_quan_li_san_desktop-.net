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
        private readonly string _connectionString = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HeThongQuanLyDatSanDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewCategoryView()
        {
            InitializeComponent();
            LoadDataCombobox();
            LoadGridPitches();
        }

        private void LoadDataCombobox()
        {
            List<object> list = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id, TenLoaiSan FROM PitchTypes";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new { Id = Convert.ToInt32(reader["Id"]), TenLoaiSan = reader["TenLoaiSan"].ToString() });
                    }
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
                string query = @"
                    SELECT p.Id, p.TenSan, pt.TenLoaiSan, pt.GiaThueTheoGio, s.TenBoMon
                    FROM Pitches p
                    INNER JOIN PitchTypes pt ON p.PitchTypeId = pt.Id
                    INNER JOIN Sports s ON pt.SportId = s.Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SanBong
                        {
                            Id = reader["Id"].ToString(),
                            TenSan = reader["TenSan"].ToString(),
                            TenBoMon = reader["TenBoMon"].ToString(),
                            TenLoaiSan = reader["TenLoaiSan"].ToString(),
                            GiaThueTheoGio = Convert.ToDecimal(reader["GiaThueTheoGio"])
                        });
                    }
                }
            }
            dgPitches.ItemsSource = list;
        }

        private void btnSavePitch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanMoi.Text) || string.IsNullOrWhiteSpace(txtTenSanMoi.Text) || cboLoaiSanMoi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền và chọn đầy đủ thông tin mẫu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Pitches (Id, PitchTypeId, TenSan) VALUES (@Id, @TypeId, @Name)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", txtMaSanMoi.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@TypeId", cboLoaiSanMoi.SelectedValue);
                        cmd.Parameters.AddWithValue("@Name", txtTenSanMoi.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm sân mới vào danh mục thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                txtMaSanMoi.Clear(); txtTenSanMoi.Clear();
                LoadGridPitches();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mã sân đã tồn tại hoặc lỗi dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeletePitch_Click(object sender, RoutedEventArgs e)
        {
            SanBong selected = dgPitches.SelectedItem as SanBong;
            if (selected == null)
            {
                MessageBox.Show("Vui lòng tích chọn dòng sân muốn xóa khỏi bảng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa bỏ {selected.TenSan} khỏi hệ thống?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Pitches WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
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