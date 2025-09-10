using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string ChucVu { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }


        // Constructor cho UPDATE, DELETE (có MaNV)

        public NhanVien(string maNV, string tenNV, string chucVu, string soDienThoai, string email, string diaChi, DateTime ngayVaoLam)
        {
            MaNV = maNV;
            TenNV = tenNV;
            ChucVu = chucVu;
            DienThoai = soDienThoai;
            Email = email;
            DiaChi = diaChi;
            NgayVaoLam = ngayVaoLam;
        }

        // Constructor cho INSERT (không cần MaNV)
        public NhanVien(string tenNV, string chucVu, string soDienThoai, string email, string diaChi, DateTime ngayVaoLam)
        {
            TenNV = tenNV;
            ChucVu = chucVu;
            DienThoai = soDienThoai;
            Email = email;
            DiaChi = diaChi;
            NgayVaoLam = ngayVaoLam;
        }

        public NhanVien()
        {
        }
    }
}
