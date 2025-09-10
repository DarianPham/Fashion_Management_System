namespace GUI._4_NhanVien
{
    partial class Frm_taiKhoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_taiKhoan));
            this.btnThem = new System.Windows.Forms.Button();
            this.imlThem = new System.Windows.Forms.ImageList(this.components);
            this.dataGridView_TK = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_chucVu = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_tenNV = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_maTk = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbb_quyenHan = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnLocTK = new System.Windows.Forms.Button();
            this.imlTimKiem = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.txtTimKiemTK = new System.Windows.Forms.TextBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.imlXoa = new System.Windows.Forms.ImageList(this.components);
            this.btnSua = new System.Windows.Forms.Button();
            this.imlSua = new System.Windows.Forms.ImageList(this.components);
            this.imlLuu = new System.Windows.Forms.ImageList(this.components);
            this.imlThoat = new System.Windows.Forms.ImageList(this.components);
            this.btnThoat = new System.Windows.Forms.Button();
            this.imlLamMoi = new System.Windows.Forms.ImageList(this.components);
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_TK)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnThem
            // 
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ImageIndex = 0;
            this.btnThem.ImageList = this.imlThem;
            this.btnThem.Location = new System.Drawing.Point(835, 477);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(159, 44);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // imlThem
            // 
            this.imlThem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlThem.ImageStream")));
            this.imlThem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlThem.Images.SetKeyName(0, "add-user.png");
            // 
            // dataGridView_TK
            // 
            this.dataGridView_TK.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_TK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_TK.Location = new System.Drawing.Point(30, 85);
            this.dataGridView_TK.Name = "dataGridView_TK";
            this.dataGridView_TK.RowHeadersWidth = 51;
            this.dataGridView_TK.RowTemplate.Height = 24;
            this.dataGridView_TK.Size = new System.Drawing.Size(780, 637);
            this.dataGridView_TK.TabIndex = 10;
            this.dataGridView_TK.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_TK_CellClick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.txt_chucVu);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_tenNV);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_maTk);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cbb_quyenHan);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtMatKhau);
            this.groupBox1.Controls.Add(this.txtTaiKhoan);
            this.groupBox1.Controls.Add(this.txtMaNV);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(875, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(569, 346);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin người dùng";
            // 
            // txt_chucVu
            // 
            this.txt_chucVu.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_chucVu.Location = new System.Drawing.Point(198, 266);
            this.txt_chucVu.Name = "txt_chucVu";
            this.txt_chucVu.ReadOnly = true;
            this.txt_chucVu.Size = new System.Drawing.Size(353, 34);
            this.txt_chucVu.TabIndex = 44;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 260);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 26);
            this.label8.TabIndex = 43;
            this.label8.Text = "Chức vụ:";
            // 
            // txt_tenNV
            // 
            this.txt_tenNV.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_tenNV.Location = new System.Drawing.Point(198, 125);
            this.txt_tenNV.Name = "txt_tenNV";
            this.txt_tenNV.ReadOnly = true;
            this.txt_tenNV.Size = new System.Drawing.Size(353, 34);
            this.txt_tenNV.TabIndex = 42;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 26);
            this.label4.TabIndex = 41;
            this.label4.Text = "Tên NV:";
            // 
            // txt_maTk
            // 
            this.txt_maTk.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_maTk.Location = new System.Drawing.Point(198, 33);
            this.txt_maTk.Name = "txt_maTk";
            this.txt_maTk.ReadOnly = true;
            this.txt_maTk.Size = new System.Drawing.Size(353, 34);
            this.txt_maTk.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 26);
            this.label1.TabIndex = 39;
            this.label1.Text = "Mã TK:";
            // 
            // cbb_quyenHan
            // 
            this.cbb_quyenHan.FormattingEnabled = true;
            this.cbb_quyenHan.Items.AddRange(new object[] {
            "Quản lý",
            "Bán hàng",
            "Kho",
            "Thu ngân"});
            this.cbb_quyenHan.Location = new System.Drawing.Point(198, 306);
            this.cbb_quyenHan.Name = "cbb_quyenHan";
            this.cbb_quyenHan.Size = new System.Drawing.Size(353, 34);
            this.cbb_quyenHan.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(14, 306);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 26);
            this.label7.TabIndex = 4;
            this.label7.Text = "Quyền:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 220);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(105, 26);
            this.label6.TabIndex = 4;
            this.label6.Text = "Mật khẩu:";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.Location = new System.Drawing.Point(198, 220);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(353, 34);
            this.txtMatKhau.TabIndex = 1;
            // 
            // txtTaiKhoan
            // 
            this.txtTaiKhoan.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTaiKhoan.Location = new System.Drawing.Point(198, 165);
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Size = new System.Drawing.Size(353, 34);
            this.txtTaiKhoan.TabIndex = 0;
            // 
            // txtMaNV
            // 
            this.txtMaNV.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNV.Location = new System.Drawing.Point(198, 82);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.Size = new System.Drawing.Size(353, 34);
            this.txtMaNV.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 26);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tài khoản:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 26);
            this.label3.TabIndex = 4;
            this.label3.Text = "Mã NV:";
            // 
            // btnLocTK
            // 
            this.btnLocTK.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLocTK.ImageIndex = 0;
            this.btnLocTK.ImageList = this.imlTimKiem;
            this.btnLocTK.Location = new System.Drawing.Point(669, 22);
            this.btnLocTK.Name = "btnLocTK";
            this.btnLocTK.Size = new System.Drawing.Size(255, 36);
            this.btnLocTK.TabIndex = 6;
            this.btnLocTK.Text = "Lọc nhân viên chưa có tài khoản";
            this.btnLocTK.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnLocTK.UseVisualStyleBackColor = true;
            this.btnLocTK.Click += new System.EventHandler(this.btnLocTK_Click);
            // 
            // imlTimKiem
            // 
            this.imlTimKiem.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlTimKiem.ImageStream")));
            this.imlTimKiem.TransparentColor = System.Drawing.Color.Transparent;
            this.imlTimKiem.Images.SetKeyName(0, "data-audit.png");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tìm kiếm người dùng:";
            // 
            // txtTimKiemTK
            // 
            this.txtTimKiemTK.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiemTK.Location = new System.Drawing.Point(251, 21);
            this.txtTimKiemTK.Name = "txtTimKiemTK";
            this.txtTimKiemTK.Size = new System.Drawing.Size(399, 34);
            this.txtTimKiemTK.TabIndex = 5;
            this.txtTimKiemTK.TextChanged += new System.EventHandler(this.txtTimKiemTK_TextChanged);
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ImageIndex = 0;
            this.btnXoa.ImageList = this.imlXoa;
            this.btnXoa.Location = new System.Drawing.Point(1200, 477);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(151, 44);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // imlXoa
            // 
            this.imlXoa.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlXoa.ImageStream")));
            this.imlXoa.TransparentColor = System.Drawing.Color.Transparent;
            this.imlXoa.Images.SetKeyName(0, "user.png");
            // 
            // btnSua
            // 
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ImageIndex = 0;
            this.btnSua.ImageList = this.imlSua;
            this.btnSua.Location = new System.Drawing.Point(1027, 477);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(158, 44);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // imlSua
            // 
            this.imlSua.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlSua.ImageStream")));
            this.imlSua.TransparentColor = System.Drawing.Color.Transparent;
            this.imlSua.Images.SetKeyName(0, "data.png");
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
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ImageIndex = 0;
            this.btnThoat.ImageList = this.imlThoat;
            this.btnThoat.Location = new System.Drawing.Point(1124, 537);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(151, 44);
            this.btnThoat.TabIndex = 9;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // imlLamMoi
            // 
            this.imlLamMoi.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imlLamMoi.ImageStream")));
            this.imlLamMoi.TransparentColor = System.Drawing.Color.Transparent;
            this.imlLamMoi.Images.SetKeyName(0, "reload.png");
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ImageIndex = 0;
            this.btnLamMoi.ImageList = this.imlLamMoi;
            this.btnLamMoi.Location = new System.Drawing.Point(1370, 477);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(158, 44);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Azure;
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.dataGridView_TK);
            this.panel2.Controls.Add(this.btnThoat);
            this.panel2.Controls.Add(this.btnLamMoi);
            this.panel2.Controls.Add(this.btnXoa);
            this.panel2.Controls.Add(this.btnSua);
            this.panel2.Controls.Add(this.btnThem);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.btnLocTK);
            this.panel2.Controls.Add(this.txtTimKiemTK);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1587, 736);
            this.panel2.TabIndex = 0;
            // 
            // Frm_taiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1587, 736);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_taiKhoan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_taiKhoan";
            this.Load += new System.EventHandler(this.Frm_taiKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_TK)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ImageList imlThem;
        private System.Windows.Forms.DataGridView dataGridView_TK;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLocTK;
        private System.Windows.Forms.ImageList imlTimKiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTimKiemTK;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.ImageList imlXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.ImageList imlSua;
        private System.Windows.Forms.ImageList imlLuu;
        private System.Windows.Forms.ImageList imlThoat;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ImageList imlLamMoi;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cbb_quyenHan;
        private System.Windows.Forms.TextBox txt_maTk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_tenNV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_chucVu;
        private System.Windows.Forms.Label label8;
    }
}