using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai17
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 12, 2, 2, 3, 4, 3, 5, 76, 33, 33, 22, 22, 22, 1 };
            Dictionary<int, int> TanSuat = new Dictionary<int, int>();

            foreach(int num in numbers)
            {
                if (TanSuat.ContainsKey(num))
                {
                    TanSuat[num]++;
                }
                else
                {
                    TanSuat.Add(num, 1);
                }
            }
            //Tìm pt xuất hiện nhiều nhất

            int max = 0;
            int SoXuatHienNhieuNhat = numbers[0];

            foreach(KeyValuePair<int,int> item in TanSuat)
            {
                if(item.Value > max)
                {
                    max = item.Value;
                    SoXuatHienNhieuNhat = item.Key;
                }
            }
            Console.WriteLine("Day so :" + string.Join(", ", numbers));
            Console.WriteLine($"So xuat hien nhieu nhat la: {SoXuatHienNhieuNhat} (Voi {max} lan)");
            Console.ReadLine();
        }
    }
}
