using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    class Program
    {
        
        static void Main(string[] args){
            List<int> numbers = new List<int>();
            Console.Write("Nhap vao so luong phan tu : ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Danh sach rong !");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i<n; i++)
            {
                Console.Write($"Nhap gia tri phan tu thu {i + 1}: ");
                numbers.Add(int.Parse(Console.ReadLine()));
            }

            // Tính tổng các phần tư trong mảng 
            int sum = 0;
            foreach(int number in numbers)
            {
                sum = sum + number;
            }
            Console.WriteLine($"Tong cac phan tu trong danh sach = {sum}");
            Console.ReadLine();
            



            
        }
    }
}
