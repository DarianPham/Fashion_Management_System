using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class NhapHangDL:DataProvider
    {
        // Trả về danh sách MaNCC gợi ý cho 1 sản phẩm (bạn sửa query phù hợp schema của bạn)
        public List<string> GetSuggestedNCC(string tenSP, string mau, string kichCo)
        {
            List<string> list = new List<string>();
            Connect();

            // *** Bạn nên điều chỉnh query sau theo bảng lưu thông tin NCC - sản phẩm của bạn. 
            // Đây lấy NCC đã từng cung cấp sản phẩm có tên tương tự trong quá khứ (nếu có).
            string sql = @"
                SELECT DISTINCT pn.MaNCC 
                FROM PhieuNhap pn
                JOIN ChiTietPhieuNhap ctpn ON pn.MaPN = ctpn.MaPN
                WHERE (ctpn.TenSP = @TenSP OR ctpn.TenSP LIKE '%' + @TenSP + '%')
                  AND (ctpn.MauSac = @Mau OR @Mau = '')
                  AND (ctpn.KichCo = @KichCo OR @KichCo = '')
            ";
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@TenSP", tenSP ?? "");
                cmd.Parameters.AddWithValue("@Mau", mau ?? "");
                cmd.Parameters.AddWithValue("@KichCo", kichCo ?? "");
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(dr["MaNCC"].ToString());
                }
                dr.Close();
            }

            // Nếu không thấy, bạn có thể trả về danh sách tất cả NCC (tùy yêu cầu)
            Disconnect();
            return list;
        }

        // Thêm phiếu nhập + chi tiết + cập nhật tồn kho (transaction)
        public void ThemPhieuNhapVaCapNhatTon(PhieuNhap pn, List<ChiTietPhieuNhap> ctpnList)
        {
            Connect();
            using (SqlTransaction tran = cn.BeginTransaction())
            {
                try
                {
                    // 1) Insert PhieuNhap
                    string sqlInsertPN = "INSERT INTO PhieuNhap(MaPN, MaNV, NgayNhap, TongTien, GhiChu) VALUES(@MaPN, @MaNV, @NgayNhap, @TongTien, @GhiChu)";
                    using (SqlCommand cmdPN = new SqlCommand(sqlInsertPN, cn, tran))
                    {
                        cmdPN.Parameters.AddWithValue("@MaPN", pn.MaPN);
                        cmdPN.Parameters.AddWithValue("@MaNV", pn.MaNV);
                        cmdPN.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
                        cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);
                        cmdPN.Parameters.AddWithValue("@GhiChu", (object)pn.GhiChu ?? DBNull.Value);
                        cmdPN.ExecuteNonQuery();
                    }

                    // 2) Insert ChiTietPhieuNhap + cập nhật tồn kho
                    foreach (var ct in ctpnList)
                    {
                        // a) Insert ChiTietPhieuNhap
                        string sqlInsertCTPN = @"
                    INSERT INTO ChiTietPhieuNhap
                        (MaCTPN, MaPN, MaNCC, MaCTSPK, MaCTSP_NCC, SoLuong, DonGiaNhap)
                    VALUES
                        (@MaCTPN, @MaPN, @MaNCC, @MaCTSPK, @MaCTSP_NCC, @SoLuong, @DonGiaNhap)";
                        using (SqlCommand cmdCT = new SqlCommand(sqlInsertCTPN, cn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
                            cmdCT.Parameters.AddWithValue("@MaPN", ct.MaPN);
                            cmdCT.Parameters.AddWithValue("@MaNCC", ct.MaNCC ?? (object)DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK ?? (object)DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@MaCTSP_NCC", ct.MaCTSP_NCC ?? (object)DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmdCT.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                            //cmdCT.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                            // cmdCT.Parameters.AddWithValue("@ThanhTien", ct.SoLuong * ct.DonGiaNhap);
                            cmdCT.ExecuteNonQuery();
                        }

                        decimal giaBan = ct.DonGiaNhap * 2;

                        if (!string.IsNullOrEmpty(ct.MaCTSPK))
                        {
                            // b) Cập nhật tồn kho và giá nếu CTSPK đã tồn tại
                            string sqlUpdateTon = @"
                        UPDATE ChiTietSanPhamKho
                        SET TonKho = TonKho + @SoLuong,
                            GiaNhapMacDinh = @GiaNhap,
                            GiaBan = @GiaBan
                        WHERE MaCTSPK = @MaCTSPK";
                            using (SqlCommand cmdUpd = new SqlCommand(sqlUpdateTon, cn, tran))
                            {
                                cmdUpd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdUpd.Parameters.AddWithValue("@GiaNhap", ct.DonGiaNhap);
                                cmdUpd.Parameters.AddWithValue("@GiaBan", giaBan);
                                cmdUpd.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK);
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // c) Trường hợp sản phẩm mới hoàn toàn, bạn phải xử lý tạo mới SP kho và CTSPK
                            string newMaCTSPK = GenerateNewMaCTSPK_WithConnection(tran);
                            string maSPK_for_insert = GetOrCreateMaSPKForTenSP(ct.TenSP, cn, tran); // bạn cần tự định nghĩa

                            string sqlInsertCTSPK = @"
                        INSERT INTO ChiTietSanPhamKho
                            (MaCTSPK, MaSPK, MauSac, KichCo, TonKho, GiaNhapMacDinh, GiaBan)
                        VALUES
                            (@MaCTSPK, @MaSPK, @MauSac, @KichCo, @TonKho, @GiaNhap, @GiaBan)";
                            using (SqlCommand cmdIns = new SqlCommand(sqlInsertCTSPK, cn, tran))
                            {
                                cmdIns.Parameters.AddWithValue("@MaCTSPK", newMaCTSPK);
                                cmdIns.Parameters.AddWithValue("@MaSPK", maSPK_for_insert);
                                cmdIns.Parameters.AddWithValue("@MauSac", ct.MauSac ?? (object)DBNull.Value);
                                cmdIns.Parameters.AddWithValue("@KichCo", ct.KichCo ?? (object)DBNull.Value);
                                cmdIns.Parameters.AddWithValue("@TonKho", ct.SoLuong);
                                cmdIns.Parameters.AddWithValue("@GiaNhap", ct.DonGiaNhap);
                                cmdIns.Parameters.AddWithValue("@GiaBan", giaBan);
                                cmdIns.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();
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
            //Connect();
            //using (SqlTransaction tran = cn.BeginTransaction())
            //{
            //    try
            //    {
            //        // 1) Insert PhieuNhap
            //        string sqlInsertPN = "INSERT INTO PhieuNhap(MaPN, MaNV, NgayNhap, TongTien, GhiChu) VALUES(@MaPN, @MaNV, @NgayNhap, @TongTien, @GhiChu)";
            //        using (SqlCommand cmdPN = new SqlCommand(sqlInsertPN, cn, tran))
            //        {
            //            cmdPN.Parameters.AddWithValue("@MaPN", pn.MaPN);
            //            cmdPN.Parameters.AddWithValue("@MaNV", pn.MaNV);
            //            cmdPN.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
            //            cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);
            //            cmdPN.Parameters.AddWithValue("@GhiChu", (object)pn.GhiChu ?? DBNull.Value);
            //            cmdPN.ExecuteNonQuery();
            //        }

            //        // 2) Với mỗi dòng chi tiết: insert ChiTietPhieuNhap, update/insert ChiTietSanPhamKho, cập nhật giá
            //        foreach (var ct in ctpnList)
            //        {
            //            // a) Insert ChiTietPhieuNhap
            //            string sqlInsertCTPN = @"
            //                INSERT INTO ChiTietPhieuNhap(MaCTPN, MaPN, MaNCC, MaCTSPK, MaCTSP_NCC, SoLuong, DonGiaNhap)
            //                VALUES(@MaCTPN, @MaPN, @MaNCC, @MaCTSPK, @TenSP, @MauSac, @KichCo, @SoLuong, @DonGiaNhap)";
            //            using (SqlCommand cmdCT = new SqlCommand(sqlInsertCTPN, cn, tran))
            //            {
            //                cmdCT.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
            //                cmdCT.Parameters.AddWithValue("@MaPN", ct.MaPN);
            //                cmdCT.Parameters.AddWithValue("@MaNCC", ct.MaNCC ?? (object)DBNull.Value);
            //                cmdCT.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK ?? (object)DBNull.Value);
            //                //cmdCT.Parameters.AddWithValue("@TenSP", ct.TenSP ?? (object)DBNull.Value);
            //               // cmdCT.Parameters.AddWithValue("@MauSac", ct.MauSac ?? (object)DBNull.Value);
            //                //cmdCT.Parameters.AddWithValue("@KichCo", ct.KichCo ?? (object)DBNull.Value);
            //                cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            //                cmdCT.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
            //                cmdCT.ExecuteNonQuery();
            //            }

            //            decimal giaBan = ct.DonGiaNhap * 2;

            //            if (!string.IsNullOrEmpty(ct.MaCTSPK))
            //            {
            //                // b) Nếu MaCTSPK có sẵn => update tồn kho và giá
            //                string sqlUpdateTon = @"
            //                    UPDATE ChiTietSanPhamKho
            //                    SET TonKho = TonKho + @SoLuong,
            //                        GiaNhapMacDinh = @GiaNhap,
            //                        GiaBan = @GiaBan
            //                    WHERE MaCTSPK = @MaCTSPK";
            //                using (SqlCommand cmdUpd = new SqlCommand(sqlUpdateTon, cn, tran))
            //                {
            //                    cmdUpd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            //                    cmdUpd.Parameters.AddWithValue("@GiaNhap", ct.DonGiaNhap);
            //                    cmdUpd.Parameters.AddWithValue("@GiaBan", giaBan);
            //                    cmdUpd.Parameters.AddWithValue("@MaCTSPK", ct.MaCTSPK);
            //                    cmdUpd.ExecuteNonQuery();
            //                }
            //            }
            //            else
            //            {
            //                // c) Nếu MaCTSPK null => chưa có trong kho: cần insert mới ChiTietSanPhamKho (và có thể SanPhamKho)
            //                // Trong hệ của bạn, bạn có thể gọi BL để tạo MaSPK/MaCTSPK và insert. 
            //                // Mình đưa 1 ví dụ insert mới vào ChiTietSanPhamKho (bạn cần thêm việc tạo MaSPK nếu chưa có)
            //                string newMaCTSPK = GenerateNewMaCTSPK_WithConnection(tran); // helper bên dưới

            //                string sqlInsertCTSPK = @"
            //                    INSERT INTO ChiTietSanPhamKho(MaCTSPK, MaSPK, MauSac, KichCo, TonKho, GiaNhapMacDinh, GiaBan)
            //                    VALUES(@MaCTSPK, @MaSPK, @MauSac, @KichCo, @TonKho, @GiaNhap, @GiaBan)";
            //                // MaSPK: bạn nên xác định MaSPK dựa TenSP -> nếu ko tồn tại tạo mới SanPhamKho
            //                string maSPK_for_insert = GetOrCreateMaSPKForTenSP(ct.TenSP, cn, tran); // bạn implement theo hệ hiện có

            //                using (SqlCommand cmdIns = new SqlCommand(sqlInsertCTSPK, cn, tran))
            //                {
            //                    cmdIns.Parameters.AddWithValue("@MaCTSPK", newMaCTSPK);
            //                    cmdIns.Parameters.AddWithValue("@MaSPK", maSPK_for_insert);
            //                    //cmdIns.Parameters.AddWithValue("@MauSac", ct.MauSac ?? (object)DBNull.Value);
            //                    //cmdIns.Parameters.AddWithValue("@KichCo", ct.KichCo ?? (object)DBNull.Value);
            //                    cmdIns.Parameters.AddWithValue("@TonKho", ct.SoLuong);
            //                    cmdIns.Parameters.AddWithValue("@GiaNhap", ct.DonGiaNhap);
            //                    cmdIns.Parameters.AddWithValue("@GiaBan", giaBan);
            //                    cmdIns.ExecuteNonQuery();
            //                }

            //                // Và có thể cập nhật lại MaCTPN.MaCTSPK nếu cần (ngược lại OK)
            //            }
            //        }

            //        tran.Commit();
            //    }
            //    catch
            //    {
            //        tran.Rollback();
            //        throw;
            //    }
            //    finally
            //    {
            //        Disconnect();
            //    }
            //}
        }

        // Helper: generate new MaCTPN (vd CTPN001)
        public string GenerateNewMaCTPN()
        {
            Connect();
            string sql = "SELECT TOP 1 MaCTPN FROM ChiTietPhieuNhap ORDER BY MaCTPN DESC";
            object obj = new SqlCommand(sql, cn).ExecuteScalar();
            Disconnect();
            if (obj != null)
            {
                string last = obj.ToString(); // CTPNxxx
                int num = int.Parse(last.Substring(4)) + 1;
                return "CTPN" + num.ToString("000");
            
            }
            else return "CTPN001";
        }

        // Helper: generate new MaCTSPK using current connection/transaction
        private string GenerateNewMaCTSPK_WithConnection(SqlTransaction tran)
        {
            // đơn giản: lấy top 1 từ DB trong transaction
            string sql = "SELECT TOP 1 MaCTSPK FROM ChiTietSanPhamKho ORDER BY MaCTSPK DESC";
            using (SqlCommand cmd = new SqlCommand(sql, cn, tran))
            {
                object obj = cmd.ExecuteScalar();
                if (obj != null)
                {
                    string last = obj.ToString();
                    int num = int.Parse(last.Substring(2)) + 1;
                    return "CT" + num.ToString("000");
                }
                else return "CT001";
            }
        }

        // Helper: GetOrCreateMaSPKForTenSP: bạn cần implement logic tạo hoặc lấy MaSPK theo TenSP
        private string GetOrCreateMaSPKForTenSP(string tenSP, SqlConnection conn, SqlTransaction tran)
        {
            // TẠM GIAO: cố gắng tìm MaSPK theo tên rồi trả về, nếu không có thì tạo mới (bạn có thể dùng SanPhamKhoDL.GenerateNewMaSPK)
            string sql = "SELECT TOP 1 MaSPK FROM SanPhamKho WHERE TenSP_Kho = @TenSP";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TenSP", tenSP ?? "");
                object obj = cmd.ExecuteScalar();
                if (obj != null) return obj.ToString();
            }

            // Nếu chưa có, tạo mới MaSPK (phải đảm bảo format)
            string newMaSPK = GenerateNewMaSPK_WithConnection(tran);

            string sqlInsertSP = "INSERT INTO SanPhamKho(MaSPK, MaLoai, TenSP_Kho, MoTa) VALUES(@MaSPK, @MaLoai, @TenSP, NULL)";
            using (SqlCommand cmd = new SqlCommand(sqlInsertSP, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaSPK", newMaSPK);
                cmd.Parameters.AddWithValue("@MaLoai", "DEFAULT"); // bạn sửa phù hợp
                cmd.Parameters.AddWithValue("@TenSP", tenSP ?? "");
                cmd.ExecuteNonQuery();
            }
            return newMaSPK;
        }

        private string GenerateNewMaSPK_WithConnection(SqlTransaction tran)
        {
            string sql = "SELECT TOP 1 MaSPK FROM SanPhamKho ORDER BY MaSPK DESC";
            using (SqlCommand cmd = new SqlCommand(sql, cn, tran))
            {
                object obj = cmd.ExecuteScalar();
                if (obj != null)
                {
                    string last = obj.ToString(); // SPKxxx
                    int num = int.Parse(last.Substring(3)) + 1;
                    return "SPK" + num.ToString("000");
                }
                else return "SPK001";
            }
        }

        public string GenerateNewMaPN()
        {
            Connect();
            string sql = "SELECT TOP 1 MaPN FROM PhieuNhap ORDER BY MaPN DESC";
            string last = new SqlCommand(sql, cn).ExecuteScalar() as string;
            Disconnect();
            if (!string.IsNullOrEmpty(last))
            {
                int num = int.Parse(last.Substring(2)) + 1;
                return "PN" + num.ToString("000");
            }
            return "PN001";
        }


        public (string MaCTSP_NCC, string MaSP_NCC, string MaNCC, decimal GiaNhap)?
    TimThongTinSP_NCC(string tenSP, string mauSac, string kichCo)
        {
            Connect();
            string sql = @"
        SELECT TOP 1 
            ct.MaCTSP_NCC, spncc.MaSP_NCC, spncc.MaNCC, ct.GiaNhap
        FROM ChiTietSanPhamNCC ct
        JOIN SanPhamNCC spncc ON ct.MaSP_NCC = spncc.MaSP_NCC
        WHERE spncc.TenSP_NCC = @TenSP
          AND ct.MauSac = @MauSac
          AND ct.KichCo = @KichCo ";

            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MauSac", mauSac);
                cmd.Parameters.AddWithValue("@KichCo", kichCo);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string maCTSP_NCC = reader["MaCTSP_NCC"].ToString();
                        string maSP_NCC = reader["MaSP_NCC"].ToString();
                        string maNCC = reader["MaNCC"].ToString();
                        decimal giaNhap = Convert.ToDecimal(reader["GiaNhap"]);

                        Disconnect();
                        return (maCTSP_NCC, maSP_NCC, maNCC, giaNhap);
                    }
                }
            }
            Disconnect();
            return null;
        }
    }
}
