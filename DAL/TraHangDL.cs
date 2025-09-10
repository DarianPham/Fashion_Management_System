using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  class TraHangDL
    {
        DataProvider dp = new DataProvider();
        public string GenerateMaPDT()
        {
            string sql = "SELECT MAX(MaPDT) FROM PhieuDoiTra";
            object result = dp.MyExecuteScalar(sql, CommandType.Text);
            if (result == DBNull.Value || result == null)
                return "PDT001";

            string maxMa = result.ToString();
            int id = int.Parse(maxMa.Substring(3)); // bỏ 3 ký tự "PDT"
            return "PDT" + (id + 1).ToString("D3");
        }
        public string GenerateMaCTPDT()
        {
            string sql = "SELECT MAX(MaCTPDT) FROM ChiTietPhieuDoiTra";
            object result = dp.MyExecuteScalar(sql, CommandType.Text);
            if (result == DBNull.Value || result == null)
                return "CTPDT001";

            string maxMa = result.ToString();
            int id = int.Parse(maxMa.Substring(5)); // bỏ 5 ký tự "CTPDT"
            return "CTPDT" + (id + 1).ToString("D3");
        }

        public int InsertPhieuDoiTra(PhieuDoiTra pdt)
        {
            string sql = @"INSERT INTO PhieuDoiTra(MaPDT, MaHD, MaNV, MaKH, NgayDoiTra, TongTienHoan, LyDo) 
                           VALUES(@MaPDT,@MaHD,@MaNV,@MaKH,@NgayDoiTra,@TongTienHoan,@LyDo)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaPDT", pdt.MaPDT);
            cmd.Parameters.AddWithValue("@MaHD", pdt.MaHD);
            cmd.Parameters.AddWithValue("@MaNV", pdt.MaNV);
            cmd.Parameters.AddWithValue("@MaKH", pdt.MaKH);
            cmd.Parameters.AddWithValue("@NgayDoiTra", pdt.NgayDoiTra);
            cmd.Parameters.AddWithValue("@TongTienHoan", pdt.TongTienHoan);
            cmd.Parameters.AddWithValue("@LyDo", pdt.LyDo);

            int r = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return r;
        }

        public int InsertChiTietPhieuDoiTra(ChiTietPhieuDoiTra ct)
        {
            string sql = @"INSERT INTO ChiTietPhieuDoiTra(MaCTPDT, MaPDT, MaCTSPK, SoLuong, GiaHoan) 
                           VALUES(@MaCTPDT,@MaPDT,@MaCTSPK,@SoLuong,@GiaHoan)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaCTPDT", ct.MaCTPDT);
            cmd.Parameters.AddWithValue("@MaPDT", ct.MaPDT);
            cmd.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@GiaHoan", ct.GiaHoan);
            //cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);

            int r = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return r;
        }

        public int CapNhatTonKho(string maCTSPK, int soLuongTra)
        {
            string sql = "UPDATE ChiTietSanPhamKho SET TonKho = TonKho + @sl WHERE MaCTSPK = @ma";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@sl", soLuongTra);
            cmd.Parameters.AddWithValue("@ma", maCTSPK);

            int r = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return r;
        }
    }
}
