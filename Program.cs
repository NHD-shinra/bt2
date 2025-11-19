using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }
}



class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
        {
            new Student(1, "An", 16),
            new Student(2, "Binh", 14),
            new Student(3, "Anh Tuan", 17),
            new Student(4, "Bao", 18),
            new Student(5, "Chau", 15)
        };

        Console.WriteLine("a. Danh sach hoc sinh:");
        var allStudents = students.ToList();
        foreach (var s in allStudents)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nb. Hoc sinh co tuoi tu 15 den 18:");
        var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
        foreach (var s in age15to18)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nc. Hoc sinh co ten bat dau bang chu 'A':");
        var nameStartWithA = students.Where(s => s.Name.StartsWith("A"));
        foreach (var s in nameStartWithA)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nd. Tong tuoi cua tat ca hoc sinh:");
        int totalAge = students.Sum(s => s.Age);
        Console.WriteLine("Tong tuoi = " + totalAge);

        Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
        int maxAge = students.Max(s => s.Age);
        var oldest = students.Where(s => s.Age == maxAge);
        foreach (var s in oldest)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nf. Danh sach sau khi sap xep tuoi tang dan:");
        var sorted = students.OrderBy(s => s.Age);
        foreach (var s in sorted)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }
    }
}
