using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class UserMenu
    {
        private readonly IBookService _bookService;

        public UserMenu(IBookService bookService)
        {
            _bookService = bookService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== USER MENU =====");

                Console.WriteLine("1. View Catalog");
                Console.WriteLine("2. Search Books");
                Console.WriteLine("0. Logout");

                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        ShowCatalog();
                        break;

                    case "2":
                        SearchMenu();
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

        private void SearchMenu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== SEARCH MENU =====");

                Console.WriteLine("1. Search By Title");
                Console.WriteLine("2. Search By Author");
                Console.WriteLine("0. Back");

                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        SearchByTitle();
                        break;

                    case "2":
                        SearchByAuthor();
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
        private void ShowCatalog()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            foreach (var book in books)
            {
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"ISBN: {book.ISBN}");
                Console.WriteLine($"Quantity: {book.Quantity}");
                Console.WriteLine();
            }

            Console.ReadKey();
        }




        private void SearchByTitle()
        {
            Console.Clear();

            Console.Write("Enter title: ");
            string title = Console.ReadLine()!;

            var books = _bookService.SearchByTitle(title);

            foreach (var book in books)
            {
                Console.WriteLine($"{book.Title} | {book.Author} | {book.Quantity}");
            }

            Console.ReadKey();
        }


        private void SearchByAuthor()
        {
            Console.Clear();

            Console.Write("Enter author: ");
            string author = Console.ReadLine()!;

            var books = _bookService.SearchByAuthor(author);

            foreach (var book in books)
            {
                Console.WriteLine($"{book.Title} | {book.Author} | {book.Quantity}");
            }

            Console.ReadKey();
        }
    }
}
