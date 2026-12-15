using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public void RegisterUser(User user)
        {
            var existingUser = _userRepository.GetUserByEmail(user.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            _userRepository.AddUser(user);

            string emailBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
</head>
<body style='margin:0; padding:0; background-color:#101018; 
             font-family:Arial,sans-serif;'>

    <table width='100%' cellpadding='0' cellspacing='0'
           style='background-color:#101018; padding:40px 10px;'>
        <tr>
            <td align='center'>

                <table width='500' cellpadding='0' cellspacing='0'
                       style='max-width:500px; width:100%;
                              background-color:#1c1c29;
                              border-radius:12px; overflow:hidden;'>

                    <tr>
                        <td align='center'
                            style='background-color:#e50914;
                                   padding:30px;'>

                            <h1 style='color:white; margin:0;
                                       font-size:28px;'>
                                🎬 CINEMA
                            </h1>

                            <p style='color:white; margin:8px 0 0;
                                      font-size:14px;'>
                                Your Movie Experience Starts Here
                            </p>
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:35px 30px; text-align:center;'>

                            <h2 style='color:#ffffff; margin-top:0;'>
                                Welcome to Cinema!
                            </h2>

                            <p style='color:#b8b8c7;
                                      font-size:15px;
                                      line-height:1.6;'>
                                Thank you for joining us!
                                To complete your registration,
                                please use the verification code below.
                            </p>

                            <div style='background-color:#292938;
                                        border:2px dashed #e50914;
                                        border-radius:10px;
                                        padding:20px;
                                        margin:30px 0;'>

                                <p style='color:#b8b8c7;
                                          margin:0 0 10px;
                                          font-size:13px;'>
                                    YOUR VERIFICATION CODE
                                </p>

                                <h1 style='color:#e50914;
                                           letter-spacing:10px;
                                           font-size:32px;
                                           margin:0;'>
                                    {user.VerificationCode}
                                </h1>

                            </div>

                            <p style='color:#b8b8c7;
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
                            style='background-color:#15151f;
                                   padding:20px;'>

                            <p style='color:#777788;
                                      font-size:12px; margin:0;'>
                                © 2026 Cinema Application.
                                All rights reserved.
                            </p>

                            <p style='color:#777788;
                                      font-size:11px; margin:8px 0 0;'>
                                Enjoy your movie experience!
                            </p>

                        </td>
                    </tr>

                </table>

            </td>
        </tr>
    </table>

</body>
</html>";

            _emailService.SendEmail(user.Email, "Welcome to the Cinema Application", emailBody);


        }


        public bool LogInUser(string email, string password)
        {
            var user = _userRepository.GetUserByEmail(email);

            if (user == null)
            {
                Console.WriteLine("User not found");
                return false;
            }

            if (!user.IsVerified)
            {
                Console.WriteLine("First you need to verify");
                return false;
            }

            if (BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                Console.WriteLine("Logged In Successfully");
                return true;
            }

            Console.WriteLine("Wrong password");
            return false;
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
