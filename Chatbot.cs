using System;
using System.Threading;

namespace CyberSecurityAwareness2
{
    internal class Chatbot
    {
        public static void ShowWelcomeMessage(string name)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            TypeText($"\nHello {name}!");
            TypeText("Welcome to the Cybersecurity Awareness Bot.");
            TypeText("Ask me about my purpose, passwords, phishing, and safe browsing.");
            TypeText("Type 'exit' anytime to quit.\n");
            Console.ResetColor();
        }

        public static string GetUserName()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(name))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Name cannot be empty. Try again: ");
                Console.ResetColor();
                name = Console.ReadLine();
            }
            return name;
        }
        public static void StartChat(string userName)
        {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{userName}: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Please enter something.");
                Console.ResetColor();
                continue;
            }

            if (input.ToLower() == "exit")
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeText("Goodbye! Stay safe online!");
                Console.ResetColor();
                break;
            }

            string response = GetResponse(input);

            Console.ForegroundColor = ConsoleColor.Magenta;
            TypeText("Bot: " + response);
            Console.ResetColor();
        }
    }
    private static string GetResponse(string input)
    {
        input = input.ToLower();

        if (input.Contains("how are you"))
            return "I'm functioning perfectly and ready to help you stay safe online!";

        if (input.Contains("purpose") || input.Contains("what can you do"))
            return "I educate users about cybersecurity topics like passwords, phishing, and safe browsing.";

        if (input.Contains("password"))
            return "Use strong passwords with a mix of letters, numbers, and symbols. Never reuse passwords.";

        if (input.Contains("phishing"))
            return "Phishing is a scam where attackers trick you into giving personal info. Always verify suspicious emails.";

        if (input.Contains("safe browsing"))
            return "Avoid clicking unknown links, use secure websites (https), and keep your browser updated.";

        return "I didn’t quite understand that. Could you rephrase?";
    }
    private static void TypeText(string text)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(20);
        }
        Console.WriteLine();
    }

}
}