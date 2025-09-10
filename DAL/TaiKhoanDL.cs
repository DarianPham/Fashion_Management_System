using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TaiKhoanDL : DataProvider
    {
        public DataTable GetAllTaiKhoan()
        {
            try
            {
                Connect();
                string sql = @"
            SELECT nv.MaNV, nv.TenNV, nv.ChucVu,
                   tk.MaTK, tk.TenDangNhap, tk.MatKhau, tk.QuyenHan
            FROM NhanVien nv
            LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
            ORDER BY nv.MaNV";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, cn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            finally
            {
                Disconnect();
            }
            //try
            //{
            //    Connect();
            //    string sql = @"
            //    SELECT tk.MaTK, tk.MaNV, nv.TenNV, nv.ChucVu, tk.TenDangNhap, tk.MatKhau, tk.QuyenHan
            //    FROM TaiKhoan tk
            //    JOIN NhanVien nv ON tk.MaNV = nv.MaNV";
            //    SqlDataAdapter adapter = new SqlDataAdapter(sql, cn);
            //    DataTable table = new DataTable();
            //    adapter.Fill(table);
            //    return table;
            //}
            //finally
            //{
            //    Disconnect();
            //}
        }
        //Cơ sở để e tạo nút lọc nha thầy
        public DataTable GetNhanVienChuaCoTaiKhoan()
        {
            try
            {
                Connect();
                string sql = @"
            SELECT 
                tk.MaTK,
                nv.MaNV,
                nv.TenNV,
                tk.TenDangNhap,
                tk.MatKhau,
                tk.QuyenHan,
                nv.ChucVu
            FROM NhanVien nv
            LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
            WHERE tk.MaNV IS NULL";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            finally
            {
                Disconnect();
            }
            //////////////////////////////////////
            //try
            //{
            //    Connect();
            //    string sql = @"
            //SELECT nv.MaNV, nv.TenNV, nv.ChucVu
            //FROM NhanVien nv
            //LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
            //WHERE tk.MaNV IS NULL";
            //    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            //    DataTable dt = new DataTable();
            //    da.Fill(dt);
            //    return dt;
            //}
            //finally
            //{
            //    Disconnect();
            //}
            ///////////////////////////////////////////////////////////////////////
            //string sql = @"
            //    SELECT MaNV, TenNV, ChucVu
            //    FROM NhanVien
            //    WHERE MaNV NOT IN (SELECT MaNV FROM TaiKhoan)";
            //Connect();
            //SqlDataAdapter da = new SqlDataAdapter(sql, cn);
            //DataTable dt = new DataTable();
            //da.Fill(dt);
            //Disconnect();
            //return dt;
        }
        public bool InsertTaiKhoan(TaiKhoan tk)
        {
            try
            {
                string sql = "INSERT INTO TaiKhoan (MaTK, MaNV, TenDangNhap, MatKhau, QuyenHan) VALUES (@matk, @manv, @user, @pass, @role)";
                Connect();
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@matk", tk.MaTK);
                cmd.Parameters.AddWithValue("@manv", tk.MaNV);
                cmd.Parameters.AddWithValue("@user", tk.Username);
                cmd.Parameters.AddWithValue("@pass", tk.Password);
                cmd.Parameters.AddWithValue("@role", tk.Role);
                int rows = cmd.ExecuteNonQuery();
                Disconnect();
                return rows > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public bool UpdateTaiKhoan(TaiKhoan tk)
        {
            try
            {
                string sql = "UPDATE TaiKhoan SET TenDangNhap=@user, MatKhau=@pass, QuyenHan=@role WHERE MaTK=@matk";
                Connect();
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@matk", tk.MaTK);
                cmd.Parameters.AddWithValue("@user", tk.Username);
                cmd.Parameters.AddWithValue("@pass", tk.Password);
                cmd.Parameters.AddWithValue("@role", tk.Role);
                int rows = cmd.ExecuteNonQuery();
                Disconnect();
                return rows > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public bool DeleteTaiKhoan(string maNV) //Xoa theo ma nhan vien 
        {
            try
            {
                Connect();
                string sql = "DELETE FROM TaiKhoan WHERE MaNV=@maNV";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@maNV", maNV);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public string GenerateNewMaTK() // Ma tai khoan tu tang nha
        {
            Connect();
            string sql = "SELECT TOP 1 MaTK FROM TaiKhoan ORDER BY MaTK DESC";
            SqlCommand cmd = new SqlCommand(sql, cn);
            object result = cmd.ExecuteScalar();
            Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // ví dụ MTK005
                int number = int.Parse(lastId.Substring(3)) + 1;
                return "TK" + number.ToString("000");
            }
            else
            {
                return "TK001";
            }
        }

        public DataTable SearchTaiKhoan(string keyword)
        {
            try
            {
                Connect();
                string sql = @"
            SELECT tk.MaTK, tk.MaNV, nv.TenNV, nv.ChucVu, tk.TenDangNhap, tk.MatKhau, tk.QuyenHan
            FROM TaiKhoan tk
            JOIN NhanVien nv ON tk.MaNV = nv.MaNV
            WHERE nv.TenNV LIKE @kw OR tk.TenDangNhap LIKE @kw";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            finally
            {
                Disconnect();
            }
        }
    }
}
