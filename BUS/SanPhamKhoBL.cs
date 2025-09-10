using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class SanPhamKhoBL
    {
        private SanPhamKhoDL spkDL = new SanPhamKhoDL();

        // Lấy danh sách sản phẩm kho theo mã
        public List<SanPhamKho> GetByMaSPK(string maSPK)
        {
            if (string.IsNullOrWhiteSpace(maSPK))
                throw new ArgumentException("Mã sản phẩm kho không được để trống!");

            return spkDL.GetByMaSPK(maSPK);
        }
        public List<SanPhamKho> GetAll()
        {
            return spkDL.GetAll();
        }

        // Thêm sản phẩm kho mới (tự sinh mã)
        public bool Insert(SanPhamKho sp)
        {
            if (sp == null)
                throw new ArgumentNullException(nameof(sp));

            // Luôn sinh mã mới khi thêm
            sp.MaSPK = spkDL.GenerateNewMaSPK();

            if (string.IsNullOrWhiteSpace(sp.MaLoai))
                throw new ArgumentException("Mã loại không được để trống!");
            if (string.IsNullOrWhiteSpace(sp.TenSP_Kho))
                throw new ArgumentException("Tên sản phẩm kho không được để trống!");

            return spkDL.Insert(sp);
        }

        // Cập nhật sản phẩm kho
        public bool Update(SanPhamKho sp)
        {
            if (sp == null)
                throw new ArgumentNullException(nameof(sp));

            if (string.IsNullOrWhiteSpace(sp.MaSPK))
                throw new ArgumentException("Mã sản phẩm kho không được để trống khi cập nhật!");

            return spkDL.Update(sp);
        }

        // Hàm này vẫn để public nếu cần dùng ở chỗ khác
        public string GenerateNewMaSPK()
        {
            return spkDL.GenerateNewMaSPK();
        }
    }
}
