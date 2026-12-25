using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class UserRespository : IUserRepository
    {

        private readonly string _path = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\User.txt";


        public void AddUser(User user)
        {
            int maxId = 1;
            var users = GetAllUsers();
            if(users.Any())
            {
                maxId = users.Max(x => x.Id);
            }

            user.Id = maxId + 1;
            File.AppendAllLines(_path, [user.ToString()]);
        }


        public List<User> GetAllUsers()
        {
            List<User> users = new();

            if (!File.Exists(_path))
            {
                return users;
            }

            var lines = File.ReadAllLines(_path);

            foreach (var item in lines)
            {
                if (string.IsNullOrWhiteSpace(item))
                    continue;

                var parts = item.Split('|');

                if (parts.Length < 8)
                {
                    Console.WriteLine("Invalid user record found!");
                    continue;
                }

                if (!int.TryParse(parts[0], out int id))
                {
                    Console.WriteLine("Invalid user ID found!");
                    continue;
                }

                if (!bool.TryParse(parts[4], out bool isActive))
                    continue;

                if (!bool.TryParse(parts[6], out bool isVerified))
                    continue;

                if (!Enum.TryParse<UserRole>(parts[7], out var role))
                    continue;

                User user = new User
                {
                    Id = id,
                    UserName = parts[1],
                    Email = parts[2],
                    Password = parts[3],
                    IsActive = isActive,
                    VerificationCode = parts[5],
                    IsVerified = isVerified,
                    Role = role
                };

                users.Add(user);
            }

            return users;
        }

        public User GetUserById(int id)
        {
            var users = GetAllUsers();
            return users.FirstOrDefault(u => u.Id == id);
        }
        public User GetUserByEmail(string email)
        {
            var users = GetAllUsers();
            return users.FirstOrDefault(u => u.Email == email);
        }



        
        public void UpdateUser(User user)
        {
            var users = GetAllUsers();

            

            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            existingUser.UserName = user.UserName;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            existingUser.IsActive = user.IsActive;
            existingUser.VerificationCode = user.VerificationCode;
            existingUser.IsVerified = user.IsVerified;
            existingUser.Role = user.Role;


            File.WriteAllLines(_path, users.Select(u => u.ToString()));
        }

        public void DeleteUser(int id)
        {
            var users = GetAllUsers();
            var userToDelete = GetUserById(id);
            users.Remove(userToDelete);
            File.WriteAllLines(_path, users.Select(u => u.ToString()));
        }
    }
}

