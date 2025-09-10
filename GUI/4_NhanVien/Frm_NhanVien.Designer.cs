namespace GUI._4_NhanVien
{
    partial class Frm_NhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_NhanVien));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.imlLamMoi = new System.Windows.Forms.ImageList(this.components);
            this.imlXoa = new System.Windows.Forms.ImageList(this.components);
            this.imlThem = new System.Windows.Forms.ImageList(this.components);
            this.imlSua = new System.Windows.Forms.ImageList(this.components);
            this.imlTimKiem = new System.Windows.Forms.ImageList(this.components);
            this.imlThoat = new System.Windows.Forms.ImageList(this.components);
            this.imlLuu = new System.Windows.Forms.ImageList(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView_NV = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.grv_thongTinNhanVien = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dtp_ngayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.label24 = new System.Windows.Forms.Label();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.txt_diaChi = new System.Windows.Forms.TextBox();
            this.txt_soDienThoai = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cbb_chucVu = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txt_tenNv = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txt_maNv = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.btn_lamMoi = new System.Windows.Forms.Button();
            this.txtTimKiemNV = new System.Windows.Forms.TextBox();
            this.btn_quanLyTaiKhoan = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_NV)).BeginInit();
            this.panel2.SuspendLayout();
            this.grv_thongTinNhanVien.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // imlLamMoi
            // 
            this.imlLamMoi.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlLamMoi.ImageStream")));
            this.imlLamMoi.TransparentColor = System.Drawing.Color.Transparent;
            this.imlLamMoi.Images.SetKeyName(0, "reload.png");
            // 
            // imlXoa
            // 
            this.imlXoa.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlXoa.ImageStream")));
            this.imlXoa.TransparentColor = System.Drawing.Color.Transparent;
            this.imlXoa.Images.SetKeyName(0, "user.png");
            // 
            // imlThem
            // 
            this.imlThem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlThem.ImageStream")));
            this.imlThem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlThem.Images.SetKeyName(0, "add-user.png");
            // 
            // imlSua
            // 
            this.imlSua.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlSua.ImageStream")));
            this.imlSua.TransparentColor = System.Drawing.Color.Transparent;
            this.imlSua.Images.SetKeyName(0, "data.png");
            // 
            // imlTimKiem
            // 
            this.imlTimKiem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlTimKiem.ImageStream")));
            this.imlTimKiem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlTimKiem.Images.SetKeyName(0, "data-audit.png");
            // 
            // imlThoat
            // 
            this.imlThoat.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlThoat.ImageStream")));
            this.imlThoat.TransparentColor = System.Drawing.Color.Transparent;
            this.imlThoat.Images.SetKeyName(0, "logout.png");
            // 
            // imlLuu
            // 
            this.imlLuu.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlLuu.ImageStream")));
            this.imlLuu.TransparentColor = System.Drawing.Color.Transparent;
            this.imlLuu.Images.SetKeyName(0, "download (1).png");
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1425, 922);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1425, 922);
            this.panel3.TabIndex = 14;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView_NV);
            this.groupBox2.Location = new System.Drawing.Point(20, 39);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1336, 387);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách nhân viên";
            // 
            // dataGridView_NV
            // 
            this.dataGridView_NV.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_NV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_NV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_NV.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_NV.Location = new System.Drawing.Point(14, 32);
            this.dataGridView_NV.Name = "dataGridView_NV";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_NV.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView_NV.RowHeadersWidth = 51;
            this.dataGridView_NV.RowTemplate.Height = 24;
            this.dataGridView_NV.Size = new System.Drawing.Size(1295, 335);
            this.dataGridView_NV.TabIndex = 10;
            this.dataGridView_NV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_NV_CellClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.grv_thongTinNhanVien);
            this.panel2.Controls.Add(this.btn_lamMoi);
            this.panel2.Controls.Add(this.txtTimKiemNV);
            this.panel2.Controls.Add(this.btn_quanLyTaiKhoan);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btn_xoa);
            this.panel2.Controls.Add(this.btn_them);
            this.panel2.Controls.Add(this.btn_sua);
            this.panel2.Location = new System.Drawing.Point(28, 432);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1144, 475);
            this.panel2.TabIndex = 0;
            // 
            // grv_thongTinNhanVien
            // 
            this.grv_thongTinNhanVien.BackColor = System.Drawing.Color.White;
            this.grv_thongTinNhanVien.Controls.Add(this.tableLayoutPanel1);
            this.grv_thongTinNhanVien.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grv_thongTinNhanVien.Location = new System.Drawing.Point(32, 78);
            this.grv_thongTinNhanVien.Name = "grv_thongTinNhanVien";
            this.grv_thongTinNhanVien.Size = new System.Drawing.Size(606, 382);
            this.grv_thongTinNhanVien.TabIndex = 8;
            this.grv_thongTinNhanVien.TabStop = false;
            this.grv_thongTinNhanVien.Text = "Thông tin nhân viên";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.84014F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.15986F));
            this.tableLayoutPanel1.Controls.Add(this.dtp_ngayVaoLam, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.label24, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_email, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.txt_diaChi, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txt_soDienThoai, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.label18, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.cbb_chucVu, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label23, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label19, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label22, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txt_tenNv, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label20, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.txt_maNv, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label21, 0, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 30);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(600, 349);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // dtp_ngayVaoLam
            // 
            this.dtp_ngayVaoLam.Location = new System.Drawing.Point(182, 296);
            this.dtp_ngayVaoLam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtp_ngayVaoLam.Name = "dtp_ngayVaoLam";
            this.dtp_ngayVaoLam.Size = new System.Drawing.Size(365, 34);
            this.dtp_ngayVaoLam.TabIndex = 5;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(3, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(83, 26);
            this.label24.TabIndex = 32;
            this.label24.Text = "Mã NV:";
            // 
            // txt_email
            // 
            this.txt_email.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_email.Location = new System.Drawing.Point(182, 248);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(353, 34);
            this.txt_email.TabIndex = 4;
            // 
            // txt_diaChi
            // 
            this.txt_diaChi.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_diaChi.Location = new System.Drawing.Point(182, 150);
            this.txt_diaChi.Name = "txt_diaChi";
            this.txt_diaChi.Size = new System.Drawing.Size(353, 34);
            this.txt_diaChi.TabIndex = 2;
            // 
            // txt_soDienThoai
            // 
            this.txt_soDienThoai.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_soDienThoai.Location = new System.Drawing.Point(182, 199);
            this.txt_soDienThoai.Name = "txt_soDienThoai";
            this.txt_soDienThoai.Size = new System.Drawing.Size(353, 34);
            this.txt_soDienThoai.TabIndex = 3;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(3, 294);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(147, 26);
            this.label18.TabIndex = 40;
            this.label18.Text = "Ngày vào làm:";
            // 
            // cbb_chucVu
            // 
            this.cbb_chucVu.FormattingEnabled = true;
            this.cbb_chucVu.Items.AddRange(new object[] {
            "Quản lý",
            "Bán hàng",
            "Kho",
            "Thu ngân"});
            this.cbb_chucVu.Location = new System.Drawing.Point(182, 101);
            this.cbb_chucVu.Name = "cbb_chucVu";
            this.cbb_chucVu.Size = new System.Drawing.Size(353, 34);
            this.cbb_chucVu.TabIndex = 1;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(3, 49);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(90, 26);
            this.label23.TabIndex = 31;
            this.label23.Text = "Tên NV:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(3, 147);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(85, 26);
            this.label19.TabIndex = 38;
            this.label19.Text = "Địa chỉ:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(3, 98);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(97, 26);
            this.label22.TabIndex = 30;
            this.label22.Text = "Chức vụ:";
            // 
            // txt_tenNv
            // 
            this.txt_tenNv.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_tenNv.Location = new System.Drawing.Point(182, 52);
            this.txt_tenNv.Name = "txt_tenNv";
            this.txt_tenNv.Size = new System.Drawing.Size(353, 34);
            this.txt_tenNv.TabIndex = 0;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(3, 245);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(71, 26);
            this.label20.TabIndex = 28;
            this.label20.Text = "Email:";
            // 
            // txt_maNv
            // 
            this.txt_maNv.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_maNv.Location = new System.Drawing.Point(182, 3);
            this.txt_maNv.Name = "txt_maNv";
            this.txt_maNv.ReadOnly = true;
            this.txt_maNv.Size = new System.Drawing.Size(353, 34);
            this.txt_maNv.TabIndex = 36;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(3, 196);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(141, 26);
            this.label21.TabIndex = 29;
            this.label21.Text = "Số điện thoại:";
            // 
            // btn_lamMoi
            // 
            this.btn_lamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lamMoi.ImageIndex = 0;
            this.btn_lamMoi.ImageList = this.imlLamMoi;
            this.btn_lamMoi.Location = new System.Drawing.Point(693, 355);
            this.btn_lamMoi.Name = "btn_lamMoi";
            this.btn_lamMoi.Size = new System.Drawing.Size(153, 44);
            this.btn_lamMoi.TabIndex = 3;
            this.btn_lamMoi.Text = "Làm mới";
            this.btn_lamMoi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_lamMoi.UseVisualStyleBackColor = true;
            this.btn_lamMoi.Click += new System.EventHandler(this.btn_lamMoi_Click);
            // 
            // txtTimKiemNV
            // 
            this.txtTimKiemNV.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiemNV.Location = new System.Drawing.Point(239, 25);
            this.txtTimKiemNV.Name = "txtTimKiemNV";
            this.txtTimKiemNV.Size = new System.Drawing.Size(399, 34);
            this.txtTimKiemNV.TabIndex = 4;
            this.txtTimKiemNV.TextChanged += new System.EventHandler(this.txtTimKiemNV_TextChanged);
            // 
            // btn_quanLyTaiKhoan
            // 
            this.btn_quanLyTaiKhoan.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_quanLyTaiKhoan.BackgroundImage")));
            this.btn_quanLyTaiKhoan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_quanLyTaiKhoan.Location = new System.Drawing.Point(897, 193);
            this.btn_quanLyTaiKhoan.Name = "btn_quanLyTaiKhoan";
            this.btn_quanLyTaiKhoan.Size = new System.Drawing.Size(221, 124);
            this.btn_quanLyTaiKhoan.TabIndex = 5;
            this.btn_quanLyTaiKhoan.UseVisualStyleBackColor = true;
            this.btn_quanLyTaiKhoan.Click += new System.EventHandler(this.btn_quanLyTaiKhoan_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(206, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tìm kiếm nhân viên:";
            // 
            // btn_xoa
            // 
            this.btn_xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xoa.ImageIndex = 0;
            this.btn_xoa.ImageList = this.imlXoa;
            this.btn_xoa.Location = new System.Drawing.Point(695, 273);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(151, 44);
            this.btn_xoa.TabIndex = 2;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_xoa.UseVisualStyleBackColor = true;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_them
            // 
            this.btn_them.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_them.ImageIndex = 0;
            this.btn_them.ImageList = this.imlThem;
            this.btn_them.Location = new System.Drawing.Point(695, 89);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(153, 44);
            this.btn_them.TabIndex = 0;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_them.UseVisualStyleBackColor = true;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sua.ImageIndex = 0;
            this.btn_sua.ImageList = this.imlSua;
            this.btn_sua.Location = new System.Drawing.Point(695, 187);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(153, 44);
            this.btn_sua.TabIndex = 1;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_sua.UseVisualStyleBackColor = true;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // Frm_NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1425, 922);
            this.Controls.Add(this.panel1);
            this.Name = "Frm_NhanVien";
            this.Text = "Frm_NhanVien";
            this.Load += new System.EventHandler(this.Frm_NhanVien_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_NV)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.grv_thongTinNhanVien.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridView_NV;
        private System.Windows.Forms.ImageList imlThoat;
        private System.Windows.Forms.Button btn_lamMoi;
        private System.Windows.Forms.ImageList imlLamMoi;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.ImageList imlXoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.ImageList imlSua;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.ImageList imlThem;
        private System.Windows.Forms.GroupBox grv_thongTinNhanVien;
        private System.Windows.Forms.ImageList imlTimKiem;
        private System.Windows.Forms.TextBox txtTimKiemNV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ImageList imlLuu;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_diaChi;
        private System.Windows.Forms.TextBox txt_soDienThoai;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cbb_chucVu;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txt_tenNv;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txt_maNv;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btn_quanLyTaiKhoan;
        private System.Windows.Forms.DateTimePicker dtp_ngayVaoLam;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel2;
    }
}