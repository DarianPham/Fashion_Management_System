using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class ChiTietSanPhamNCCBL
    {
        private ChiTietSanPhamNCCDL dal = new ChiTietSanPhamNCCDL();

        public List<ChiTietSanPhamNCC> GetByMaSP(string maSP)
        {
            return dal.GetByMaSP(maSP);
        }

        public bool Add(ChiTietSanPhamNCC ct)
        {
            return dal.Insert(ct);
        }

        public string GenerateNewMaCTSP()
        {
            return dal.GenerateNewMaCTSP();
        }

        public bool Update(ChiTietSanPhamNCC ct)
        {
            if (string.IsNullOrWhiteSpace(ct.MaCTSP_NCC))
                throw new Exception("Mã chi tiết SP NCC không được để trống!");

            return dal.UpdateChiTietSPNCC(ct);
        }
    }
}
