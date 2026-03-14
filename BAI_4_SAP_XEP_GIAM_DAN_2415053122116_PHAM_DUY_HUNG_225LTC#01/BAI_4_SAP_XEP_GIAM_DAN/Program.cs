using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_4_SAP_XEP_GIAM_DAN
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 5, 1, 9, 3, 7, 2, 8, 4, 10, 6 };

            var result = numbers.OrderByDescending(n => n);

            Console.WriteLine("Danh sach sau khi sap xep giam dan:");
            Console.WriteLine(string.Join(" ", result));

            Console.ReadKey();
        }
    }
}