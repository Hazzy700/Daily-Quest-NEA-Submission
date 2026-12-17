using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class ScreenPosition
    {
        public int XOffset, YOffset;
        public double XScale, YScale;

        public ScreenPosition(int xOffset, double xScale, int yOffset, double yScale)
        {
            XOffset = xOffset;
            YOffset = yOffset;
            XScale = xScale;
            YScale = yScale;
        }

        public (int, int) Derive(Screen Display)
        {
            int ScreenSizeX = Display.ToDisplay.GetLength(1);
            int ScreenSizeY = Display.ToDisplay.GetLength(0);

            int X = XOffset + (int)(ScreenSizeX * XScale);
            int Y = YOffset + (int)(ScreenSizeY * YScale);

            return (X, Y);
        }
    }
}
