using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class AdminMenu
    {
        public void Show()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== ADMIN MENU =====");

                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Add Book");
                Console.WriteLine("3. Update Book");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("0. Logout");

                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("View Books selected");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("Add Book selected");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.WriteLine("Update Book selected");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.WriteLine("Delete Book selected");
                        Console.ReadKey();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}

