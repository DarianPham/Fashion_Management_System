namespace GUI._3_SanPham_TonKho
{
    partial class Frm_TonKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_TonKho));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_tonKho = new System.Windows.Forms.TextBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_giaBan = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_mauSac = new System.Windows.Forms.TextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtKichCo = new System.Windows.Forms.TextBox();
            this.txt_giaNhap = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTenNV = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_maNV = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.dgvNhapHang = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnChonTatCa = new System.Windows.Forms.Button();
            this.btnLocTonKho = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.numTonKhoToiDa = new System.Windows.Forms.NumericUpDown();
            this.dgvChiTietSanPhamKho = new System.Windows.Forms.DataGridView();
            this.dgvSanPhamKho = new System.Windows.Forms.DataGridView();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXacNhanNhap = new System.Windows.Forms.Button();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapHang)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTonKhoToiDa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietSanPhamKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhamKho)).BeginInit();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1693, 894);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Ivory;
            this.panel4.Controls.Add(this.label2);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(766, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(927, 47);
            this.panel4.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(479, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "NHẬP KHO";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Controls.Add(this.dgvNhapHang);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(766, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(927, 894);
            this.panel3.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDate);
            this.groupBox1.Controls.Add(this.lblClock);
            this.groupBox1.Controls.Add(this.txt_tonKho);
            this.groupBox1.Controls.Add(this.txtTongTien);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_giaBan);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_mauSac);
            this.groupBox1.Controls.Add(this.txtGhiChu);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtKichCo);
            this.groupBox1.Controls.Add(this.txt_giaNhap);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtTenNV);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txt_maNV);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Location = new System.Drawing.Point(23, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(885, 162);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin phiếu nhập";
            // 
            // txt_tonKho
            // 
            this.txt_tonKho.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_tonKho.Location = new System.Drawing.Point(92, 211);
            this.txt_tonKho.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_tonKho.Name = "txt_tonKho";
            this.txt_tonKho.Size = new System.Drawing.Size(255, 25);
            this.txt_tonKho.TabIndex = 66;
            // 
            // txtTongTien
            // 
            this.txtTongTien.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongTien.Location = new System.Drawing.Point(586, 73);
            this.txtTongTien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTongTien.Multiline = true;
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(255, 23);
            this.txtTongTien.TabIndex = 65;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(498, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 17);
            this.label7.TabIndex = 64;
            this.label7.Text = "Tổng tiền:";
            // 
            // txt_giaBan
            // 
            this.txt_giaBan.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_giaBan.Location = new System.Drawing.Point(596, 266);
            this.txt_giaBan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_giaBan.Name = "txt_giaBan";
            this.txt_giaBan.Size = new System.Drawing.Size(255, 25);
            this.txt_giaBan.TabIndex = 63;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(499, 265);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 17);
            this.label10.TabIndex = 62;
            this.label10.Text = "Giá bán:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(499, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 17);
            this.label4.TabIndex = 60;
            this.label4.Text = "Màu sắc:";
            // 
            // txt_mauSac
            // 
            this.txt_mauSac.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mauSac.Location = new System.Drawing.Point(596, 167);
            this.txt_mauSac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_mauSac.Name = "txt_mauSac";
            this.txt_mauSac.Size = new System.Drawing.Size(255, 25);
            this.txt_mauSac.TabIndex = 61;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGhiChu.Location = new System.Drawing.Point(146, 108);
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(695, 25);
            this.txtGhiChu.TabIndex = 59;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(67, 113);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 17);
            this.label8.TabIndex = 58;
            this.label8.Text = "Ghi chú:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(499, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 17);
            this.label1.TabIndex = 46;
            this.label1.Text = "Kích cỡ:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(442, 39);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(75, 17);
            this.label13.TabIndex = 47;
            this.label13.Text = "Ngày nhập:";
            // 
            // txtKichCo
            // 
            this.txtKichCo.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKichCo.Location = new System.Drawing.Point(596, 214);
            this.txtKichCo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKichCo.Name = "txtKichCo";
            this.txtKichCo.Size = new System.Drawing.Size(255, 25);
            this.txtKichCo.TabIndex = 52;
            // 
            // txt_giaNhap
            // 
            this.txt_giaNhap.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_giaNhap.Location = new System.Drawing.Point(92, 258);
            this.txt_giaNhap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_giaNhap.Name = "txt_giaNhap";
            this.txt_giaNhap.Size = new System.Drawing.Size(255, 25);
            this.txt_giaNhap.TabIndex = 54;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(20, 260);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(63, 17);
            this.label14.TabIndex = 48;
            this.label14.Text = "Giá nhập:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(20, 219);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(59, 17);
            this.label15.TabIndex = 49;
            this.label15.Text = "Tồn kho:";
            // 
            // txtTenNV
            // 
            this.txtTenNV.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNV.Location = new System.Drawing.Point(146, 71);
            this.txtTenNV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTenNV.Name = "txtTenNV";
            this.txtTenNV.Size = new System.Drawing.Size(255, 25);
            this.txtTenNV.TabIndex = 55;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(32, 79);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(94, 17);
            this.label16.TabIndex = 50;
            this.label16.Text = "Tên nhân viên:";
            // 
            // txt_maNV
            // 
            this.txt_maNV.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_maNV.Location = new System.Drawing.Point(146, 36);
            this.txt_maNV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_maNV.Name = "txt_maNV";
            this.txt_maNV.Size = new System.Drawing.Size(255, 25);
            this.txt_maNV.TabIndex = 56;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(32, 39);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(91, 17);
            this.label17.TabIndex = 51;
            this.label17.Text = "Mã nhân viên:";
            // 
            // dgvNhapHang
            // 
            this.dgvNhapHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhapHang.Location = new System.Drawing.Point(23, 250);
            this.dgvNhapHang.Name = "dgvNhapHang";
            this.dgvNhapHang.RowHeadersWidth = 51;
            this.dgvNhapHang.RowTemplate.Height = 24;
            this.dgvNhapHang.Size = new System.Drawing.Size(885, 491);
            this.dgvNhapHang.TabIndex = 1;
            this.dgvNhapHang.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhapHang_CellValueChanged);
            this.dgvNhapHang.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvNhapHang_RowsRemoved);
            this.dgvNhapHang.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvNhapHang_UserAddedRow);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.dgvChiTietSanPhamKho);
            this.panel2.Controls.Add(this.dgvSanPhamKho);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(766, 894);
            this.panel2.TabIndex = 1;
            // 
            // btnChonTatCa
            // 
            this.btnChonTatCa.Location = new System.Drawing.Point(248, 67);
            this.btnChonTatCa.Name = "btnChonTatCa";
            this.btnChonTatCa.Size = new System.Drawing.Size(204, 35);
            this.btnChonTatCa.TabIndex = 3;
            this.btnChonTatCa.Text = "Chọn tất cả";
            this.btnChonTatCa.UseVisualStyleBackColor = true;
            this.btnChonTatCa.Click += new System.EventHandler(this.btnChonTatCa_Click);
            // 
            // btnLocTonKho
            // 
            this.btnLocTonKho.Location = new System.Drawing.Point(248, 17);
            this.btnLocTonKho.Name = "btnLocTonKho";
            this.btnLocTonKho.Size = new System.Drawing.Size(204, 35);
            this.btnLocTonKho.TabIndex = 2;
            this.btnLocTonKho.Text = "Lọc sản phẩm tồn kho tối thiếu";
            this.btnLocTonKho.UseVisualStyleBackColor = true;
            this.btnLocTonKho.Click += new System.EventHandler(this.btnLocTonKho_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Tồn kho tối thiểu:";
            // 
            // numTonKhoToiDa
            // 
            this.numTonKhoToiDa.Location = new System.Drawing.Point(144, 24);
            this.numTonKhoToiDa.Name = "numTonKhoToiDa";
            this.numTonKhoToiDa.Size = new System.Drawing.Size(77, 22);
            this.numTonKhoToiDa.TabIndex = 0;
            // 
            // dgvChiTietSanPhamKho
            // 
            this.dgvChiTietSanPhamKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietSanPhamKho.Location = new System.Drawing.Point(12, 462);
            this.dgvChiTietSanPhamKho.Name = "dgvChiTietSanPhamKho";
            this.dgvChiTietSanPhamKho.RowHeadersWidth = 51;
            this.dgvChiTietSanPhamKho.RowTemplate.Height = 24;
            this.dgvChiTietSanPhamKho.Size = new System.Drawing.Size(736, 397);
            this.dgvChiTietSanPhamKho.TabIndex = 1;
            this.dgvChiTietSanPhamKho.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietSanPhamKho_CellClick);
            this.dgvChiTietSanPhamKho.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietSanPhamKho_CellDoubleClick);
            // 
            // dgvSanPhamKho
            // 
            this.dgvSanPhamKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPhamKho.Location = new System.Drawing.Point(12, 186);
            this.dgvSanPhamKho.Name = "dgvSanPhamKho";
            this.dgvSanPhamKho.RowHeadersWidth = 51;
            this.dgvSanPhamKho.RowTemplate.Height = 24;
            this.dgvSanPhamKho.Size = new System.Drawing.Size(736, 252);
            this.dgvSanPhamKho.TabIndex = 0;
            this.dgvSanPhamKho.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPhamKho_CellClick);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnXacNhanNhap);
            this.panel5.Controls.Add(this.btnLamMoi);
            this.panel5.Controls.Add(this.btnChonTatCa);
            this.panel5.Controls.Add(this.btnLocTonKho);
            this.panel5.Controls.Add(this.numTonKhoToiDa);
            this.panel5.Controls.Add(this.label5);
            this.panel5.Location = new System.Drawing.Point(12, 18);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(736, 159);
            this.panel5.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(502, 17);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(204, 35);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXacNhanNhap
            // 
            this.btnXacNhanNhap.Location = new System.Drawing.Point(502, 67);
            this.btnXacNhanNhap.Name = "btnXacNhanNhap";
            this.btnXacNhanNhap.Size = new System.Drawing.Size(204, 35);
            this.btnXacNhanNhap.TabIndex = 5;
            this.btnXacNhanNhap.Text = "Xác nhận nhập\r\n";
            this.btnXacNhanNhap.UseVisualStyleBackColor = true;
            this.btnXacNhanNhap.Click += new System.EventHandler(this.btnXacNhanNhap_Click);
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblClock.Location = new System.Drawing.Point(519, 39);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(31, 16);
            this.lblClock.TabIndex = 67;
            this.lblClock.Text = "Giờ";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDate.Location = new System.Drawing.Point(608, 39);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(44, 16);
            this.lblDate.TabIndex = 68;
            this.lblDate.Text = "Ngày";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick_1);
            // 
            // Frm_TonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1693, 894);
            this.Controls.Add(this.panel1);
            this.Name = "Frm_TonKho";
            this.Text = "Frm_TonKho";
            this.Load += new System.EventHandler(this.Frm_TonKho_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapHang)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numTonKhoToiDa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietSanPhamKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhamKho)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvSanPhamKho;
        private System.Windows.Forms.DataGridView dgvNhapHang;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvChiTietSanPhamKho;
        private System.Windows.Forms.TextBox txt_tonKho;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_giaBan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_mauSac;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtKichCo;
        private System.Windows.Forms.TextBox txt_giaNhap;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTenNV;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_maNV;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnChonTatCa;
        private System.Windows.Forms.Button btnLocTonKho;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numTonKhoToiDa;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXacNhanNhap;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Timer timerClock;
    }
}