using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace BUS
{
    public class NhapHangBL
    {
        private NhapHangDL dal = new NhapHangDL();

        public List<string> GetSuggestedNCC(string tenSP, string mau, string kichCo)
        {
            return dal.GetSuggestedNCC(tenSP, mau, kichCo);
        }

        public void ThemPhieuNhapVaCapNhatTon(PhieuNhap pn, List<ChiTietPhieuNhap> ctpnList)
        {
            dal.ThemPhieuNhapVaCapNhatTon(pn, ctpnList);
        }
        public (string MaCTSP_NCC, string MaSP_NCC, string MaNCC, decimal GiaNhap)?
            LayThongTinSanPhamNCC(string tenSP, string mauSac, string kichCo)
        {
            return dal.TimThongTinSP_NCC(tenSP, mauSac, kichCo);
        }
        public string GenerateNewMaCTPN()
        {
            return dal.GenerateNewMaCTPN();
        }
        public string GenerateNewMaPN()
        {
            return dal.GenerateNewMaPN();
        }
    }
}
