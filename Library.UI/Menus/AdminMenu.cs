using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class AdminMenu
    {
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        private readonly INotificationService _notificationService;

        public AdminMenu(IBookService bookService,IBorrowService borrowService,INotificationService notificationService)
        {
            _bookService = bookService;
            _borrowService = borrowService;
            _notificationService = notificationService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== ADMIN MENU =====");

                 var choice = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Please select an option:")
        .AddChoices("1. View Books", "2. Add Book", "3. Update Book", "4. Delete Book", "5. Manage Borrow Requests", "6. Send Notifications", "0. Logout"));

                switch (choice)
                {
                    case "1. View Books":
                        ViewBooks();
                        break;

                    case "2. Add Book   ":
                        AddBook();
                        break;

                    case "3. Update Book":
                        UpdateBook();
                        break;

                    case "4. Delete Book":
                        DeleteBook();
                        break;
                    case "5. Manage Borrow Requests":
                        ManageBorrowRequests();
                        break;
                    case "6. Send Notifications":
                        SendNotifications();
                        break;

                    case "0. Logout":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.ReadKey();
                        break;
                }

            }

        }
        private void SendNotifications()
        {
            Console.Clear();

            Console.WriteLine("===== SEND NOTIFICATIONS =====");

            try
            {
                int sentCount =
                    _notificationService.SendDueDateNotifications();

                Console.WriteLine(
                    $"{sentCount} notification(s) sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Notification error: {ex.Message}");
            }

            Console.ReadKey();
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
        private void ManageBorrowRequests()
        {




            Console.Clear();

            var requests = _borrowService.GetPendingRequests();

            if (!requests.Any())
            {
                Console.WriteLine("No pending requests.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("===== PENDING REQUESTS =====");

            for (int i = 0; i < requests.Count; i++)
            {
                var book = _bookService.GetBookById(requests[i].BookId);

                Console.WriteLine(
                    $"{i + 1}. {book?.Title ?? "Unknown Book"} " +
                    $"| User ID: {requests[i].UserId}");
            }

            Console.WriteLine("0. Back");
            Console.Write("Select request: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 ||
                choice > requests.Count)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
                return;

            var request = requests[choice - 1];

            Console.WriteLine("1. Approve");
            Console.WriteLine("2. Reject");
            Console.WriteLine("0. Cancel");

            string action = Console.ReadLine()!;

            bool success;

            switch (action)
            {
                case "1":
                    success = _borrowService.ApproveRequest(request.Id);
                    break;

                case "2":
                    success = _borrowService.RejectRequest(request.Id);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    return;
            }

            Console.WriteLine(
                success ? "Request processed successfully!"
                        : "Operation failed!");

            Console.ReadKey();
        }
    }
}