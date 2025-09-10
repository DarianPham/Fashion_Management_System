using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class NhaCungCapBL
    {
        private NhaCungCapDL dal = new NhaCungCapDL();

        public List<NhaCungCap> GetAll()
        {
            return dal.GetAll();
        }

        public bool Add(NhaCungCap ncc)
        {
            return dal.Insert(ncc);
        }

        public bool Update(NhaCungCap ncc)
        {
            return dal.Update(ncc);
        }

        public bool Delete(string maNCC)
        {
            return dal.Delete(maNCC);
        }

        public string GenerateNewMaNCC()
        {
            return dal.GenerateNewMaNCC();
        }
    }
}
