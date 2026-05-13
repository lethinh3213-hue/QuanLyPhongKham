using MySql.Data.MySqlClient;

namespace QUANLYPHONGKHAM.Helpers
{
    public class DBHelper
    {
        // Đổi Pwd= thành mật khẩu MySQL của bạn
        private readonly string connectionString =
            "Server=localhost;Database=QUANLYPHONGKHAM;Uid=root;Pwd=123456789;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}