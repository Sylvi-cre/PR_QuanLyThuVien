using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class TaiKhoanAccess: DatabaseAccess
    {
        public string CheckLogin(TaiKhoan tk)
        {
            return CheckLoginDTO(tk);
        }

        public string RegisterUser(TaiKhoan tk)
        {
            if (CheckUser(tk.sTenDangNhap))              
                return "TaiKhoan_TonTai";
            if (InsertUser(tk)) return "ThanhCong";
            return "ThatBai";
            
        }
        
    }
}
