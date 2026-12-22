using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien.DAL.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public double? DiemTB { get; set; }
    }
}
