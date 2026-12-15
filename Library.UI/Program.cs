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
            IUserRepository userRepository = new UserRespository();
            IEmailService emailSevrice = new EmailService();

            IUserService userService = new UserService(userRepository, emailSevrice);
            LogRepository logRepository = new LogRepository();

            MainMenu menu = new MainMenu(userService, logRepository);

            menu.Show();

        }
    }
}

