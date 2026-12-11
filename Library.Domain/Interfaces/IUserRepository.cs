using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    public interface IUserRepository
    {
        void AddUser(User user);

        User GetUserById(int id);
        User GetUserByEmail(string email);
        void UpdateUser(User user);
        void DeleteUser(int id);
    }
}
