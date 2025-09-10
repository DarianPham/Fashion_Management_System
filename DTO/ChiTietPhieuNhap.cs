using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuNhap
    {
        public string MaCTPN { get; set; }
        public string MaPN { get; set; }
        public string MaNCC { get; set; }           // nhà cung cấp cho dòng này
        public string MaCTSPK { get; set; }         // nếu có (null nếu sản phẩm mới trong kho)
        public string TenSP { get; set; }           // để tạo mới nếu cần
        public string MauSac { get; set; }
        public string MaCTSP_NCC { get; set; }
        public string KichCo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaNhap;

        public ChiTietPhieuNhap(string maCTPN, string maPN, string maNCC, string maCTSPK, string tenSP, string mauSac, string maCTSP_NCC, string kichCo, int soLuong, decimal donGiaNhap)
        {
            MaCTPN = maCTPN;
            MaPN = maPN;
            MaNCC = maNCC;
            MaCTSPK = maCTSPK;
            TenSP = tenSP;
            MauSac = mauSac;
            MaCTSP_NCC = maCTSP_NCC;
            KichCo = kichCo;
            SoLuong = soLuong;
            DonGiaNhap = donGiaNhap;
        }

        public ChiTietPhieuNhap()
        {
        }
    }
}
