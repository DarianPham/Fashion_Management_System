using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PhieuNhapDL:DataProvider
    {
        //public string GenerateNewMaPN()
        //{
        //    Connect();
        //    string sql = "SELECT TOP 1 MaPN FROM PhieuNhap ORDER BY MaPN DESC";
        //    string last = new SqlCommand(sql, cn).ExecuteScalar() as string;
        //    Disconnect();
        //    if (!string.IsNullOrEmpty(last))
        //    {
        //        int num = int.Parse(last.Substring(2)) + 1;
        //        return "PN" + num.ToString("000");
        //    }
        //    return "PN001";
        //}

        public bool InsertPhieuNhapVoiChiTiet(PhieuNhap pn, List<ChiTietPhieuNhap> dsCTPN)
        {
            Connect();
            using (var tran = cn.BeginTransaction())
            {
                try
                {
                    // Insert PhieuNhap
                    string sqlPn = "INSERT INTO PhieuNhap (MaPN, MaNV, NgayNhap, TongTien, GhiChu) VALUES (@MaPN,@MaNV,@NgayNhap,@TongTien,@GhiChu)";
                    using (var cmd = new SqlCommand(sqlPn, cn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaPN", pn.MaPN);
                        cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
                        cmd.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
                        cmd.Parameters.AddWithValue("@TongTien", pn.TongTien);
                        cmd.Parameters.AddWithValue("@GhiChu", pn.GhiChu ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    // Insert Chi tiết
                    string sqlCt = @"INSERT INTO ChiTietPhieuNhap (MaCTPN, MaPN, MaCTSPK, MaCTSP_NCC, MaNCC, SoLuong, DonGiaNhap)
                                 VALUES (@MaCTPN,@MaPN,@MaCTSPK,@MaCTSP_NCC,@MaNCC,@SoLuong,@DonGiaNhap)";
                    foreach (var ct in dsCTPN)
                    {
                        using (var cmd = new SqlCommand(sqlCt, cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
                            cmd.Parameters.AddWithValue("@MaPN", pn.MaPN);
                            cmd.Parameters.AddWithValue("@MaCTSPK", (object)ct.MaCTSPK ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaCTSP_NCC", (object)ct.MaCTSP_NCC ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaNCC", (object)ct.MaNCC ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmd.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
                finally
                {
                    Disconnect();
                }
            }
        }

    }
}
