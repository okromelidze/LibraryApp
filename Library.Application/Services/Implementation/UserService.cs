using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public void RegisterUser(User user)
        {
            // todo validationns
            _userRepository.AddUser(user);

            _emailService.SendEmail(user.Email, "Welcome to Our Library", $"Your verification code is: {user.VerificationCode}");


        }


        public void LogInUser(string email, string password)
        {
            // todo login logic
            var user = _userRepository.GetUserByEmail(email);


            if (user.IsVerified)
            {
                if (BCrypt.Net.BCrypt.Verify(password, user.Password))
                {
                    Console.WriteLine("Loged In Successfully");
                }
            }
            else
            {
                Console.WriteLine("first you need to verify");
            }

        }


        public void UpdateUser(User user)
        {
            _userRepository.UpdateUser(user);
        }

        public User GetUserByEmail(string email)
        {
            return _userRepository.GetUserByEmail(email);
        }

        public List<User> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public void AddUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}
