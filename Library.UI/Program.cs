using Library.Application.Services.Implementation;
using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Interfaces.Library.Domain.Interfaces;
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

            // CATEGORY
            IBookCategoryRepository categoryRepository =
                new BookCategoryRepository();

            ICategoryService categoryService =
                new CategoryService(categoryRepository);

            // FINES
            IFineRepository fineRepository =
                new FineRepository();

            IFineService fineService =
                new FineService(fineRepository);

            // NOTIFICATIONS
            INotificationRepository notificationRepository =
                new NotificationRepository();


            IBookRepository bookRepository = new BookRepository();
            IBorrowRepository borrowRepository = new BorrowRepository();
            

            IBorrowService borrowService = new BorrowService(borrowRepository,bookRepository);
            


            IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

            IUserRepository userRepository = new UserRespository();

            IEmailService emailService = new EmailService(configuration);

            INotificationService notificationService =
    new NotificationService(
        borrowRepository,
        userRepository,
        emailService,
        notificationRepository);


            IUserService userService = new UserService(
                userRepository,
                emailService,
                configuration
            );

            LogRepository logRepository = new LogRepository();

            

            IBookService bookService = new BookService(bookRepository);

            UserMenu userMenu = new UserMenu(bookService, borrowService, notificationService);

            AdminMenu adminMenu = new AdminMenu(bookService, borrowService,notificationService,categoryService);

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

