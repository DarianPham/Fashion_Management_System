using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhaCungCap
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string GhiChu { get; set; }

        public NhaCungCap(string maNCC, string tenNCC, string diaChi, string dienThoai, string email, string ghiChu)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DiaChi = diaChi;
            DienThoai = dienThoai;
            Email = email;
            GhiChu = ghiChu;
        }

        public NhaCungCap(string tenNCC, string diaChi, string dienThoai, string email, string ghiChu)
        {
            TenNCC = tenNCC;
            DiaChi = diaChi;
            DienThoai = dienThoai;
            Email = email;
            GhiChu = ghiChu;
        }

        public NhaCungCap()
        {
        }
    }
}
