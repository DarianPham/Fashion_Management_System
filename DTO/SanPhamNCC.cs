using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPhamNCC
    {
        public string MaSP_NCC { get; set; }
        public string MaNCC { get; set; }
        public string MaLoai { get; set; }
        public string TenSP_NCC { get; set; }
        public string MoTa { get; set; }

        public SanPhamNCC(string maSP_NCC, string maNCC, string maLoai, string tenSP_NCC, string moTa)
        {
            MaSP_NCC = maSP_NCC;
            MaNCC = maNCC;
            MaLoai = maLoai;
            TenSP_NCC = tenSP_NCC;
            MoTa = moTa;
        }

        public SanPhamNCC()
        {
        }
    }
}
