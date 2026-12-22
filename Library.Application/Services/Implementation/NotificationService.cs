using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static Library.Domain.Models.BorrowRecord;

namespace Library.Application.Services.Implementation
{
    public class NotificationService : INotificationService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public NotificationService(
            IBorrowRepository borrowRepository,
            IUserRepository userRepository,
            IEmailService emailService)
        {
            _borrowRepository = borrowRepository;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public int SendDueDateNotifications()
        {
            var records = _borrowRepository.GetAll()
                .Where(x =>
                    x.Status == BorrowStatus.Approved &&
                    x.ReturnDate.HasValue)
                .ToList();

            int sentCount = 0;

            foreach (var record in records)
            {
                var user = _userRepository.GetUserById(record.UserId);

                if (user == null)
                    continue;

                int daysLeft =
                    (record.ReturnDate!.Value.Date - DateTime.Today).Days;

                string subject;
                string body;

                if (daysLeft == 1)
                {
                    subject = "Library - Return Reminder";

                    body =
                        $"Hello {user.UserName},\n\n" +
                        "Your borrowed book is due tomorrow.\n" +
                        $"Return date: {record.ReturnDate:yyyy-MM-dd}\n\n" +
                        "Please return it on time.";
                }
                else if (daysLeft < 0)
                {
                    subject = "Library - Overdue Book";

                    body =
                        $"Hello {user.UserName},\n\n" +
                        $"Your borrowed book is {Math.Abs(daysLeft)} day(s) overdue.\n" +
                        "Please return it as soon as possible.";
                }
                else
                {
                    continue;
                }

                _emailService.SendEmail(user.Email, subject, body);

                sentCount++;
            }

            return sentCount;
        }
    }
}