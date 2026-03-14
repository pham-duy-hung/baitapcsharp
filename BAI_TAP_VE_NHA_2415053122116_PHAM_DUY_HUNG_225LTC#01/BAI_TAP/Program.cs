using System;
using System.Collections.Generic;
using System.Linq;

namespace BAI_TAP_LINQ_SINH_VIEN
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string Ten { get; set; }
        public int Tuoi { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        // Khóa là 2 số đầu của mã SV
        public int KhoaHoc => int.Parse(MaSV.Substring(0, 2));
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<SinhVien> dsSV = new List<SinhVien> {
                new SinhVien{MaSV="2115053122101", Ten="Nguyễn Văn An", Tuoi=23, Khoa="CNS", DiemTB=8.2},
                new SinhVien{MaSV="2415053122102", Ten="Trần Thị Bình", Tuoi=20, Khoa="Xây dựng", DiemTB=7.8},
                new SinhVien{MaSV="2115053122103", Ten="Lê Hoàng Cường", Tuoi=22, Khoa="CNS", DiemTB=7.5},
                new SinhVien{MaSV="2415053122104", Ten="Phạm Minh Dũng", Tuoi=20, Khoa="Cơ khí", DiemTB=6.9},
                new SinhVien{MaSV="2415053122105", Ten="Hoàng Thị Én", Tuoi=20, Khoa="CNS", DiemTB=8.5},
                new SinhVien{MaSV="2315053122106", Ten="Đỗ Văn Phong", Tuoi=21, Khoa="Xây dựng", DiemTB=9.0},
                new SinhVien{MaSV="2415053122107", Ten="Vũ Thị Gấm", Tuoi=20, Khoa="CNS", DiemTB=7.2},
                new SinhVien{MaSV="2215053122108", Ten="Bùi Văn Hùng", Tuoi=22, Khoa="Xây dựng", DiemTB=6.5},
                new SinhVien{MaSV="2415053122109", Ten="Đặng Thị Lan", Tuoi=20, Khoa="CNS", DiemTB=8.1},
                new SinhVien{MaSV="2415053122110", Ten="Ngô Văn Khải", Tuoi=20, Khoa="Điện - Điện tử", DiemTB=7.9},
                new SinhVien{MaSV="2415053122111", Ten="Lý Minh Long", Tuoi=20, Khoa="Cơ khí", DiemTB=8.4},
                new SinhVien{MaSV="2415053122112", Ten="Trịnh Thị Mai", Tuoi=20, Khoa="CNS", DiemTB=7.6},
                new SinhVien{MaSV="2415053122113", Ten="Phan Văn Nam", Tuoi=20, Khoa="Công nghệ sinh học", DiemTB=7.0},
                new SinhVien{MaSV="2415053122114", Ten="Đinh Thị Ngọc", Tuoi=20, Khoa="CNS", DiemTB=8.8},
                new SinhVien{MaSV="2415053122115", Ten="Tạ Quang Quyết", Tuoi=20, Khoa="CNS", DiemTB=7.4},
                new SinhVien{MaSV="2415053122116", Ten="Mai Thị Sen", Tuoi=20, Khoa="CNS", DiemTB=8.3},
                new SinhVien{MaSV="2415053122117", Ten="Chu Văn Thắng", Tuoi=20, Khoa="Điện - Điện tử", DiemTB=6.8},
                new SinhVien{MaSV="2115053122118", Ten="Đoàn Thị Tuyết", Tuoi=23, Khoa="CNS", DiemTB=8.0},
                new SinhVien{MaSV="2415053122119", Ten="Võ Văn Uy", Tuoi=20, Khoa="CNS", DiemTB=7.7},
                new SinhVien{MaSV="2415053122120", Ten="Hồ Thị Vân", Tuoi=20, Khoa="Điện - Điện tử", DiemTB=8.6}
            };

            // 1. Max tuổi, Min tuổi
            Console.WriteLine($"1. Max tuoi: {dsSV.Max(s => s.Tuoi)}, Min tuoi: {dsSV.Min(s => s.Tuoi)}");

            // 2. Kt có SV khoa CNS không (Dữ liệu của bạn là CNS/Xây dựng/Cơ khí)
            bool coCNTT = dsSV.Any(s => s.Khoa == "CNS");
            Console.WriteLine($"2. Co sinh vien khoa CNS khong? {(coCNTT ? "Co" : "Khong")}");

            // 3. Lấy 10 SV có điểm TB cao nhất khoa
            var top10CNTT = dsSV.Where(s => s.Khoa == "CNS")
                                .OrderByDescending(s => s.DiemTB)
                                .Take(10);
            Console.WriteLine("3. Top SV diem cao nhat khoa CNS:");
            foreach (var s in top10CNTT) Console.WriteLine($"   - {s.Ten}: {s.DiemTB}");

            // 4. Bỏ qua SV năm cuối
            var dsConLai = dsSV.Where(s => s.KhoaHoc != 21);
            Console.WriteLine("4. Danh sach SV khong phai nam cuoi:");
            foreach (var s in dsConLai) Console.WriteLine($"   - {s.Ten} (Khoa {s.KhoaHoc})");

            Console.ReadKey();
        }
    }
}