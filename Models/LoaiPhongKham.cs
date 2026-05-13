using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYPHONGKHAM.Models
{
    public class LoaiPhongKham
    {
        public string MaLoaiPhongKham { get; set; } = string.Empty;
        public string TenLoaiPhongKham { get; set; } = string.Empty;
        public int SoLuongToiDa { get; set; }
    }
}
