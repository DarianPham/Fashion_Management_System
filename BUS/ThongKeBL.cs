using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class ThongKeBL
    {
        ThongKeDL dal = new ThongKeDL();

        public DataTable ThongKeDoanhThu(DateTime from, DateTime to)
        {
            return dal.ThongKeDoanhThu(from, to);
        }
    }
}
