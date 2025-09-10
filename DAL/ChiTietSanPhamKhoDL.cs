using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ChiTietSanPhamKhoDL: DataProvider
    {
        DataProvider dp = new DataProvider();

        // Lấy tất cả chi tiết theo MaSPK
        public List<ChiTietSanPhamKho> GetByMaSPK(string maSPK)
        {
            List<ChiTietSanPhamKho> list = new List<ChiTietSanPhamKho>();
            dp.Connect();

            string sql = "SELECT * FROM ChiTietSanPhamKho WHERE MaSPK = @MaSPK";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaSPK", maSPK);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ChiTietSanPhamKho
                {
                    MaCTSPK = dr["MaCTSPK"].ToString(),
                    MaSPK = dr["MaSPK"].ToString(),
                    KichCo = dr["KichCo"].ToString(),
                    MauSac = dr["MauSac"].ToString(),
                    TonKho = Convert.ToInt32(dr["TonKho"]),
                    GiaNhapMacDinh = Convert.ToDecimal(dr["GiaNhapMacDinh"]),
                    GiaBan = Convert.ToDecimal(dr["GiaBan"])
                });
            }
            dp.Disconnect();
            return list;
        }
        ///Lấy tồn thấp
        public List<ChiTietSanPhamKho> GetByTonKhoThap(int tonKhoToiDa)
        {
            List<ChiTietSanPhamKho> list = new List<ChiTietSanPhamKho>();
            dp.Connect();

            string sql = "SELECT * FROM ChiTietSanPhamKho WHERE TonKho <= @TonKhoToiDa";
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@TonKhoToiDa", tonKhoToiDa);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ChiTietSanPhamKho
                {
                    MaCTSPK = dr["MaCTSPK"].ToString(),
                    MaSPK = dr["MaSPK"].ToString(),
                    KichCo = dr["KichCo"].ToString(),
                    MauSac = dr["MauSac"].ToString(),
                    TonKho = Convert.ToInt32(dr["TonKho"]),
                    GiaNhapMacDinh = Convert.ToDecimal(dr["GiaNhapMacDinh"]),
                    GiaBan = Convert.ToDecimal(dr["GiaBan"]),
                    GhiChu = dr["GhiChu"]?.ToString()
                });
            }
            dp.Disconnect();
            return list;
        }
        /// Lấy tồn thấp ver2
        /// 
        public List<ChiTietSanPhamKho> GetByMaSPKAndTonKhoThap(string maSPK, int tonKhoToiDa)
        {
            List<ChiTietSanPhamKho> list = new List<ChiTietSanPhamKho>();
            dp.Connect();

            string sql = @"SELECT * 
                   FROM ChiTietSanPhamKho
                   WHERE MaSPK = @MaSPK AND TonKho <= @TonKhoToiDa";

            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaSPK", maSPK);
            cmd.Parameters.AddWithValue("@TonKhoToiDa", tonKhoToiDa);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ChiTietSanPhamKho
                {
                    MaCTSPK = dr["MaCTSPK"].ToString(),
                    MaSPK = dr["MaSPK"].ToString(),
                    KichCo = dr["KichCo"].ToString(),
                    MauSac = dr["MauSac"].ToString(),
                    TonKho = Convert.ToInt32(dr["TonKho"]),
                    GiaNhapMacDinh = Convert.ToDecimal(dr["GiaNhapMacDinh"]),
                    GiaBan = Convert.ToDecimal(dr["GiaBan"]),
                    GhiChu = dr["GhiChu"]?.ToString()
                });
            }

            dp.Disconnect();
            return list;
        }

        ///
        //Lấy mã spk tồn thấp
        public List<string> GetMaSPKCoTonKhoThap(int tonKhoToiDa)
        {
            List<string> list = new List<string>();
            dp.Connect();

            string sql = @"
        SELECT DISTINCT MaSPK
        FROM ChiTietSanPhamKho
        WHERE TonKho <= @TonKhoToiDa";

            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@TonKhoToiDa", tonKhoToiDa);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["MaSPK"].ToString());
            }

            dp.Disconnect();
            return list;
        }

        // Thêm chi tiết sản phẩm kho
        public bool Insert(ChiTietSanPhamKho ct)
        {
            string sql = @"INSERT INTO ChiTietSanPhamKho (MaCTSPK, MaSPK, KichCo, MauSac, TonKho, GiaNhapMacDinh, GiaBan)
                           VALUES (@MaCTSPK, @MaSPK, @KichCo, @MauSac, @TonKho, @GiaNhapMacDinh, @GiaBan)";
            dp.Connect();

            using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
            {
                cmd.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK);
                cmd.Parameters.AddWithValue("@MaSPK", ct.MaSPK);
                cmd.Parameters.AddWithValue("@KichCo", ct.KichCo);
                cmd.Parameters.AddWithValue("@MauSac", ct.MauSac);
                cmd.Parameters.AddWithValue("@TonKho", ct.TonKho);
                cmd.Parameters.AddWithValue("@GiaNhapMacDinh", ct.GiaNhapMacDinh);
                cmd.Parameters.AddWithValue("@GiaBan", ct.GiaBan);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        // Cập nhật chi tiết sản phẩm kho
        public bool Update(ChiTietSanPhamKho ct)
        {
            string sql = @"UPDATE ChiTietSanPhamKho
                           SET KichCo = @KichCo, MauSac = @MauSac, TonKho = @TonKho, GiaNhapMacDinh = @GiaNhapMacDinh, GiaBan = @GiaBan
                           WHERE MaCTSPK = @MaCTSPK";

            dp.Connect();
            using (SqlCommand cmd = new SqlCommand(sql, dp.cn))
            {
                cmd.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK);
                cmd.Parameters.AddWithValue("@KichCo", ct.KichCo);
                cmd.Parameters.AddWithValue("@MauSac", ct.MauSac);
                cmd.Parameters.AddWithValue("@TonKho", ct.TonKho);
                cmd.Parameters.AddWithValue("@GiaNhapMacDinh", ct.GiaNhapMacDinh);
                cmd.Parameters.AddWithValue("@GiaBan", ct.GiaBan);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Sinh mã mới cho ChiTietSanPhamKho
        public string GenerateNewMaCTSPK()
        {
            dp.Connect();
            string sql = "SELECT TOP 1 MaCTSPK FROM ChiTietSanPhamKho ORDER BY MaCTSPK DESC";

            object result = new SqlCommand(sql, dp.cn).ExecuteScalar();
            dp.Disconnect();

            if (result != null && !string.IsNullOrEmpty(result.ToString()))
            {
                string lastId = result.ToString(); // VD: CT001
                int number = int.Parse(lastId.Substring(2)) + 1;
                return "CT" + number.ToString("000");
            }
            else
            {
                return "CT001";
            }
        }

        //Ton kho giam do bans hàng
        public bool TruTonKho(string maCTSPK, int soLuongTru)
        {
            try
            {
                dp.Connect();

                // Kiểm tra tồn kho hiện tại
                string sqlCheck = "SELECT TonKho FROM ChiTietSanPhamKho WHERE MaCTSPK = @MaCTSPK";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, dp.cn);
                cmdCheck.Parameters.AddWithValue("@MaCTSPK", maCTSPK);

                object result = cmdCheck.ExecuteScalar();
                if (result == null) return false;

                int tonKhoHienTai = Convert.ToInt32(result);

                if (tonKhoHienTai < soLuongTru)
                {
                    dp.Disconnect();
                    return false; // Không đủ tồn kho
                }

                // Trừ tồn kho
                string sqlUpdate = "UPDATE ChiTietSanPhamKho SET TonKho = TonKho - @SoLuongTru WHERE MaCTSPK = @MaCTSPK";
                SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, dp.cn);
                cmdUpdate.Parameters.AddWithValue("@SoLuongTru", soLuongTru);
                cmdUpdate.Parameters.AddWithValue("@MaCTSPK", maCTSPK);

                int rows = cmdUpdate.ExecuteNonQuery();

                dp.Disconnect();

                return rows > 0;
            }
            catch
            {
                dp.Disconnect();
                return false;
            }
            //// Lấy tồn kho hiện tại
            //var ctsp = db.ChiTietSanPhamKhos.SingleOrDefault(x => x.MaCTSPK == maCTSPK);
            //if (ctsp == null) return false;

            //if (ctsp.TonKho < soLuongTru) return false; // Không đủ tồn kho

            //ctsp.TonKho -= soLuongTru;
            //db.SaveChanges();

            //return true;
        }



        ///Xử lý barcode, team giá
        ///
        public List<ChiTietSanPhamKho> GetAllChiTietSP()
        {
            List<ChiTietSanPhamKho> list = new List<ChiTietSanPhamKho>();

            try
            {
                dp.Connect();

                string sql = @"
                    SELECT ct.MaCTSPK, sp.TenSP_Kho, ct.MauSac, ct.KichCo, ct.GiaBan
                    FROM ChiTietSanPhamKho ct
                    INNER JOIN SanPhamKho sp ON ct.MaSPK = sp.MaSPK";

                SqlCommand cmd = new SqlCommand(sql, dp.cn);
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new ChiTietSanPhamKho
                    {
                        MaCTSPK = r["MaCTSPK"].ToString(),
                        TenSP_Kho = r["TenSP_Kho"].ToString(),
                        MauSac = r["MauSac"].ToString(),
                        KichCo = r["KichCo"].ToString(),
                        GiaBan = Convert.ToDecimal(r["GiaBan"])
                    });
                }

                r.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                dp.Disconnect();
            }

            return list;
        }

        ////Xử lý tìm dựa trên barcode
        ///
        public List<ChiTietSanPhamKho> TimKiemChiTietSPK(string keyword)
        {
            List<ChiTietSanPhamKho> list = new List<ChiTietSanPhamKho>();
            try
            {
                Connect();
                string sql = "SELECT MaCTSPK, MaSPK, MauSac, KichCo, GiaNhapMacDinh, GiaBan, TonKho, GhiChu " +
                             "FROM ChiTietSanPhamKho " +
                             "WHERE MaCTSPK LIKE @keyword";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ChiTietSanPhamKho ct = new ChiTietSanPhamKho
                    {
                        MaCTSPK = dr["MaCTSPK"].ToString(),
                        MaSPK = dr["MaSPK"].ToString(),
                        MauSac = dr["MauSac"].ToString(),
                        KichCo = dr["KichCo"].ToString(),
                        GiaNhapMacDinh = Convert.ToDecimal(dr["GiaNhapMacDinh"]),
                        GiaBan = Convert.ToDecimal(dr["GiaBan"]),
                        TonKho = Convert.ToInt32(dr["TonKho"]),
                        GhiChu = dr["GhiChu"].ToString()
                    };
                    list.Add(ct);
                }
                dr.Close();
            }
            finally
            {
                Disconnect();
            }
            return list;
        }












    }
}
