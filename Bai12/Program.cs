using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai12
{
    class Program
    {
        public class Student
        {
            public int id;
            public String name;
        }
        static void Main(string[] args)
        {
            List<Student> DanhSachSV = new List<Student>();

            DanhSachSV.Add(new Student { id = 1, name = "Nguyen Thi Thuong" });
            DanhSachSV.Add(new Student { id = 1, name = "Nguyen Thi An" });
            DanhSachSV.Add(new Student { id = 1, name = "Nguyen Thi Thu" });

            Console.Write("Nhap ten SV muon tim:");
            String Ten = Console.ReadLine().ToLower();

            bool daTimThay = false;

            foreach(Student sv in DanhSachSV)
            {
                if(Ten == sv.name.ToLower())
                {
                    Console.WriteLine($"Đa tim thay sv : {sv.name}");
                    daTimThay = true;
                    break;
                }
                
            }
            if(!daTimThay)
            {
                
                    Console.WriteLine($"Khong tim thay sv trong danh sach!!");
                
            }
            Console.ReadLine();//
        }
    }
}
