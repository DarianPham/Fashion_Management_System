using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BUS
{
    public class ChiTietSanPhamKhoBL
    {
        private ChiTietSanPhamKhoDL ctDL = new ChiTietSanPhamKhoDL();

        public List<ChiTietSanPhamKho> GetByMaSPK(string maSPK)
        {
            if (string.IsNullOrWhiteSpace(maSPK))
                throw new ArgumentException("Mã sản phẩm kho không được để trống!");

            return ctDL.GetByMaSPK(maSPK);
        }

        //ver1 
        public List<ChiTietSanPhamKho> GetByTonKhoThap(int tonKhoToiDa)
        {
            if (tonKhoToiDa < 0)
                throw new ArgumentException("Số tồn kho tối đa không hợp lệ!");
            return ctDL.GetByTonKhoThap(tonKhoToiDa);
        }
        ///ver 2
        public List<string> GetMaSPKCoTonKhoThap(int tonKhoToiDa)
        {
            if (tonKhoToiDa < 0)
                throw new ArgumentException("Ngưỡng tồn kho không hợp lệ!");
            return ctDL.GetMaSPKCoTonKhoThap(tonKhoToiDa);
        }

        public List<ChiTietSanPhamKho> GetByMaSPKAndTonKhoThap(string maSPK, int tonKhoToiDa)
        {
            if (string.IsNullOrWhiteSpace(maSPK))
                throw new ArgumentException("Mã sản phẩm kho không được rỗng!");
            if (tonKhoToiDa < 0)
                throw new ArgumentException("Ngưỡng tồn kho không hợp lệ!");
            return ctDL.GetByMaSPKAndTonKhoThap(maSPK, tonKhoToiDa);
        }

        public bool Insert(ChiTietSanPhamKho ct)
        {
            if (ct == null)
                throw new ArgumentNullException(nameof(ct));

            ct.MaCTSPK = ctDL.GenerateNewMaCTSPK();

            if (string.IsNullOrWhiteSpace(ct.MaSPK))
                throw new ArgumentException("Mã sản phẩm kho không được để trống!");
            if (string.IsNullOrWhiteSpace(ct.KichCo))
                throw new ArgumentException("Kích thước không được để trống!");
            if (string.IsNullOrWhiteSpace(ct.MauSac))
                throw new ArgumentException("Màu sắc không được để trống!");

            return ctDL.Insert(ct);
        }

        public bool Update(ChiTietSanPhamKho ct)
        {
            if (ct == null)
                throw new ArgumentNullException(nameof(ct));
            if (string.IsNullOrWhiteSpace(ct.MaCTSPK))
                throw new ArgumentException("Mã chi tiết sản phẩm kho không được để trống!");

            return ctDL.Update(ct);
        }

        public string GenerateNewMaCTSPK()
        {
            return ctDL.GenerateNewMaCTSPK();
        }
        public bool TruTonKho(string maCTSPK, int soLuongTru)
        {
            // Bạn có thể thêm logic nghiệp vụ nếu cần
            return ctDL.TruTonKho(maCTSPK, soLuongTru);
        }



        ///Barcode, team giá
        ///
        public List<ChiTietSanPhamKho> GetAllChiTietSP()
        {
            return ctDL.GetAllChiTietSP();
        }

        public List<ChiTietSanPhamKho> TimKiemChiTietSPK(string keyword)
        {
            return ctDL.TimKiemChiTietSPK(keyword);
        }
    }
}
