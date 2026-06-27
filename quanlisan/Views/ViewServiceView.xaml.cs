using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace quanlisan.Views
{
    public partial class ViewServiceView : UserControl
    {
        private readonly string _connStr = "Server=LAPTOP-C9M44HON\\SQLEXPRESS;Database=HệThốngQuảnLýSânThểThao_TLDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public ViewServiceView()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            List<dynamic> list = new List<dynamic>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, TenDichVu, GiaTien, DonViTinh, LoaiDichVu FROM Services", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        // Chuyển mã Code dưới SQL thành chữ hiển thị tiếng Việt
                        string maLoai = r["LoaiDichVu"].ToString();
                        string tenLoai = maLoai == "ThueDo" ? "Dịch Vụ Thuê" : "Đồ Ăn / Đồ Uống";

                        list.Add(new
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            TenDichVu = r["TenDichVu"].ToString(),
                            GiaTien = Convert.ToDecimal(r["GiaTien"]),
                            DonViTinh = r["DonViTinh"].ToString(),
                            LoaiDichVu = tenLoai
                        });
                    }
                }
            }
            dgServices.ItemsSource = list;
        }

        private void btnLuuDV_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDV.Text) || !decimal.TryParse(txtGiaDV.Text, out decimal gia))
            {
                MessageBox.Show("Vui lòng nhập tên và giá tiền hợp lệ!"); return;
            }

            // Lấy mã phân loại từ ComboBox (DoUong hoặc ThueDo)
            string maLoai = ((ComboBoxItem)cboLoaiDichVu.SelectedItem).Tag.ToString();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Services (TenDichVu, GiaTien, DonViTinh, LoaiDichVu) VALUES (@Ten, @Gia, @Dvt, @Loai)", conn))
                {
                    cmd.Parameters.AddWithValue("@Ten", txtTenDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.Parameters.AddWithValue("@Dvt", txtDVT.Text.Trim());
                    cmd.Parameters.AddWithValue("@Loai", maLoai);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Thêm dịch vụ thành công!");
            txtTenDV.Clear(); txtGiaDV.Clear(); txtDVT.Clear(); LoadData();
        }

        private void btnXoaDV_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem != null)
            {
                // Lấy ID từ object dynamic
                dynamic selected = dgServices.SelectedItem;
                int serviceId = selected.Id;

                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Services WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", serviceId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
        }
    }
}