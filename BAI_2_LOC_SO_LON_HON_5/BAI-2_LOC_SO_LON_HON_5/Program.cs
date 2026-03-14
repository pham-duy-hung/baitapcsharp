using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_2_LOC_SO_LON_HON_5
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 3, 5, 7, 9, 2, 4, 6, 8, 10 };
            var result = numbers.Where(n => n > 5);
            Console.WriteLine("Cac so lon hon 5 la:");
            foreach (var n in result)
            {
                Console.Write(n + " ");
            }
            Console.ReadKey();
        }
    }
}
