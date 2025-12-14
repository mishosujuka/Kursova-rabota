using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 

    namespace kursova_rabotа
{
    class Student
    {
        public string FirstName;
        public string LastName;
        public double Grade;
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(){ FirstName="Ivan", LastName="Petrov", Grade=5.60 },
                new Student(){ FirstName="Maria", LastName="Georgieva", Grade=4.80 },
                new Student(){ FirstName="Petar", LastName="Ivanov", Grade=5.90 },
                new Student(){ FirstName="Simeon", LastName="Dimitrov", Grade=6.00 },
                new Student(){ FirstName="Elena", LastName="Koleva", Grade=5.20 }
            };

            var result = students.Select(s => new
            {
                FullName = $"{s.FirstName} {s.LastName}",
                Category =
                    s.Grade == 6.00 ? "Отличен" :
                    s.Grade >= 5.50 ? "Много добър" :
                    s.Grade >= 5.00 ? "Добър" :
                    "Среден"
            });

            Console.WriteLine("Класификация на учениците:");
            Console.WriteLine("-------------------------------------");

            foreach (var student in result)
            {
                Console.WriteLine($"Име: {student.FullName} | Категория: {student.Category}");
            }

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Генериране приключи.");
            Console.ReadKey();
        }
    }
}
