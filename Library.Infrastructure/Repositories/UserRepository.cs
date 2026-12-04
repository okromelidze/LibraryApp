using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _path = @"C:\Users\VENTURY\source\repos\LibraryApp\Library.Infrastructure\Data\User.txt";


        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            var lines = File.ReadAllLines(_path);

            foreach (var item in lines)
            {
                var parts = item.Split('|');  

                User user = new User();

                user.Id = int.Parse(parts[0]);
                user.Name = parts[1];
                user.Email = parts[2];
                user.Password = parts[3];

                users.Add(user);
            }

            return users;

        }



        public void AddUser(User user)
        {

            string newLine = user.ToString();

            File.AppendAllLines(_path, [newLine]);
        }


    }
}
