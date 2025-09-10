namespace GUI
{
    partial class Frm_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Main));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_trangChu = new System.Windows.Forms.TabPage();
            this.tabPage_qlSanPham_TonKho = new System.Windows.Forms.TabPage();
            this.tabPage_qlDonHang = new System.Windows.Forms.TabPage();
            this.tabPage_qlKhachHang = new System.Windows.Forms.TabPage();
            this.tabPage_qlNhanVien = new System.Windows.Forms.TabPage();
            this.tabPage_qlBaoCao_ThongKe = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage_sanPham = new System.Windows.Forms.TabPage();
            this.tabPage_tonKho = new System.Windows.Forms.TabPage();
            this.imgL_iconChucNang_1 = new System.Windows.Forms.ImageList(this.components);
            this.tabControl1.SuspendLayout();
            this.tabPage_qlSanPham_TonKho.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel5.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage_trangChu);
            this.tabControl1.Controls.Add(this.tabPage_qlSanPham_TonKho);
            this.tabControl1.Controls.Add(this.tabPage_qlDonHang);
            this.tabControl1.Controls.Add(this.tabPage_qlKhachHang);
            this.tabControl1.Controls.Add(this.tabPage_qlNhanVien);
            this.tabControl1.Controls.Add(this.tabPage_qlBaoCao_ThongKe);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tabControl1.ImageList = this.imgL_iconChucNang_1;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1214, 711);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage_trangChu
            // 
            this.tabPage_trangChu.BackColor = System.Drawing.Color.Gainsboro;
            this.tabPage_trangChu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabPage_trangChu.BackgroundImage")));
            this.tabPage_trangChu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage_trangChu.ImageIndex = 0;
            this.tabPage_trangChu.Location = new System.Drawing.Point(4, 29);
            this.tabPage_trangChu.Name = "tabPage_trangChu";
            this.tabPage_trangChu.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_trangChu.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_trangChu.TabIndex = 0;
            this.tabPage_trangChu.Text = "Trang chủ";
            // 
            // tabPage_qlSanPham_TonKho
            // 
            this.tabPage_qlSanPham_TonKho.BackColor = System.Drawing.Color.LightGray;
            this.tabPage_qlSanPham_TonKho.Controls.Add(this.tabControl2);
            this.tabPage_qlSanPham_TonKho.ImageIndex = 1;
            this.tabPage_qlSanPham_TonKho.Location = new System.Drawing.Point(4, 29);
            this.tabPage_qlSanPham_TonKho.Name = "tabPage_qlSanPham_TonKho";
            this.tabPage_qlSanPham_TonKho.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_qlSanPham_TonKho.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_qlSanPham_TonKho.TabIndex = 1;
            this.tabPage_qlSanPham_TonKho.Text = "Quản lý Sản phẩm - Tồn kho";
            // 
            // tabPage_qlDonHang
            // 
            this.tabPage_qlDonHang.BackColor = System.Drawing.Color.Silver;
            this.tabPage_qlDonHang.ImageIndex = 2;
            this.tabPage_qlDonHang.Location = new System.Drawing.Point(4, 29);
            this.tabPage_qlDonHang.Name = "tabPage_qlDonHang";
            this.tabPage_qlDonHang.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_qlDonHang.TabIndex = 2;
            this.tabPage_qlDonHang.Text = "Quản lý Đơn Hàng";
            // 
            // tabPage_qlKhachHang
            // 
            this.tabPage_qlKhachHang.BackColor = System.Drawing.Color.DarkGray;
            this.tabPage_qlKhachHang.ImageIndex = 3;
            this.tabPage_qlKhachHang.Location = new System.Drawing.Point(4, 29);
            this.tabPage_qlKhachHang.Name = "tabPage_qlKhachHang";
            this.tabPage_qlKhachHang.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_qlKhachHang.TabIndex = 3;
            this.tabPage_qlKhachHang.Text = "Quản lý Khách Hàng";
            // 
            // tabPage_qlNhanVien
            // 
            this.tabPage_qlNhanVien.BackColor = System.Drawing.Color.Gray;
            this.tabPage_qlNhanVien.ImageIndex = 4;
            this.tabPage_qlNhanVien.Location = new System.Drawing.Point(4, 29);
            this.tabPage_qlNhanVien.Name = "tabPage_qlNhanVien";
            this.tabPage_qlNhanVien.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_qlNhanVien.TabIndex = 4;
            this.tabPage_qlNhanVien.Text = "Quản lý Nhân Viên";
            // 
            // tabPage_qlBaoCao_ThongKe
            // 
            this.tabPage_qlBaoCao_ThongKe.BackColor = System.Drawing.Color.DimGray;
            this.tabPage_qlBaoCao_ThongKe.ImageIndex = 5;
            this.tabPage_qlBaoCao_ThongKe.Location = new System.Drawing.Point(4, 29);
            this.tabPage_qlBaoCao_ThongKe.Name = "tabPage_qlBaoCao_ThongKe";
            this.tabPage_qlBaoCao_ThongKe.Size = new System.Drawing.Size(1206, 678);
            this.tabPage_qlBaoCao_ThongKe.TabIndex = 5;
            this.tabPage_qlBaoCao_ThongKe.Text = "Báo cáo - Thống kê";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1396, 34);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 34);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(182, 711);
            this.panel2.TabIndex = 2;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.tabControl1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(182, 34);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1214, 711);
            this.panel3.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1356, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(28, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(182, 205);
            this.panel4.TabIndex = 0;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(3, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(40, 31);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(49, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Fashion Store Management System\n";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.pictureBox2);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(429, 34);
            this.panel5.TabIndex = 2;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage_sanPham);
            this.tabControl2.Controls.Add(this.tabPage_tonKho);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(3, 3);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1200, 672);
            this.tabControl2.TabIndex = 0;
            // 
            // tabPage_sanPham
            // 
            this.tabPage_sanPham.Location = new System.Drawing.Point(4, 29);
            this.tabPage_sanPham.Name = "tabPage_sanPham";
            this.tabPage_sanPham.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_sanPham.Size = new System.Drawing.Size(1192, 639);
            this.tabPage_sanPham.TabIndex = 0;
            this.tabPage_sanPham.Text = "Sản phẩm";
            this.tabPage_sanPham.UseVisualStyleBackColor = true;
            // 
            // tabPage_tonKho
            // 
            this.tabPage_tonKho.Location = new System.Drawing.Point(4, 29);
            this.tabPage_tonKho.Name = "tabPage_tonKho";
            this.tabPage_tonKho.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_tonKho.Size = new System.Drawing.Size(1192, 639);
            this.tabPage_tonKho.TabIndex = 1;
            this.tabPage_tonKho.Text = "Tồn kho";
            this.tabPage_tonKho.UseVisualStyleBackColor = true;
            // 
            // imgL_iconChucNang_1
            // 
            this.imgL_iconChucNang_1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgL_iconChucNang_1.ImageStream")));
            this.imgL_iconChucNang_1.TransparentColor = System.Drawing.Color.Transparent;
            this.imgL_iconChucNang_1.Images.SetKeyName(0, "home_house_10811.png");
            this.imgL_iconChucNang_1.Images.SetKeyName(1, "package_box_10801.png");
            this.imgL_iconChucNang_1.Images.SetKeyName(2, "calc_calculator_10824.png");
            this.imgL_iconChucNang_1.Images.SetKeyName(3, "safety_reader_card_10784.png");
            this.imgL_iconChucNang_1.Images.SetKeyName(4, "folder_blue_photos_10983.png");
            this.imgL_iconChucNang_1.Images.SetKeyName(5, "games_tetris_10814.png");
            // 
            // Frm_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1396, 745);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fashion Store Management System\n";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tabControl1.ResumeLayout(false);
            this.tabPage_qlSanPham_TonKho.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_trangChu;
        private System.Windows.Forms.TabPage tabPage_qlSanPham_TonKho;
        private System.Windows.Forms.TabPage tabPage_qlDonHang;
        private System.Windows.Forms.TabPage tabPage_qlKhachHang;
        private System.Windows.Forms.TabPage tabPage_qlNhanVien;
        private System.Windows.Forms.TabPage tabPage_qlBaoCao_ThongKe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage_sanPham;
        private System.Windows.Forms.TabPage tabPage_tonKho;
        private System.Windows.Forms.ImageList imgL_iconChucNang_1;
    }
}