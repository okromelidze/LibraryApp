using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.UI.Helpers
{
    public static class MenuHelper
    {
        public static string Select(
            string title,
            params string[] options)
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(title)
                    .PageSize(10)
                    .AddChoices(options)
            );
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}