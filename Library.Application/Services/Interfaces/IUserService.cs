using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface IUserService
    {
        void RegisterUser(User user);

        User? LogInUser(string email,string password, string? secretWord = null);
        User GetUserByEmail(string email);
        void UpdateUser(User user);
    }
}
