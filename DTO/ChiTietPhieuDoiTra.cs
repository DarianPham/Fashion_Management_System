using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuDoiTra
    {
        public string MaCTPDT { get; set; }
        public string MaPDT { get; set; }
        public string MaCTSPK { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaHoan { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietPhieuDoiTra(string maCTPDT, string maPDT, string maCTSPK, int soLuong, decimal giaHoan, decimal thanhTien)
        {
            MaCTPDT = maCTPDT;
            MaPDT = maPDT;
            MaCTSPK = maCTSPK;
            SoLuong = soLuong;
            GiaHoan = giaHoan;
            ThanhTien = thanhTien;
        }

        public ChiTietPhieuDoiTra()
        {
        }
    }
}
