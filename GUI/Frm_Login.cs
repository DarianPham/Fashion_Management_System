using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GUI
{
    public partial class Frm_Login : Form 
    {
        public string usernamed;
        public string maNVed;
        //private LoginBL loginBL;
        LoginBL loginBL = new LoginBL();
        public string roled;
        public Frm_Login()
        {
            InitializeComponent();
        }
        private bool UserLogin(TaiKhoan tk)
        {
            loginBL = new LoginBL();
            try
            {
                roled = loginBL.CheckLoginBL(tk); // Lấy role của tài khoản

                // Danh sách quyền hợp lệ
                string[] validRoles = { "Quản trị", "Bán hàng", "Kho", "Thủ quỹ" };

                // Kiểm tra role có nằm trong danh sách hợp lệ hay không
                return validRoles.Contains(roled);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
        //Nút Login
        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txt_userName.Text == "" || txt_passWord.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !", MessageBoxButtons.OK.ToString());
                return;
            }
            //string user, pass;
            //user = txt_userName.Text.Trim();
            //usernamed = user;
            //pass = txt_passWord.Text.Trim();

            //TaiKhoan tk = new TaiKhoan(user, pass);
            TaiKhoan tk = new TaiKhoan(txt_userName.Text, txt_passWord.Text);
            TaiKhoan loggedInUser = loginBL.GetUserInfo(tk);
            if (loggedInUser != null)
            {
                // Ẩn form đăng nhập
                this.Hide();

                // Mở form chính và truyền role, username nếu cần
                Frm_TrangChinh frmMain = new Frm_TrangChinh();
                frmMain.ShowDialog();

                // Đóng form login sau khi form chính đóng
                this.Close();
            }
            else
            {
                DialogResult result = MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Đăng nhập", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                if (result == DialogResult.Retry)
                {
                    txt_userName.Clear();
                    txt_passWord.Clear();
                    txt_userName.Focus();
                }
                else
                {
                    this.Close();
                }
            }
            // this.Hide(); // Ẩn form đăng nhập để không thấy nữa
            //Frm_TrangChinh frm_Main = new Frm_TrangChinh();
            // frm_Main.ShowDialog(); // Dùng ShowDialog sẽ giữ app sống, và tạo loop riêng
            // this.Close();
        }
        // Nút Exit
        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txt_passWord.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }
    }
}
