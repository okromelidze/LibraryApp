using Library.Application.Services.Implementation;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using Library.Infrastructure.Repositories;

namespace Library.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IUserRepository userRepository = new UserRepository();

            UserService userService = new UserService(userRepository);

            User user = new();
            user.Id = 1;
            user.Name = "John";
            user.Email = "ssdd@";
            userService.AddUser(user);

        }
    }
}