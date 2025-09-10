using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class LoginBL
    {
        private LoginDL loginDL;
        public LoginBL()
        {
            loginDL = new LoginDL();
        }
        public string CheckLoginBL(TaiKhoan taiKhoan)
        {
            try
            {
                if (loginDL.CheckLoginDL(taiKhoan) != null && loginDL.CheckLoginDL(taiKhoan) != "")
                    return loginDL.CheckLoginDL(taiKhoan);
                else
                    return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public TaiKhoan GetUserInfo(TaiKhoan tk)
        {
            return loginDL.GetUserInfo(tk);
        }

    }
}
