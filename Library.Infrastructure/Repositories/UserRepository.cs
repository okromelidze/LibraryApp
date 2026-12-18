using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class UserRespository : IUserRepository
    {

        private readonly string _path = "C:\\Users\\okrom\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\User.txt";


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

            var lines = File.ReadAllLines(_path);
            foreach (var item in lines)
            {
                var parts = item.Split("|");
                User user = new();
                user.Id = int.Parse(parts[0]);
                user.UserName = parts[1];
                user.Email = parts[2];
                user.Password = parts[3];
                user.IsActive = bool.Parse(parts[4]);
                user.VerificationCode = parts[5];
                user.IsVerified = bool.Parse(parts[6]);
                user.Role = (UserRole)Enum.Parse(typeof(UserRole), parts[7]);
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

