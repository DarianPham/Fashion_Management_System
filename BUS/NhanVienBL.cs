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
    public class NhanVienBL
    {
        static NhanVienDL dal = new NhanVienDL();

        public static DataTable LayDanhSach()
        {
            return dal.GetAllNhanVien();
        }

        public static bool ThemNhanVien(NhanVien nv)
        {
            nv.MaNV = dal.GenerateNewMaNV();
            return dal.InsertNhanVien(nv);
        }

        public static bool CapNhatNhanVien(NhanVien nv)
        {
            return dal.UpdateNhanVien(nv);
        }

        public static bool XoaNhanVien(string maNV)
        {
            return dal.DeleteNhanVien(maNV);
        }

        public static DataTable TimKiemNhanVien(string keyword)
        {
            return dal.SearchNhanVien(keyword);
        }

    }
}
