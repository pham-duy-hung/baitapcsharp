using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PHAN_2_BAI_8_14_LINQ
{
    class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Score { get; set; }
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            // Bài 8: Lọc sinh viên giỏi (Score >= 8)
            var gioi = students.Where(s => s.Score >= 8);
            Console.WriteLine("Bài 8 - Sinh viên giỏi (>=8): " + string.Join(", ", gioi.Select(s => s.Name)));

            // Bài 9 Lấy danh sách tên sinh viên
            var names = students.Select(s => s.Name);
            Console.WriteLine("Bài 9 - Danh sách tên: " + string.Join(" ", names));

            // Bài 10 Sắp xếp theo điểm giảm dần
            var sort = students.OrderByDescending(s => s.Score);
            Console.WriteLine("Bài 10 - Sắp xếp điểm giảm dần:");
            foreach (var s in sort) Console.WriteLine($"- {s.Name}: {s.Score}");

            // Bài 11 Lấy sinh viên điểm cao nhất
            var highest = students.OrderByDescending(s => s.Score).FirstOrDefault();
            Console.WriteLine($"Bài 11 - Sinh viên điểm cao nhất là {highest.Name} ({highest.Score})");

            // Bài 12 Đếm sinh viên đạt (Score >= 7)
            int countDat = students.Count(s => s.Score >= 7);
            Console.WriteLine($"Bài 12 - Số sinh viên đạt (>=7): {countDat}");

            // Bài 13 Lấy sinh viên đầu tiên có điểm > 7
            var firstOver7 = students.FirstOrDefault(s => s.Score > 7);
            Console.WriteLine($"Bài 13 - Người đầu tiên điểm > 7 là: {firstOver7?.Name}");

            // Bài 14 Kiểm tra có sinh viên rớt không (Score < 5)
            bool hasFailed = students.Any(s => s.Score < 5);
            Console.WriteLine($"Bài 14 - Có sinh viên rớt (điểm < 5) không? {(hasFailed ? "Có" : "Không")}");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
