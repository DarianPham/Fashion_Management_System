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
using BUS;
using DocumentFormat.OpenXml.Office2010.Drawing;
using DTO;
namespace GUI._5_KhachHang
{
    public partial class Frm_DoiTra : Form
    {
        BanHangBL banHangBL = new BanHangBL();
        TraHangBL traHangBL = new TraHangBL();
        public Frm_DoiTra()
        {
            InitializeComponent();
        }
        private void LoadHoaDon()
        {
            dgvHoaDon.DataSource = banHangBL.GetAllHoaDon();
        }
        private void LoadChiTiet(string maHD)
        {
            dgvChiTietHoaDon.DataSource = banHangBL.GetChiTietByMaHD(maHD);
        }
        private void Frm_DoiTra_Click(object sender, EventArgs e)
        {
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maHD = dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value.ToString();
                txtMaKH.Text = dgvHoaDon.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                txtMaNV.Text = Session.MaNV.ToString();
                txtTenNV.Text = Session.TenNV.ToString();   
                //txtTongTienHoan.Text = dgvHoaDon.Rows[e.RowIndex].Cells["TongTien"].Value.ToString();
                LoadChiTiet(maHD);
            }
        }
        private void TinhTongHoan()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvTraHang.Rows)
            {
                if (row.IsNewRow) continue;
                tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            }
            txtTongTienHoan.Text = tong.ToString("0.##");
        }

        private void setupDgvTraHang()
        {
            dgvTraHang.AutoGenerateColumns = false;
            dgvTraHang.Columns.Clear();

            dgvTraHang.Columns.Add("MaCTSPK", "Mã CTSPK");
            dgvTraHang.Columns.Add("SoLuong", "Số lượng");
            dgvTraHang.Columns.Add("GiaHoan", "Giá hoàn");
            dgvTraHang.Columns.Add("ThanhTien", "Thành tiền");
        }
        private void dgvChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DateTime ngayLap = Convert.ToDateTime(dgvHoaDon.Rows[e.RowIndex].Cells["NgayLap"].Value);

                // Kiểm tra số ngày
                if ((DateTime.Now - ngayLap).TotalDays > 7)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn để trả hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng lại, không thêm vào dgvTraHang
                }

                string maCTSPK = dgvChiTietHoaDon.Rows[e.RowIndex].Cells["MaCTSPK"].Value.ToString();
                int soLuong = Convert.ToInt32(dgvChiTietHoaDon.Rows[e.RowIndex].Cells["SoLuong"].Value);
                decimal donGia = Convert.ToDecimal(dgvChiTietHoaDon.Rows[e.RowIndex].Cells["DonGiaBan"].Value);
                decimal thanhTienGoc = soLuong * donGia;
                decimal thanhTienHoan = thanhTienGoc * 0.9m; // hoàn lại 90%, trừ 10%

                dgvTraHang.Rows.Add(maCTSPK, soLuong, donGia, thanhTienHoan);
                //decimal thanhTien = soLuong * donGia;

                //dgvTraHang.Rows.Add(maCTSPK, soLuong, donGia, thanhTien);

                TinhTongHoan();
            }

        }

        private void Frm_DoiTra_Load(object sender, EventArgs e)
        {
            setupDgvTraHang();
            LoadHoaDon();
        }

        private void txtTimKiemHoaDon_TextChanged(object sender, EventArgs e)
        {
            string key = txtTimKiemHoaDon.Text.Trim();

            if (string.IsNullOrEmpty(key))
            {
                LoadHoaDon();
            }
            else
            {
                dgvHoaDon.DataSource = banHangBL.TimKiemHoaDon(key);
            }
        }

        private void btnTraHang_Click(object sender, EventArgs e)
        {
            string maPDT = traHangBL.TaoMaPDT();
            PhieuDoiTra pdt = new PhieuDoiTra()
            {
                MaPDT = maPDT,
                MaHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString(),
                MaNV = txtMaNV.Text,
                MaKH = txtMaKH.Text,
                NgayDoiTra = DateTime.Now,
                TongTienHoan = Convert.ToDecimal(txtTongTienHoan.Text),
                LyDo = txtLyDo.Text
            };

            List<ChiTietPhieuDoiTra> listCT = new List<ChiTietPhieuDoiTra>();
            foreach (DataGridViewRow row in dgvTraHang.Rows)
            {
                if (row.IsNewRow) continue;
                int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                decimal giaHoan = Convert.ToDecimal(row.Cells["GiaHoan"].Value);
                decimal thanhTienGoc = soLuong * giaHoan;
                decimal thanhTienHoan = thanhTienGoc * 0.9m;

                ChiTietPhieuDoiTra ct = new ChiTietPhieuDoiTra()
                {
                    MaCTPDT = traHangBL.TaoMaCTPDT(),
                    MaPDT = maPDT,
                    MaCTSPK = row.Cells["MaCTSPK"].Value.ToString(),
                    SoLuong = soLuong,
                    GiaHoan = giaHoan,
                    ThanhTien = thanhTienHoan
                };
                    
                }

            if (traHangBL.TaoPhieuDoiTra(pdt, listCT))
            {
                MessageBox.Show("Trả hàng thành công!");
            }
            else
            {
                MessageBox.Show("Trả hàng thất bại!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTraHang.CurrentRow != null)
                {
                    dgvTraHang.Rows.Remove(dgvTraHang.CurrentRow);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn dòng để xóa.");
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            setupDgvTraHang();
            LoadHoaDon();
        }
    }
}
