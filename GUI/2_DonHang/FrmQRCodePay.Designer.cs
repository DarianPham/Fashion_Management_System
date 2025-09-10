namespace GUI._2_DonHang
{
    partial class FrmQRCodePay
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
            this.picQrThanhToan = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picQrThanhToan)).BeginInit();
            this.SuspendLayout();
            // 
            // picQrThanhToan
            // 
            this.picQrThanhToan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picQrThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picQrThanhToan.Location = new System.Drawing.Point(0, 0);
            this.picQrThanhToan.Name = "picQrThanhToan";
            this.picQrThanhToan.Size = new System.Drawing.Size(737, 822);
            this.picQrThanhToan.TabIndex = 0;
            this.picQrThanhToan.TabStop = false;
            // 
            // FrmQRCodePay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 822);
            this.Controls.Add(this.picQrThanhToan);
            this.Name = "FrmQRCodePay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QR CODE THANH TOÁN";
            ((System.ComponentModel.ISupportInitialize)(this.picQrThanhToan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picQrThanhToan;
    }
}