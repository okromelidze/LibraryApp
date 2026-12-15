using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Models;
using Library.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Menus
{
    public class MainMenu
    {
        private readonly IUserService _userService;
        private readonly LogRepository _logRepository;
        public MainMenu(IUserService userService, LogRepository logRepository)
        {
            _userService = userService;
            _logRepository = logRepository;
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
            Console.WriteLine("Enter user password");
            
            user.Password = BCrypt.Net.BCrypt.HashPassword(Console.ReadLine());
            Console.WriteLine("Enter user email");
            user.Email = Console.ReadLine();
            Console.WriteLine("Enter user active status (true/false)");
            user.IsActive = true;

            user.VerificationCode = random.Next(1000, 9999).ToString();
            user.IsVerified = false;
            Console.WriteLine("enter your role");
            user.Role = Enum.Parse<UserRole>(Console.ReadLine());


            _userService.RegisterUser(user);
            _logRepository.Log($"User {user.Email} registered with verification code {user.VerificationCode}.");
        }


        private void LoginUser()
        {
            Console.WriteLine("Enter user email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter user password");
            string password = Console.ReadLine();
            _userService.LogInUser(email, password);
            _logRepository.Log($"User {email} logged in.");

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
