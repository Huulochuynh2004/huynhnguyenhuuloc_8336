using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_03
{
    // Lớp cơ sở chứa các thông tin chung của sinh viên và giảng viên
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa}";
        }
    }
}