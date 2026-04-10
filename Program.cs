using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityAwareness2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Cybersecurity Awareness Bot";

            VoiceGreeting.PlayGreeting();
            AsciiArt.Show();

            string userName = Chatbot.GetUserName();
            Chatbot.ShowWelcomeMessage(userName);

            Chatbot.StartChat(userName);
        }
    }
}
