using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai18
{
    class Program
    {
        class Student
        {
            public String name;
            public double diem;
        }
        static void Main(string[] args)
        {
            List<Student> DanhSachSV = new List<Student>();
            DanhSachSV.Add(new Student { name = "Thuong0", diem = 5.6 });
            DanhSachSV.Add(new Student { name = "Thuong1", diem = 9 });
            DanhSachSV.Add(new Student { name = "Thuong2", diem = 10 });
            DanhSachSV.Add(new Student { name = "Thuong3", diem = 8.6 });

            Student SVDiemCaoNhat = DanhSachSV[0];

            foreach (Student sv in DanhSachSV)
            {
                if(sv.diem > SVDiemCaoNhat.diem)
                {
                    SVDiemCaoNhat = sv;
                }
            }
            Console.WriteLine("Danh Sach SV:");
            foreach(Student sv in DanhSachSV)
            {
                Console.WriteLine($"{sv.name}:{sv.diem}");
            }
            Console.WriteLine($"Sinh Vien Co Diem Cao Nhat {SVDiemCaoNhat.name}:{SVDiemCaoNhat.diem} ");
            Console.ReadLine();

        }
    }
}
