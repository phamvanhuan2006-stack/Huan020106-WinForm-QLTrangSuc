using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn1
{
    public class Cart
    {
        public static DataTable gioHang = new DataTable();

        static Cart()
        {
            gioHang.Columns.Add("MaSP");
            gioHang.Columns.Add("TenSP");
            gioHang.Columns.Add("Gia", typeof(float));
            gioHang.Columns.Add("SoLuong", typeof(int));
        }
    }
}
