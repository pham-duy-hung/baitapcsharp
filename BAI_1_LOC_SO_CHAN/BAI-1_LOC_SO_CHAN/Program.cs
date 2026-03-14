using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI_1_LOC_SO_CHAN
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var sochan = numbers.Where(n => n % 2 == 0).ToList();
            Console.WriteLine("Cac so chan trong danh sach la:");
            sochan.ForEach(n => Console.Write(n + " "));
            Console.ReadKey();
        }
    }
}
