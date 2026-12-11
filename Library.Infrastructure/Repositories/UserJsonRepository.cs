using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class UserJsonRepository : IUserRepository
    {

        private readonly string _path = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\User.json";
        public void AddUser(User user)
        {
            // json serialization
        }

        public void DeleteUser(int id)
        {
            throw new NotImplementedException();
        }

        public User GetUserByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public User GetUserById(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}

