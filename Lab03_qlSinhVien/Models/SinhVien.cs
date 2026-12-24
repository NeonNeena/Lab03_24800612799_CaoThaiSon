using System;
using System.Collections.Generic;
using System.Text;

namespace Bai01_qlSinhVien_SQL.Models
{
    public class SinhVien
    {
        public string Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public double DTB { get; set; }


        public int KhoaID { get; set; }
        public Khoa? khoa { get; set; }
    }
}
