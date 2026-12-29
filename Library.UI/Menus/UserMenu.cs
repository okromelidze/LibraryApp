using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Library.UI.Helpers;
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
        private readonly INotificationService _notificationService;

        private int _currentUserId;

        public UserMenu(
            IBookService bookService,
            IBorrowService borrowService,
            INotificationService notificationService)
        {
            _bookService = bookService;
            _borrowService = borrowService;
            _notificationService = notificationService;
        }

        public void Show(int userId)
        {
            _currentUserId = userId;

            while (true)
            {
                Console.Clear();

                AnsiConsole.Write(
                    new FigletText("LIBRARY")
                        .Centered()
                        .Color(Color.Green));

                string choice = MenuHelper.Select(
                    "[yellow]USER DASHBOARD[/]",
                    "View Catalog",
                    "Search Books",
                    "Borrow Book",
                    "Return Book",
                    "My Fines",
                    "Notifications",
                    "Logout"
                );

                switch (choice)
                {
                    case "View Catalog":
                        ShowCatalog();
                        break;

                    case "Search Books":
                        SearchMenu();
                        break;

                    case "Borrow Book":
                        BorrowBook();
                        break;

                    case "Return Book":
                        ReturnBook();
                        break;

                    case "My Fines":
                        ShowMyFines();
                        break;

                    case "Notifications":
                        ShowNotifications();
                        break;

                    case "Logout":
                        return;
                }
            }
        }


        private void ShowNotifications()
        {
            Console.Clear();

            var notifications = _notificationService
                .GetUserNotifications(_currentUserId);

            Console.WriteLine("===== MY NOTIFICATIONS =====");

            if (notifications.Count == 0)
            {
                Console.WriteLine("You have no notifications.");
                MenuHelper.Pause();
                return;
            }

            var table = new Table();

            table.Border(TableBorder.Rounded);

            table.AddColumn("Date");
            table.AddColumn("Message");

            foreach (var notification in notifications)
            {
                table.AddRow(
                    notification.SentDate.ToString("dd/MM/yyyy HH:mm"),
                    Markup.Escape(notification.Message));
            }

            AnsiConsole.Write(table);

            MenuHelper.Pause();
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

                string choice = MenuHelper.Select(
                    "SEARCH BOOKS",
                    "Search By Title",
                    "Search By Author",
                    "Back");

                switch (choice)
                {
                    case "Search By Title":
                        SearchByTitle();
                        break;

                    case "Search By Author":
                        SearchByAuthor();
                        break;

                    case "Back":
                        return;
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

            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
                MenuHelper.Pause();
                return;
            }

            var options = books
                .Select(x => $"{x.Title} | Available: {x.Quantity} | {x.Id}")
                .ToList();

            options.Add("Back");

            string choice = MenuHelper.Select(
                "SELECT BOOK TO BORROW",
                options.ToArray());

            if (choice == "Back")
                return;

            var book = books.FirstOrDefault(x =>
                $"{x.Title} | Available: {x.Quantity} | {x.Id}" == choice);

            if (book == null)
                return;

            Console.Write("How many days? ");

            if (!int.TryParse(Console.ReadLine(), out int days) ||
                days <= 0)
            {
                Console.WriteLine("Invalid days.");
                MenuHelper.Pause();
                return;
            }

            bool success = _borrowService.BorrowBook(
                _currentUserId,
                book.Id,
                days);

            Console.WriteLine(
                success
                    ? "Borrow request sent! Status: Pending"
                    : "Borrow request failed.");

            MenuHelper.Pause();
        }

        private void ReturnBook()
        {
            Console.Clear();

            var records = _borrowService
                .GetUserBorrowRecords(_currentUserId)
                .Where(x => x.Status == BorrowStatus.Approved)
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("You have no borrowed books.");
                MenuHelper.Pause();
                return;
            }

            var options = records.Select(x =>
            {
                var book = _bookService.GetBookById(x.BookId);

                return $"{book?.Title ?? "Unknown Book"} | Due: {x.ReturnDate:d} | {x.Id}";
            }).ToList();

            options.Add("Back");

            string choice = MenuHelper.Select(
                "SELECT BOOK TO RETURN",
                options.ToArray());

            if (choice == "Back")
                return;

            var record = records.FirstOrDefault(x =>
            {
                var book = _bookService.GetBookById(x.BookId);

                return $"{book?.Title ?? "Unknown Book"} | Due: {x.ReturnDate:d} | {x.Id}" == choice;
            });

            if (record == null)
                return;

            bool success = _borrowService.ReturnBook(
                _currentUserId,
                record.BookId);

            Console.WriteLine(
                success ? "Book returned!" : "Return failed.");

            MenuHelper.Pause();
        }
    }
}
