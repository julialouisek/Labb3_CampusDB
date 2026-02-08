using Labb3_CampusDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_CampusDB
{
    internal class GetInfo
    {

        internal static void GetAllStudents()
        {
            using (var context = new CampusDbContext())
            {
                //hämta alla elever
                var allStudents = context.Students.ToList();
                Console.WriteLine("All students: ");
                PrintStudents(allStudents);
            }

        }
        internal static void PrintStudents(List<Student> allStudents)
        {

            foreach (var student in allStudents)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName} ");
            }
        }

        internal static void GetAllClasses()
        {
            using (var context = new CampusDbContext())
            {
                //hämta alla klasser
                var allClasses = context.Classes.ToList();
                Console.WriteLine("All classes: ");
                PrintClasses(allClasses);
            }

        }

        internal static void PrintClasses(List<Class> allClasses)
        {

            Console.Clear();
            Console.WriteLine("Pick a class ID to see list of students");
            Console.WriteLine();
            foreach (var classes in allClasses)
            {
                Console.WriteLine($"{classes.ClassId} {classes.ClassName}");
            }
            
            if (!int.TryParse(Console.ReadLine(), out int classId))
            {
                Console.WriteLine("Invalid input. Please enter a number (class id).");
                return;
            }

            Console.Clear();

            using var context = new CampusDbContext();

            var studentsInClass = context.Students
                    .Where(s => s.ClassId == classId)
                    .ToList();

            if (studentsInClass.Count > 0)
            {
                Console.WriteLine("Students in picked class:");
                PrintStudents(studentsInClass);
            }
            else
            {
                Console.WriteLine("There is no student in picked class.");
            }
        }
        internal static void OrderByFirstName()
        {
            using (var context = new CampusDbContext())
            {
                bool IsAscending = Menu.IsAscending();

                Console.Clear();

                if (IsAscending)
                {
                    var studentsOrderByFirstName = context.Students
                    .OrderBy(s => s.FirstName)
                    .ToList();
                    PrintStudents(studentsOrderByFirstName);
                }
                else
                {
                    var studentsOrderByFirstName = context.Students
                    .OrderByDescending(s => s.FirstName)
                    .ToList();
                    PrintStudents(studentsOrderByFirstName);

                }

            }

        }
        internal static void OrderByLastName()
        {
            using (var context = new CampusDbContext())
            {
                bool IsAscending = Menu.IsAscending();

                Console.Clear();

                if (IsAscending)
                {
                    var studentsOrderByLastName = context.Students
                    .OrderBy(s => s.LastName)
                    .ToList();
                    PrintStudents(studentsOrderByLastName);
                }
                else
                {
                    var studentsOrderByLastName = context.Students
                    .OrderByDescending(s => s.LastName)
                    .ToList();
                    PrintStudents(studentsOrderByLastName);

                }

            }
        }
        internal static void OrderByDescendingFirstName()
        {
            using (var context = new CampusDbContext())
            {
                var allStudents = context.Students
                    .OrderByDescending(s => s.FirstName)
                    .ToList();
                Console.WriteLine("Students by first name in descending order: ");
                PrintStudents(allStudents);
            }
        }

        internal static void OrderByAscendingFirstName()
        {
            using (var context = new CampusDbContext())
            {
                var allStudents = context.Students
                    .OrderBy(s => s.FirstName)
                    .ToList();
                Console.WriteLine("Students by first name in ascending order: ");
                PrintStudents(allStudents);
            }
        }

        internal static void TeachersPerDepartmentEf()
        {
            using var context = new CampusDbContext();

            var result = context.Staff
                .Where(s => s.Role.RoleName == "Teacher")
                .GroupBy(s => s.Department.DepartmentName)
                .Select(g => new { Department = g.Key, Count = g.Count() })
                .OrderBy(x => x.Department)
                .ToList();

            foreach (var row in result)
                Console.WriteLine($"{row.Department}: {row.Count}");
        }

        internal static void ShowAllStudentsInfoEf()
        {
            using var context = new CampusDbContext();

            var result = context.Students
                .Select(s => new { s.FirstName, s.LastName, ClassName = s.Class.ClassName })
                .OrderBy(x => x.ClassName)
                .ThenBy(x => x.LastName)
                .ToList();

            foreach (var s in result)
                Console.WriteLine($"{s.FirstName} {s.LastName} | Class: {s.ClassName}");
        }

        internal static void ShowActiveCoursesEf()
        {
            using var context = new CampusDbContext();

            var result = context.Subjects
                .Where(s => s.Isactive)
                .OrderBy(s => s.SubjectName)
                .ToList();

            foreach (var s in result)
                Console.WriteLine($"{s.SubjectId}. {s.SubjectName}");
        }

    }
}





















