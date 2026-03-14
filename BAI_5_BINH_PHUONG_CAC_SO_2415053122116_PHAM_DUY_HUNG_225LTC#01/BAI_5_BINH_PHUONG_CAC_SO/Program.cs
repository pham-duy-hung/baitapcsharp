using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_5_BINH_PHUONG_CAC_SO
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Danh sach ban dau: " + string.Join(" ", numbers));
            Console.WriteLine("Danh sach binh phuong: " + string.Join(" ", squaredNumbers));

            Console.ReadKey();
        }
    }
}
