using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietSanPhamKho
    {
        public string MaCTSPK { get; set; }
        public string MaSPK { get; set; }
        public string MauSac { get; set; }
        public string KichCo { get; set; }
        public decimal GiaNhapMacDinh { get; set; }
        public decimal GiaBan { get; set; }
        public int TonKho { get; set; }
        public string GhiChu { get; set; }
        public string TenSP_Kho { get; set; }
        public ChiTietSanPhamKho(string maCTSPK, string maSPK, string mauSac, string kichCo, decimal giaNhapMacDinh, decimal giaBan, int tonKho, string ghiChu)
        {
            MaCTSPK = maCTSPK;
            MaSPK = maSPK;
            MauSac = mauSac;
            KichCo = kichCo;
            GiaNhapMacDinh = giaNhapMacDinh;
            GiaBan = giaBan;
            TonKho = tonKho;
            GhiChu = ghiChu;
        }

        public ChiTietSanPhamKho()
        {
        }
    }
}
