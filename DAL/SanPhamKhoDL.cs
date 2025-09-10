using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SanPhamKhoDL : DataProvider
    {
        DataProvider dp = new DataProvider();
        public List<SanPhamKho> GetAll()
        {
            List<SanPhamKho> list = new List<SanPhamKho>();
            dp.Connect();

            string sql = "SELECT * FROM SanPhamKho";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SanPhamKho
                {
                    MaSPK = dr["MaSPK"].ToString(),
                    MaLoai = dr["MaLoai"].ToString(),
                    TenSP_Kho = dr["TenSP_Kho"].ToString(),
                    MoTa = dr["MoTa"].ToString()
                });
            }

            dp.Disconnect();
            return list;
        }
        public List<SanPhamKho> GetByMaSPK(string maSPK)
        {
            List<SanPhamKho> list = new List<SanPhamKho>();
            dp.Connect();
            string sql = "SELECT * FROM SanPhamKho WHERE MaSPK=@maSPK";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaSPK", maSPK);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new SanPhamKho
                {
                    MaSPK = dr["MaSP_NCC"].ToString(),
                    MaLoai = dr["MaLoai"].ToString(),
                    TenSP_Kho = dr["TenSP_Kho"].ToString(),
                    MoTa = dr["MoTa"].ToString()
                });
            }
            dp.Disconnect();
            return list;
        }

        public bool Insert(SanPhamKho sp)
        {
            string sql = "INSERT INTO SanPhamKho (MaSPK, MaLoai, TenSP_Kho, MoTa) VALUES (@MaSPK, @MaLoai, @TenSP_Kho, @MoTa)";
            dp.Connect();

            using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
            {
                cmd.Parameters.AddWithValue("@MaSPK", sp.MaSPK);
                cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                cmd.Parameters.AddWithValue("@TenSP_Kho", sp.TenSP_Kho);
                cmd.Parameters.AddWithValue("@MoTa", sp.MoTa ?? (object)DBNull.Value);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public string GenerateNewMaSPK()
        {
            dp.Connect();
            string sql = "SELECT TOP 1 MaSPK FROM SanPhamKho ORDER BY MaSPK DESC";

            using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
            {
                object result = cmd.ExecuteScalar();
                dp.Disconnect();

                if (result != null && !string.IsNullOrEmpty(result.ToString()))
                {
                    string lastId = result.ToString(); // ví dụ: SPK005
                    int number = int.Parse(lastId.Substring(3)) + 1;
                    return "SPK" + number.ToString("000");
                }
                else
                {
                    return "SPK001";
                }
            }
        }

        public bool Update(SanPhamKho sp)
        {
            string sql = "UPDATE SanPhamKho " +
                         "SET MaLoai = @MaLoai, TenSP_Kho = @TenSP_Kho, MoTa = @MoTa " +
                         "WHERE MaSPK = @MaSPK";

            try
            {
                dp.Connect();
                using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
                {
                    cmd.Parameters.AddWithValue("@MaSPK", sp.MaSPK);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    cmd.Parameters.AddWithValue("@TenSP_Kho", sp.TenSP_Kho);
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
