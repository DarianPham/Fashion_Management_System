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

namespace GUI
{
    public partial class Frm_TrangChinh : Form
    {
        //Khối khai báo
        List<Button> menuButtons; //Tạo list nút để em xử lý giao diện I.1


        public Frm_TrangChinh()
        {
            InitializeComponent();
        }

        private void Frm_TrangChinh_Load(object sender, EventArgs e)
        {
            lbl_tenLogin.Text = Session.TenNV;
            menuButtons = new List<Button>()
            {
                btn_trangChu,
                btn_dangXuat,
                btn_donHang,
                btn_khachHang,
                btn_nhanVien,
                btn_sanPham_tonKho,
                btn_thongKe_baoCao
            };
            btn_trangChu_Click(null,null);
        }

        //I. Mấy cái sử lý giao diện về thao tác (Khoa)
        //1. Nhấn nút chuyển form khác và đổi màu nút.
        private void HandleMenuClick(Button clickedButton, Form childForm)
        {
            // Reset màu tất cả nút
            foreach (Button btn in menuButtons)
            {
                btn.UseVisualStyleBackColor = true;
                btn.ForeColor = SystemColors.ControlText;
            }

            // Làm mờ nút được chọn
            clickedButton.BackColor = Color.LightGray;
            clickedButton.ForeColor = Color.Gray;
            //clickedButton.Font = new Font(clickedButton.Font, FontStyle.Regular);

            // Load form vào panel
            pnl_nenChucNang.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnl_nenChucNang.Controls.Add(childForm);
            childForm.Show();
        }

        private void btn_trangChu_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_trangChu, new _1_TrangChu.Frm_TrangChu());
        }

        private void btn_donHang_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_donHang, new _2_DonHang.Frm_DonHang());
        }

        private void btn_sanPham_tonKho_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_sanPham_tonKho, new _3_SanPham_TonKho.Frm_SanPham_TonKho());
        }

        private void btn_nhanVien_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_nhanVien, new _4_NhanVien.Frm_NhanVien());
        }
         
        private void btn_khachHang_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_khachHang, new _5_KhachHang.Frm_KhachHang());
        }

        private void btn_thongKe_baoCao_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_thongKe_baoCao, new _6_ThongKe_BaoCao.Frm_thongKe_BaoCao());
        }

        private void btn_dangXuat_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_dangXuat, new _7_DangXuat.Frm_DangXuat());
            DialogResult result = MessageBox.Show(
                   "Bạn có chắc chắn muốn thoát chương trình !",
                   "Xác nhận thoát",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Frm_Login login = new Frm_Login();
                login.ShowDialog();
            }

        }

        //2. Thêm một cái thanh thời gian thực ở bìa trên của app.
        private void timerClock_Tick(object sender, EventArgs e)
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

       
        //3. Thoát ứng dụng
         private void pic_thoatChuongTrinh_Click(object sender, EventArgs e)
        {         
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình !",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit(); 
                }
        }



        //II. Xử lý giao diện chuyên xâu (Khoa)




    }
}
