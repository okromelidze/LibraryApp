using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface INotificationService
    {
        int SendDueDateNotifications();

        List<Notification> GetUserNotifications(int userId);
    }
}