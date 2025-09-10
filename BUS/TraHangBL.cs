using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
   public  class TraHangBL
    {
        TraHangDL dal = new TraHangDL();
        public string TaoMaPDT()
        {
            return dal.GenerateMaPDT();
        }

        public string TaoMaCTPDT()
        {
            return dal.GenerateMaCTPDT();
        }

        public bool TaoPhieuDoiTra(PhieuDoiTra pdt, List<ChiTietPhieuDoiTra> listCT)
        {
            if (dal.InsertPhieuDoiTra(pdt) > 0)
            {
                foreach (var ct in listCT)
                {
                    ct.MaCTPDT = dal.GenerateMaCTPDT();
                    dal.InsertChiTietPhieuDoiTra(ct);
                    dal.CapNhatTonKho(ct.MaCTSPK, ct.SoLuong);
                }
                return true;
            }
            return false;
        }
    }
}
