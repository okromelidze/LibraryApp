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

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void RegisterUser(User user)
        {
            // todo validationns
            _userRepository.AddUser(user);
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
