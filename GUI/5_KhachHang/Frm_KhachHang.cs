using BUS;
using DTO;
using GUI._4_NhanVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI._5_KhachHang
{
    public partial class Frm_KhachHang : Form
    {
        public Frm_KhachHang()
        {
            InitializeComponent();
            LoadData();
        }

        private void ResetForm()
        {
            txt_maKH.Text = "";
            txt_tenKH.Text = "";
            txt_diaChi.Text = "";
            txt_soDienThoai.Text = "";
            txt_email.Text = "";
            txt_ghiChu.Text = "";
            txt_maKH.Enabled = false;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txt_tenKH.Text) ||
                string.IsNullOrWhiteSpace(txt_diaChi.Text) ||
                string.IsNullOrWhiteSpace(txt_soDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txt_email.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }
            if (txt_soDienThoai.Text.Length < 10 || !txt_soDienThoai.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số!");
                return false;
            }
            return true;
        }

        private void LoadData()
        {
            dataGridView_KH.DataSource = KhachHangBL.LayDanhSach();
            dataGridView_KH.Columns["MaKH"].HeaderText = "Mã KH";
            dataGridView_KH.Columns["TenKH"].HeaderText = "Họ tên";
            dataGridView_KH.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dataGridView_KH.Columns["DienThoai"].HeaderText = "Điện thoại";
            dataGridView_KH.Columns["Email"].HeaderText = "Email";
            dataGridView_KH.Columns["GhiChu"].HeaderText = "Ghi chú";
            dataGridView_KH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ResetForm();
        }

        private void btn_topKhachHang_Click(object sender, EventArgs e)
        {
            dataGridView_KH.DataSource = KhachHangBL.LayTopKhachHang();

            // Đặt tiêu đề cột
            dataGridView_KH.Columns["MaKH"].HeaderText = "Mã KH";
            dataGridView_KH.Columns["TenKH"].HeaderText = "Họ tên";
            dataGridView_KH.Columns["TongTien"].HeaderText = "Tổng tiền";
            dataGridView_KH.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dataGridView_KH.Columns["DienThoai"].HeaderText = "Điện thoại";
            dataGridView_KH.Columns["Email"].HeaderText = "Email";
            dataGridView_KH.Columns["GhiChu"].HeaderText = "Ghi chú";

            dataGridView_KH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btn_them_Click(object sender, EventArgs e)
        {

        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            KhachHang kh = new KhachHang(
                txt_maKH.Text,
                txt_tenKH.Text,
                txt_diaChi.Text,
                txt_soDienThoai.Text,
                txt_email.Text,
                txt_ghiChu.Text
            );

            if (KhachHangBL.CapNhatKhachHang(kh))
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
            if (string.IsNullOrEmpty(txt_maKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xoá?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (KhachHangBL.XoaKhachHang(txt_maKH.Text))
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

        private void btn_lamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtTimKiemKH_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiemKH.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
                LoadData();
            else
                dataGridView_KH.DataSource = KhachHangBL.TimKiemKhachHang(keyword);
        }

        private void dataGridView_KH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_KH.Rows[e.RowIndex];
                txt_maKH.Text = row.Cells["MaKH"].Value?.ToString();
                txt_tenKH.Text = row.Cells["TenKH"].Value?.ToString();
                txt_diaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txt_soDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
                txt_email.Text = row.Cells["Email"].Value?.ToString();
                txt_ghiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void btn_quanLyDoiTra_Click(object sender, EventArgs e)
        {
            Frm_DoiTra frm_doiTra = new Frm_DoiTra();
            frm_doiTra.Show();
        }
    }
}
