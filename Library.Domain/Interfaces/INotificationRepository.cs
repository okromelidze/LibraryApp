using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    public interface INotificationRepository
    {
        List<Notification> GetAll();
        void Add(Notification notification);
    }
}
