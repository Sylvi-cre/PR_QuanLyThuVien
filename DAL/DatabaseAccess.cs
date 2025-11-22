using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class SqlConnectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=SAYURI;Initial Catalog=QuanLyThuVien;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }
    public class DatabaseAccess
    {
       public static string CheckLoginDTO(TaiKhoan tk)
        {
            string user = null;
            SqlConnection conn = SqlConnectionData.Connect();
            conn.Open();
            SqlCommand command = new SqlCommand("proc_login", conn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue(@"user", tk.sTenDangNhap);
            command.Parameters.AddWithValue(@"pass", tk.sMatkau);
            command.Connection = conn;
            SqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    user = reader["sTenDangNhap"].ToString();
                    return user;
                }
                reader.Close();
                conn.Close();
            }
            else
            {
                return "Tài khoản hoặc mật khẩu không chính xác!";
            }
            return user;
        }

        public static bool CheckUser(string username)
        {
            SqlConnection conn = SqlConnectionData.Connect();
            conn.Open();
            SqlCommand command = new SqlCommand("proc_check_exist", conn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@user", username);
            // ExecuteScalar lấy giá trị đầu tiên (số lượng count)
            int count = (int)command.ExecuteScalar();

            conn.Close();
            return count > 0; // Trả về true nếu > 0 (đã tồn tại)
        }

        public static bool InsertUser(TaiKhoan tk)
        {
            SqlConnection conn = SqlConnectionData.Connect();
            conn.Open();
            SqlCommand command = new SqlCommand("proc_register", conn);
            command.CommandType = CommandType.StoredProcedure;

            // Truyền tham số
            command.Parameters.AddWithValue("@user", tk.sTenDangNhap);
            command.Parameters.AddWithValue("@pass", tk.sMatkau);
            command.Parameters.AddWithValue("@hoten", tk.sHoten);

            int result = command.ExecuteNonQuery(); // Trả về số dòng bị ảnh hưởng
            conn.Close();

            return result > 0;
        }
        
    }
}
