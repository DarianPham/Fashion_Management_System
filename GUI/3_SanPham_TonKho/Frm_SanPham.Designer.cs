namespace GUI._3_SanPham_TonKho
{
    partial class Frm_SanPham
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_SanPham));
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.imlTimKiem = new System.Windows.Forms.ImageList(this.components);
            this.txt_timKiemSanPham = new System.Windows.Forms.TextBox();
            this.dgv_chiTietSanPham = new System.Windows.Forms.DataGridView();
            this.dgv_sanPham = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_xuatTem = new System.Windows.Forms.Button();
            this.imlSua = new System.Windows.Forms.ImageList(this.components);
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.imlXoa = new System.Windows.Forms.ImageList(this.components);
            this.btn_lamMoi = new System.Windows.Forms.Button();
            this.imlLamMoi = new System.Windows.Forms.ImageList(this.components);
            this.txt_tonKho = new System.Windows.Forms.TextBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_giaBan = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_mauSac = new System.Windows.Forms.TextBox();
            this.txtMaChiTietSP = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtKichCo = new System.Windows.Forms.TextBox();
            this.txtMaLoaiSP = new System.Windows.Forms.TextBox();
            this.txt_giaNhap = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_maSP = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.imlThem = new System.Windows.Forms.ImageList(this.components);
            this.imlLuu = new System.Windows.Forms.ImageList(this.components);
            this.imlThoat = new System.Windows.Forms.ImageList(this.components);
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_chiTietSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sanPham)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.panel1);
            this.panel3.Controls.Add(this.dgv_chiTietSanPham);
            this.panel3.Controls.Add(this.dgv_sanPham);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1705, 894);
            this.panel3.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_timKiemSanPham);
            this.panel1.Location = new System.Drawing.Point(24, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(647, 53);
            this.panel1.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 19);
            this.label2.TabIndex = 7;
            this.label2.Text = "Tìm kiếm sản phẩm:";
            // 
            // imlTimKiem
            // 
            this.imlTimKiem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlTimKiem.ImageStream")));
            this.imlTimKiem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlTimKiem.Images.SetKeyName(0, "data-audit.png");
            // 
            // txt_timKiemSanPham
            // 
            this.txt_timKiemSanPham.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_timKiemSanPham.Location = new System.Drawing.Point(154, 12);
            this.txt_timKiemSanPham.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_timKiemSanPham.Name = "txt_timKiemSanPham";
            this.txt_timKiemSanPham.Size = new System.Drawing.Size(268, 27);
            this.txt_timKiemSanPham.TabIndex = 8;
            this.txt_timKiemSanPham.TextChanged += new System.EventHandler(this.txt_timKiemSanPham_TextChanged);
            // 
            // dgv_chiTietSanPham
            // 
            this.dgv_chiTietSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_chiTietSanPham.Location = new System.Drawing.Point(24, 500);
            this.dgv_chiTietSanPham.Name = "dgv_chiTietSanPham";
            this.dgv_chiTietSanPham.RowHeadersWidth = 51;
            this.dgv_chiTietSanPham.RowTemplate.Height = 24;
            this.dgv_chiTietSanPham.Size = new System.Drawing.Size(896, 366);
            this.dgv_chiTietSanPham.TabIndex = 2;
            this.dgv_chiTietSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_chiTietSanPham_CellClick);
            // 
            // dgv_sanPham
            // 
            this.dgv_sanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_sanPham.Location = new System.Drawing.Point(24, 68);
            this.dgv_sanPham.Name = "dgv_sanPham";
            this.dgv_sanPham.RowHeadersWidth = 51;
            this.dgv_sanPham.RowTemplate.Height = 24;
            this.dgv_sanPham.Size = new System.Drawing.Size(896, 409);
            this.dgv_sanPham.TabIndex = 1;
            this.dgv_sanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_sanPham_CellClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Controls.Add(this.txt_tonKho);
            this.groupBox1.Controls.Add(this.txtMoTa);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_giaBan);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_mauSac);
            this.groupBox1.Controls.Add(this.txtMaChiTietSP);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtKichCo);
            this.groupBox1.Controls.Add(this.txtMaLoaiSP);
            this.groupBox1.Controls.Add(this.txt_giaNhap);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtTenSP);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txt_maSP);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Location = new System.Drawing.Point(948, 68);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(741, 415);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "THÔNG TIN SẢN PHẨM";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.btn_xuatTem, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_sua, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_xoa, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_lamMoi, 3, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(82, 332);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(636, 62);
            this.tableLayoutPanel2.TabIndex = 28;
            // 
            // btn_xuatTem
            // 
            this.btn_xuatTem.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_xuatTem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xuatTem.ImageIndex = 0;
            this.btn_xuatTem.ImageList = this.imlSua;
            this.btn_xuatTem.Location = new System.Drawing.Point(3, 3);
            this.btn_xuatTem.Name = "btn_xuatTem";
            this.btn_xuatTem.Size = new System.Drawing.Size(153, 44);
            this.btn_xuatTem.TabIndex = 10;
            this.btn_xuatTem.Text = "Xuất tem";
            this.btn_xuatTem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_xuatTem.UseVisualStyleBackColor = false;
            this.btn_xuatTem.Click += new System.EventHandler(this.btn_xuatTem_Click);
            // 
            // imlSua
            // 
            this.imlSua.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlSua.ImageStream")));
            this.imlSua.TransparentColor = System.Drawing.Color.Transparent;
            this.imlSua.Images.SetKeyName(0, "data.png");
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sua.ImageIndex = 0;
            this.btn_sua.ImageList = this.imlSua;
            this.btn_sua.Location = new System.Drawing.Point(162, 3);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(153, 44);
            this.btn_sua.TabIndex = 9;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xoa.ImageIndex = 0;
            this.btn_xoa.ImageList = this.imlXoa;
            this.btn_xoa.Location = new System.Drawing.Point(321, 3);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(151, 44);
            this.btn_xoa.TabIndex = 9;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // imlXoa
            // 
            this.imlXoa.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlXoa.ImageStream")));
            this.imlXoa.TransparentColor = System.Drawing.Color.Transparent;
            this.imlXoa.Images.SetKeyName(0, "user.png");
            // 
            // btn_lamMoi
            // 
            this.btn_lamMoi.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_lamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lamMoi.ImageIndex = 0;
            this.btn_lamMoi.ImageList = this.imlLamMoi;
            this.btn_lamMoi.Location = new System.Drawing.Point(480, 3);
            this.btn_lamMoi.Name = "btn_lamMoi";
            this.btn_lamMoi.Size = new System.Drawing.Size(153, 44);
            this.btn_lamMoi.TabIndex = 9;
            this.btn_lamMoi.Text = "Làm mới";
            this.btn_lamMoi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_lamMoi.UseVisualStyleBackColor = false;
            this.btn_lamMoi.Click += new System.EventHandler(this.btn_lamMoi_Click);
            // 
            // imlLamMoi
            // 
            this.imlLamMoi.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlLamMoi.ImageStream")));
            this.imlLamMoi.TransparentColor = System.Drawing.Color.Transparent;
            this.imlLamMoi.Images.SetKeyName(0, "reload.png");
            // 
            // txt_tonKho
            // 
            this.txt_tonKho.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_tonKho.Location = new System.Drawing.Point(82, 215);
            this.txt_tonKho.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_tonKho.Name = "txt_tonKho";
            this.txt_tonKho.ReadOnly = true;
            this.txt_tonKho.Size = new System.Drawing.Size(255, 25);
            this.txt_tonKho.TabIndex = 45;
            // 
            // txtMoTa
            // 
            this.txtMoTa.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMoTa.Location = new System.Drawing.Point(466, 83);
            this.txtMoTa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(229, 23);
            this.txtMoTa.TabIndex = 44;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(365, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 17);
            this.label7.TabIndex = 43;
            this.label7.Text = "Mô tả:";
            // 
            // txt_giaBan
            // 
            this.txt_giaBan.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_giaBan.Location = new System.Drawing.Point(466, 262);
            this.txt_giaBan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_giaBan.Name = "txt_giaBan";
            this.txt_giaBan.Size = new System.Drawing.Size(255, 25);
            this.txt_giaBan.TabIndex = 39;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(381, 264);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 17);
            this.label10.TabIndex = 38;
            this.label10.Text = "Giá bán:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(379, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 17);
            this.label4.TabIndex = 35;
            this.label4.Text = "Màu sắc:";
            // 
            // txt_mauSac
            // 
            this.txt_mauSac.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mauSac.Location = new System.Drawing.Point(466, 163);
            this.txt_mauSac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_mauSac.Name = "txt_mauSac";
            this.txt_mauSac.ReadOnly = true;
            this.txt_mauSac.Size = new System.Drawing.Size(255, 25);
            this.txt_mauSac.TabIndex = 36;
            // 
            // txtMaChiTietSP
            // 
            this.txtMaChiTietSP.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaChiTietSP.Location = new System.Drawing.Point(108, 163);
            this.txtMaChiTietSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaChiTietSP.Name = "txtMaChiTietSP";
            this.txtMaChiTietSP.ReadOnly = true;
            this.txtMaChiTietSP.Size = new System.Drawing.Size(229, 25);
            this.txtMaChiTietSP.TabIndex = 34;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(7, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 17);
            this.label8.TabIndex = 31;
            this.label8.Text = "Mã chi tiết SP:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(4, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 17);
            this.label3.TabIndex = 27;
            this.label3.Text = "CHI TIẾT SẢN PHẨM";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(379, 213);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Kích cỡ:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(358, 40);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(76, 17);
            this.label13.TabIndex = 13;
            this.label13.Text = "Mã loại SP:";
            // 
            // txtKichCo
            // 
            this.txtKichCo.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKichCo.Location = new System.Drawing.Point(466, 210);
            this.txtKichCo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKichCo.Name = "txtKichCo";
            this.txtKichCo.ReadOnly = true;
            this.txtKichCo.Size = new System.Drawing.Size(255, 25);
            this.txtKichCo.TabIndex = 18;
            // 
            // txtMaLoaiSP
            // 
            this.txtMaLoaiSP.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaLoaiSP.Location = new System.Drawing.Point(466, 32);
            this.txtMaLoaiSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaLoaiSP.Name = "txtMaLoaiSP";
            this.txtMaLoaiSP.ReadOnly = true;
            this.txtMaLoaiSP.Size = new System.Drawing.Size(255, 25);
            this.txtMaLoaiSP.TabIndex = 19;
            // 
            // txt_giaNhap
            // 
            this.txt_giaNhap.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_giaNhap.Location = new System.Drawing.Point(82, 262);
            this.txt_giaNhap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_giaNhap.Name = "txt_giaNhap";
            this.txt_giaNhap.ReadOnly = true;
            this.txt_giaNhap.Size = new System.Drawing.Size(255, 25);
            this.txt_giaNhap.TabIndex = 20;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(10, 264);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(63, 17);
            this.label14.TabIndex = 14;
            this.label14.Text = "Giá nhập:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(10, 223);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(59, 17);
            this.label15.TabIndex = 15;
            this.label15.Text = "Tồn kho:";
            // 
            // txtTenSP
            // 
            this.txtTenSP.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenSP.Location = new System.Drawing.Point(94, 81);
            this.txtTenSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.ReadOnly = true;
            this.txtTenSP.Size = new System.Drawing.Size(255, 25);
            this.txtTenSP.TabIndex = 21;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(22, 83);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(55, 17);
            this.label16.TabIndex = 16;
            this.label16.Text = "Tên SP:";
            // 
            // txt_maSP
            // 
            this.txt_maSP.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_maSP.Location = new System.Drawing.Point(94, 40);
            this.txt_maSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_maSP.Name = "txt_maSP";
            this.txt_maSP.ReadOnly = true;
            this.txt_maSP.Size = new System.Drawing.Size(255, 25);
            this.txt_maSP.TabIndex = 22;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(22, 43);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(52, 17);
            this.label17.TabIndex = 17;
            this.label17.Text = "Mã SP:";
            // 
            // imlThem
            // 
            this.imlThem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlThem.ImageStream")));
            this.imlThem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlThem.Images.SetKeyName(0, "add-user.png");
            // 
            // imlLuu
            // 
            this.imlLuu.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlLuu.ImageStream")));
            this.imlLuu.TransparentColor = System.Drawing.Color.Transparent;
            this.imlLuu.Images.SetKeyName(0, "download (1).png");
            // 
            // imlThoat
            // 
            this.imlThoat.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlThoat.ImageStream")));
            this.imlThoat.TransparentColor = System.Drawing.Color.Transparent;
            this.imlThoat.Images.SetKeyName(0, "logout.png");
            // 
            // Frm_SanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1705, 894);
            this.Controls.Add(this.panel3);
            this.Name = "Frm_SanPham";
            this.Text = "Frm_SanPham";
            this.Load += new System.EventHandler(this.Frm_SanPham_Load);
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_chiTietSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sanPham)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txt_timKiemSanPham;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv_chiTietSanPham;
        private System.Windows.Forms.DataGridView dgv_sanPham;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtKichCo;
        private System.Windows.Forms.TextBox txtMaLoaiSP;
        private System.Windows.Forms.TextBox txt_giaNhap;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_maSP;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtMaChiTietSP;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_mauSac;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_lamMoi;
        private System.Windows.Forms.ImageList imlThem;
        private System.Windows.Forms.ImageList imlSua;
        private System.Windows.Forms.ImageList imlXoa;
        private System.Windows.Forms.ImageList imlLamMoi;
        private System.Windows.Forms.ImageList imlTimKiem;
        private System.Windows.Forms.ImageList imlLuu;
        private System.Windows.Forms.ImageList imlThoat;
        private System.Windows.Forms.TextBox txt_giaBan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_tonKho;
        private System.Windows.Forms.Button btn_xuatTem;
    }
}