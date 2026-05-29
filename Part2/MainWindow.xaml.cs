using System;
using System.Windows;
using System.Windows.Controls;

using System.Threading.Tasks;

namespace Part2
{
    public partial class MainWindow : Window
    {
        Random rand = new Random();
        string lastTopic = "";
       

        public MainWindow()
        {
            InitializeComponent();

            // Welcome message
            AddMessage("Bot", "Welcome to the Cybersecurity Awareness Chatbot!");
            Speak("Welcome to the Cybersecurity Awareness Chatbot!");
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            string userInput = UserInput.Text.ToLower();

            if (string.IsNullOrWhiteSpace(userInput))
                return;

            AddMessage("You", userInput);

            string response = GetResponse(userInput);

            AddMessage("Bot", response);

            Speak(response);

            UserInput.Clear();
        }

        
        private string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "I didn't understand that.";
            }

            
            else if (input.Contains("worried") || input.Contains("scared"))
            {
                return "It's okay to feel that way. Staying informed will help you stay safe.";
            }

           
            else if (input.Contains("phishing"))
            {
                lastTopic = "phishing";

                string[] tips =
                {
                    "Be careful of emails asking for personal information.",
                    "Do not click suspicious links.",
                    "Always verify the sender before responding.",
                    "Phishing can also happen through fake websites and SMS."
                };

                return tips[rand.Next(tips.Length)];
            }

            
            else if (input.Contains("password"))
            {
                lastTopic = "password";
                return "Use a long password or passphrase. Avoid personal information and reuse.";
            }

            
            else if (input.Contains("more") && lastTopic == "password")
            {
                return "Use at least 15 characters. A passphrase like 'BlueTiger@2026Secure' is strong.";
            }

            else if (input.Contains("more") && lastTopic == "phishing")
            {
                return "Phishing attacks often create urgency. Never rush into clicking links.";
            }

            
            else if (input.Contains("scam"))
            {
                lastTopic = "scam";
                return "Scams trick users into giving money or personal information. Always verify sources.";
            }

            
            else if (input.Contains("privacy"))
            {
                lastTopic = "privacy";
                return "Keep personal data private. Avoid oversharing on social media.";
            }

            
            else if (input.Contains("safe"))
            {
                lastTopic = "safety";
                return "Avoid suspicious links, use strong passwords, and keep your apps updated.";
            }

            
            else if (input.Contains("how are you"))
            {
                return "I'm doing great! Ready to help you stay safe online.";
            }

            
            else
            {
                return "Ask me about phishing, passwords, scams, or online safety.";
            }
        }

        
        private async void AddMessage(string sender, string message)
        {
            DisplayChat.AppendText(sender + ": ");

            foreach (char c in message)
            {
                DisplayChat.AppendText(c.ToString());
                await Task.Delay(15); // typing effect
            }

            DisplayChat.AppendText("\n\n");
            DisplayChat.ScrollToEnd();
        }

        
        private void Speak(string text)
        {
            try
            {
                
            }
            catch
            {
                // ignore errors
            }
        }
    }
}