using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS4P2 {
    class Program {
        static void Main(string[] args) {
            string nameP, nameS, nameT;
            int ageP, ageS, course, group, ageT, experience, skillLevel;
            Console.Write("Введите имя человека\n>>: ");
            nameP = Console.ReadLine();
            Console.Write("Введите возраст человека\n>>: ");
            ageP = Convert.ToInt32(Console.ReadLine());
            People people = new People(nameP, ageP);

            Console.Write("\nВведите имя студента\n>>: ");
            nameS = Console.ReadLine();
            Console.Write("Введите возраст студента\n>>: ");
            ageS = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите курс студента\n>>: ");
            course = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите группу студента\n>>: ");
            group = Convert.ToInt32(Console.ReadLine());
            Student student = new Student(nameS, ageS, course, group);

            Console.Write("\nВведите имя преподователя\n>>: ");
            nameT = Console.ReadLine();
            Console.Write("Введите возраст преподователя\n>>: ");
            ageT = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите стаж работы преподователя\n>>: ");
            experience = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите уровень квалификации преподователя\n1 - кандидат в доктора\n2 - доктор наук\n>>: ");
            skillLevel = Convert.ToInt32(Console.ReadLine());
            Teacher teacher = new Teacher(nameT, ageT, experience, skillLevel);

            Console.Write($"\nЧеловек:\n{people.Info()}\nСтудент:\n{student.Info()}\nПреподаватель:\n{teacher.Info()}\n\nЗаработная плата преподователя:\n{teacher.Wages()}\n");
            Console.ReadKey();
        }
    }
}
