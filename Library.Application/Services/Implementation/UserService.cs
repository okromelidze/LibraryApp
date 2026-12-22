using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public UserService(
    IUserRepository userRepository,
    IEmailService emailService,
    IConfiguration configuration)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _configuration = configuration;
        }

        public void RegisterUser(User user)
        {
            var existingUser = _userRepository.GetUserByEmail(user.Email);

            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            user.IsActive = true;
            user.IsVerified = false;
            

            _userRepository.AddUser(user);

            string emailBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
</head>
<body style='margin:0; padding:0; background-color:#eef0ea;
             font-family:Arial,sans-serif;'>

    <table width='100%' cellpadding='0' cellspacing='0'
           style='background-color:#eef0ea; padding:40px 10px;'>
        <tr>
            <td align='center'>

                <table width='500' cellpadding='0' cellspacing='0'
                       style='max-width:500px; width:100%;
                              background-color:#ffffff;
                              border-radius:12px; overflow:hidden;'>

                    <tr>
                        <td align='center'
                            style='background-color:#1f4d3a;
                                   padding:30px;'>

                            <h1 style='color:#ffffff; margin:0;
                                       font-family:Georgia,serif;
                                       font-size:28px;'>
                                📚 LIBRARY
                            </h1>

                            <p style='color:#dbe7df; margin:8px 0 0;
                                      font-size:14px;'>
                                Your Reading Journey Starts Here
                            </p>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:35px 30px; text-align:center;'>

                            <h2 style='color:#1d2a23; margin-top:0;
                                       font-family:Georgia,serif;'>
                                Welcome to the Library!
                            </h2>

                            <p style='color:#55625a;
                                      font-size:15px;
                                      line-height:1.6;'>
                                Thank you for joining us!
                                To complete your registration,
                                please use the verification code below.
                            </p>

                            <div style='background-color:#f7f3e8;
                                        border:2px dashed #1f4d3a;
                                        border-radius:10px;
                                        padding:20px;
                                        margin:30px 0;'>

                                <p style='color:#55625a;
                                          margin:0 0 10px;
                                          font-size:13px;'>
                                    YOUR VERIFICATION CODE
                                </p>

                                <h1 style='color:#1f4d3a;
                                           letter-spacing:10px;
                                           font-size:32px;
                                           margin:0;'>
                                    {user.VerificationCode}
                                </h1>

                            </div>

                            <p style='color:#55625a;
                                      font-size:13px;
                                      line-height:1.6;'>
                                Please enter this code in the application
                                to verify your email address.
                                If you did not create an account,
                                you can safely ignore this email.
                            </p>

                        </td>
                    </tr>

                    <tr>
                        <td align='center'
                            style='background-color:#f7f3e8;
                                   padding:20px;'>

                            <p style='color:#6b7269;
                                      font-size:12px; margin:0;'>
                                © 2026 Library Application.
                                All rights reserved.
                            </p>

                            <p style='color:#6b7269;
                                      font-size:11px; margin:8px 0 0;'>
                                Happy reading!
                            </p>

                        </td>
                    </tr>

                </table>

            </td>
        </tr>
    </table>

</body>
</html>";

            _emailService.SendEmail(user.Email, "Welcome to the Library Application", emailBody);


        }


        public User? LogInUser(string email, string password,string? secretWord = null)
        {
            var user = _userRepository.GetUserByEmail(email);

            if (user == null)
            {
                Console.WriteLine("User not found!");
                return null;
            }

            if (!user.IsActive)
            {
                Console.WriteLine("User is not active!");
                return null;
            }

            if (!user.IsVerified)
            {
                Console.WriteLine("User is not verified!");
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                Console.WriteLine("Wrong password!");
                return null;
            }

            if (user.Role == UserRole.Admin)
            {
                string? correctSecret = _configuration["secretWord"];

                if (string.IsNullOrWhiteSpace(correctSecret) ||
                    secretWord != correctSecret)
                {
                    Console.WriteLine("Incorrect Admin SecretWord!");
                    return null;
                }
            }

            return user;
        }

        public void UpdateUser(User user)
        {
            _userRepository.UpdateUser(user);
        }

        public User GetUserByEmail(string email)
        {
            return _userRepository.GetUserByEmail(email);
        }
    }
}
