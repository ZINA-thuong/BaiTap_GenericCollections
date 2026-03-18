using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 2, 5, 6, 44, 10, 99 };
            Console.Write("Danh sach : ");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            int dem = 0;
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    dem = dem + 1;
                }
            }
            Console.WriteLine($" ==> Co {dem} so chan trong danh sach.");
            Console.ReadLine();
        }
    }
}
