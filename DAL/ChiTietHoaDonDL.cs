using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class ChiTietHoaDonDL: DataProvider
    {
        private DataProvider dp = new DataProvider();
        public List<ChiTietHoaDon> GetChiTietByMaHD(string maHD)
        {
            List<ChiTietHoaDon> list = new List<ChiTietHoaDon>();
            string sql = "SELECT * FROM ChiTietHoaDon WHERE MaHD = @maHD";

            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@maHD", maHD);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ChiTietHoaDon ct = new ChiTietHoaDon(
                    dr["MaCTHD"].ToString(),
                    dr["MaHD"].ToString(),
                    dr["MaCTSPK"].ToString(),
                    Convert.ToInt32(dr["SoLuong"]),
                    Convert.ToDecimal(dr["DonGiaBan"]),
                    Convert.ToDecimal(dr["ThanhTien"])
                );
                list.Add(ct);
            }
            dr.Close();
            dp.Disconnect();
            return list;
        }

        public string GenerateMaCTHD()
        {
            string sql = "SELECT MAX(MaCTHD) FROM ChiTietHoaDon";
            object result = dp.MyExecuteScalar(sql, CommandType.Text);
            if (result == DBNull.Value || result == null)
                return "CTHD001";

            string maxMa = result.ToString();
            int id = int.Parse(maxMa.Substring(4));
            return "CTHD" + (id + 1).ToString("D3");
        }

        public int Insert(ChiTietHoaDon cthd)
        {
            string sql = "INSERT INTO ChiTietHoaDon(MaCTHD, MaHD, MaCTSPK, SoLuong, DonGiaBan) " +
                         "VALUES(@MaCTHD, @MaHD, @MaCTSPK, @SoLuong, @DonGiaBan)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaCTHD", cthd.MaCTHD);
            cmd.Parameters.AddWithValue("@MaHD", cthd.MaHD);
            cmd.Parameters.AddWithValue("@MaCTSPK", cthd.MaCTSPK);
            cmd.Parameters.AddWithValue("@SoLuong", cthd.SoLuong);
            cmd.Parameters.AddWithValue("@DonGiaBan", cthd.DonGiaBan);
            //cmd.Parameters.AddWithValue("@ThanhTien", cthd.ThanhTien);
            int result = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return result;
        }
    }
}
