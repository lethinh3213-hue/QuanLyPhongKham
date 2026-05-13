using MySql.Data.MySqlClient;
using QUANLYPHONGKHAM.Helpers;
using QUANLYPHONGKHAM.Models;
using System.Windows;

namespace QUANLYPHONGKHAM.Repositories
{
    public class LoaiPhongKhamRepository
    {
        private readonly DBHelper _dbHelper = new DBHelper();

        public List<LoaiPhongKham> GetAll()
        {
            List<LoaiPhongKham> danhSach = new List<LoaiPhongKham>();
            try
            {
                using (MySqlConnection conn = _dbHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MaLoaiPhongKham, TenLoaiPhongKham, SoLuongToiDa FROM LOAIPHONGKHAM";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                danhSach.Add(new LoaiPhongKham
                                {
                                    MaLoaiPhongKham = reader.GetString("MaLoaiPhongKham"),
                                    TenLoaiPhongKham = reader.GetString("TenLoaiPhongKham"),
                                    SoLuongToiDa = reader.GetInt32("SoLuongToiDa")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách loại phòng khám: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return danhSach;
        }
    }
}