using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai11
{
    class Program
    {
        public class Student
        {
            public int id ;
            public string Name;
        }
        static void Main(string[] args)
        {
            List<Student> sv = new List<Student>();

            sv.Add(new Student { id = 1, Name = "Thuong" }) ;
            sv.Add(new Student { id = 2, Name = "Ngoc Ha" });

            Console.WriteLine("Danh sach sinh vien");
            foreach (Student SV in sv)
            {
                Console.WriteLine($"ID: {SV.id} - Tên : {SV.Name}");
            }
            Console.ReadLine();
        }
    }
}
