using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI._4_NhanVien
{
    public partial class Frm_taiKhoan : Form
    {
        TaiKhoanBL tkBL = new TaiKhoanBL();
        public Frm_taiKhoan()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
      //  private bool isAdding = false;
       // private bool isEditing = false;
        private void ResetForm()
        {
            txt_chucVu.Clear();
            txt_maTk.Clear();
            txt_tenNV.Clear();
            txtMaNV.Clear();
            txtMatKhau.Clear();
            txtTaiKhoan.Clear();
            txtTimKiemTK.Clear();
            cbb_quyenHan.SelectedIndex = -1;

            // Đưa focus về ô nhập đầu tiên
            txtTaiKhoan.Focus();
           // isAdding = false;
           // isEditing = false;
        }
        private void LoadTaiKhoan()
        {
            dataGridView_TK.DataSource = tkBL.GetAllTaiKhoan();
            dataGridView_TK.Columns["MaTK"].HeaderText = "Mã TK";
            dataGridView_TK.Columns["MaNV"].HeaderText = "Mã NV";
            dataGridView_TK.Columns["TenNV"].HeaderText = "Họ tên";
            dataGridView_TK.Columns["ChucVu"].HeaderText = "Chức vụ";
            dataGridView_TK.Columns["QuyenHan"].HeaderText = "Quyền hạn";
            dataGridView_TK.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dataGridView_TK.Columns["MatKhau"].HeaderText = "Mật khẩu";
            dataGridView_TK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ResetForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = new TaiKhoan();
            tk.MaTK = txt_maTk.Text.Trim();
            tk.Username = txtTaiKhoan.Text.Trim();
            tk.Password = txtMatKhau.Text.Trim();
            tk.Role = cbb_quyenHan.Text.Trim();

            if (tkBL.UpdateTaiKhoan(tk))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadTaiKhoan();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = new TaiKhoan();
            tk.MaNV = txtMaNV.Text.Trim();
            tk.Username = txtTaiKhoan.Text.Trim();
            tk.Password = txtMatKhau.Text.Trim();
            tk.Role = cbb_quyenHan.Text;

            if (tkBL.AddTaiKhoan(tk))
            {
                MessageBox.Show("Thêm tài khoản thành công!");
                LoadTaiKhoan();
            }
            else
            {
                MessageBox.Show("Thêm tài khoản thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (tkBL.DeleteTaiKhoan(txtMaNV.Text.Trim()))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadTaiKhoan();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadTaiKhoan() ;
        }

        private void btnLocTK_Click(object sender, EventArgs e)
        {
            dataGridView_TK.DataSource = tkBL.GetNhanVienChuaCoTaiKhoan();
        }

        private void txtTimKiemTK_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiemTK.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadTaiKhoan(); // Nếu ô tìm kiếm trống → load lại toàn bộ
            }
            else
            {
                dataGridView_TK.DataSource = tkBL.SearchTaiKhoan(keyword);
            }
        }

        private void Frm_taiKhoan_Load(object sender, EventArgs e)
        {
            LoadTaiKhoan() ;
        }

        private void dataGridView_TK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex < 0 || e.RowIndex >= dataGridView_TK.Rows.Count - (dataGridView_TK.AllowUserToAddRows ? 1 : 0))
            //    return;

            //DataGridViewRow row = dataGridView_TK.Rows[e.RowIndex];

            //txt_maTk.Text = row.Cells["MaTK"]?.Value?.ToString() ?? "";
            //txtMaNV.Text = row.Cells["MaNV"]?.Value?.ToString() ?? "";
            //txt_tenNV.Text = row.Cells["TenNV"]?.Value?.ToString() ?? "";
            //txt_chucVu.Text = row.Cells["ChucVu"]?.Value?.ToString() ?? "";

            //if (dataGridView_TK.Columns.Contains("TenDangNhap"))
            //    txtTaiKhoan.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
            //else
            //    txtTaiKhoan.Clear();

            //if (dataGridView_TK.Columns.Contains("MatKhau"))
            //    txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
            //else
            //    txtMatKhau.Clear();

            //if (dataGridView_TK.Columns.Contains("QuyenHan"))
            //    cbb_quyenHan.Text = row.Cells["QuyenHan"].Value?.ToString() ?? "";
            //else
            //    cbb_quyenHan.SelectedIndex = -1;

            //// Nếu chưa có tài khoản → clear phần tài khoản để nhập mới
            //if (string.IsNullOrEmpty(txt_maTk.Text))
            //{
            //    txtTaiKhoan.Clear();
            //    txtMatKhau.Clear();
            //    cbb_quyenHan.SelectedIndex = -1;
            //}
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView_TK.Rows.Count)
            {
                DataGridViewRow row = dataGridView_TK.Rows[e.RowIndex];

                txt_maTk.Text = row.Cells["MaTK"].Value?.ToString() ?? "";
                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
                txt_tenNV.Text = row.Cells["TenNV"].Value?.ToString() ?? "";
                txt_chucVu.Text = row.Cells["ChucVu"].Value?.ToString() ?? "";

                txtTaiKhoan.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                cbb_quyenHan.Text = row.Cells["QuyenHan"].Value?.ToString() ?? "";

                // Nếu nhân viên chưa có tài khoản → clear phần tài khoản để nhập mới
                if (string.IsNullOrEmpty(txt_maTk.Text))
                {
                    txtTaiKhoan.Clear();
                    txtMatKhau.Clear();
                    cbb_quyenHan.SelectedIndex = -1;
                }

            }
        }
    }
}
