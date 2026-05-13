using MySql.Data.MySqlClient;
using QUANLYPHONGKHAM.Helpers;
using QUANLYPHONGKHAM.Models;
using System.Windows;

namespace QUANLYPHONGKHAM.Repositories
{
    public class BenhNhanRepository
    {
        private readonly DBHelper _dbHelper = new DBHelper();

        public List<BenhNhan> GetByKhamBenh(string maKhamBenh)
        {
            List<BenhNhan> danhSach = new List<BenhNhan>();
            try
            {
                using (MySqlConnection conn = _dbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT MaBenhNhan, HoTen, GioiTinh, 
                                    NamSinh, DiaChi, MaKhamBenh 
                                    FROM BENHNHAN 
                                    WHERE MaKhamBenh = @Ma";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", maKhamBenh);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                danhSach.Add(new BenhNhan
                                {
                                    MaBenhNhan = reader.GetString("MaBenhNhan"),
                                    HoTen = reader.GetString("HoTen"),
                                    GioiTinh = reader.GetString("GioiTinh"),
                                    NamSinh = reader.GetInt32("NamSinh"),
                                    DiaChi = reader.GetString("DiaChi"),
                                    MaKhamBenh = reader.GetString("MaKhamBenh")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách bệnh nhân: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return danhSach;
        }

        public bool ThemBenhNhan(BenhNhan bn)
        {
            try
            {
                using (MySqlConnection conn = _dbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO BENHNHAN 
                                    (MaBenhNhan, HoTen, GioiTinh, NamSinh, DiaChi, MaKhamBenh) 
                                    VALUES (@Ma, @Ten, @GT, @NS, @DC, @KB)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", bn.MaBenhNhan);
                        cmd.Parameters.AddWithValue("@Ten", bn.HoTen);
                        cmd.Parameters.AddWithValue("@GT", bn.GioiTinh);
                        cmd.Parameters.AddWithValue("@NS", bn.NamSinh);
                        cmd.Parameters.AddWithValue("@DC", bn.DiaChi);
                        cmd.Parameters.AddWithValue("@KB", bn.MaKhamBenh);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bệnh nhân: " + ex.Message, "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}