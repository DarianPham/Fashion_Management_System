using BUS;
using DAL;
using DTO;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xceed.Words.NET;
using Xceed.Document.NET;
using System.IO;
using System.Text.RegularExpressions;
using Word = Microsoft.Office.Interop.Word;


namespace GUI._2_DonHang
{
    public partial class Frm_DonHang : Form
    {
        BanHangBL banHangBL = new BanHangBL();
        private SanPhamKhoBL spkBL = new SanPhamKhoBL();
        private ChiTietSanPhamKhoBL ctspkBL = new ChiTietSanPhamKhoBL();
        public Frm_DonHang()
        {
            InitializeComponent();
            txtMaNV.Text = Session.MaNV;
            txtTenNV.Text = Session.TenNV;
            //  lbConLai.Text = 
            dgvBanHang.CellValueChanged += dgvBanHang_CellValueChanged;
            dgvBanHang.RowsRemoved += dgvBanHang_RowsRemoved;
            dgvBanHang.UserAddedRow += dgvBanHang_UserAddedRow;
            dgvBanHang.CurrentCellDirtyStateChanged += dgvBanHang_CurrentCellDirtyStateChanged;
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

        private void SetupDgvBanHang()
        {
            dgvBanHang.Columns.Clear();

            dgvBanHang.Columns.Add("MaCTHD", "Mã chi tiết hóa đơn");
            dgvBanHang.Columns.Add("TenSP_Kho", "Tên sản phẩm");
            dgvBanHang.Columns.Add("MaCTSPK", "Mã chi tiết sản phẩm kho");
            dgvBanHang.Columns.Add("KichCo", "Size");
            dgvBanHang.Columns.Add("MauSac", "Màu");
            dgvBanHang.Columns.Add("SoLuong", "Số lượng");
            dgvBanHang.Columns.Add("DonGia", "Đơn giá");
            dgvBanHang.Columns.Add("ThanhTien", "Thành tiền");

            dgvBanHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        } 

        private void Frm_DonHang_Load(object sender, EventArgs e)
        {
            
            LoadSanPhamKho();
            SetupDgvBanHang();
            //  dgv_chiTietSanPham.SelectionChanged += dgv;
            numSLDH.Minimum = 1; //set min
            txtMaCTSP.Focus();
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
            }
        }
        private void dgv_chiTietSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv_chiTietSanPham.Rows[e.RowIndex].Cells.Count == 0) return;

            DataGridViewRow ctspRow = dgv_chiTietSanPham.Rows[e.RowIndex];

            // Lấy tên sản phẩm kho từ dòng tương ứng của dgv_sanPham (tìm dựa vào MaSPK)
            string maSPK = ctspRow.Cells["MaSPK"].Value?.ToString();
            string tenSPKho = "";
            foreach (DataGridViewRow spRow in dgv_sanPham.Rows)
            {
                if (spRow.Cells["MaSPK"].Value?.ToString() == maSPK)
                {
                    tenSPKho = spRow.Cells["TenSP_Kho"].Value?.ToString();
                    break;
                }
            }

            lblTenSP.Text = tenSPKho;
            lblKichCo.Text = ctspRow.Cells["KichCo"].Value?.ToString();
            lblMauSac.Text = ctspRow.Cells["MauSac"].Value?.ToString(); // Đã sửa từ GiaNhapMacDinh thành MauSac
            lbGiaBan.Text = ctspRow.Cells["GiaBan"].Value?.ToString();
            lblTonKho.Text = ctspRow.Cells["TonKho"].Value?.ToString();
            lblMaChiTietSP.Text = ctspRow.Cells["MaCTSPK"].Value?.ToString();

            // Cập nhật maximum của số lượng theo tồn kho
            if (int.TryParse(lblTonKho.Text, out int tonKho))
            {
                numSLDH.Maximum = tonKho;
                numSLDH.Value = tonKho > 0 ? 1 : 0;
            }
        }

        private void btn_chon_Click(object sender, EventArgs e)
        {
            try
            {

                string maCTSPK = lblMaChiTietSP.Text;
                string tenSPK = lblTenSP.Text;
                string size = lblKichCo.Text;
                string mauSac = lblMauSac.Text;
                if (string.IsNullOrEmpty(maCTSPK))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm.");
                    return;
                }

                int soLuong = (int)numSLDH.Value;
                int tonKho = (int)numSLDH.Maximum;

                if (!banHangBL.KiemTraSoLuong(soLuong, tonKho, out string msg))
                {
                    MessageBox.Show(msg);
                    return;
                }

                decimal donGia = decimal.Parse(lbGiaBan.Text);
                decimal thanhTien = soLuong * donGia;

                string maCTHD = ""; // để trống trước, sẽ sinh khi lưu

                dgvBanHang.Rows.Add(maCTHD, tenSPK, maCTSPK,size, mauSac, soLuong, donGia, thanhTien);
                TinhTongTien();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBanHang.CurrentRow != null)
                {
                    dgvBanHang.Rows.Remove(dgvBanHang.CurrentRow);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn dòng để xóa.");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dgvBanHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng để sửa.");
                return;
            }

            var row = dgvBanHang.CurrentRow;
            string maCTSPK = row.Cells["MaCTSPK"].Value.ToString();

            if (!int.TryParse(lblTonKho.Text, out int tonKho))
            {
                MessageBox.Show("Không xác định được tồn kho.");
                return;
            }

            int soLuongMoi = (int)numSLDH.Value;

            if (!banHangBL.KiemTraSoLuong(soLuongMoi, tonKho, out string msg))
            {
                MessageBox.Show(msg);
                return;
            }

            decimal donGia = decimal.Parse(lbGiaBan.Text);
            decimal thanhTienMoi = soLuongMoi * donGia;

            row.Cells["SoLuong"].Value = soLuongMoi;
            row.Cells["ThanhTien"].Value = thanhTienMoi;
        }


        ///Xử lý giao diện bình thượnggf

        private void timerClock_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            // Hiển thị giờ:phút:giây
            lblClock.Text = now.ToString("HH:mm:ss");
   
            var ci = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
            string weekday = ci.DateTimeFormat.GetDayName(now.DayOfWeek); 

            int weekOfYear = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                now,
                System.Globalization.CalendarWeekRule.FirstDay,
                DayOfWeek.Monday
            );

            lblDate.Text = $"{weekday}, {now.Day} tháng {now.Month}, {now.Year}, tuần {weekOfYear}";
        }

        private void numSLDH_ValueChanged(object sender, EventArgs e)
        {
            if (int.TryParse(lblTonKho.Text, out int tonKho))
            {
                int soLuong = (int)numSLDH.Value;
                if (soLuong < 1 || soLuong > tonKho)
                {
                    MessageBox.Show($"Số lượng nhập không hợp lệ! Tồn kho hiện tại: {tonKho}");
                    numSLDH.Value = Math.Min(Math.Max(soLuong, 1), tonKho);
                }
            }
        }

        private void btnXacNhanXuat_Click(object sender, EventArgs e)
        {
            if (dgvBanHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm để xuất.");
                return;
            }

            if (string.IsNullOrEmpty(txtTenKhachHang.Text.Trim()) || string.IsNullOrEmpty(txtSoDienThoai.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng (Tên, Điện thoại).");
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Mã nhân viên không được để trống.");
                return;
            }

            // Lấy hoặc tạo khách hàng
            KhachHang kh = banHangBL.LayHoacTaoKhachHang(
                txtTenKhachHang.Text.Trim(),
                txtDiaChi.Text.Trim(),
                txtSoDienThoai.Text.Trim(),
                txtEmail.Text.Trim()
            );
            
            // Chuẩn bị danh sách chi tiết hóa đơn
            List<ChiTietHoaDon> dsCTHD = new List<ChiTietHoaDon>();

            foreach (DataGridViewRow row in dgvBanHang.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ qua dòng thêm

                // Kiểm tra các giá trị null
                if (row.Cells["MaCTSPK"].Value == null ||
                    row.Cells["SoLuong"].Value == null ||
                    row.Cells["DonGia"].Value == null ||
                    row.Cells["ThanhTien"].Value == null)
                {
                    MessageBox.Show("Dữ liệu trong bảng không hợp lệ. Vui lòng kiểm tra lại.");
                    return;
                }

                dsCTHD.Add(new ChiTietHoaDon()
                {
                    MaCTHD = "", // sẽ sinh khi lưu
                    MaCTSPK = row.Cells["MaCTSPK"].Value.ToString(),
                    SoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value),
                    DonGiaBan = Convert.ToDecimal(row.Cells["DonGia"].Value),
                   // ThanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value)
                });
            }


            decimal tongTien = 0;
            if (!decimal.TryParse(lbTongTien.Text, System.Globalization.NumberStyles.AllowThousands, null, out tongTien))
            {
                MessageBox.Show("Tổng tiền không hợp lệ.");
                return;
            }
            foreach (DataGridViewRow row in dgvBanHang.Rows)
            {
                if (row.IsNewRow) continue;

                string maCTSPK = row.Cells["MaCTSPK"].Value.ToString();
                int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

                bool truThanhCong = ctspkBL.TruTonKho(maCTSPK, soLuong);
                if (!truThanhCong)
                {
                    MessageBox.Show($"Không thể trừ tồn kho cho sản phẩm {maCTSPK}. Tồn kho không đủ hoặc lỗi dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;  // Dừng xử lý, không lưu hóa đơn
                }
            }
            //// thông tin hoa din 
            HoaDon hd = banHangBL.XacNhanXuatHoaDon(maNV, kh, dsCTHD, tongTien, "", out string msg);

            if (hd != null)
            {
                MessageBox.Show(msg);


                if (hd != null)
                {
                    MessageBox.Show(msg);

                    // Gọi hàm xuất hóa đơn
                    XuatHoaDon(hd, dgvBanHang, txtTenKhachHang, txtDiaChi, txtSoDienThoai, txtEmail, txtTenNV, lbTongTien, "");

                    dgvBanHang.Rows.Clear();
                    ClearForm();
                    lbTongTien.Text = "0";
                }

                dgvBanHang.Rows.Clear();
                ClearForm();
                lbTongTien.Text = "0";
            }
            else
            {
                MessageBox.Show(msg);
            }
        }

        private void XuatHoaDon(HoaDon hd, DataGridView dgvBanHang,
    TextBox txtTenKH, TextBox txtDiaChi, TextBox txtSDT, TextBox txtEmail, TextBox txtTenNV,
    Label lbTongTien, string ghiChu)
        {
            string templatePath = @"E:\FashionManagementSystem_PhamTranDangKhoa\HoaDon_BanHang.docx";
            string outputPath = $@"E:\FashionManagementSystem_PhamTranDangKhoa\HoaDon_output\HoaDon_{hd.MaHD}.docx";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Word.Application wordApp = new Word.Application();
            Word.Document doc = null;

            try
            {
                //dùng 1 bản sao , ko dùng bản gốc 
                doc = wordApp.Documents.Add(templatePath, Visible: false);

                // ===== Thông tin chung =====
                FindAndReplaceAll(doc, "{MaHD}", hd.MaHD);
                FindAndReplaceAll(doc, "{NgayLap}", hd.NgayLap.ToString("dd/MM/yyyy HH:mm"));
                FindAndReplaceAll(doc, "{TenNV}", txtTenNV.Text.Trim());
                FindAndReplaceAll(doc, "{TenKH}", txtTenKH.Text.Trim());
                FindAndReplaceAll(doc, "{DiaChi}", txtDiaChi.Text.Trim());
                FindAndReplaceAll(doc, "{SoDienThoai}", txtSDT.Text.Trim());
                FindAndReplaceAll(doc, "{Email}", txtEmail.Text.Trim());
                FindAndReplaceAll(doc, "{TongTien}", lbTongTien.Text.Trim());
                FindAndReplaceAll(doc, "{GhiChu}", (ghiChu ?? "").Trim());

                // ===== Chi tiết sản phẩm =====
                var sb = new StringBuilder();
                int stt = 1;
                foreach (DataGridViewRow row in dgvBanHang.Rows)
                {
                    if (row.IsNewRow) continue;

                    string tenSP = row.Cells["TenSP_Kho"]?.Value?.ToString() ?? "";
                    string mauSac = row.Cells["MauSac"]?.Value?.ToString() ?? "";
                    string kichCo = row.Cells["KichCo"]?.Value?.ToString() ?? "";
                    string slStr = row.Cells["SoLuong"]?.Value?.ToString() ?? "0";
                    string giaStr = row.Cells["DonGia"]?.Value?.ToString() ?? "0";
                    string ttStr = row.Cells["ThanhTien"]?.Value?.ToString() ?? "0";

                    sb.AppendLine($"{stt}. {tenSP} | Màu: {mauSac} | Size: {kichCo} | SL: {slStr} | Đơn giá: {giaStr} | Thành tiền: {ttStr}");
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

            MessageBox.Show($"Xuất hóa đơn thành công!\nĐường dẫn: {outputPath}", "Thông báo",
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

            // ===== 3. Replace trong các Table Cell =====
            foreach (Word.Table table in doc.Tables)
            {
                foreach (Word.Row row in table.Rows)
                {
                    foreach (Word.Cell cell in row.Cells)
                    {
                        Word.Range rngCell = cell.Range;
                        rngCell.Find.ClearFormatting();
                        rngCell.Find.Replacement.ClearFormatting();
                        rngCell.Find.Execute(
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
        }
       
        private void ClearForm()
        {
            txtTenKhachHang.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            lblTenSP.Text = "";
            lblKichCo.Text = "";
            lblMauSac.Text = "";
            lbGiaBan.Text = "";
            lblTonKho.Text = "";
            lblMaChiTietSP.Text = "";
            numSLDH.Value = 1;
        }
        public void TinhTongTien()
        {
                 decimal tongTien = 0;

                foreach (DataGridViewRow row in dgvBanHang.Rows)
                {
                    if (row.IsNewRow) continue; // Bỏ qua dòng trống cuối cùng

                    decimal thanhTien = 0;

                    if (row.Cells["ThanhTien"].Value != null)
                        decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out thanhTien);

                    tongTien += thanhTien;
                }

                lbTongTien.Text = tongTien.ToString("N0"); // Hiển thị dạng có dấu phân cách hàng nghìn

        }

        private void dgvBanHang_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            TinhTongTien();
        }

        private void dgvBanHang_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            TinhTongTien();
        }

        private void dgvBanHang_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            TinhTongTien();
        }

        private void dgvBanHang_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBanHang.IsCurrentCellDirty)
            {
                dgvBanHang.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        //////Xử lý QR code thanh toán

        private void btn_thanhToan_Click(object sender, EventArgs e)
        {
            
            var stk = "100144318600001"; 
            var tentaikhoan = "Pham Tran Dang Khoa"; 
            var noidung = "Khong so ngheo, chi so khong co do mac !"; 

            
            if (!int.TryParse(lbTongTien.Text.Replace(",", "").Trim(), out int sotien))
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }

           //Request
            var apiRequest = new APIRequest
            {
                acqId = 970428, // Mã ngân hàng NAB
                accountNo = stk,
                accountName = tentaikhoan,
                amount = sotien,
                logo = "", 
                addInfo = noidung,
                template = "compact2",
                theme = "compact2"
            };

            var jsonRequest = JsonConvert.SerializeObject(apiRequest);

            // Gọi API
            var client = new RestClient("https://api.vietqr.io/v2/generate");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(jsonRequest, DataFormat.Json);

            var response = client.Execute(request);


            if (response.IsSuccessful)
            {
                var dataResult = JsonConvert.DeserializeObject<ApiResponse>(response.Content);

                if (dataResult?.data?.qrDataURL != null)
                {
                    var base64Str = dataResult.data.qrDataURL.Replace("data:image/png;base64,", "");
                    var image = APIRequest.Base64ToImage(base64Str);

                    // Hiển thị QR trên form mới
                    FrmQRCodePay frm = new FrmQRCodePay(image);
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không lấy được dữ liệu QR code từ API!");
                }
            }
            else
            {
                MessageBox.Show("Lỗi khi gọi API: " + response.ErrorMessage + "\n\n" + response.Content);
            }
        }
        ///Xử lý sự kiện tìm sản phẩm chi tiết ở txt này bằng scan barcode 
        private void txtMaCTSP_TextChanged(object sender, EventArgs e)
        {
          
            string keyword = txtMaCTSP.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadSanPhamKho(); // Nếu ô tìm kiếm trống → load lại toàn bộ
            }
            else
            {
                dgv_chiTietSanPham.DataSource = ctspkBL.TimKiemChiTietSPK(keyword);


            }
        }
        //Tìm theo tên sản phẩm
        private void txt_timKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvBanHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
