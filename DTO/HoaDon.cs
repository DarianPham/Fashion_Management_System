using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon
    {
        public string MaHD { get; set; }
        public string MaKH { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }

        public HoaDon(string maHD, string maKH, string maNV, DateTime ngayLap, decimal tongTien, string ghiChu)
        {
            MaHD = maHD;
            MaKH = maKH;
            MaNV = maNV;
            NgayLap = ngayLap;
            TongTien = tongTien;
            GhiChu = ghiChu;
        }

        public HoaDon()
        {
        }
    }
}
