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
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get students from specific class");
                Console.WriteLine("3. Add staff");
                Console.WriteLine("4. Exit");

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
                        AddStaffMenu();
                        break;
                    case 4:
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

            Console.WriteLine("Please put in correct information below to proceed");
            Console.WriteLine();
            Console.WriteLine("Enter first name: ");
            string firstName = Console.ReadLine()!;
            Console.WriteLine("Enter last name: ");
            string lastName = Console.ReadLine()!;
            Console.WriteLine("Enter personal number: ");
            string personalNumber = Console.ReadLine()!;
            Console.WriteLine("Enter role ID (1-5): ");
            Console.WriteLine();

            int roleId;
            while (!int.TryParse(Console.ReadLine(), out roleId))
            {
                Console.WriteLine("Wrong input. Try again!");
            }

            int newStaffId = AddInfo.AddStaff(firstName, lastName, personalNumber, roleId);

            Console.WriteLine($"Staff saved! New staff id: {newStaffId}");
            Pause();
            
        }
        internal static void Pause()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }

    }
}

























