using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using Library.Infrastructure.Repositories;
using Library.UI.Menus;
using Microsoft.Extensions.Configuration;

namespace Library.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
.AddJsonFile("appsettings.json")
.Build();

            IUserRepository userRepository = new UserRespository();
            IEmailService emailSevrice = new EmailService(configuration);

    
            IBookRepository bookRepository = new BookRepository();

            IBookService bookService = new BookService(bookRepository);

            UserMenu userMenu = new UserMenu(bookService);

            AdminMenu adminMenu = new AdminMenu();

            IUserService userService = new UserService(userRepository, emailSevrice);
            LogRepository logRepository = new LogRepository();
  

            MainMenu mainMenu = new MainMenu(userService, logRepository,userMenu,adminMenu, configuration);

            mainMenu.Show();

            mainMenu.Show();


        }
    }
}

