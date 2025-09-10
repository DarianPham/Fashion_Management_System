using BUS;
using DAL;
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
using Word = Microsoft.Office.Interop.Word;
using System.IO;


namespace GUI._3_SanPham_TonKho
{
    public partial class Frm_TonKho : Form
    {
        private BindingList<ChiTietNhap> danhSachNhap = new BindingList<ChiTietNhap>();
        private NhapHangBL nhapBL = new NhapHangBL();
        private SanPhamKhoBL spkBL = new SanPhamKhoBL();
        private ChiTietSanPhamKhoBL ctspkBL = new ChiTietSanPhamKhoBL();
        public Frm_TonKho()
        {
            InitializeComponent();
            txt_maNV.Text = Session.MaNV;
            txtTenNV.Text = Session.TenNV;

        }
        private void LoadSanPhamKho()
        {
            numTonKhoToiDa.Value = 0;
            try
            {
                List<SanPhamKho> list = spkBL.GetAll();
                dgvSanPhamKho.DataSource = list;

                dgvSanPhamKho.Columns["MaSPK"].HeaderText = "Mã sản phẩm kho";
                dgvSanPhamKho.Columns["MaLoai"].HeaderText = "Mã loại";
                dgvSanPhamKho.Columns["TenSP_Kho"].HeaderText = "Tên sản phẩm kho";
                dgvSanPhamKho.Columns["MoTa"].HeaderText = "Mô tả";

                dgvSanPhamKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }

            txtTongTien.Clear();
            dgvNhapHang.DataSource = null;
        }
        private string tenSPKhoHienTai = "";
        private void dgvSanPhamKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSanPhamKho.Rows[e.RowIndex].Cells["MaSPK"].Value != null)
            {
                string maSPK = dgvSanPhamKho.Rows[e.RowIndex].Cells["MaSPK"].Value.ToString();
                tenSPKhoHienTai = dgvSanPhamKho.Rows[e.RowIndex].Cells["TenSP_Kho"].Value?.ToString(); // Lưu tên sản phẩm kho

                if (!string.IsNullOrEmpty(maSPK))
                {
                    int tonKhoToiDa = (int)numTonKhoToiDa.Value;

                    if (tonKhoToiDa > 0) // đang lọc
                    {
                        dgvChiTietSanPhamKho.DataSource = ctspkBL.GetByMaSPKAndTonKhoThap(maSPK, tonKhoToiDa);
                    }
                    else // xem tất cả
                    {
                        dgvChiTietSanPhamKho.DataSource = ctspkBL.GetByMaSPK(maSPK);
                    }

                    var cols = dgvChiTietSanPhamKho.Columns;
                    if (cols.Contains("MaCTSPK")) cols["MaCTSPK"].HeaderText = "Mã chi tiết SP";
                    if (cols.Contains("MaSPK")) cols["MaSPK"].HeaderText = "Mã SP kho";
                    if (cols.Contains("MauSac")) cols["MauSac"].HeaderText = "Màu sắc";
                    if (cols.Contains("KichCo")) cols["KichCo"].HeaderText = "Kích cỡ";
                    if (cols.Contains("TonKho")) cols["TonKho"].HeaderText = "Tồn kho";
                    if (cols.Contains("GiaNhapMacDinh")) cols["GiaNhapMacDinh"].HeaderText = "Giá nhập";
                    if (cols.Contains("GiaBan")) cols["GiaBan"].HeaderText = "Giá bán";
                }
            }
        }

        private void dgvChiTietSanPhamKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Frm_TonKho_Load(object sender, EventArgs e)
        {
            LoadSanPhamKho();
        }

        private void btnLocTonKho_Click(object sender, EventArgs e)
        {
            try
            {
                int tonKhoToiDa = (int)numTonKhoToiDa.Value;

                // Lấy mã sản phẩm có biến thể tồn kho thấp
                var maSPKList = ctspkBL.GetMaSPKCoTonKhoThap(tonKhoToiDa);

                // Lọc danh sách sản phẩm kho
                var spList = spkBL.GetAll()
                                  .Where(sp => maSPKList.Contains(sp.MaSPK))
                                  .ToList();

                dgvSanPhamKho.DataSource = spList;
                dgvChiTietSanPhamKho.DataSource = null; // Xóa dữ liệu cũ

                dgvSanPhamKho.Columns["MaSPK"].HeaderText = "Mã sản phẩm kho";
                dgvSanPhamKho.Columns["MaLoai"].HeaderText = "Mã loại";
                dgvSanPhamKho.Columns["TenSP_Kho"].HeaderText = "Tên sản phẩm kho";
                dgvSanPhamKho.Columns["MoTa"].HeaderText = "Mô tả";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc tồn kho thấp: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadSanPhamKho();
        }

        private void btnChonTatCa_Click(object sender, EventArgs e)
        {
            if (dgvChiTietSanPhamKho.Rows.Count == 0) return;

            if (MessageBox.Show("Bạn có chắc muốn nhập tất cả các mặt hàng này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgvChiTietSanPhamKho.Rows)
                {
                    if (row.Cells["MaCTSPK"].Value == null) continue;

                    string mau = row.Cells["MauSac"].Value?.ToString();
                    string size = row.Cells["KichCo"].Value?.ToString();
                    var nccInfo = nhapBL.LayThongTinSanPhamNCC(tenSPKhoHienTai, mau, size);
                    if (nccInfo == null)
                    {
                        MessageBox.Show($"Không tìm thấy NCC phù hợp cho: {tenSPKhoHienTai}, {mau}, {size}");
                        continue;
                    }
                  //  var giaNhapMacDinh = Convert.ToDecimal(row.Cells["GiaNhapMacDinh"].Value);

                    danhSachNhap.Add(new ChiTietNhap
                    {
                        MaCTSPK = row.Cells["MaCTSPK"].Value.ToString(),
                        TenSP = tenSPKhoHienTai, // dùng biến tạm
                        MauSac = mau,
                        KichCo = size,
                        SoLuong = 0, // mặc định
                        GiaNhap = nccInfo.Value.GiaNhap,
                        MaNCC = nccInfo.Value.MaNCC,
                        MaCTSP_NCC = nccInfo.Value.MaCTSP_NCC
                    });
                }

                dgvNhapHang.DataSource = danhSachNhap;
            }
            
        }
        
        private void btnXacNhanNhap_Click(object sender, EventArgs e)
        {

            if (danhSachNhap == null || danhSachNhap.Count == 0)
            {
                MessageBox.Show("Không có hàng để nhập.");
                return;
            }

            // Validate: mỗi dòng phải có SoLuong > 0 và MaNCC (nếu yêu cầu)
            foreach (var d in danhSachNhap)
            {
                if (d.SoLuong <= 0)
                {
                    MessageBox.Show("Số lượng phải > 0 cho mọi dòng.");
                    return;
                }
            }

            // Tạo PhieuNhapDTO
            PhieuNhap pn = new PhieuNhap
            {
                MaPN = nhapBL.GenerateNewMaPN(), // bạn tự implement hoặc qua BLyu 
                MaNV = Session.MaNV,  // giả sử bạn có thông tin NV
                NgayNhap = DateTime.Now,
                TongTien = danhSachNhap.Sum(x => x.SoLuong * x.GiaNhap),
                GhiChu = "" // nếu có
            };

            // Tạo list ChiTietPhieuNhapDTO
            List<ChiTietPhieuNhap> ctpn = new List<ChiTietPhieuNhap>();
            foreach (var d in danhSachNhap)
            {
                var item = new ChiTietPhieuNhap
                {
                    MaCTPN = nhapBL.GenerateNewMaCTPN(),
                    MaPN = pn.MaPN,
                    MaNCC = d.MaNCC,
                    MaCTSPK = d.MaCTSPK,
                    SoLuong = d.SoLuong,
                    DonGiaNhap = d.GiaNhap,
                    MaCTSP_NCC = d.MaCTSP_NCC
                };
                ctpn.Add(item);
            }

            try
            {
                nhapBL.ThemPhieuNhapVaCapNhatTon(pn, ctpn);
                MessageBox.Show("Nhập kho thành công!");
                // refresh UI: load lại danh sách tồn, clear danhSachNhap...
                danhSachNhap.Clear();
                LoadSanPhamKho(); // bạn có hàm này rồi
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu nhập: " + ex.Message);
            }
            ///

            XuatPhieuNhap(pn, dgvNhapHang, txtTenNV, txtTongTien, "");


        }

        private void XuatPhieuNhap(PhieuNhap pn, DataGridView dgvNhapHang, TextBox txtTenNV,
     TextBox txtTongTien, string ghiChu)
        {
            string templatePath = @"E:\FashionManagementSystem_PhamTranDangKhoa\HoaDon_NhapKho.docx";
            string outputPath = $@"E:\FashionManagementSystem_PhamTranDangKhoa\PhieuNhap_output\PhieuNhap_{pn.MaPN}.docx";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Word.Application wordApp = new Word.Application();
            Word.Document doc = null;

            try
            {
                // Dùng bản sao, không đụng vào template gốc
                doc = wordApp.Documents.Add(templatePath, Visible: false);

                // ===== Thông tin chung =====
                FindAndReplaceAll(doc, "{MaPN}", pn.MaPN);
                FindAndReplaceAll(doc, "{NgayNhap}", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                FindAndReplaceAll(doc, "{TenNV}", txtTenNV.Text.Trim());
                //FindAndReplaceAll(doc, "{NCC}", txtNCC.Text.Trim());
                //FindAndReplaceAll(doc, "{DiaChiNCC}", txtDiaChiNCC.Text.Trim());
                FindAndReplaceAll(doc, "{TongTien}", txtTongTien.Text.Trim());
                FindAndReplaceAll(doc, "{GhiChu}", (ghiChu ?? "").Trim());

                // ===== Chi tiết sản phẩm =====
                var sb = new StringBuilder();
                int stt = 1;
                foreach (DataGridViewRow row in dgvNhapHang.Rows)
                {
                    if (row.IsNewRow) continue;

                    string maCTSPK = row.Cells["MaCTSPK"]?.Value?.ToString() ?? "";
                    string tenSP = row.Cells["TenSP"]?.Value?.ToString() ?? "";
                    string mauSac = row.Cells["MauSac"]?.Value?.ToString() ?? "";
                    string kichCo = row.Cells["KichCo"]?.Value?.ToString() ?? "";
                    string slStr = row.Cells["SoLuong"]?.Value?.ToString() ?? "0";
                    string giaNhapStr = row.Cells["GiaNhap"]?.Value?.ToString() ?? "0";
                    string ttStr = row.Cells["ThanhTien"]?.Value?.ToString() ?? "0";

                    sb.AppendLine($"{stt}. {tenSP} (MãCTSPK: {maCTSPK}) | Màu: {mauSac} | Size: {kichCo} | SL: {slStr} | Giá nhập: {giaNhapStr} | Thành tiền: {ttStr}");
                    stt++;
                }

                FindAndReplaceAll(doc, "{ChiTiet}", sb.ToString());

                // Lưu file xuất ra
                doc.SaveAs2(outputPath);
            }
            finally
            {
                if (doc != null)
                {
                    doc.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                }
                wordApp.Quit(false);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
            }

            MessageBox.Show($"Xuất phiếu nhập thành công!\nĐường dẫn: {outputPath}", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FindAndReplaceAll(Word.Document doc, string findText, string replaceText)
        {
            object replaceAll = Word.WdReplace.wdReplaceAll;
            object missing = Type.Missing;
            object forward = true;

            // ===== 1. Replace trong thân tài liệu =====
            Word.Range rngDoc = doc.Content;
            rngDoc.Find.ClearFormatting();
            rngDoc.Find.Replacement.ClearFormatting();
            rngDoc.Find.Execute(
                FindText: findText,
                MatchCase: false,
                MatchWholeWord: false,
                MatchWildcards: false,
                MatchSoundsLike: missing,
                MatchAllWordForms: false,
                Forward: ref forward,
                Wrap: Word.WdFindWrap.wdFindContinue,
                Format: false,
                ReplaceWith: replaceText ?? "",
                Replace: ref replaceAll);

            // ===== 2. Replace trong Header và Footer =====
            foreach (Word.Section section in doc.Sections)
            {
                foreach (Word.HeaderFooter header in section.Headers)
                {
                    Word.Range rngHeader = header.Range;
                    rngHeader.Find.ClearFormatting();
                    rngHeader.Find.Replacement.ClearFormatting();
                    rngHeader.Find.Execute(
                        FindText: findText,
                        MatchCase: false,
                        MatchWholeWord: false,
                        MatchWildcards: false,
                        MatchSoundsLike: missing,
                        MatchAllWordForms: false,
                        Forward: ref forward,
                        Wrap: Word.WdFindWrap.wdFindContinue,
                        Format: false,
                        ReplaceWith: replaceText ?? "",
                        Replace: ref replaceAll);
                }

                foreach (Word.HeaderFooter footer in section.Footers)
                {
                    Word.Range rngFooter = footer.Range;
                    rngFooter.Find.ClearFormatting();
                    rngFooter.Find.Replacement.ClearFormatting();
                    rngFooter.Find.Execute(
                        FindText: findText,
                        MatchCase: false,
                        MatchWholeWord: false,
                        MatchWildcards: false,
                        MatchSoundsLike: missing,
                        MatchAllWordForms: false,
                        Forward: ref forward,
                        Wrap: Word.WdFindWrap.wdFindContinue,
                        Format: false,
                        ReplaceWith: replaceText ?? "",
                        Replace: ref replaceAll);
                }
            }
        }

            private void dgvChiTietSanPhamKho_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvChiTietSanPhamKho.Rows[e.RowIndex];
                    if (MessageBox.Show("Chọn nhập hàng này đúng không?",
                        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        string mau = row.Cells["MauSac"].Value?.ToString();
                        string size = row.Cells["KichCo"].Value?.ToString();
                        //var giaNhapMacDinh = Convert.ToDecimal(row.Cells["GiaNhapMacDinh"].Value);
                        var nccInfo = nhapBL.LayThongTinSanPhamNCC(tenSPKhoHienTai, mau, size);

                        if (nccInfo == null)
                        {
                            MessageBox.Show($"Không tìm thấy NCC phù hợp cho: {tenSPKhoHienTai}, {mau}, {size}");
                        }

                        danhSachNhap.Add(new ChiTietNhap
                        {
                            MaCTSPK = row.Cells["MaCTSPK"].Value.ToString(),
                            TenSP = tenSPKhoHienTai, // dùng biến tạm
                            MauSac = mau,
                            KichCo = size,
                            SoLuong = 0,
                            GiaNhap = nccInfo.Value.GiaNhap,
                            MaNCC = nccInfo.Value.MaNCC,
                            MaCTSP_NCC = nccInfo.Value.MaCTSP_NCC
                        });

                        dgvNhapHang.DataSource = danhSachNhap;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }   
        }

        private void timerClock_Tick_1(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            // Hiển thị giờ:phút:giây
            lblClock.Text = now.ToString("HH:mm:ss");

            // Hiển thị thứ, ngày, tháng, năm, tuần thứ mấy (không viết hoa)
            var ci = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
            string weekday = ci.DateTimeFormat.GetDayName(now.DayOfWeek); // Thứ (viết thường)

            int weekOfYear = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                now,
                System.Globalization.CalendarWeekRule.FirstDay,
                DayOfWeek.Monday
            );

            lblDate.Text = $"{weekday}, {now.Day} tháng {now.Month}, {now.Year}, tuần {weekOfYear}";
        }




        //
        public void TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvNhapHang.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ qua dòng trống cuối cùng

                int soLuong = 0;
                decimal giaNhap = 0;

                // Đảm bảo không bị lỗi khi ô rỗng hoặc null
                if (row.Cells["SoLuong"].Value != null)
                    int.TryParse(row.Cells["SoLuong"].Value.ToString(), out soLuong);

                if (row.Cells["GiaNhap"].Value != null)
                    decimal.TryParse(row.Cells["GiaNhap"].Value.ToString(), out giaNhap);

                tongTien += soLuong * giaNhap;
            }

           txtTongTien.Text = tongTien.ToString("N0"); 
        }

        private void dgvNhapHang_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            TinhTongTien();
        }

        private void dgvNhapHang_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            TinhTongTien();
        }

        private void dgvNhapHang_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            TinhTongTien();
        }




    }
}
