using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO; 

namespace BUS
{
    public class SanPhamNCCBL
    {
        private SanPhamNCCDL dal = new SanPhamNCCDL();

        public List<SanPhamNCC> GetByMaNCC(string maNCC)
        {
            return dal.GetByMaNCC(maNCC);
        }

        public bool Add(SanPhamNCC sp)
        {
            return dal.Insert(sp);
        }

        public string GenerateNewMaSP()
        {
            return dal.GenerateNewMaSP();
        }

        public bool Update(SanPhamNCC sp)
        {
            if (string.IsNullOrWhiteSpace(sp.MaSP_NCC))
                throw new Exception("Mã sản phẩm NCC không được để trống!");

            return dal.Update(sp);
        }
    }
}
