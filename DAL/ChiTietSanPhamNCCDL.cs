using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class ChiTietSanPhamNCCDL : DataProvider
    {
        DataProvider dp = new DataProvider();

        public List<ChiTietSanPhamNCC> GetByMaSP(string maSP)
        {
            List<ChiTietSanPhamNCC> list = new List<ChiTietSanPhamNCC>();
            dp.Connect();
            string sql = "SELECT * FROM ChiTietSanPhamNCC WHERE MaSP_NCC=@MaSP";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ChiTietSanPhamNCC
                {
                    MaCTSP_NCC = dr["MaCTSP_NCC"].ToString(),
                    MaSP_NCC = dr["MaSP_NCC"].ToString(),
                    MauSac = dr["MauSac"].ToString(),
                    KichCo = dr["KichCo"].ToString(),
                    GiaNhap = decimal.Parse(dr["GiaNhap"].ToString()),
                    GhiChu = dr["GhiChu"].ToString()
                });
            }
            dp.Disconnect();
            return list;
        }

        public bool Insert(ChiTietSanPhamNCC ct)
        {
            string sql = "INSERT INTO ChiTietSanPhamNCC VALUES (@MaCTSP,@MaSP,@MauSac,@KichCo,@GiaNhap,@GhiChu)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaCTSP", ct.MaCTSP_NCC);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP_NCC);
            cmd.Parameters.AddWithValue("@MauSac", ct.MauSac);
            cmd.Parameters.AddWithValue("@KichCo", ct.KichCo);
            cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
            cmd.Parameters.AddWithValue("@GhiChu", ct.GhiChu);
            int rows = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return rows > 0;
        }

        public string GenerateNewMaCTSP()
        {
            dp.Connect();
            string sql = "SELECT TOP 1 MaCTSP_NCC FROM ChiTietSanPhamNCC ORDER BY MaCTSP_NCC DESC";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            object result = cmd.ExecuteScalar();
            dp.Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // ví dụ CTN005
                int number = int.Parse(lastId.Substring(3)) + 1;
                return "CTN" + number.ToString("000");
            }
            else
            {
                return "CTN001";
            }
        }

        public bool UpdateChiTietSPNCC(ChiTietSanPhamNCC ct)
        {
            
                string sql = "UPDATE ChiTietSanPhamNCC " +
                             "SET MaSP_NCC = @MaSP_NCC, MauSac = @MauSac, KichCo = @KichCo, GiaNhap = @GiaNhap, GhiChu = @GhiChu " +
                             "WHERE MaCTSP_NCC = @MaCTSP_NCC";

                try
                {
                    dp.Connect();
                    using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
                    {
                        cmd.Parameters.AddWithValue("@MaCTSP_NCC", ct.MaCTSP_NCC);
                        cmd.Parameters.AddWithValue("@MaSP_NCC", ct.MaSP_NCC);
                        cmd.Parameters.AddWithValue("@MauSac", ct.MauSac ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@KichCo", ct.KichCo ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                        cmd.Parameters.AddWithValue("@GhiChu", ct.GhiChu ?? (object)DBNull.Value);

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
