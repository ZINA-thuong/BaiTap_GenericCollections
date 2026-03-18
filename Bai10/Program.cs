using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai10
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> nums = new List<int> { 12, 4, 5, 8, 50 };
            Console.WriteLine("Danh sach cac phtu:" + string.Join(", ", nums));

            //Tìm min 
            int min = nums[0];
            foreach (int num in nums)
            {
                if (num < min)
                {
                    min = num;
                }
            }

            Console.WriteLine($"MIN = {min}");
            Console.ReadLine();
        }
    }
}
