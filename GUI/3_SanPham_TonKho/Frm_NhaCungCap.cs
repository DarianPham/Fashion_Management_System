using BUS;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.Text.RegularExpressions;

namespace GUI._3_SanPham_TonKho
{
    public partial class Frm_NhaCungCap : Form
    {
        private NhaCungCapBL nccBUS = new NhaCungCapBL();
        private SanPhamNCCBL spBUS = new SanPhamNCCBL();
        private ChiTietSanPhamNCCBL ctBUS = new ChiTietSanPhamNCCBL();
        public Frm_NhaCungCap()
        {
            InitializeComponent();
        }
        private void LoadNhaCungCap()
        {
            dgv_NCC.DataSource = nccBUS.GetAll();
        }
        private void Frm_NhaCungCap_Load(object sender, EventArgs e)
        {
            LoadNhaCungCap();
        }
        private void dgv_NCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maNCC = dgv_NCC.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                dgv_SPNCC.DataSource = spBUS.GetByMaNCC(maNCC);

                // Load thông tin lên groupbox
                txt_maNCC.Text = dgv_NCC.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                txt_tenNCC.Text = dgv_NCC.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
                txt_diaChi.Text = dgv_NCC.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                txt_soDienThoai.Text = dgv_NCC.Rows[e.RowIndex].Cells["DienThoai"].Value.ToString();
                txt_email.Text = dgv_NCC.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                txt_ghiChu_NCC.Text = dgv_NCC.Rows[e.RowIndex].Cells["GhiChu"].Value.ToString();
            }
        }

        private void dgv_SPNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maSP = dgv_SPNCC.Rows[e.RowIndex].Cells["MaSP_NCC"].Value.ToString();
                dgv_chiTietSPNCC.DataSource = ctBUS.GetByMaSP(maSP);


                txt_maSPNCC.Text = dgv_SPNCC.Rows[e.RowIndex].Cells["MaSP_NCC"].Value.ToString();
                txt_maLoai.Text = dgv_SPNCC.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
                txt_tenSPNCC.Text = dgv_SPNCC.Rows[e.RowIndex].Cells["TenSP_NCC"].Value.ToString();
                txt_moTa.Text = dgv_SPNCC.Rows[e.RowIndex].Cells["MoTa"].Value.ToString();
            }

        }

        private void dgv_chiTietSPNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
                if (e.RowIndex >= 0 && dgv_chiTietSPNCC.Rows[e.RowIndex].Cells.Count > 0)
                {
                    DataGridViewRow row = dgv_chiTietSPNCC.Rows[e.RowIndex];

                    // Đổ dữ liệu ra TextBox
                    txt_maCTSPNCC.Text = row.Cells["MaCTSP_NCC"].Value?.ToString();
                    //txt_maSPNCC.Text = row.Cells["MaSP_NCC"].Value?.ToString();
                    txt_mauSac.Text = row.Cells["MauSac"].Value?.ToString();
                    txt_kichCo.Text = row.Cells["KichCo"].Value?.ToString();
                    txt_giaNhap.Text = row.Cells["GiaNhap"].Value?.ToString();
                    txt_ghiChu_CTSP.Text = row.Cells["GhiChu"].Value?.ToString();
                }
        }

        private void btn_lamMoi_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in gb_thongTin.Controls) // groupBox1 là tên GroupBox của bạn
            {
                if (ctrl is TextBox)
                {
                    (ctrl as TextBox).Text = "";
                }
                else if (ctrl is ComboBox)
                {
                    (ctrl as ComboBox).SelectedIndex = -1;
                }
                else if (ctrl is DateTimePicker)
                {
                    (ctrl as DateTimePicker).Value = DateTime.Now;
                }
                //txtMaNCC.Text = "";
                //txtTenNCC.Text = "";
                //txtDiaChi.Text = "";
                //txtDienThoai.Text = "";
                //txtEmail.Text = "";
                //txtGhiChu.Text = "";
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            //NhaCungCap ncc = new NhaCungCap
            //{
            //    MaNCC = txt_maNCC.Text,
            //    TenNCC = txt_tenNCC.Text,
            //    DiaChi = txt_diaChi.Text,
            //    DienThoai = txt_soDienThoai.Text,
            //    Email = txt_email.Text,
            //    GhiChu = txt_ghiChu_NCC.Text
            //};
            //if (nccBUS.Update(ncc))
            //{
            //    MessageBox.Show("Cập nhật thành công!");
            //    LoadNhaCungCap();
            //}

            bool daSua = false;

            // Sửa Nhà Cung Cấp
            if (!string.IsNullOrWhiteSpace(txt_maNCC.Text))
            {
                NhaCungCap ncc = new NhaCungCap
                {
                    MaNCC = txt_maNCC.Text,
                    TenNCC = txt_tenNCC.Text,
                    DiaChi = txt_diaChi.Text,
                    DienThoai = txt_soDienThoai.Text,
                    Email = txt_email.Text,
                    GhiChu = txt_ghiChu_NCC.Text
                };

                if (nccBUS.Update(ncc))
                {
                    MessageBox.Show("Cập nhật Nhà cung cấp thành công!");
                    LoadNhaCungCap();
                    daSua = true;
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật Nhà cung cấp!");
                }
            }

            // Sửa Sản Phẩm Nhà Cung Cấp
            if (!string.IsNullOrWhiteSpace(txt_maSPNCC.Text))
            {
                SanPhamNCC sp = new SanPhamNCC
                {
                    MaSP_NCC = txt_maSPNCC.Text,
                    MaNCC = txt_maNCC.Text,
                    MaLoai = txt_maLoai.Text,
                    TenSP_NCC = txt_tenSPNCC.Text,
                    MoTa = txt_moTa.Text
                };

                if (spBUS.Update(sp))
                {
                    MessageBox.Show("Cập nhật Sản phẩm NCC thành công!");
                    //LoadSanPhamNCC(sp.MaNCC);
                    daSua = true;
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật Sản phẩm NCC!");
                }
            }

            // Sửa Chi Tiết Sản Phẩm Nhà Cung Cấp
            if (!string.IsNullOrWhiteSpace(txt_maCTSPNCC.Text))
            {
                decimal.TryParse(txt_giaNhap.Text, out decimal giaNhap);

                ChiTietSanPhamNCC ctsp = new ChiTietSanPhamNCC
                {
                    MaCTSP_NCC = txt_maCTSPNCC.Text,
                    MaSP_NCC = txt_maSPNCC.Text,
                    MauSac = txt_mauSac.Text,
                    KichCo = txt_kichCo.Text,
                    GiaNhap = giaNhap,
                    GhiChu = txt_ghiChu_CTSP.Text
                };

                if (ctBUS.Update(ctsp))
                {
                    MessageBox.Show("Cập nhật Chi tiết SP NCC thành công!");
                   // LoadChiTietSPNCC(ctsp.MaSP_NCC);
                    daSua = true;
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật Chi tiết SP NCC!");
                }
            }

            if (!daSua)
            {
                MessageBox.Show("Không có dữ liệu để sửa! Vui lòng chọn một bản ghi.");
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string maNCC = txt_maNCC.Text;
            if (nccBUS.Delete(maNCC))
            {
                MessageBox.Show("Xóa thành công!");
                LoadNhaCungCap();
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            NhaCungCap ncc = new NhaCungCap
            {
                MaNCC = nccBUS.GenerateNewMaNCC(),
                TenNCC = txt_tenNCC.Text,
                DiaChi = txt_diaChi.Text,
                DienThoai = txt_soDienThoai.Text,
                Email = txt_email.Text,
                GhiChu = txt_ghiChu_NCC.Text
            };
            if (nccBUS.Add(ncc))
            {
                MessageBox.Show("Thêm nhà cung cấp thành công!");
                LoadNhaCungCap();
            }
        }

        private void txt_timKiemNCC_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_NCC_Click(object sender, EventArgs e)
        {

        }
    }
}
