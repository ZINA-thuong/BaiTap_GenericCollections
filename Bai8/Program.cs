using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 2, 6, 7, 98, 55, 44, 78 };
            Console.WriteLine("Danh sach ban dau : " + string.Join(", ", numbers));

            numbers.Reverse();
            Console.WriteLine("Danh sach da dao chieu : " + string.Join(", ", numbers));

            Console.ReadLine();
        }
    }
}
