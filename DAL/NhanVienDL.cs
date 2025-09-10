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
    public class NhanVienDL:DataProvider 
    {
        public DataTable GetAllNhanVien()
        {
            try
            {
                Connect();
                string sql = "SELECT * FROM NhanVien";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, cn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
            finally
            {
                Disconnect();
            }
        }

        public bool InsertNhanVien(NhanVien nv)
        {
            try
            {
                Connect();
                string sql = @"INSERT INTO NhanVien 
                            (MaNV, TenNV, ChucVu, DienThoai, Email, DiaChi, NgayVaoLam)
                           VALUES 
                            (@manv, @ten, @chucvu, @sodienthoai, @email, @diachi, @ngayvaolam)";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@manv", SqlDbType.NVarChar, 10).Value = nv.MaNV;
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 200).Value = nv.TenNV;
                    cmd.Parameters.Add("@chucvu", SqlDbType.NVarChar, 100).Value = nv.ChucVu;
                    cmd.Parameters.Add("@sodienthoai", SqlDbType.NVarChar, 20).Value = nv.DienThoai;
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = nv.Email;
                    cmd.Parameters.Add("@diachi", SqlDbType.NVarChar, 255).Value = nv.DiaChi;
                    cmd.Parameters.Add("@ngayvaolam", SqlDbType.Date).Value = nv.NgayVaoLam;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                Disconnect();
            }
        //try
        //{
        //    Connect();
        //    string sql = "INSERT INTO NhanVien (TenNV, ChucVu, DienThoai, Email, DiaChi, NgayVaoLam) " +
        //                 "VALUES (@ten, @chucvu, @sodienthoai, @email, @diachi, @ngayvaolam)";
        //    SqlCommand cmd = new SqlCommand(sql, cn);
        //    cmd.Parameters.AddWithValue("@ten", nv.TenNV);
        //    cmd.Parameters.AddWithValue("@chucvu", nv.ChucVu);
        //    cmd.Parameters.AddWithValue("@sodienthoai", nv.DienThoai);
        //    cmd.Parameters.AddWithValue("@email", nv.Email);
        //    cmd.Parameters.AddWithValue("@diachi", nv.DiaChi);
        //    cmd.Parameters.AddWithValue("@ngayvaolam", nv.NgayVaoLam);
        //    return cmd.ExecuteNonQuery() > 0;
        //}
        //finally
        //{
        //    Disconnect();
        //}
    }
        public string GenerateNewMaNV()
        {
            Connect();
            string sql = "SELECT TOP 1 MaNV FROM NhanVien ORDER BY MaNV DESC";
            SqlCommand cmd = new SqlCommand(sql, cn);
            object result = cmd.ExecuteScalar();
            Disconnect();

            if (result != null)
            {
                string lastId = result.ToString(); // ví dụ NV005
                int number = int.Parse(lastId.Substring(2)) + 1;
                return "NV" + number.ToString("000");
            }
            else
            {
                return "NV001";
            }
        }


        public bool UpdateNhanVien(NhanVien nv)
        {
            try
            {
                Connect();
                string sql = "UPDATE NhanVien SET TenNV=@ten, ChucVu=@chucvu, DienThoai=@dienthoai, Email=@email, DiaChi=@diachi, NgayVaoLam=@ngayvaolam WHERE MaNV=@ma";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@ma", nv.MaNV);
                cmd.Parameters.AddWithValue("@ten", nv.TenNV);
                cmd.Parameters.AddWithValue("@chucvu", nv.ChucVu);
                cmd.Parameters.AddWithValue("@dienthoai", nv.DienThoai);
                cmd.Parameters.AddWithValue("@email", nv.Email);
                cmd.Parameters.AddWithValue("@diachi", nv.DiaChi);
                cmd.Parameters.AddWithValue("@ngayvaolam", nv.NgayVaoLam);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public bool DeleteNhanVien(string maNV)
        {
            try
            {
                Connect();
                string sql = "DELETE FROM NhanVien WHERE MaNV = @ma";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@ma", maNV);
                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                Disconnect();
            }
        }

        public DataTable SearchNhanVien(string keyword)
        {
            try
            {
                Connect();
                string sql = "SELECT * FROM NhanVien WHERE TenNV LIKE @kw";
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
