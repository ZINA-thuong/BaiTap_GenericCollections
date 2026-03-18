using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai14
{
    class Program
    {
        public class Student
        {
            //thay đổi xíu thôi
            public int id;
            public String name;
        }
        static void Main(string[] args)
        {
            List<Student> DanhSachSV = new List<Student>();

            DanhSachSV.Add(new Student { id = 1, name = "Nguyen Thi Thuong" });
            DanhSachSV.Add(new Student { id = 2, name = "Nguyen Thi An" });
            DanhSachSV.Add(new Student { id = 3, name = "Nguyen Thi Thu" });

            Console.Write("Nhap ten ID SV muon xóa:");
            int MSV = int.Parse(Console.ReadLine());


            foreach (Student sv in DanhSachSV)
            {
                if (MSV == sv.id)
                {
                    DanhSachSV.Remove(sv);
                    Console.WriteLine($"Đa xoa sv {sv.name} khoi danh sach!!");
                    break;
                }
                

            }
            Console.WriteLine("Danh sach sv sau khi xoa");
            foreach (Student sv in DanhSachSV)
            {
               
                Console.WriteLine($"{sv.id} - {sv.name}");
            }

            Console.ReadLine();
        }
    }
}
