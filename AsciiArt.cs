using System;

namespace CyberSecurityAwareness2
{
    internal class AsciiArt
    {
        // Displays the ASCII art banner for the Cybersecurity Awareness Bot.
        public static void Show()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
==================================================
   ____       _                 _   _             
  / ___|  ___| |__   ___   ___ | |_(_) ___  _ __  
  \___ \ / __| '_ \ / _ \ / _ \| __| |/ _ \| '_ \ 
   ___) | (__| | | | (_) | (_) | |_| | (_) | | | |
  |____/ \___|_| |_|\___/ \___/ \__|_|\___/|_| |_|

    ****** CYBERSECURITY AWARENESS BOT ******
==================================================
");
            Console.ResetColor();
        }
    }
}