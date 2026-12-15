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
        public ConsoleKey? LastKey;
        public void Update()
        {
            LastKey = null;

            if (Console.KeyAvailable)
            {
                LastKey = Console.ReadKey(true).Key;
            }
        }
    }
}
