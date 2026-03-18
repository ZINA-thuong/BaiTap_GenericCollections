using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    class Program
    {
        static void Main(string[] args)
        {
            //tạo ds tên sv 
            List<string> names = new List<string> { "Thuong", "Ha", "Anh", "Hoa" };
            Console.WriteLine("Danh sach sv: ");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }

            // Nhập tên 1 sv 
            Console.Write("Nhap ten mot SV : ");
            string ten = Console.ReadLine();

            bool kienTra = names.Contains(ten);
            if (kienTra)
            {
                Console.WriteLine("Chuoi ton tai");

            }
            else
            {
                Console.WriteLine("Chuoi ko ton tai");
            }

            Console.ReadLine();
        }
    }
}
