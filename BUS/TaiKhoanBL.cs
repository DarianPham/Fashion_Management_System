using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class TaiKhoanBL
    {
        TaiKhoanDL dal = new TaiKhoanDL();

        public DataTable GetAllTaiKhoan()
        {
            return dal.GetAllTaiKhoan();
        }

        public DataTable GetNhanVienChuaCoTaiKhoan()
        {
            return dal.GetNhanVienChuaCoTaiKhoan();
        }

        public bool AddTaiKhoan(TaiKhoan tk)
        {
            // Sinh mã tài khoản mới
            tk.MaTK = dal.GenerateNewMaTK();
            return dal.InsertTaiKhoan(tk);
        }

        public bool UpdateTaiKhoan(TaiKhoan tk)
        {
            return dal.UpdateTaiKhoan(tk);
        }

        public bool DeleteTaiKhoan(string matk)
        {
            return dal.DeleteTaiKhoan(matk);
        }

        public string GenerateNewMaTK()
        {
            return dal.GenerateNewMaTK();
        }

        public DataTable SearchTaiKhoan(string keyword)
        {
            return dal.SearchTaiKhoan(keyword);
        }

    }
}
