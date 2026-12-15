using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Library.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class MainMenu
{
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        private readonly LogRepository _logRepository;
        private readonly BookService _bookService;

        public MainMenu(
            IUserService userService,
            LogRepository logRepository,
            BookService bookService)
        {
            _userService = userService;
            _logRepository = logRepository;
            _bookService = bookService;
        }

        public MainMenu(IUserService userService, LogRepository logRepository, IConfiguration configuration)
        {
            _userService = userService;
            _logRepository = logRepository;
            _configuration = configuration;
        }

        public void Show()
        {


            string choice = "";
            while (choice != "0")
            {
                Console.WriteLine("Welcome to the Library Application!");
                Console.WriteLine("Please select an option:");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Verify");
                Console.WriteLine("0. Exit");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterUser();
                        //_logRepository.Log("User registration attempted.");
                        Console.WriteLine("Registration selected.");
                        break;
                    case "2":
                        LoginUser();
                        //_logRepository.Log("User login attempted.");
                        Console.WriteLine("Login selected.");
                        break;
                    case "3":
                        VerifyUser();
                        //_logRepository.Log("User verification attempted.");
                        Console.WriteLine("Verification selected.");
                        break;
                    case "0":
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }




        private void RegisterUser()
        {
            Random random = new Random();
            User user = new User();
            Console.WriteLine("Enter user name");
            user.UserName = Console.ReadLine();
            var password = new TextPrompt<string>("Enter your [green]password[/]:").Secret();
            var result = AnsiConsole.Prompt(password);
            user.Password = BCrypt.Net.BCrypt.HashPassword(result);
            Console.WriteLine("Enter user email");
            user.Email = Console.ReadLine();


            var role = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Select Your role")
            .AddChoices("Admin", "User"));
            user.Role = Enum.Parse<UserRole>(role);
            if(user.Role == UserRole.Admin)
            {
                Console.WriteLine("Enter secret word for admin registration");
                string secretWord = Console.ReadLine();
                if (_configuration.GetSection("SecretWord").Value.Equals(secretWord)){
                    Console.WriteLine();
                }
                else
                {

                }

            }


            _userService.RegisterUser(user);
            _logRepository.Log($"User {user.Email} registered with verification code {user.VerificationCode}.");
        }


        private void LoginUser()
        {
            Console.WriteLine("Enter user email");
            string email = Console.ReadLine();

            Console.WriteLine("Enter user password");
            string password = Console.ReadLine();

            bool success = _userService.LogInUser(email, password);

            if (success)
            {
                Console.WriteLine("Login successful!");

                bool v = _userService.LogInUser(email, password);

                if (v)
                {
                    _logRepository.Log($"User {email} logged in.");

                    Console.ReadKey();

                    LibraryMenu();
                }
                else
                {
                    _logRepository.Log($"Failed login attempt for {email}");

                    Console.ReadKey();
                }

                Console.ReadKey();

                LibraryMenu();
            }
            else
            {
                Console.WriteLine("Invalid email or password");

                _logRepository.Log($"Failed login attempt for {email}");

                Console.ReadKey();
            }
        }


        private void VerifyUser()
        {
            Console.WriteLine("Enter email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter verification code");
            string code = Console.ReadLine();

            var user = _userService.GetUserByEmail(email);

            if (user.VerificationCode == code)
            {
                user.IsVerified = true;
                _userService.UpdateUser(user);
                Console.WriteLine("User verified successfully");
                _logRepository.Log($"User {email} verified successfully.");
            }
            else
            {
                Console.WriteLine("Invalid verification code");
                _logRepository.Log($"User {email} Invalid verification code {code}");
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



        private void LibraryMenu()
        {
            string choice = "";

            while (choice != "0")
            {
                Console.Clear();

                Console.WriteLine("===== LIBRARY MENU =====");
                Console.WriteLine("1. View Catalog");
                Console.WriteLine("2. Search Books");
                Console.WriteLine("0. Logout");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowCatalog();
                        break;

                    case "2":
                        SearchMenu();
                        break;

                    case "0":
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        Console.ReadKey();
                        break;
                }
            }
        }


        private void SearchMenu()
        {
            string choice = "";

            while (choice != "0")
            {
                Console.Clear();

                Console.WriteLine("===== SEARCH MENU =====");
                Console.WriteLine("1. Search By Title");
                Console.WriteLine("2. Search By Author");
                Console.WriteLine("0. Back");

                choice = Console.ReadLine();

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
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }

    }
}
