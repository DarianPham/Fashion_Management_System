using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietSanPhamNCC
    {
        public string MaCTSP_NCC { get; set; }
        public string MaSP_NCC { get; set; }
        public string MauSac { get; set; }
        public string KichCo { get; set; }
        public decimal GiaNhap { get; set; }
        public string GhiChu { get; set; }

        public ChiTietSanPhamNCC(string maCTSP_NCC, string maSP_NCC, string mauSac, string kichCo, decimal giaNhap, string ghiChu)
        {
            MaCTSP_NCC = maCTSP_NCC;
            MaSP_NCC = maSP_NCC;
            MauSac = mauSac;
            KichCo = kichCo;
            GiaNhap = giaNhap;
            GhiChu = ghiChu;
        }

        public ChiTietSanPhamNCC()
        {
        }
    }
}
