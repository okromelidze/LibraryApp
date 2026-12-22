using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class User
    {
        private int _id;
        public int Id
        {
            get { return _id; }
            set
            {
                if (value >= 0)
                {
                    _id = value;
                }
            }
        }

        private string _userName = string.Empty;
        public string UserName
        {
            get { return _userName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _userName = value;
                }
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get { return _email; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Contains("@"))
                {
                    _email = value;
                }
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get { return _password; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _password = value;
                }
            }
        }

        public bool IsActive { get; set; }

        public string VerificationCode { get; set; } = string.Empty;

        public bool IsVerified { get; set; }

        public UserRole Role { get; set; } = UserRole.User;


        public override string ToString()
        {
            return $"{Id}|{UserName}|{Email}|{Password}|{IsActive}|{VerificationCode}|{IsVerified}|{Role}";
        }
    }


    public enum UserRole
    {
        Admin,
        User
    }
}
