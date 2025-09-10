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
using ZXing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Globalization;

namespace GUI._3_SanPham_TonKho
{
    public partial class Frm_SanPham : Form
    {
        private SanPhamKhoBL spkBL = new SanPhamKhoBL();
        private ChiTietSanPhamKhoBL ctspkBL = new ChiTietSanPhamKhoBL();
        public Frm_SanPham()
        {
            InitializeComponent();
        }
        private void LoadSanPhamKho()
        {
            try
            {
                List<SanPhamKho> list = spkBL.GetAll();
                dgv_sanPham.DataSource = list;
                
                dgv_sanPham.Columns["MaSPK"].HeaderText = "Mã sản phẩm kho";
                dgv_sanPham.Columns["MaLoai"].HeaderText = "Mã loại";
                dgv_sanPham.Columns["TenSP_Kho"].HeaderText = "Tên sản phẩm kho";
                dgv_sanPham.Columns["MoTa"].HeaderText = "Mô tả";
                
                dgv_sanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                //dgv_sanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                //dgv_sanPham.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void Frm_SanPham_Load(object sender, EventArgs e)
        {
            LoadSanPhamKho();
        }

        private void dgv_sanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                // Lấy mã sản phẩm kho từ dgv_sanPham
                string maSPK = dgv_sanPham.Rows[e.RowIndex].Cells["MaSPK"].Value?.ToString();

                // Load chi tiết sản phẩm kho vào dgv_chiTietSanPham
                if (!string.IsNullOrEmpty(maSPK))
                {
                    dgv_chiTietSanPham.DataSource = ctspkBL.GetByMaSPK(maSPK);
                }
                txt_maSP.Text = dgv_sanPham.Rows[e.RowIndex].Cells["MaSPK"].Value.ToString();
                txtTenSP.Text = dgv_sanPham.Rows[e.RowIndex].Cells["TenSP_Kho"].Value.ToString();
                txtMoTa.Text = dgv_sanPham.Rows[e.RowIndex].Cells["MoTa"].Value.ToString();
                txtMaLoaiSP.Text = dgv_sanPham.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
               // txtMaNCC.Text = dgv_sanPham.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
               // txt_tenNCC.Text = dgv_sanPham.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
            }
        }

        private void dgv_chiTietSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv_chiTietSanPham.Rows[e.RowIndex].Cells.Count > 0)
            {
                DataGridViewRow row = dgv_chiTietSanPham.Rows[e.RowIndex];

                // Đổ dữ liệu ra TextBox
                txtMaChiTietSP.Text = row.Cells["MaCTSPK"].Value?.ToString();
                
                txt_mauSac.Text = row.Cells["MauSac"].Value?.ToString();
                txtKichCo.Text = row.Cells["KichCo"].Value?.ToString();
                txt_giaNhap.Text = row.Cells["GiaNhapMacDinh"].Value?.ToString();
                txt_giaBan.Text = row.Cells["GiaBan"].Value?.ToString();
                txt_tonKho.Text = row.Cells["TonKho"].Value?.ToString();
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            bool daSua = false;
            // Sửa Sản Phẩm
            if (!string.IsNullOrWhiteSpace(txt_maSP.Text))
            {
                SanPhamKho sp = new SanPhamKho
                {
                    MaSPK = txt_maSP.Text,
                    MaLoai = txtMaLoaiSP.Text,
                    TenSP_Kho = txtTenSP.Text,
                    MoTa = txtMoTa.Text
                };

                if (spkBL.Update(sp))
                {
                    MessageBox.Show("Cập nhật Sản phẩm NCC thành công!");
                    LoadSanPhamKho();
                    daSua = true;
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật Sản phẩm NCC!");
                }
            }

            // Sửa Chi Tiết Sản Phẩm Nhà Cung Cấp
            if (!string.IsNullOrWhiteSpace(txtMaChiTietSP.Text))
            {
                decimal.TryParse(txt_giaNhap.Text, out decimal giaNhap);
                decimal.TryParse(txt_giaBan.Text, out decimal giaBan);
                int.TryParse(txt_tonKho.Text, out int tonKho);

                ChiTietSanPhamKho ctsp = new ChiTietSanPhamKho
                {
                    MaCTSPK = txtMaChiTietSP.Text,
                    MaSPK = txt_maSP.Text,
                    MauSac = txt_mauSac.Text,
                    KichCo = txtKichCo.Text,
                    GiaNhapMacDinh = giaNhap,
                    GiaBan = giaBan,
                    TonKho = tonKho
                };

                if (ctspkBL.Update(ctsp))
                {
                    MessageBox.Show("Cập nhật Chi tiết SP NCC thành công!");
                    dgv_chiTietSanPham.DataSource = ctspkBL.GetByMaSPK(txt_maSP.Text);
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

        private void btn_lamMoi_Click(object sender, EventArgs e)
        {
            LoadSanPhamKho();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {

        }

        private void btn_xuatTem_Click(object sender, EventArgs e)
        {
            try
            {
                var listSP = ctspkBL.GetAllChiTietSP();

                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF File|*.pdf";
                save.Title = "Lưu file barcode";
                save.FileName = "DanhSachBarcode.pdf";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    ExportBarcodeToPDF(listSP, save.FileName);
                    MessageBox.Show("Xuất barcode thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void ExportBarcodeToPDF(List<ChiTietSanPhamKho> listSP, string path)
        {
            // ===== Font Unicode cho tiếng Việt =====
            string fontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string fontFile = System.IO.Path.Combine(fontsPath, "arial.ttf"); // hoặc "tahoma.ttf"
            var bfVN = iTextSharp.text.pdf.BaseFont.CreateFont(
                            fontFile,
                            iTextSharp.text.pdf.BaseFont.IDENTITY_H,
                            iTextSharp.text.pdf.BaseFont.EMBEDDED);
            var fontVN_Small = new iTextSharp.text.Font(bfVN, 9f, iTextSharp.text.Font.NORMAL);
            var fontVN_Title = new iTextSharp.text.Font(bfVN, 10f, iTextSharp.text.Font.BOLD);

            // ===== PDF =====
            var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4);
            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));
            doc.Open();

            // 3 tem mỗi hàng
            var table = new iTextSharp.text.pdf.PdfPTable(3)
            {
                WidthPercentage = 100
            };
            table.DefaultCell.Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER;

            var barcodeWriter = new ZXing.BarcodeWriter
            {
                Format = ZXing.BarcodeFormat.CODE_128,
                Options = new ZXing.Common.EncodingOptions
                {
                    Height = 60,
                    Width = 200,
                    Margin = 1
                }
            };

            var cultureVN = new CultureInfo("vi-VN");

            foreach (var sp in listSP)
            {
                // 1) Sinh ảnh barcode từ MaCTSPK
                using (var bmp = barcodeWriter.Write(sp.MaCTSPK))
                using (var ms = new MemoryStream())
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    var img = iTextSharp.text.Image.GetInstance(ms.ToArray());
                    img.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    img.ScaleToFit(200f, 60f);

                    // thong tun duoi barcode
                    string dongTen = sp.TenSP_Kho ?? "";
                    string dongInfo = $"Màu: {sp.MauSac}  |  Size: {sp.KichCo}";
                    string dongGia = $"Giá: {string.Format(cultureVN, "{0:C0}", sp.GiaBan)}";

                    var inner = new iTextSharp.text.pdf.PdfPTable(1);
                    inner.DefaultCell.Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER;

                    inner.AddCell(new iTextSharp.text.pdf.PdfPCell(img)
                    {
                        Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER,
                        HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                        PaddingBottom = 2f
                    });

                    inner.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(dongTen, fontVN_Title))
                    {
                        Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER,
                        HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                        PaddingBottom = 1f
                    });

                    inner.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(dongInfo, fontVN_Small))
                    {
                        Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER,
                        HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                        PaddingBottom = 1f
                    });

                    inner.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(dongGia, fontVN_Small))
                    {
                        Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER,
                        HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER
                    });

                    table.AddCell(inner);
                }
            }

            //bo sung
            int extra = listSP.Count % 3;
            if (extra != 0)
            {
                for (int i = 0; i < 3 - extra; i++) table.AddCell("");
            }

            doc.Add(table);
            doc.Close();
        }

        private void btn_timKiem_Click(object sender, EventArgs e)
        {

        }

        private void txt_timKiemSanPham_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
