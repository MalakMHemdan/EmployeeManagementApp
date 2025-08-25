using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Menu options
            string[] menu = { "New", "Edit", "Delete","Search" ,"Display", "Exit" };
            int highlight = 0;
            bool looping = true;

            do
            {
                Console.Clear();
                for (int i = 0; i < menu.Length; i++)
                {
                    Console.SetCursorPosition(60, (30 / menu.Length) * i);
                    if (i == highlight)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    Console.WriteLine(menu[i]);
                }

                ConsoleKeyInfo cki = Console.ReadKey();
                switch (cki.Key)
                {
                    case ConsoleKey.UpArrow:
                        highlight--;
                        if (highlight < 0)
                            highlight = menu.Length - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        highlight++;
                        if (highlight > menu.Length - 1)
                            highlight = 0;
                        break;
                    case ConsoleKey.Enter:
                        switch (highlight)
                        {
                            case 0:
                                Console.Clear();
                                Console.Write("New:\n1. Employee\n2. Department\n");
                                int cc = GetValidOption();
                                if (cc == 1)
                                {
                                    Employee.AddEmployee();
                                    Console.WriteLine("press enter to exit");
                                }
                                else if (cc == 2)
                                {
                                    Department.AddDepartment();
                                    Console.WriteLine("press enter to exit");
                                }
                                break;
                            case 1:
                                Console.Clear();
                                Console.Write("Edit:\n1. Employee\n2. Department\n");
                                int c3 = GetValidOption();
                                if (c3 == 1)
                                {
                                    Employee.EditEmployee();
                                    Console.WriteLine("press enter to exit");
                                }
                                else if (c3 == 2)
                                { 
                                    Department.EditDepartment();
                                    Console.WriteLine("press enter to exit");
                                }
                                break;
                            case 2:
                                Console.Clear();
                                Console.Write("Delete:\n1. Employee\n2. Department\n");
                                int cs = GetValidOption();
                                if (cs == 1)
                                {
                                    Employee.DeleteEmployee();
                                    Console.WriteLine("press enter to exit");
                                }
                                else if (cs == 2)
                                {
                                    Department.DeleteDepartment();
                                    Console.WriteLine("press enter to exit");
                                }
                                break;
                                case 3:
                                    Console.Clear();
                                Console.Write("Display:\n1. Employee\n2. Department\n");
                                int op = GetValidOption();
                                if (op == 1)
                                {
                                    Employee.SearchByName();
                                    Console.WriteLine("press enter to exit");
                                }
                                else if (op == 2)
                                {
                                    Department.searchbyname();
                                    Console.WriteLine("press enter to exit");
                                }
                                break;
                            case 4:
                                Console.Clear();
                                Console.Write("Display:\n1. Employee\n2. Department\n");
                                int c2 = GetValidOption();
                                if (c2 == 1)
                                {
                                    Employee.DisplayEmp();
                                    Console.WriteLine("press enter to exit");
                                }
                                else if (c2 == 2)
                                {
                                    Department.DisplayDept(); 
                                    Console.WriteLine("press enter to exit");
                                }
                               

                                break;
                            case 5:
                                Console.ResetColor();
                                looping = false;
                                break;
                        }
                        Console.ReadLine();
                        break;
                    case ConsoleKey.Escape:
                        looping = false;
                        break;
                }
            } while (looping);
        }

        static int GetValidOption()
        {
            int option;
            while (true)
            {
                Console.Write("Enter your choice: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out option) && (option == 1 || option == 2))
                {
                    return option;
                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }
            }
        }
    }

}