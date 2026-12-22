using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Microsoft.VisualBasic;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using static Library.Domain.Models.BorrowRecord;

namespace Library.UI.Menus
{
    public class UserMenu
    {
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        private int _currentUserId;

        public UserMenu(
            IBookService bookService,
            IBorrowService borrowService)
        {
            _bookService = bookService;
            _borrowService = borrowService;
        }

        public void Show(int userId)
        {
            _currentUserId = userId;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== USER MENU =====");
                Console.WriteLine("1. View Catalog");
                Console.WriteLine("2. Search Books");
                Console.WriteLine("3. Borrow Book");
                Console.WriteLine("4. Return Book");
                Console.WriteLine("5. My Fines");
                Console.WriteLine("0. Logout");

                var choice = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Please select an option:")
        .AddChoices("1. View Catalog", "2. Add Book", "3. Update Book", "4. Delete Book", "5. Manage Borrow Requests", "6. Send Notifications", "0. Logout"));

                switch (choice)
                {
                    case "1":
                        ShowCatalog();
                        break;

                    case "2":
                        SearchMenu();
                        break;

                    case "3":
                        BorrowBook();
                        break;

                    case "4":
                        ReturnBook();
                        break;
                    case "5":
                        ShowMyFines();
                        break;

                    case "0":
                        return;
                }
            }
        }


        private void ShowMyFines()
        {
            Console.Clear();

            decimal fine = _borrowService.GetUserFine(_currentUserId);

            Console.WriteLine("===== MY FINES =====");

            Console.WriteLine($"Unpaid fine: {fine:F2} GEL");

            if (fine > 0)
            {
                Console.WriteLine("1. Pay Fine");
                Console.WriteLine("0. Back");

                string choice = Console.ReadLine()!;

                if (choice == "1")
                {
                    bool success = _borrowService.PayFine(_currentUserId);

                    Console.WriteLine(
                        success
                            ? "Fine paid successfully!"
                            : "Payment failed.");
                }
            }

            Console.ReadKey();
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
        private void BorrowBook()
        {
            Console.Clear();

            var books = _bookService.GetCatalog()
                .Where(x => x.Quantity > 0)
                .ToList();

            if (!books.Any())
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("===== BORROW BOOK =====");

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {books[i].Title} | Available: {books[i].Quantity}");
            }

            Console.WriteLine("0. Back");
            Console.Write("Select book: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 ||
                choice > books.Count)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
                return;

            var selectedBook = books[choice - 1];

            Console.Write("How many days? ");

            if (!int.TryParse(Console.ReadLine(), out int days) || days <= 0)
            {
                Console.WriteLine("Invalid number of days.");
                Console.ReadKey();
                return;
            }

            bool success = _borrowService.BorrowBook(
                _currentUserId,
                selectedBook.Id,
                days);

            Console.WriteLine(success? "Borrow request submitted! Status: Pending": "Borrow request failed.");

            Console.ReadKey();
        }

        private void ReturnBook()
        {
            Console.Clear();

            var records = _borrowService
                .GetUserBorrowRecords(_currentUserId)
                .Where(x => x.Status ==BorrowStatus.Approved)
                .ToList();

            if (!records.Any())
            {
                Console.WriteLine("You have no borrowed books.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("===== RETURN BOOK =====");

            for (int i = 0; i < records.Count; i++)
            {
                var book = _bookService.GetBookById(records[i].BookId);

                var dueDate = records[i].ReturnDate?.ToString("d") ?? "Not set";
                Console.WriteLine(
    $"{i + 1}. {book?.Title ?? "Unknown Book"} | Due: {dueDate}");
            }

            Console.WriteLine("0. Back");
            Console.Write("Select book to return: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 ||
                choice > records.Count)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
                return;

            var selectedRecord = records[choice - 1];

            bool success = _borrowService.ReturnBook(
                _currentUserId,
                selectedRecord.BookId);

            Console.WriteLine(
                success ? "Book returned successfully!" : "Return failed.");

            Console.ReadKey();
        }
    }
}
