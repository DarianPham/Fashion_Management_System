using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string GhiChu { get; set; }

        public KhachHang(string maKH, string tenKH, string diaChi, string dienThoai, string email, string ghiChu)
        {
            MaKH = maKH;
            TenKH = tenKH;
            DiaChi = diaChi;
            DienThoai = dienThoai;
            Email = email;
            GhiChu = ghiChu;
        }

        public KhachHang(string tenKH, string diaChi, string dienThoai, string email, string ghiChu)
        {
            TenKH = tenKH;
            DiaChi = diaChi;
            DienThoai = dienThoai;
            Email = email;
            GhiChu = ghiChu;
        }

        public KhachHang()
        {
        }


    }
}
