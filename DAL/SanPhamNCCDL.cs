using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class SanPhamNCCDL:DataProvider
    {
        DataProvider dp = new DataProvider();

        public List<SanPhamNCC> GetByMaNCC(string maNCC)
        {
            List<SanPhamNCC> list = new List<SanPhamNCC>();
            dp.Connect();
            string sql = "SELECT * FROM SanPhamNCC WHERE MaNCC=@MaNCC";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaNCC", maNCC);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new SanPhamNCC
                {
                    MaSP_NCC = dr["MaSP_NCC"].ToString(),
                    MaNCC = dr["MaNCC"].ToString(),
                    MaLoai = dr["MaLoai"].ToString(),
                    TenSP_NCC = dr["TenSP_NCC"].ToString(),
                    MoTa = dr["MoTa"].ToString()
                });
            }
            dp.Disconnect();
            return list;
        }

        public bool Insert(SanPhamNCC sp)
        {
            string sql = "INSERT INTO SanPhamNCC VALUES (@MaSP_NCC,@MaNCC,@MaLoai,@TenSP_NCC,@MoTa)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaSP_NCC", sp.MaSP_NCC);
            cmd.Parameters.AddWithValue("@MaNCC", sp.MaNCC);
            cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
            cmd.Parameters.AddWithValue("@TenSP_NCC", sp.TenSP_NCC);
            cmd.Parameters.AddWithValue("@MoTa", sp.MoTa);
            int rows = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return rows > 0;
        }

        public string GenerateNewMaSP()
        {
            dp.Connect();
            string sql = "SELECT TOP 1 MaSP_NCC FROM SanPhamNCC ORDER BY MaSP_NCC DESC";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            object result = cmd.ExecuteScalar();
            dp.Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // ví dụ SPN005
                int number = int.Parse(lastId.Substring(3)) + 1;
                return "SPN" + number.ToString("000");
            }
            else
            {
                return "SPN001";
            }
        }

        public bool Update(SanPhamNCC sp)
        {
            string sql = "UPDATE SanPhamNCC " +
                         "SET MaNCC = @MaNCC, MaLoai = @MaLoai, TenSP_NCC = @TenSP_NCC, MoTa = @MoTa " +
                         "WHERE MaSP_NCC = @MaSP_NCC";

            try
            {
                dp.Connect();
                using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
                {
                    cmd.Parameters.AddWithValue("@MaSP_NCC", sp.MaSP_NCC);
                    cmd.Parameters.AddWithValue("@MaNCC", sp.MaNCC);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    cmd.Parameters.AddWithValue("@TenSP_NCC", sp.TenSP_NCC);
                    cmd.Parameters.AddWithValue("@MoTa", sp.MoTa ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                dp.Disconnect();
            }
        }
    }
}
