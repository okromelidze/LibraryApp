using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class AdminMenu
    {
        private readonly IBookService _bookService;

        public AdminMenu(IBookService bookService)
        {
            _bookService = bookService;
        }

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
                        ViewBooks();
                        break;

                    case "2":
                        AddBook();
                        break;

                    case "3":
                        UpdateBook();
                        break;

                    case "4":
                        DeleteBook();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ViewBooks()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"ISBN: {book.ISBN}");
                Console.WriteLine($"Quantity: {book.Quantity}");
                Console.WriteLine("-------------------------");
            }

            Console.ReadKey();
        }

        private void AddBook()
        {
            Console.Clear();

            Book book = new Book();

            Console.Write("Title: ");
            book.Title = Console.ReadLine()!;

            Console.Write("Author: ");
            book.Author = Console.ReadLine()!;

            Console.Write("ISBN: ");
            book.ISBN = Console.ReadLine()!;

            Console.Write("Quantity: ");
            book.Quantity = int.Parse(Console.ReadLine()!);

            _bookService.AddBook(book);

            Console.WriteLine("Book added successfully!");
            Console.ReadKey();
        }

        private void UpdateBook()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            if (!books.Any())
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i].Title}");
            }

            Console.WriteLine("0. Back");
            Console.Write("Select book: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 ||
                choice > books.Count)
            {
                Console.WriteLine("Invalid choice!");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
                return;

            var book = books[choice - 1];

            Console.Write("New Title: ");
            book.Title = Console.ReadLine()!;

            Console.Write("New Author: ");
            book.Author = Console.ReadLine()!;

            Console.Write("New ISBN: ");
            book.ISBN = Console.ReadLine()!;

            Console.Write("New Quantity: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity) ||
                quantity < 0)
            {
                Console.WriteLine("Invalid quantity!");
                Console.ReadKey();
                return;
            }

            book.Quantity = quantity;

            _bookService.UpdateBook(book);

            Console.WriteLine("Book updated successfully!");
            Console.ReadKey();
        }

        private void DeleteBook()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            if (!books.Any())
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("===== DELETE BOOK =====");

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {books[i].Title} | {books[i].Author}");
            }

            Console.WriteLine("0. Back");
            Console.Write("\nSelect book to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 ||
                choice > books.Count)
            {
                Console.WriteLine("Invalid choice!");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
                return;

            var selectedBook = books[choice - 1];

            Console.WriteLine($"\nSelected book: {selectedBook.Title}");
            Console.Write("Are you sure you want to delete this book? (yes/no): ");

            string confirmation = Console.ReadLine()!;

            if (confirmation?.Trim().ToLower() != "yes")
            {
                Console.WriteLine("Deletion cancelled.");
                Console.ReadKey();
                return;
            }

            _bookService.DeleteBook(selectedBook.Id);

            Console.WriteLine("Book deleted successfully!");

            Console.ReadKey();
        }
    }
}