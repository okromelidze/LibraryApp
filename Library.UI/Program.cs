using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using Library.Infrastructure.Repositories;
using Library.UI.Menus;

namespace Library.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IUserRepository userRepository = new UserRepository();

            IUserService userService = new UserService(userRepository);


            MainMenu menu = new MainMenu(userService);

            menu.Show();

        }
    }
}
