using Labb3_CampusDB.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_CampusDB
{
    internal class Menu
    {

        internal static void StartMenu()
        {
            bool showMenu = true;
            while (showMenu)
            {
                Console.Clear();

                Console.WriteLine("Choose from menu");
                Console.WriteLine();
                Console.WriteLine("1. Show all students (EF)");
                Console.WriteLine("2. Get students from specific class (EF)");
                Console.WriteLine("3. Staff overview (ADO.NET)");
                Console.WriteLine("4. Add staff (ADO.NET)");
                Console.WriteLine("5. Show grades for a student (ADO.NET)");
                Console.WriteLine("6. Salary payout per department (ADO.NET)");
                Console.WriteLine("7. Average salary per department (ADO.NET)");
                Console.WriteLine("8. Get student info (Stored Procedure)");
                Console.WriteLine("9. Set grade (Transaction)");
                Console.WriteLine("10. Teachers per department (EF)");
                Console.WriteLine("11. Show all students info (EF)");
                Console.WriteLine("12. Show active courses (EF)");

                Console.WriteLine("13. Exit");


                int input;
                if (!int.TryParse(Console.ReadLine(), out input))
                    continue;


                switch (input)
                {
                    case 1:
                        ShowStudentsMenu();
                        break;
                    case 2:
                        GetInfo.GetAllClasses();
                        Pause();
                        break;
                    case 3:
                        DbManager.PrintStaffOverview();
                        Pause();
                        break;
                    case 4:
                        AddStaffMenu();
                        break;
                    case 5:
                        ShowGradesMenu();
                        break;
                    case 6:
                        DbManager.PrintSalaryPerDepartment();
                        Pause();
                        break;
                    case 7:
                        DbManager.PrintAverageSalaryPerDepartment();
                        Pause();
                        break;
                    case 8:
                        GetStudentInfoMenu();
                        break;
                    case 9:
                        SetGradeMenu();
                        break;
                    case 10:
                        GetInfo.TeachersPerDepartmentEf();
                        Pause();
                        break;
                    case 11:
                        GetInfo.ShowAllStudentsInfoEf();
                        Pause();
                        break;
                    case 12:
                        GetInfo.ShowActiveCoursesEf();
                        Pause();
                        break;
                    case 13:
                        showMenu = false;
                        break;


                }

            }
        }
        internal static void ShowStudentsMenu()
        {
            bool showMenu = true;
            while (showMenu)
            {
                Console.Clear();

                Console.WriteLine("Show students by first or last name");
                Console.WriteLine();
                Console.WriteLine("1. Sort by first name");
                Console.WriteLine("2. Sort by last name");
                Console.WriteLine("3. Back to main menu");

                int input;
                if (!int.TryParse(Console.ReadLine(), out input))
                    continue;


                switch (input)
                {

                    case 1:
                        GetInfo.OrderByFirstName();
                        Pause();
                        break;
                    case 2:
                        GetInfo.OrderByLastName();
                        Pause();
                        break;
                    case 3:
                        showMenu = false;
                        break;

                }

            }

        }
        internal static bool IsAscending()
        {
            Console.Clear();

            Console.WriteLine("Order student list by: ");
            Console.WriteLine();
            Console.WriteLine("1. Ascending");
            Console.WriteLine("2. Descending");

            int input;
            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Wrong input. Try again!");
            }


            return input == 1;
        }
        internal static void AddStaffMenu()
        {
            Console.Clear();

            Console.WriteLine("Add staff (ADO.NET)");
            Console.Write("Enter first name: ");
            string firstName = Console.ReadLine()!;
            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine()!;
            Console.Write("Enter personal number: ");
            string personalNumber = Console.ReadLine()!;

            Console.Write("Enter role ID (1-5): ");
            if (!int.TryParse(Console.ReadLine(), out int roleId))
            {
                Console.WriteLine("Invalid role id.");
                Pause();
                return;
            }

            Console.Write("Enter department ID (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int departmentId))
            {
                Console.WriteLine("Invalid department id.");
                Pause();
                return;
            }

            Console.Write("Enter monthly salary: ");
            if (!int.TryParse(Console.ReadLine(), out int monthlySalary))
            {
                Console.WriteLine("Invalid salary.");
                Pause();
                return;
            }

            DateTime startDate = DateTime.Today;

            DbManager.AddStaffAdo(firstName, lastName, personalNumber, roleId, departmentId, startDate, monthlySalary);
            Pause();
        }
        internal static void Pause()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }

        internal static void GetStudentInfoMenu()
        {
            Console.Clear();
            Console.Write("Enter StudentId: ");

            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Invalid input.");
                Pause();
                return;
            }

            DbManager.GetStudentInfoById(studentId);
            Pause();
        }

        internal static void SetGradeMenu()
        {
            Console.Clear();

            Console.Write("Enter StudentId: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Invalid StudentId.");
                Pause();
                return;
            }

            Console.Write("Enter SubjectId: ");
            if (!int.TryParse(Console.ReadLine(), out int subjectId))
            {
                Console.WriteLine("Invalid SubjectId.");
                Pause();
                return;
            }

            Console.Write("Enter StaffId (teacher): ");
            if (!int.TryParse(Console.ReadLine(), out int staffId))
            {
                Console.WriteLine("Invalid StaffId.");
                Pause();
                return;
            }

            Console.Write("Enter Grade (IG/G/VG/MVG): ");
            string gradeValue = Console.ReadLine()!.Trim().ToUpper();

            DbManager.SetGradeWithTransaction(studentId, subjectId, staffId, gradeValue);
            Pause();
        }

        internal static void ShowGradesMenu()
        {
            Console.Clear();
            Console.Write("Enter StudentId: ");

            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Invalid input.");
                Pause();
                return;
            }

            DbManager.PrintGradesForStudent(studentId);
            Pause();
        }
    }
}




































