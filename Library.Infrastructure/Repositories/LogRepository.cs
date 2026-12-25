using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class LogRepository
    {

        private readonly string logFilePath = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\logs.txt";

        static string GetLocalIpAdress()
        {
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "not femiliar network";
        }


        public void Log(string message)
        {

            string logMessage = $"{DateTime.Now} - {GetLocalIpAdress()} - {message}";
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
        }

    }
}
