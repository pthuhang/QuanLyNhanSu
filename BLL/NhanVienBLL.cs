using demoPTTH.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoQLNhanSu.BLL
{
    public class NhanVienBLL
    {
        public DataTable GetAllNhanVien()
        {
            string sql = "SELECT * FROM NhanVien"; // đúng tên bảng trong CSDL
            return DatabaseHelper.GetData(sql);
        }
    }
}
