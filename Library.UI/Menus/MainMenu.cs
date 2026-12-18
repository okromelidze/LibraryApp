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

        private readonly UserMenu _userMenu;
        private readonly AdminMenu _adminMenu;

        public MainMenu(
            IUserService userService,
            LogRepository logRepository,
            UserMenu userMenu,
            AdminMenu adminMenu, IConfiguration configuration)
        {
            _userService = userService;
            _logRepository = logRepository;
            _configuration = configuration;

            _userMenu = userMenu;
            _adminMenu = adminMenu;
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
            if (user.Role == UserRole.Admin)
            {
                Console.WriteLine("Enter secret word");
                string secretWord = Console.ReadLine();
                if (_configuration.GetSection("secretWord").Value.Equals(secretWord))
                {
                    Console.WriteLine("Secret word is correct. You can register as Admin.");
                }
                else
                {
                    Console.WriteLine("Incorrect secret word. You cannot register as Admin.");
                    return;
                }
            }

            user.VerificationCode = random.Next(1000, 9999).ToString();

            _userService.RegisterUser(user);
            _logRepository.Log($"User {user.Email} registered with verification code {user.VerificationCode}.");
        }


        private void LoginUser()
        {
            Console.WriteLine("Enter user email:");
            string email = Console.ReadLine()!;

            Console.WriteLine("Enter user password:");
            string password = Console.ReadLine()!;

            var user = _userService.LogInUser(email, password);

            if (user == null)
            {
                Console.WriteLine("Login failed!");
                _logRepository.Log($"Failed login attempt for {email}");
                Console.ReadKey();
                return;
            }
            else if (!user.IsVerified)
            {
                Console.WriteLine("User is not verified. Please verify your account before logging in.");
                _logRepository.Log($"Failed login attempt for {email} - User not verified.");
                Console.ReadKey();
                return;
            }
            else
            {
                Console.WriteLine("Login successful!");
                _logRepository.Log($"User {email} logged in.");
                Console.ReadKey();
            }


            //_userService.LogInUser(email, password);
            //_logRepository.Log($"User {email} logged in.");

            //User user = _userService.GetUserByEmail(email);


            if (user.Role == UserRole.Admin)
            {
                _adminMenu.Show();
            }
            else if (user.Role == UserRole.User)
            {
                _userMenu.Show();
            }
            else
            {
                Console.WriteLine("Unknown user role.");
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



        

    }
}
