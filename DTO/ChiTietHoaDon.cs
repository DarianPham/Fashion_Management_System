using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDon
    {
        public string MaCTHD { get; set; }
        public string MaHD { get; set; }
        public string MaCTSPK { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietHoaDon(string maCTHD, string maHD, string maCTSPK, int soLuong, decimal donGiaBan, decimal thanhTien)
        {
            MaCTHD = maCTHD;
            MaHD = maHD;
            MaCTSPK = maCTSPK;
            SoLuong = soLuong;
            DonGiaBan = donGiaBan;
            ThanhTien = thanhTien;
        }

        public ChiTietHoaDon()
        {
        }
    }
}
