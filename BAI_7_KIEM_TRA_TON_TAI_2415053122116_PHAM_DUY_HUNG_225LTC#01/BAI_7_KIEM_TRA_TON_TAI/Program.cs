using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_7_KIEM_TRA_TON_TAI
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 3, 5, 7, 9, 12, 4, 6 };

            bool hasNumberGreaterThanTen = numbers.Any(n => n > 10);

            Console.WriteLine("Danh sach: " + string.Join(" ", numbers));

            if (hasNumberGreaterThanTen)
            {
                Console.WriteLine("Co ton tai so lon hon 10 trong danh sach.");
            }
            else
            {
                Console.WriteLine("Khong co so nao lon hon 10.");
            }

            Console.ReadKey();
        }
    }
}
