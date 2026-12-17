using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class Input
    {
        public Input() { }
        public bool Sinked = false;
        public ConsoleKey? LastKey;
        public char? LastChar;
        public void Update()
        {
            LastKey = null;
            LastChar = null;
            Sinked = false;

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo KeyInfo = Console.ReadKey(true);
                LastKey = KeyInfo.Key;
                LastChar = KeyInfo.KeyChar;
            }
        }
        public void Sink()
        {
            Sinked = true;
        }
        public bool IsPressed(ConsoleKey Key, bool IgnoreSink = false)
        {
            if (IgnoreSink)
            {
                return LastKey == Key;
            }
            else
            {
                return !Sinked && LastKey == Key;
            }
        }
    }
}
