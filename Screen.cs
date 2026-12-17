using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    enum AnchorPoint
    {
        Left = 0,
        Middle = 1,
        Right = 2,

        Top = 3,
        Bottom = 4,
    }
    internal class Screen
    {
        public char[,] ToDisplay;
        char[,] LastDisplay;

        char Empty = ' ';

        public Screen() { Clear(); }
        void Clear()
        {
            ToDisplay = new char[Console.WindowHeight, Console.WindowWidth];
            for (int y = 0; y < ToDisplay.GetLength(0); y++)
            {
                for (int x = 0; x < ToDisplay.GetLength(1); x++)
                {
                    ToDisplay[y, x] = Empty;
                }
            }
        }
        bool IsDifferent()
        {
            bool Different = false;

            if (LastDisplay == null)
            {
                Different = true;
            }
            else if (ToDisplay.GetLength(0) != LastDisplay.GetLength(0) ||
                LastDisplay.GetLength(1) != ToDisplay.GetLength(1))
            {
                Different = true;
            }
            else
            {
                for (int x = 0; x < ToDisplay.GetLength(1); x++)
                {
                    for (int y = 0; y < ToDisplay.GetLength(0); y++)
                    {
                        if (ToDisplay[y, x] != LastDisplay[y, x])
                        {
                            Different = true;
                            break;
                        }
                    }

                    if (Different) break;
                }
            }

            return Different;
        }
        void Display()
        {
            string BuiltDisplay = "";
            for (int y = 0; y < ToDisplay.GetLength(0); y++)
            {
                for (int x = 0; x < ToDisplay.GetLength(1); x++)
                {
                    BuiltDisplay += ToDisplay[y, x];
                }
                BuiltDisplay += "\n";
            }
            Console.Clear();
            Console.Write(BuiltDisplay);
        }
        public void Update()
        {
            bool Diff = IsDifferent();
            if (Diff)
            {
                Display();
            }

            LastDisplay = (char[,])ToDisplay.Clone();
            Clear();
        }  
        void WriteChar(char C, int x, int y)
        {
            if (
                x >= ToDisplay.GetLength(1)
                || y >= ToDisplay.GetLength(0)
                || x < 0
                || y < 0)
            {
                return;
            }

            ToDisplay[y, x] = C;
        }  
        public void WriteString(string ToWrite, ScreenPosition Pos, AnchorPoint AP)
        {
            (int x, int y) = Pos.Derive(this);

            int StartPositionX = x;

            if (AP == AnchorPoint.Right)
            {
                StartPositionX -= ToWrite.Length;
            }
            else if (AP == AnchorPoint.Middle)
            {
                StartPositionX -= ToWrite.Length / 2;
            }

            for (int i = 0; i < ToWrite.Length; i++)
            {
                WriteChar(ToWrite[i], StartPositionX + i, y);
            }
        }
    }
}
