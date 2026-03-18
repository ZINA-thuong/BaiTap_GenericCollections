using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai16
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap vao mot chuoi: ");
            string input = Console.ReadLine();

            Dictionary<char, int> demKyTu = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (c == ' ') continue; 

                if (demKyTu.ContainsKey(c))
                {
                    demKyTu[c] += 1;
                }
                else
                {
                    demKyTu.Add(c, 1);
                }
            }

            // in kết qủa
            Console.WriteLine("Ket qua thong ke:");
            foreach (KeyValuePair < char,int> item in demKyTu)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }

            Console.ReadLine();


        }
    }
}
