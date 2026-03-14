using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PHAN_3_BAI_15_20_LINQ
{
    class Student { 
        public string Name { get; set; } 
        public double Score { get; set; } }

    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            List<Student> students = new List<Student> {
                new Student{Name="An", Score=9}, new Student{Name="Binh", Score=7},
                new Student{Name="Chi", Score=5}, new Student{Name="Dung", Score=8},
                new Student{Name="Em", Score=6}
            };

            // Bài 15: Loại bỏ số trùng
            Console.WriteLine("Bài 15: " + string.Join(" ", numbers.Distinct()));

            // Bài 16: Tính tổng
            Console.WriteLine("Bài 16 (Tổng): " + numbers.Sum());

            // Bài 17: Tính trung bình điểm sinh viên
            Console.WriteLine("Bài 17 (Trung bình): " + students.Average(s => s.Score));

            // Bài 18: Nhóm sinh viên theo xếp loại
            var groups = students.GroupBy(s => s.Score >= 8 ? "Giỏi" : (s.Score >= 6 ? "Khá" : "Trung bình"));
            Console.WriteLine("Bài 18 (Phân nhóm):");
            foreach (var g in groups) Console.WriteLine($"- {g.Key}: {string.Join(", ", g.Select(x => x.Name))}");

            // Bài 19: Số xuất hiện nhiều nhất (Mode)
            var mode = numbers.GroupBy(n => n).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;
            Console.WriteLine("Bài 19 (Xuất hiện nhiều nhất): " + mode);

            // Bài 20: Top 3 sinh viên điểm cao nhất
            var top3 = students.OrderByDescending(s => s.Score).Take(3);
            Console.WriteLine("Bài 20 (Top 3): " + string.Join(", ", top3.Select(s => s.Name)));

            Console.ReadKey();
        }
    }
}