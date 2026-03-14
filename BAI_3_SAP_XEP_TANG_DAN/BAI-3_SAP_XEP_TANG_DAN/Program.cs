using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_3_SAP_XEP_TANG_DAN
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 5, 1, 9, 3, 7, 2, 8, 4, 10, 6 };

            var result = numbers.OrderBy(n => n);

            Console.WriteLine("Danh sach sau khi sap xep tang dan:");
            Console.WriteLine(string.Join(" ", result));

            Console.ReadKey();
        }
    }
}
