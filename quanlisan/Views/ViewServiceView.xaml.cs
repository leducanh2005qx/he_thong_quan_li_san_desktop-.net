using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace quanlisan.Views
{
    public partial class ViewServiceView : UserControl
    {
        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";
        private int _selectedId = -1;

        // ĐÃ THÊM: Danh sách gốc để phục vụ tính năng tìm kiếm nhanh
        private List<ServiceModel> _allServices = new List<ServiceModel>();

        public ViewServiceView()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            _allServices.Clear();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenDichVu, GiaTien, DonViTinh, LoaiDichVu, ISNULL(GiaDenBu, 0) AS GiaDenBu FROM Services ORDER BY Id DESC", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string maLoai = r["LoaiDichVu"].ToString();
                        string tenLoai = maLoai == "ThueDo" ? "Dịch Vụ Thuê" : "Đồ Ăn / Đồ Uống";

                        _allServices.Add(new ServiceModel
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            TenDichVu = r["TenDichVu"].ToString(),
                            GiaTien = Convert.ToDecimal(r["GiaTien"]),
                            DonViTinh = r["DonViTinh"].ToString(),
                            MaLoai = maLoai,
                            LoaiDichVu = tenLoai,
                            GiaDenBu = Convert.ToDecimal(r["GiaDenBu"])
                        });
                    }
                }
            }

            // Lọc dữ liệu ngay sau khi nạp để phòng trường hợp thanh tìm kiếm đang có sẵn chữ
            FilterData();
            ResetForm();
        }

        // ====================================================================
        // THUẬT TOÁN TÌM KIẾM DỊCH VỤ REAL-TIME
        // ====================================================================
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterData();
        }

        private void FilterData()
        {
            string filter = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filter))
            {
                dgServices.ItemsSource = _allServices;
            }
            else
            {
                // Lọc tìm từ khóa nằm trong Tên Dịch Vụ
                var filteredList = _allServices.Where(x => x.TenDichVu.ToLower().Contains(filter)).ToList();
                dgServices.ItemsSource = filteredList;
            }
        }

        // ====================================================================
        // CÁC HÀM XỬ LÝ NGHIỆP VỤ THÊM / SỬA / XÓA
        // ====================================================================
        private void dgServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgServices.SelectedItem is ServiceModel selected)
            {
                _selectedId = selected.Id;
                txtTenDV.Text = selected.TenDichVu;
                txtGiaDV.Text = selected.GiaTien.ToString("0.##");
                txtGiaDenBu.Text = selected.GiaDenBu.ToString("0.##");
                txtDVT.Text = selected.DonViTinh;

                foreach (ComboBoxItem item in cboLoaiDichVu.Items)
                {
                    if (item.Tag.ToString() == selected.MaLoai)
                    {
                        cboLoaiDichVu.SelectedItem = item;
                        break;
                    }
                }
                btnUpdateDV.IsEnabled = true;
            }
        }

        private void btnLuuDV_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDV.Text) || !decimal.TryParse(txtGiaDV.Text, out decimal gia))
            {
                MessageBox.Show("Vui lòng nhập tên và giá tiền hợp lệ!"); return;
            }

            decimal giaDenBu = 0;
            if (!string.IsNullOrWhiteSpace(txtGiaDenBu.Text)) decimal.TryParse(txtGiaDenBu.Text, out giaDenBu);

            string maLoai = ((ComboBoxItem)cboLoaiDichVu.SelectedItem).Tag.ToString();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Services (TenDichVu, GiaTien, DonViTinh, LoaiDichVu, GiaDenBu) VALUES (@Ten, @Gia, @Dvt, @Loai, @GiaDenBu)", conn))
                {
                    cmd.Parameters.AddWithValue("@Ten", txtTenDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.Parameters.AddWithValue("@Dvt", txtDVT.Text.Trim());
                    cmd.Parameters.AddWithValue("@Loai", maLoai);
                    cmd.Parameters.AddWithValue("@GiaDenBu", giaDenBu);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Thêm dịch vụ thành công!");
            LoadData();
        }

        private void btnUpdateDV_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == -1 || string.IsNullOrWhiteSpace(txtTenDV.Text) || !decimal.TryParse(txtGiaDV.Text, out decimal gia))
            {
                MessageBox.Show("Vui lòng nhập tên và giá tiền hợp lệ!"); return;
            }

            decimal giaDenBu = 0;
            if (!string.IsNullOrWhiteSpace(txtGiaDenBu.Text)) decimal.TryParse(txtGiaDenBu.Text, out giaDenBu);

            string maLoai = ((ComboBoxItem)cboLoaiDichVu.SelectedItem).Tag.ToString();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Services SET TenDichVu = @Ten, GiaTien = @Gia, DonViTinh = @Dvt, LoaiDichVu = @Loai, GiaDenBu = @GiaDenBu WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Ten", txtTenDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.Parameters.AddWithValue("@Dvt", txtDVT.Text.Trim());
                    cmd.Parameters.AddWithValue("@Loai", maLoai);
                    cmd.Parameters.AddWithValue("@GiaDenBu", giaDenBu);
                    cmd.Parameters.AddWithValue("@Id", _selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Cập nhật dịch vụ thành công!");
            LoadData();
        }

        private void btnXoaDV_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is ServiceModel selected)
            {
                if (MessageBox.Show($"Bạn có muốn xóa [{selected.TenDichVu}]?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(_connStr))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand("DELETE FROM Services WHERE Id = @Id", conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", selected.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadData();
                    }
                    catch
                    {
                        MessageBox.Show("Không thể xóa món này do đã có trong hóa đơn của khách!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedId = -1;
            txtTenDV.Clear();
            txtGiaDV.Clear();
            txtDVT.Clear();
            txtGiaDenBu.Text = "0";
            cboLoaiDichVu.SelectedIndex = 0;
            btnUpdateDV.IsEnabled = false;
        }
    }

    // Class đại diện cấu trúc dữ liệu hiển thị trên DataGrid
    public class ServiceModel
    {
        public int Id { get; set; }
        public string TenDichVu { get; set; }
        public decimal GiaTien { get; set; }
        public string DonViTinh { get; set; }
        public string LoaiDichVu { get; set; }
        public string MaLoai { get; set; }
        public decimal GiaDenBu { get; set; }
    }
}