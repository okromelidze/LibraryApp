using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Library.UI.Helpers;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class AdminMenu
    {
        private readonly ICategoryService _categoryService;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        private readonly INotificationService _notificationService;

        public AdminMenu(
    IBookService bookService,
    IBorrowService borrowService,
    INotificationService notificationService,
    ICategoryService categoryService)
        {
            _bookService = bookService;
            _borrowService = borrowService;
            _notificationService = notificationService;
            _categoryService = categoryService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();

                AnsiConsole.Write(
                    new FigletText("ADMIN")
                        .Centered()
                        .Color(Color.Red));

                string choice = MenuHelper.Select(
                    "[yellow]ADMIN DASHBOARD[/]",
                    "View Books",
                    "Add Book",
                    "Update Book",
                    "Delete Book",
                    "Manage Borrow Requests",
                    "Send Notifications",
                    "Add Category",
                    "View Categories",
                    "Logout"
                );

                switch (choice)
                {
                    case "View Books":
                        ViewBooks();
                        break;

                    case "Add Book":
                        AddBook();
                        break;

                    case "Update Book":
                        UpdateBook();
                        break;

                    case "Delete Book":
                        DeleteBook();
                        break;

                    case "Manage Borrow Requests":
                        ManageBorrowRequests();
                        break;

                    case "Send Notifications":
                        SendNotifications();
                        break;

                    case "Add Category":
                        AddCategory();
                        break;

                    case "View Categories":
                        ViewCategories();
                        break;

                    case "Logout":
                        return;
                }
            }
        }

        private void AddCategory()
        {
            Console.Clear();

            BookCategory category = new BookCategory();

            Console.Write("Category name: ");
            category.Name = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            category.Description = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(category.Name) ||
                category.Name.Contains('|') ||
                category.Description.Contains('|'))
            {
                Console.WriteLine("Invalid category data.");
                Console.ReadKey();
                return;
            }

            _categoryService.AddCategory(category);

            Console.WriteLine("Category added successfully!");
            Console.ReadKey();
        }


        private void ViewCategories()
        {
            while (true)
            {
                Console.Clear();

                var categories = _categoryService.GetCategories();

                if (categories.Count == 0)
                {
                    Console.WriteLine("No categories available.");
                    MenuHelper.Pause();
                    return;
                }

                var options = categories
                    .Select(x => $"{x.Id}. {x.Name}")
                    .ToList();

                options.Add("Back");

                string choice = MenuHelper.Select(
                    "[yellow]SELECT CATEGORY[/]",
                    options.ToArray());

                if (choice == "Back")
                    return;

                var selectedCategory = categories
                    .FirstOrDefault(x =>
                        $"{x.Id}. {x.Name}" == choice);

                if (selectedCategory == null)
                    continue;

                ShowCategoryBooks(selectedCategory);
            }
        }

        private void ShowCategoryBooks(BookCategory category)
        {
            Console.Clear();

            var books = _bookService.GetCatalog()
                .Where(x => x.CategoryId == category.Id)
                .ToList();

            AnsiConsole.MarkupLine(
                $"[yellow]Category: {Markup.Escape(category.Name)}[/]");

            Console.WriteLine();

            if (books.Count == 0)
            {
                Console.WriteLine("No books in this category.");
                MenuHelper.Pause();
                return;
            }

            var table = new Table();

            table.Border(TableBorder.Rounded);

            table.AddColumn("Title");
            table.AddColumn("Author");
            table.AddColumn("ISBN");
            table.AddColumn("Quantity");

            foreach (var book in books)
            {
                table.AddRow(
                    Markup.Escape(book.Title),
                    Markup.Escape(book.Author),
                    Markup.Escape(book.ISBN),
                    book.Quantity.ToString());
            }

            AnsiConsole.Write(table);

            MenuHelper.Pause();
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

            var categories = _categoryService.GetCategories();

            if (categories.Count > 0)
            {
                Console.WriteLine("Available categories:");

                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.Id}. {category.Name}");
                }

                Console.Write("Enter Category ID (0 for none): ");

                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                {
                    Console.WriteLine("Invalid Category ID.");
                    Console.ReadKey();
                    return;
                }

                if (categoryId == 0)
                {
                    book.CategoryId = null;
                }
                else if (categories.Any(x => x.Id == categoryId))
                {
                    book.CategoryId = categoryId;
                }
                else
                {
                    Console.WriteLine("Category not found.");
                    Console.ReadKey();
                    return;
                }
            }


            _bookService.AddBook(book);

            Console.WriteLine("Book added successfully!");
            Console.ReadKey();
        }

        private void UpdateBook()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
                MenuHelper.Pause();
                return;
            }

            var options = books
                .Select(x => $"{x.Title} | {x.Author} | {x.Id}")
                .ToList();

            options.Add("Back");

            string choice = MenuHelper.Select(
                "SELECT BOOK TO UPDATE",
                options.ToArray());

            if (choice == "Back")
                return;

            var book = books.FirstOrDefault(x =>
                $"{x.Title} | {x.Author} | {x.Id}" == choice);

            if (book == null)
                return;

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
                Console.WriteLine("Invalid quantity.");
                MenuHelper.Pause();
                return;
            }

            book.Quantity = quantity;

            _bookService.UpdateBook(book);

            Console.WriteLine("Book updated successfully!");
            MenuHelper.Pause();
        }

        private void DeleteBook()
        {
            Console.Clear();

            var books = _bookService.GetCatalog();

            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
                MenuHelper.Pause();
                return;
            }

            var options = books
                .Select(x => $"{x.Title} | {x.Author} | {x.Id}")
                .ToList();

            options.Add("Back");

            string choice = MenuHelper.Select(
                "SELECT BOOK TO DELETE",
                options.ToArray());

            if (choice == "Back")
                return;

            var selectedBook = books.FirstOrDefault(x =>
                $"{x.Title} | {x.Author} | {x.Id}" == choice);

            if (selectedBook == null)
                return;

            string confirmation = MenuHelper.Select(
                $"Delete {selectedBook.Title}?",
                "Yes",
                "No");

            if (confirmation == "No")
                return;

            _bookService.DeleteBook(selectedBook.Id);

            Console.WriteLine("Book deleted successfully!");
            MenuHelper.Pause();
        }



        private void ManageBorrowRequests()
        {
            Console.Clear();

            var requests = _borrowService.GetPendingRequests();

            if (requests.Count == 0)
            {
                Console.WriteLine("No pending requests.");
                MenuHelper.Pause();
                return;
            }

            var options = requests
                .Select(x => $"User: {x.UserId} | Book: {x.BookId} | {x.Id}")
                .ToList();

            options.Add("Back");

            string choice = MenuHelper.Select(
                "PENDING REQUESTS",
                options.ToArray());

            if (choice == "Back")
                return;

            var request = requests.FirstOrDefault(x =>
                $"User: {x.UserId} | Book: {x.BookId} | {x.Id}" == choice);

            if (request == null)
                return;

            string action = MenuHelper.Select(
                "SELECT ACTION",
                "Approve",
                "Reject",
                "Cancel");

            bool success;

            switch (action)
            {
                case "Approve":
                    success = _borrowService.ApproveRequest(request.Id);
                    break;

                case "Reject":
                    success = _borrowService.RejectRequest(request.Id);
                    break;

                default:
                    return;
            }

            Console.WriteLine(
                success ? "Request processed!" : "Operation failed!");

            MenuHelper.Pause();
        }
    }
}