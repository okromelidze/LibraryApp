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
            IEmailService emailService = new EmailService();

            IUserService userService = new UserService(userRepository,emailService);


            MainMenu menu = new MainMenu(userService);

            menu.Show();

        }
    }
}
