using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ThongKeDL:DataProvider
    {
        DataProvider dp = new DataProvider();

        public DataTable ThongKeDoanhThu(DateTime from, DateTime to)
        {
            string sql = @"
                SELECT hd.NgayLap, SUM(hd.TongTien) AS TongBan,
                       ISNULL(SUM(pdt.TongTienHoan),0) AS TongTra,
                       (SUM(hd.TongTien) - ISNULL(SUM(pdt.TongTienHoan),0)) AS LoiNhuan
                FROM HoaDon hd
                LEFT JOIN PhieuDoiTra pdt ON hd.MaHD = pdt.MaHD
                WHERE hd.NgayLap BETWEEN @from AND @to
                GROUP BY hd.NgayLap
                ORDER BY hd.NgayLap";

            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dp.Disconnect();
            return dt;
        }
    }
}
