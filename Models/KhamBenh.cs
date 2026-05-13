using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYPHONGKHAM.Models
{
    public class KhamBenh
    {
        public string MaKhamBenh { get; set; } = string.Empty;
        public DateTime NgayKham { get; set; }
        public string MaLoaiPhongKham { get; set; } = string.Empty;
    }
}
