using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai9
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            Console.WriteLine("Nhap vao sl phtu: ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Danh sach rong !!");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap pt thu {i + 1}: ");//
                numbers.Add(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("Cac phan tu trong ds cu : " + string.Join(", ", numbers));

            List<int> newNumbers = new List<int>();
            foreach (int num in numbers)
            {
                if (!newNumbers.Contains(num))
                {
                    newNumbers.Add(num);
                }
            }

            Console.WriteLine("Danh sach da loai bo ptu trung : " + string.Join(", ", newNumbers));
            Console.ReadLine();
        }
    }
}
