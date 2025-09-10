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
    public class LoginDL : DataProvider
    {
        public string CheckLoginDL(TaiKhoan taiKhoan)
        {
            string sql = "SELECT QuyenHan FROM TaiKhoan WHERE TenDangNhap = '" + taiKhoan.Username + "' AND MatKhau = '" + taiKhoan.Password + "'";
            try
            {
                return MyExecuteScalar(sql, CommandType.Text).ToString();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public TaiKhoan GetUserInfo(TaiKhoan taiKhoan)
        {
            string sql = @"
        SELECT tk.MaTK, tk.MaNV, tk.TenDangNhap, tk.MatKhau, tk.QuyenHan,
               nv.TenNV, nv.ChucVu, nv.DienThoai, nv.Email, nv.DiaChi, nv.NgayVaoLam
        FROM TaiKhoan tk
        JOIN NhanVien nv ON tk.MaNV = nv.MaNV
        WHERE tk.TenDangNhap = @username AND tk.MatKhau = @password";

            try
            {
                Connect(); // mở kết nối

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@username", taiKhoan.Username);
                    cmd.Parameters.AddWithValue("@password", taiKhoan.Password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            TaiKhoan tkObj = new TaiKhoan
                            {
                                MaTK = reader["MaTK"].ToString(),
                                MaNV = reader["MaNV"].ToString(),
                                Username = reader["TenDangNhap"].ToString(),
                                Password = reader["MatKhau"].ToString(),
                                Role = reader["QuyenHan"].ToString()
                            };

                            // Lưu thêm thông tin nhân viên
                            Session.TenNV = reader["TenNV"].ToString();
                            Session.ChucVu = reader["ChucVu"].ToString();
                            Session.DienThoai = reader["DienThoai"].ToString();
                            Session.Email = reader["Email"].ToString();
                            Session.DiaChi = reader["DiaChi"].ToString();
                            Session.NgayVaoLam = Convert.ToDateTime(reader["NgayVaoLam"]);

                            // Lưu thông tin tài khoản vào Session luôn
                            Session.MaTK = tkObj.MaTK;
                            Session.MaNV = tkObj.MaNV;
                            Session.Username = tkObj.Username;
                            Session.Role = tkObj.Role;

                            return tkObj;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                Disconnect(); // đóng kết nối
            }

            return null;
        }


    }
}
