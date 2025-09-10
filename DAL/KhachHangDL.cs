using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAL
{
    public class KhachHangDL: DataProvider
    {
        private DataProvider dp = new DataProvider();
        public DataTable GetAllKhachHang()
        {
            try
            {
                Connect();
                string sql = "SELECT * FROM KhachHang";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            finally
            {
                Disconnect();
            }
        }
        public string GenerateNewMaKH()
        {
            Connect();
            string sql = "SELECT TOP 1 MaKH FROM KhachHang ORDER BY MaKH DESC";
            SqlCommand cmd = new SqlCommand(sql, cn);
            object result = cmd.ExecuteScalar();
            Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // VD: KH005
                int number = int.Parse(lastId.Substring(2)) + 1;
                return "KH" + number.ToString("000");
            }
            else
            {
                return "KH001";
            }
        }
        public bool UpdateKhachHang(KhachHang kh)
        {
            try
            {
                Connect();
                string sql = @"UPDATE KhachHang SET TenKH=@ten, DiaChi=@diachi, DienThoai=@dienthoai, 
                               Email=@email, GhiChu=@ghichu WHERE MaKH=@ma";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@ma", kh.MaKH);
                cmd.Parameters.AddWithValue("@ten", kh.TenKH);
                cmd.Parameters.AddWithValue("@diachi", kh.DiaChi);
                cmd.Parameters.AddWithValue("@dienthoai", kh.DienThoai);
                cmd.Parameters.AddWithValue("@email", kh.Email);
                cmd.Parameters.AddWithValue("@ghichu", kh.GhiChu);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public bool DeleteKhachHang(string maKH)
        {
            try
            {
                Connect();
                string sql = "DELETE FROM KhachHang WHERE MaKH = @ma";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@ma", maKH);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                Disconnect();
            }
        }
        public DataTable SearchKhachHang(string keyword)
        {
            try
            {
                Connect();
                string sql = "SELECT * FROM KhachHang WHERE TenKH LIKE @kw";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            finally
            {
                Disconnect();
            }
        }


        //Truy vấn nhẹ nhẹ lấy top nha (Khoa)

        public DataTable GetTopKhachHang()
        {
            try
            {
                Connect();
                string sql = @"
            SELECT kh.MaKH, kh.TenKH, SUM(hd.TongTien) AS TongTien,
                   kh.DiaChi, kh.DienThoai, kh.Email, kh.GhiChu
            FROM KhachHang kh
            INNER JOIN HoaDon hd ON kh.MaKH = hd.MaKH
            GROUP BY kh.MaKH, kh.TenKH, kh.DiaChi, kh.DienThoai, kh.Email, kh.GhiChu
            ORDER BY SUM(hd.TongTien) DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            finally
            {
                Disconnect();
            }
        }


        /// <summary>
        /// Bên dưới liên quan đến nghiệp vụ bán hàng
        /// </summary>
        /// <returns></returns>
        public string GenerateMaKH()
        {
            string sql = "SELECT MAX(MaKH) FROM KhachHang";
            object result = dp.MyExecuteScalar(sql, CommandType.Text);
            if (result == DBNull.Value || result == null)
                return "KH001";

            string maxMa = result.ToString();
            int id = int.Parse(maxMa.Substring(3));
            return "KH" + (id + 1).ToString("D3");
        }
        public KhachHang GetKhachHangByInfo(string tenKH, string dienThoai, string email)
        {
            string sql = "SELECT * FROM KhachHang WHERE TenKH = @TenKH AND DienThoai = @DienThoai AND Email = @Email";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@TenKH", tenKH);
            cmd.Parameters.AddWithValue("@DienThoai", dienThoai);
            cmd.Parameters.AddWithValue("@Email", email);
            SqlDataReader reader = cmd.ExecuteReader();

            KhachHang kh = null;
            if (reader.Read())
            {
                kh = new KhachHang()
                {
                    MaKH = reader["MaKH"].ToString(),
                    TenKH = reader["TenKH"].ToString(),
                    DiaChi = reader["DiaChi"].ToString(),
                    DienThoai = reader["DienThoai"].ToString(),
                    Email = reader["Email"].ToString(),
                    GhiChu = reader["GhiChu"].ToString()
                };
            }
            reader.Close();
            dp.Disconnect();
            return kh;
        }
        public int Insert(KhachHang kh)
        {
            string sql = "INSERT INTO KhachHang(MaKH, TenKH, DiaChi, DienThoai, Email, GhiChu) " +
                         "VALUES(@MaKH, @TenKH, @DiaChi, @DienThoai, @Email, @GhiChu)";
            dp.Connect();
            SqlCommand cmd = new SqlCommand(sql, dp.cn);
            cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
            cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
            cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi ?? "");
            cmd.Parameters.AddWithValue("@DienThoai", kh.DienThoai ?? "");
            cmd.Parameters.AddWithValue("@Email", kh.Email ?? "");
            cmd.Parameters.AddWithValue("@GhiChu", kh.GhiChu ?? "");
            int result = cmd.ExecuteNonQuery();
            dp.Disconnect();
            return result;
        }




    }
}
