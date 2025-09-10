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
    public class KhachHangBL
    {
        static KhachHangDL dal = new KhachHangDL();

        public static DataTable LayDanhSach()
        {
            return dal.GetAllKhachHang();
        }

        //public static bool ThemKhachHang(KhachHang kh)
        //{
        //    //kh.MaKH = dal.GenerateNewMaKH();
        //    //return dal.InsertKhachHang(kh);
        //}

        public static bool CapNhatKhachHang(KhachHang kh)
        {
            return dal.UpdateKhachHang(kh);
        }

        public static bool XoaKhachHang(string maKH)
        {
            return dal.DeleteKhachHang(maKH);
        }

        public static DataTable TimKiemKhachHang(string keyword)
        {
            return dal.SearchKhachHang(keyword);
        }

        public static DataTable LayTopKhachHang()
        {
            return dal.GetTopKhachHang();
        }
    }
}
