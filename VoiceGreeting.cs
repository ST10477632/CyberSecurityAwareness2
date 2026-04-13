using System;
using System.IO;
using System.Media;
using static System.Console;

namespace CyberSecurityAwareness2
{
    internal class VoiceGreeting
    {
        public static void PlayGreeting()
        {
            string path_directory = AppDomain.CurrentDomain.BaseDirectory;
            WriteLine($"{path_directory}");
            string recordPath = path_directory.Replace("\\bin\\Debug", "");
            string voiceFile = Path.Combine(recordPath, "george.wav");

            PlayVoice(voiceFile);
        }
        public static void PlayVoice(string voice)
        {
            try
            {
                if (!File.Exists(voice))
                {
                    WriteLine("george.wav file not found.");
                    return;
                }

                using (SoundPlayer speechObj = new SoundPlayer(voice))
                {
                    speechObj.Load();
                    speechObj.PlaySync();
                }
            }
            catch (Exception e)
            {
                WriteLine("Audio error: " + e.Message);
            }
        }
    }
}