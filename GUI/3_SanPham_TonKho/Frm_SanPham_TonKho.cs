using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI._3_SanPham_TonKho
{
    public partial class Frm_SanPham_TonKho : Form
    {
        List<Button> menuButtons;
        public Frm_SanPham_TonKho()
        {
            InitializeComponent();
        }
        private void Frm_SanPham_TonKho_Load(object sender, EventArgs e)
        {
            menuButtons = new List<Button>()
            {
                btn_quanLyKhoHang,
                btn_quanLyNhaCungCap,
                btn_quanLySanPham
            };
            btn_quanLySanPham_Click(null, null);

        }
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
            pnl_chucNangSanPham_TonKho.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnl_chucNangSanPham_TonKho.Controls.Add(childForm);
            childForm.Show();
        }

        private void btn_quanLySanPham_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_quanLySanPham, new Frm_SanPham());
        }

        private void btn_quanLyKhoHang_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_quanLyKhoHang, new Frm_TonKho());
        }

        private void btn_quanLyNhaCungCap_Click(object sender, EventArgs e)
        {
            HandleMenuClick(btn_quanLyNhaCungCap, new Frm_NhaCungCap());
        }
    }
}
