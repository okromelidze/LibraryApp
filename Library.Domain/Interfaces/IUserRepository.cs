using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        void AddUser(User user);
    }
}