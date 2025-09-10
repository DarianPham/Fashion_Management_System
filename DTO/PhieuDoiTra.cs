using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuDoiTra
    {
        public string MaPDT { get; set; }
        public string MaHD { get; set; }
        public string MaNV { get; set; }
        public string MaKH { get; set; }
        public DateTime NgayDoiTra { get; set; }
        public decimal TongTienHoan { get; set; }
        public string LyDo { get; set; }

        public PhieuDoiTra(string maPDT, string maHD, string maNV, string maKH, DateTime ngayDoiTra, decimal tongTienHoan, string lyDo)
        {
            MaPDT = maPDT;
            MaHD = maHD;
            MaNV = maNV;
            MaKH = maKH;
            NgayDoiTra = ngayDoiTra;
            TongTienHoan = tongTienHoan;
            LyDo = lyDo;
        }

        public PhieuDoiTra()
        {
        }
    }
}
