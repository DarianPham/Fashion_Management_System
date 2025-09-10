using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class NhaCungCapDL:DataProvider
    {
        DataProvider dp = new DataProvider();
        public List<NhaCungCap> GetAll()
        {
            List<NhaCungCap> list = new List<NhaCungCap>();
            dp.Connect();
            string sql = "SELECT * FROM NhaCungCap";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new NhaCungCap
                {
                    MaNCC = dr["MaNCC"].ToString(),
                    TenNCC = dr["TenNCC"].ToString(),
                    DiaChi = dr["DiaChi"].ToString(),
                    DienThoai = dr["DienThoai"].ToString(),
                    Email = dr["Email"].ToString(),
                    GhiChu = dr["GhiChu"].ToString()
                });
            }
            dp.Disconnect();
            return list;
        }

        //Lấy nhà cung cấp dựa vào tên sản phẩm ( lịch sử chi tiết phiếu nhập )
        public List<NhaCungCap> GetSuggestedByProduct(string tenSP, string mauSac, string kichCo)
        {
            List<NhaCungCap> list = new List<NhaCungCap>();
            Connect();
            string sql = @"
                SELECT DISTINCT n.MaNCC, n.TenNCC
                FROM ChiTietPhieuNhap ctp
                INNER JOIN NhaCungCap n ON ctp.MaNCC = n.MaNCC
                INNER JOIN ChiTietSanPhamKho ct ON ctp.MaCTSPK = ct.MaCTSPK
                INNER JOIN SanPhamKho sp ON ct.MaSPK = sp.MaSPK
                WHERE sp.TenSP_Kho = @TenSP AND ct.MauSac = @MauSac AND ct.KichCo = @KichCo";
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@TenSP", tenSP ?? "");
                cmd.Parameters.AddWithValue("@MauSac", mauSac ?? "");
                cmd.Parameters.AddWithValue("@KichCo", kichCo ?? "");
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new NhaCungCap
                        {
                            MaNCC = dr["MaNCC"].ToString(),
                            TenNCC = dr["TenNCC"].ToString()
                        });
                    }
                }
            }
            Disconnect();
            return list;
        }
        public bool Insert(NhaCungCap ncc)
        {
            string sql = "INSERT INTO NhaCungCap VALUES (@MaNCC,@TenNCC,@DiaChi,@DienThoai,@Email,@GhiChu)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
            cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
            cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
            cmd.Parameters.AddWithValue("@DienThoai", ncc.DienThoai);
            cmd.Parameters.AddWithValue("@Email", ncc.Email);
            cmd.Parameters.AddWithValue("@GhiChu", ncc.GhiChu);
            int rows = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return rows > 0;
        }

        public bool Update(NhaCungCap ncc)
        {
            string sql = "UPDATE NhaCungCap SET TenNCC=@TenNCC, DiaChi=@DiaChi, DienThoai=@DienThoai, Email=@Email, GhiChu=@GhiChu WHERE MaNCC=@MaNCC";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
            cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
            cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
            cmd.Parameters.AddWithValue("@DienThoai", ncc.DienThoai);
            cmd.Parameters.AddWithValue("@Email", ncc.Email);
            cmd.Parameters.AddWithValue("@GhiChu", ncc.GhiChu);
            int rows = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return rows > 0;
        }

        public bool Delete(string maNCC)
        {
            string sql = "DELETE FROM NhaCungCap WHERE MaNCC=@MaNCC";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaNCC", maNCC);
            int rows = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return rows > 0;
        }

        public string GenerateNewMaNCC()
        {
            dp.Connect();
            string sql = "SELECT TOP 1 MaNCC FROM NhaCungCap ORDER BY MaNCC DESC";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            object result = cmd.ExecuteScalar();
            dp.Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // ví dụ NCC005
                int number = int.Parse(lastId.Substring(3)) + 1;
                return "NCC" + number.ToString("000");
            }
            else
            {
                return "NCC001";
            }
        }
    }
}
