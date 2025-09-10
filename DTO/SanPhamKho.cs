using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPhamKho
    {
        public string MaSPK { get; set; }
        public string TenSP_Kho { get; set; }
        public string MaLoai { get; set; }
        public string MoTa { get; set; }

        public SanPhamKho(string maSPK, string maLoai, string tenSP_Kho, string moTa)
        {
            MaSPK = maSPK;
            MaLoai = maLoai;
            TenSP_Kho = tenSP_Kho;
            MoTa = moTa;
        }

        public SanPhamKho()
        {
        }
    }
}
