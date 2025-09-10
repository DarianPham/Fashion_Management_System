using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietNhap
    {
        public string MaCTSPK { get; set; }    // nếu chọn từ danh sách tồn kho, sẽ có mã, nếu không null
        public string TenSP { get; set; }
        public string MauSac { get; set; }
        public string KichCo { get; set; }
        public int SoLuong { get; set; }
        public string MaNCC { get; set; }
        public string MaCTSP_NCC { get; set; }
        public decimal GiaNhap { get; set; }

        public ChiTietNhap(string maCTSPK, string tenSP, string mauSac, string kichCo, int soLuong, string maNCC, string maCTSP_NCC, decimal giaNhap)
        {
            MaCTSPK = maCTSPK;
            TenSP = tenSP;
            MauSac = mauSac;
            KichCo = kichCo;
            SoLuong = soLuong;
            MaNCC = maNCC;
            MaCTSP_NCC = maCTSP_NCC;
            GiaNhap = giaNhap;
        }

        public ChiTietNhap()
        {
        }
    }
}
