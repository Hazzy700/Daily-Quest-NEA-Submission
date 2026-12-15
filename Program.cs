using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Daily_Quest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Thread.Sleep(1000 / 60);
                Screen Display = new Screen();
                Display.WriteString("Hello World", new ScreenPosition(0, 0.5, 0, 0.5), AnchorPoint.Middle);
                Display.Update();
            }
        }
    }
}
