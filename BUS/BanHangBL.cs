using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
namespace BUS
{
    public class BanHangBL
    {

        private HoaDonDL hoaDonDL = new HoaDonDL();
        private ChiTietHoaDonDL chiTietHoaDonDL = new ChiTietHoaDonDL();
        private KhachHangDL khachHangDL = new KhachHangDL();

        // Kiểm tra tồn kho hợp lệ
        public bool KiemTraSoLuong(int soLuong, int tonKho, out string msg)
        {
            if (soLuong <= 0)
            {
                msg = "Số lượng phải lớn hơn 0.";
                return false;
            }
            if (soLuong > tonKho)
            {
                msg = $"Số lượng không được lớn hơn tồn kho: {tonKho}.";
                return false;
            }
            msg = "";
            return true;
        }

        // Tạo mới khách hàng hoặc lấy khách hàng hiện có dựa trên thông tin
        public KhachHang LayHoacTaoKhachHang(string tenKH, string diaChi, string dienThoai, string email)
        {
            KhachHang kh = khachHangDL.GetKhachHangByInfo(tenKH, dienThoai, email);
            if (kh == null)
            {
                kh = new KhachHang()
                {
                    MaKH = khachHangDL.GenerateMaKH(),
                    TenKH = tenKH,
                    DiaChi = diaChi,
                    DienThoai = dienThoai,
                    Email = email,
                    GhiChu = ""
                };
                khachHangDL.Insert(kh);
            }
            return kh;
        }

        // Lưu hóa đơn + chi tiết hóa đơn
        public HoaDon XacNhanXuatHoaDon(string maNV, KhachHang kh, List<ChiTietHoaDon> dsCTHD, decimal tongTien, string ghiChuHD, out string msg)
        {
            try
            {
                HoaDon hd = new HoaDon()
                {
                    MaHD = hoaDonDL.GenerateMaHD(),
                    MaKH = kh.MaKH,
                    MaNV = maNV,
                    NgayLap = DateTime.Now,
                    TongTien = tongTien,
                    GhiChu = ghiChuHD
                };

                //decimal tongTien = 0;
                //foreach (var cthd in dsCTHD)
                //{
                //    tongTien += cthd.ThanhTien;
                //}
                //hd.TongTien = tongTien;

                // Lưu hóa đơn
                hoaDonDL.Insert(hd);

                // Lưu chi tiết hóa đơn
                foreach (var cthd in dsCTHD)
                {
                    cthd.MaCTHD = chiTietHoaDonDL.GenerateMaCTHD();
                    cthd.MaHD = hd.MaHD;
                    chiTietHoaDonDL.Insert(cthd);
                }

                msg = "Lưu hóa đơn thành công.";
                return hd; // trả về hóa đơn để lấy mã hóa đơn xuất phiếu 
            }
            catch (Exception ex)
            {
                msg = "Lỗi khi lưu hóa đơn: " + ex.Message;
                return null;
            }
        }


        //Giao diện đổi trả 
        public List<HoaDon> GetAllHoaDon()
        {
            return hoaDonDL.GetAllHoaDon();
        }

        public List<HoaDon> TimKiemHoaDon(string maHD)
        {
            return hoaDonDL.TimKiemHoaDon(maHD);
        }

        public List<ChiTietHoaDon> GetChiTietByMaHD(string maHD)
        {
            return chiTietHoaDonDL.GetChiTietByMaHD(maHD);
        }
    }
}
