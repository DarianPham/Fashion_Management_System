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
    public partial class Frm_NhanVien : Form
    {
      //  private bool isAdding = false;
      //  private bool isEditing = false;
        public Frm_NhanVien()
        {
            InitializeComponent();
            LoadData();
        }

        private void btn_quanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            Frm_taiKhoan frm_taiKhoan = new Frm_taiKhoan();
            frm_taiKhoan.Show();
        }

        // Em dựng một số hàm (Khoa)
        //Lam sach cac toolbox
        private void ResetForm()
        {
            txt_maNv.Text = "";
            txt_tenNv.Text = "";
            cbb_chucVu.SelectedIndex = -1;
            txt_soDienThoai.Text = "";
            txt_email.Text = "";
            txt_diaChi.Text = "";
            dtp_ngayVaoLam.Value = DateTime.Now;
            txt_maNv.Enabled = false;
          //  isAdding = false;
          //  isEditing = false;
        }
        //Kiểm tra dữ liệu đầu vào nha.
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txt_tenNv.Text) ||
                string.IsNullOrWhiteSpace(cbb_chucVu.Text) ||
                string.IsNullOrWhiteSpace(txt_soDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txt_email.Text) ||
                string.IsNullOrWhiteSpace(txt_diaChi.Text) ||
                dtp_ngayVaoLam.Value == DateTime.MinValue)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                return false;
            }
            if (txt_soDienThoai.Text.Length < 10 || !txt_soDienThoai.Text.All(char.IsDigit))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và số điện thoại phải gồm đúng 10 chữ số.", "Thông báo", MessageBoxButtons.OK);
                return false;
            }
            return true;
        }
        private void LoadData()
        {
            dataGridView_NV.DataSource = NhanVienBL.LayDanhSach();
            dataGridView_NV.Columns["MaNV"].HeaderText = "Mã NV";
            dataGridView_NV.Columns["TenNV"].HeaderText = "Họ tên";
            dataGridView_NV.Columns["ChucVu"].HeaderText = "Chức vụ";
            dataGridView_NV.Columns["DienThoai"].HeaderText = "Email";
            dataGridView_NV.Columns["Email"].HeaderText = "Email";
            dataGridView_NV.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dataGridView_NV.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
            dataGridView_NV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ResetForm();
        }

        private void Frm_NhanVien_Load(object sender, EventArgs e)
        {

        }

        private void btn_lamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dataGridView_NV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa!");
                return;
            }

            if (!ValidateInput())
            {
                MessageBox.Show("Thông tin không hợp lệ!");
                return;
            }
            string maNV = txt_maNv.Text.Trim();
            NhanVien nv = new NhanVien(
                maNV,
                txt_tenNv.Text,
                cbb_chucVu.Text,
                txt_soDienThoai.Text,
                txt_email.Text,
                txt_diaChi.Text,
                dtp_ngayVaoLam.Value
            );

            if (NhanVienBL.CapNhatNhanVien(nv))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dataGridView_NV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xoá!");
                return;
            }

            string maNV = txt_maNv.Text;
            if (MessageBox.Show("Bạn có chắc muốn xoá?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (NhanVienBL.XoaNhanVien(maNV))
                {
                    MessageBox.Show("Xoá thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xoá thất bại!");
                }
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;
            // KHÔNG tạo với MaNV
            NhanVien nv = new NhanVien(
                txt_tenNv.Text,
                cbb_chucVu.Text,
                txt_soDienThoai.Text,
                txt_email.Text,
                txt_diaChi.Text,
                dtp_ngayVaoLam.Value
            );

            if (NhanVienBL.ThemNhanVien(nv))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        //private void btnTimKiemNV_Click(object sender, EventArgs e)
        //{
        //    string keyword = txtTimKiemNV.Text.Trim();
        //    if (string.IsNullOrEmpty(keyword))
        //    {
        //        LoadData(); // Nếu ô tìm kiếm trống → load lại toàn bộ
        //    }
        //    else
        //    {
        //        dataGridView_NV.DataSource = NhanVienBL.TimKiemNhanVien(keyword);
        //    }
        //    //string keyword = txtTimKiemNV.Text.Trim();
        //    //dataGridView_NV.DataSource = NhanVienBL.TimKiemNhanVien(keyword);
        //}

        private void dataGridView_NV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_NV.Rows[e.RowIndex];

                txt_maNv.Text = row.Cells["MaNV"].Value?.ToString();
                txt_tenNv.Text = row.Cells["TenNV"].Value?.ToString();
                cbb_chucVu.Text = row.Cells["ChucVu"].Value?.ToString();
                txt_soDienThoai.Text = row.Cells["DienThoai"].Value?.ToString(); // nếu trong DB là DienThoai
                txt_email.Text = row.Cells["Email"].Value?.ToString();
                txt_diaChi.Text = row.Cells["DiaChi"].Value?.ToString();

                // Gán ngày vào làm cho DateTimePicker
                if (row.Cells["NgayVaoLam"].Value != DBNull.Value)
                {
                    dtp_ngayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                }
                else
                {
                    // Nếu muốn để trống ngày (nếu cột có thể null)
                    dtp_ngayVaoLam.Checked = false;
                }
            }
        }

        private void txtTimKiemNV_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiemNV.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData(); // Nếu ô tìm kiếm trống → load lại toàn bộ
            }
            else
            {
                dataGridView_NV.DataSource = NhanVienBL.TimKiemNhanVien(keyword);
            }
            //string keyword = txtTimKiemNV.Text.Trim();
            //dataGridView_NV.DataSource = NhanVienBL.TimKiemNhanVien(keyword);
        }
    }
}
