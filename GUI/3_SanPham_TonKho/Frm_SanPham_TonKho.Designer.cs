namespace GUI._3_SanPham_TonKho
{
    partial class Frm_SanPham_TonKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_SanPham_TonKho));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_chucNangSanPham_TonKho = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_quanLyNhaCungCap = new System.Windows.Forms.Button();
            this.btn_quanLyKhoHang = new System.Windows.Forms.Button();
            this.btn_quanLySanPham = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.pnl_chucNangSanPham_TonKho);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1748, 1023);
            this.panel1.TabIndex = 0;
            // 
            // pnl_chucNangSanPham_TonKho
            // 
            this.pnl_chucNangSanPham_TonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_chucNangSanPham_TonKho.Location = new System.Drawing.Point(0, 110);
            this.pnl_chucNangSanPham_TonKho.Name = "pnl_chucNangSanPham_TonKho";
            this.pnl_chucNangSanPham_TonKho.Size = new System.Drawing.Size(1748, 913);
            this.pnl_chucNangSanPham_TonKho.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_quanLyNhaCungCap);
            this.panel2.Controls.Add(this.btn_quanLyKhoHang);
            this.panel2.Controls.Add(this.btn_quanLySanPham);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1748, 110);
            this.panel2.TabIndex = 0;
            // 
            // btn_quanLyNhaCungCap
            // 
            this.btn_quanLyNhaCungCap.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_quanLyNhaCungCap.BackgroundImage")));
            this.btn_quanLyNhaCungCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_quanLyNhaCungCap.Location = new System.Drawing.Point(394, 11);
            this.btn_quanLyNhaCungCap.Name = "btn_quanLyNhaCungCap";
            this.btn_quanLyNhaCungCap.Size = new System.Drawing.Size(148, 92);
            this.btn_quanLyNhaCungCap.TabIndex = 2;
            this.btn_quanLyNhaCungCap.UseVisualStyleBackColor = true;
            this.btn_quanLyNhaCungCap.Click += new System.EventHandler(this.btn_quanLyNhaCungCap_Click);
            // 
            // btn_quanLyKhoHang
            // 
            this.btn_quanLyKhoHang.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_quanLyKhoHang.BackgroundImage")));
            this.btn_quanLyKhoHang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_quanLyKhoHang.Location = new System.Drawing.Point(218, 11);
            this.btn_quanLyKhoHang.Name = "btn_quanLyKhoHang";
            this.btn_quanLyKhoHang.Size = new System.Drawing.Size(148, 92);
            this.btn_quanLyKhoHang.TabIndex = 1;
            this.btn_quanLyKhoHang.UseVisualStyleBackColor = true;
            this.btn_quanLyKhoHang.Click += new System.EventHandler(this.btn_quanLyKhoHang_Click);
            // 
            // btn_quanLySanPham
            // 
            this.btn_quanLySanPham.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_quanLySanPham.BackgroundImage")));
            this.btn_quanLySanPham.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_quanLySanPham.Location = new System.Drawing.Point(50, 11);
            this.btn_quanLySanPham.Name = "btn_quanLySanPham";
            this.btn_quanLySanPham.Size = new System.Drawing.Size(148, 92);
            this.btn_quanLySanPham.TabIndex = 0;
            this.btn_quanLySanPham.UseVisualStyleBackColor = true;
            this.btn_quanLySanPham.Click += new System.EventHandler(this.btn_quanLySanPham_Click);
            // 
            // Frm_SanPham_TonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1748, 1023);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Frm_SanPham_TonKho";
            this.Text = "Frm_SanPham_TonKho";
            this.Load += new System.EventHandler(this.Frm_SanPham_TonKho_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_quanLyKhoHang;
        private System.Windows.Forms.Button btn_quanLySanPham;
        private System.Windows.Forms.Button btn_quanLyNhaCungCap;
        private System.Windows.Forms.Panel pnl_chucNangSanPham_TonKho;
    }
}