using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Security.Cryptography;
namespace BLL
{
    public class TaikhoanBLL
    {
        TaiKhoanAccess access = new TaiKhoanAccess();
        public string CheckLoginBLL(TaiKhoan tk)
        {
            if(tk.sTenDangNhap == "")
            {
                return "user_trong";
            }
            if (tk.sMatkau == "")
            {
                return "MatKhau_trong";
            }
            tk.sMatkau = MaHoaMatKhau(tk.sMatkau);
            return access.CheckLogin(tk);
        }

        public string RegisterBLL(TaiKhoan tk)
        {
            if (tk.sTenDangNhap == "" || tk.sMatkau == "" || tk.sHoten == "")
            {
                return "data_empty";
            }
            tk.sMatkau = MaHoaMatKhau(tk.sMatkau);
            return access.RegisterUser(tk);
        }

        public string MaHoaMatKhau(string pass)
        {
            // Tạo đối tượng SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Chuyển chuỗi password thành mảng byte
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(pass));

                // Chuyển mảng byte thành chuỗi Hex để lưu vào DB
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2")); // x2 nghĩa là chuyển sang Hex viết thường
                }
                return builder.ToString();
            }
        }
    }
}
