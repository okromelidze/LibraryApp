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
            IBorrowRepository borrowRepository = new BorrowRepository();
            IBookRepository bookRepository = new BookRepository();

            IBorrowService borrowService = new BorrowService(borrowRepository,bookRepository);
            


            IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

            IUserRepository userRepository = new UserRespository();

            IEmailService emailService = new EmailService(configuration);

            INotificationService notificationService = new NotificationService(borrowRepository, userRepository, emailService);


            IUserService userService = new UserService(
                userRepository,
                emailService,
                configuration
            );

            LogRepository logRepository = new LogRepository();

            

            IBookService bookService = new BookService(bookRepository);

            UserMenu userMenu = new UserMenu(bookService, borrowService);

            AdminMenu adminMenu = new AdminMenu(bookService, borrowService,notificationService);

            MainMenu mainMenu = new MainMenu(
                userService,
                logRepository,
                userMenu,
                adminMenu,
                configuration
            );

            mainMenu.Show();

        }
    }
}

