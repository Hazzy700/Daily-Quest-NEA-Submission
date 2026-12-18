using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Daily_Quest
{
    internal class WritingUtility
    {
        public void Header(AppState State, string text, ScreenPosition Pos, AnchorPoint APText, AnchorPoint APVertical, int Addition = 2) 
        {
            string Bars = new string('=', text.Length + Addition * 2);

            // Top = 0, Middle = -1, Bottom = -2;
            int StartY = APVertical == AnchorPoint.Top ? 1 :
                         APVertical == AnchorPoint.Middle ? -1 : -3;

            double ScaleY = APVertical == AnchorPoint.Top ? 0 :
                            APVertical == AnchorPoint.Middle ? 0.5 :
                            APVertical == AnchorPoint.Bottom ? 1 : Pos.YScale;

            ScreenPosition Top = new ScreenPosition(Pos.XOffset, Pos.XScale, StartY, ScaleY);
            ScreenPosition Middle = new ScreenPosition(Pos.XOffset, Pos.XScale, StartY + 1, ScaleY);
            ScreenPosition Bottom = new ScreenPosition(Pos.XOffset, Pos.XScale, StartY + 2, ScaleY);

            State.Display.WriteString(Bars, Top, APText);
            State.Display.WriteString(text, Middle, APText);
            State.Display.WriteString(Bars, Bottom, APText);
        }


    }

    internal class TextBox
    {
        public string Content = "";
        public string BaseContent = "";
        public int SelectedIndex;
        public ScreenPosition Position;
        public AnchorPoint APText;
        public TextBox(int index, ScreenPosition Pos, AnchorPoint apText)
        {
            SelectedIndex = index;
            Position = Pos;
            APText = apText;
        }

        public void Render(AppState State, UiSource Source)
        {
            string ThisContent = "| " + (Content.Length > 0 ? Content : BaseContent) + " |";    
            if (Source.Selected == SelectedIndex)
            {
                ThisContent = "| >> " + (Content.Length > 0 ? Content : BaseContent) + " << |";
            }

            string Bars = new string('-', ThisContent.Length);

            State.Display.WriteString(Bars, new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset - 1, Position.YScale), APText);
            State.Display.WriteString(ThisContent, new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset, Position.YScale), APText);
            State.Display.WriteString(Bars, new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset + 1, Position.YScale), APText);
        }

        public void Write(string text)
        {
            Content += text;
        }
        public void Write(char text)
        {
            Content += text;
        }

        public void Clear()
        {
            Content = "";
        }
        public void Backspace()
        {
            if (Content.Length > 0)
            {
                Content = Content.Substring(0, Content.Length - 1);
            }
        }
    }

    enum ScrollType
    {
        Choices = 0,
        Amount = 1,
        Habit = 2,
    }

    internal class ScrollSelection
    {
        public int SelectionPosition;
        public string[] Selections;
        public int Max;
        public Habit AssociatedHabit;
        public int SelectedIndex;
        public ScreenPosition Position;
        public AnchorPoint APText;
        public ScrollType Type;
        public ScrollSelection(int index, ScreenPosition Pos, AnchorPoint apText, string[] selections, ScrollType type = ScrollType.Choices)
        {
            SelectedIndex = index;
            Position = Pos;
            APText = apText;
            Type = type;

            SelectionPosition = 0;
            Selections = selections;
        }
        public ScrollSelection(int index, ScreenPosition Pos, AnchorPoint apText, int max, ScrollType type = ScrollType.Amount)
        {
            SelectedIndex = index;
            Position = Pos;
            APText = apText;
            Type = type;

            SelectionPosition = 0;
            Max = max;
        }

        public ScrollSelection(int index, ScreenPosition Pos, AnchorPoint apText, Habit associatedHabit, ScrollType type = ScrollType.Habit)
        {
            SelectedIndex = index;
            Position = Pos;
            APText = apText;
            Type = type;

            SelectionPosition = 0;
            AssociatedHabit = associatedHabit;
        }

        public void Render(AppState State, UiSource Source)
        {
            if (Type == ScrollType.Choices)
            {
                string Middle = GetSelection();

                Select(-1); string Left = GetSelection();
                Select(2); string Right = GetSelection();

                Select(-1);

                string Prefix = Left + (Source.Selected == SelectedIndex ? " <<  " : "   ");
                string Suffix = (Source.Selected == SelectedIndex ? "  >> " : "   ") + Right;
                string Content = Prefix + Middle + Suffix;

                (int CenterX, _) = Position.Derive(State.Display);
                int ContentStartX = CenterX - Prefix.Length - Middle.Length / 2;

                State.Display.WriteString(
                    Content,
                    new ScreenPosition(ContentStartX, 0, Position.YOffset, Position.YScale),
                    AnchorPoint.Left
                    );

                string Underline = new string('-', Middle.Length + 2);
                int UnderlineStartX = CenterX - Underline.Length / 2;

                State.Display.WriteString(
                    Underline,
                    new ScreenPosition(UnderlineStartX, 0, Position.YOffset + 1, Position.YScale),
                    AnchorPoint.Left
                    );
            }
            else if (Type == ScrollType.Habit)
            {
                int Progress = this.AssociatedHabit.GetProgress();
                double DecimalProgress = (double)Progress / AssociatedHabit.MaxCompletion;
                int PercentProgress = (int)(DecimalProgress * 100);

                string Top = AssociatedHabit.Name 
                    + " (" + Progress + "/" + AssociatedHabit.MaxCompletion + " - " + PercentProgress + "%)"
                    + "  -  "
                    + (AssociatedHabit.GetFormattedTimeLeft().Item1 == TimeType.Days ? AssociatedHabit.GetFormattedTimeLeft().Item2 + " Days" : AssociatedHabit.GetFormattedTimeLeft().Item2 + " Hrs")
                    + "  -  " 
                    + (AssociatedHabit.Difficulty == HabitDifficultyIndex.Easy ? "Easy" : AssociatedHabit.Difficulty == HabitDifficultyIndex.Medium ? "Medium" : "Hard")
                    + "  -  "
                    + (AssociatedHabit.Time == HabitTime.Daily ? "Daily" : AssociatedHabit.Time == HabitTime.Weekly ? "Weekly" : "Monthly");
                string Middle = (Source.Selected == SelectedIndex ? " << " : "") + "|" + new string('=', PercentProgress / 2) + new string('-', 50 - PercentProgress / 2) + "|" + (Source.Selected == SelectedIndex ? " >> " : "");
                string Bottom = AssociatedHabit.Description;

                State.Display.WriteString(
                    Top,
                    new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset, Position.YScale),
                    AnchorPoint.Middle
                    );

                State.Display.WriteString(
                    Middle,
                    new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset + 1, Position.YScale),
                    AnchorPoint.Middle
                    );

                State.Display.WriteString(
                    Bottom,
                    new ScreenPosition(Position.XOffset, Position.XScale, Position.YOffset + 2, Position.YScale),
                    AnchorPoint.Middle
                    );

            }
            
        }
        public void Select(int direction)
        {
            if (Type == ScrollType.Amount) 
            {
                SelectionPosition += direction;
                if (SelectionPosition < 0) { SelectionPosition = 0; }

                if (SelectionPosition >= Max) { SelectionPosition = Max; }

            }

            if (Type == ScrollType.Habit)
            {
                AssociatedHabit.AddProgress(direction);
            }

            if (Type == ScrollType.Choices)
            {

                SelectionPosition += (Selections.Length + direction);
                SelectionPosition %= Selections.Length;
            }
        }
        public string GetSelection()
        {
            if (Type == ScrollType.Amount || Type == ScrollType.Habit)
            {
                return SelectionPosition.ToString();
            }

            return Selections[SelectionPosition];
        }
    }
}
