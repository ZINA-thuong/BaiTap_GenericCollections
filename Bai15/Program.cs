using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai15
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> tuDien = new Dictionary<string, string>();

            tuDien.Add("Hello", "Xin Chao");
            tuDien.Add("Custommer", "Khach Hang");
            tuDien.Add("Server", "May Chu");
            tuDien.Add("Client", "May Khach");
            tuDien.Add("Computer", "May Tinh");

            Console.Write("Nhap vao Tieng Anh can tra: ");
            String TuTA = Console.ReadLine();

            if (tuDien.ContainsKey(TuTA))
            {
                Console.WriteLine($"Nghia cua {TuTA} la : {tuDien[TuTA]}");
            }
            else
            {
                Console.WriteLine("Rat tiec, tu nay chua co trong tu dien.");
            }
            Console.ReadLine();
        }

    }
}
