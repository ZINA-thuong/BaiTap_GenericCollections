using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            //nhập pht
            Console.Write("Nhap vao so luong phan tu : ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Danh sach rong !");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < n; i++)
            {

                Console.Write($"Nhap gia tri PT thu {i + 1} : ");
                numbers.Add(int.Parse(Console.ReadLine()));

            }
            Console.WriteLine("Danh sach ban dau : " + string.Join(", ", numbers));

            numbers.Sort();

            Console.WriteLine("Danh sach sau khi sap xep tang dan:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }

            Console.ReadLine();

        }
    }
}
