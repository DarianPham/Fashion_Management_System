using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class PhieuNhapBL
    {
        private PhieuNhapDL phieuNhapDL = new PhieuNhapDL();

        /// <summary>
        /// Sinh mã phiếu nhập mới (tự động tăng)
        /// </summary>
        /// <returns>Mã PN mới, ví dụ: PN001, PN002,...</returns>
        //public string GenerateNewMaPN()
        //{
        //    return phieuNhapDL.GenerateNewMaPN();
        //}

        /// <summary>
        /// Thêm phiếu nhập và danh sách chi tiết vào CSDL, đồng thời cập nhật tồn kho
        /// </summary>
        /// <param name="pn">Thông tin phiếu nhập</param>
        /// <param name="dsCTPN">Danh sách chi tiết phiếu nhập</param>
        public void ThemPhieuNhapVaCapNhatTon(PhieuNhap pn, List<ChiTietPhieuNhap> dsCTPN)
        {
            // Gọi DAL để thêm phiếu nhập và chi tiết
            bool result = phieuNhapDL.InsertPhieuNhapVoiChiTiet(pn, dsCTPN);

            // Nếu cần, xử lý logic cập nhật tồn kho ở đây
            // Ví dụ: gọi các lớp tồn kho để tăng số lượng sản phẩm lên
            // => bạn có thể tích hợp thêm ở đây hoặc viết riêng trong DAL/BL liên quan đến kho

            if (!result)
            {
                throw new Exception("Không thể lưu phiếu nhập.");
            }

            // Nếu thành công, có thể ghi log hoặc xử lý thêm logic tùy yêu cầu
        }
    }
}
