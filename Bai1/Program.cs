using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            numbers.Add(5);
            numbers.Add(7);
            numbers.Add(10);
            numbers.Add(74);
            numbers.Add(77);

            Console.WriteLine("Cac so nguyen trong danh sach: ");//
            foreach (int number in numbers)
            {
                Console.Write(number + " ");
            }
            Console.ReadLine();
        }
    }
}
