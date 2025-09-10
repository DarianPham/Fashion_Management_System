using BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI._6_ThongKe_BaoCao
{
    public partial class Frm_thongKe_BaoCao : Form
    {
        ThongKeBL tkBLL = new ThongKeBL();

        public Frm_thongKe_BaoCao()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            DataTable dt = tkBLL.ThongKeDoanhThu(from, to);

            dgvThongKe.DataSource = dt;

            // tính tổng để hiển thị
            decimal tongBan = 0, tongTra = 0, loiNhuan = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongBan += Convert.ToDecimal(row["TongBan"]);
                tongTra += Convert.ToDecimal(row["TongTra"]);
                loiNhuan += Convert.ToDecimal(row["LoiNhuan"]);
            }
            lbDoanhThu.Text = "Tổng bán: " + tongBan.ToString("N0");
           // lblTongTraHang.Text = "Tổng trả: " + tongTra.ToString("N0");
            lbLoiNhuan.Text = "Lợi nhuận: " + loiNhuan.ToString("N0");

            // vẽ biểu đồ
            chartDoanhThu.Series.Clear();
            Series s = new Series("Doanh thu");
            s.ChartType = SeriesChartType.Column;

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["NgayLap"]);
                decimal doanhThu = Convert.ToDecimal(row["LoiNhuan"]);
                s.Points.AddXY(ngay.ToString("dd/MM"), doanhThu);
            }
            chartDoanhThu.Series.Add(s);
        }
    }
}
