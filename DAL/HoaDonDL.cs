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
    public class HoaDonDL:DataProvider
    {
        private DataProvider dp = new DataProvider();

        public List<HoaDon> GetAllHoaDon()
        {
            List<HoaDon> list = new List<HoaDon>();
            string sql = "SELECT * FROM HoaDon";

            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                HoaDon hd = new HoaDon(
                    dr["MaHD"].ToString(),
                    dr["MaKH"].ToString(),
                    dr["MaNV"].ToString(),
                    Convert.ToDateTime(dr["NgayLap"]),
                    Convert.ToDecimal(dr["TongTien"]),
                    dr["GhiChu"].ToString()
                );
                list.Add(hd);
            }
            dr.Close();
            dp.Disconnect();
            return list;
        }

        public List<HoaDon> TimKiemHoaDon(string maHD)
        {
            List<HoaDon> list = new List<HoaDon>();
            string sql = "SELECT * FROM HoaDon WHERE MaHD LIKE @maHD";

            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@maHD", "%" + maHD + "%");
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                HoaDon hd = new HoaDon(
                    dr["MaHD"].ToString(),
                    dr["MaKH"].ToString(),
                    dr["MaNV"].ToString(),
                    Convert.ToDateTime(dr["NgayLap"]),
                    Convert.ToDecimal(dr["TongTien"]),
                    dr["GhiChu"].ToString()
                );
                list.Add(hd);
            }
            dr.Close();
            dp.Disconnect();
            return list;
        }
        public string GenerateMaHD()
        {
            string sql = "SELECT MAX(MaHD) FROM HoaDon";
            object result = dp.MyExecuteScalar(sql, CommandType.Text);
            if (result == DBNull.Value || result == null)
                return "HD001";

            string maxMa = result.ToString();
            int id = int.Parse(maxMa.Substring(2));
            return "HD" + (id + 1).ToString("D3");
        }

        public int Insert(HoaDon hd)
        {
            string sql = "INSERT INTO HoaDon(MaHD, MaKH, MaNV, NgayLap, TongTien, GhiChu) " +
                         "VALUES(@MaHD, @MaKH, @MaNV, @NgayLap, @TongTien, @GhiChu)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
            cmd.Parameters.AddWithValue("@MaKH", hd.MaKH);
            cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
            cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
            cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
            cmd.Parameters.AddWithValue("@GhiChu", hd.GhiChu ?? "");
            int result = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return result;
        }
    }
}
