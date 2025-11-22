using BTVN2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BTVN2
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(1, "An", 16),
                new Student(2, "Bao", 14),
                new Student(3, "Hoang", 18),
                new Student(4, "Anh", 17),
                new Student(5, "Khoa", 19)
            };

            Console.WriteLine("a. Danh sach toan bo hoc sinh:");
            students.ForEach(s => s.Display());

            Console.WriteLine("\nb. Hoc sinh tu 15 den 18 tuoi:");
            var ageRange = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in ageRange) s.Display();

            Console.WriteLine("\nc. Ten bat dau bang chu 'A':");
            var startsWithA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in startsWithA) s.Display();

            Console.WriteLine($"\nd. Tong tuoi hoc sinh: {students.Sum(s => s.Age)}");

            Console.WriteLine("\ne. Hoc sinh lon nhat:");
            students.OrderByDescending(s => s.Age).First().Display();

            Console.WriteLine("\nf. Sap xep theo tuoi tang dan:");
            var sorted = students.OrderBy(s => s.Age);
            foreach (var s in sorted) s.Display();

            Console.ReadLine();
        }
    }
}
