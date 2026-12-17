using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class WritingUtility
    {
        public void Header(AppState State, string text, ScreenPosition PosX, AnchorPoint APText, AnchorPoint APVertical, int Addition = 2) 
        {
            string Bars = new string('=', text.Length + Addition * 2);

            // Top = 0, Middle = -1, Bottom = -2;
            int StartY = APVertical == AnchorPoint.Top ? 1 :
                         APVertical == AnchorPoint.Middle ? -1 : -3;

            double ScaleY = APVertical == AnchorPoint.Top ? 0 :
                            APVertical == AnchorPoint.Middle ? 0.5 : 1;

            ScreenPosition Top = new ScreenPosition(PosX.XOffset, PosX.XScale, StartY, ScaleY);
            ScreenPosition Middle = new ScreenPosition(PosX.XOffset, PosX.XScale, StartY + 1, ScaleY);
            ScreenPosition Bottom = new ScreenPosition(PosX.XOffset, PosX.XScale, StartY + 2, ScaleY);

            State.Display.WriteString(Bars, Top, APText);
            State.Display.WriteString(text, Middle, APText);
            State.Display.WriteString(Bars, Bottom, APText);
        }


    }
}
