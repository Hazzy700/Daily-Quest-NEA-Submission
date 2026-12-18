using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class MainMenu : UiSource
    {
        public MainMenu(AppState State) { Initialise(State); Name = "MainMenu"; MaxSelect = 4; }
        public override void Initialise(AppState State)
        {
            base.Initialise(State);
        }
        public override void Update(AppState State)
        {
            base.Update(State);
            if (base.IsEnabled(State))
            {
                // Top
                State.Utility.Header(State, "MAIN MENU", new ScreenPosition(0, 0.5, 0, 0), AnchorPoint.Middle, AnchorPoint.Top);

                // Middle
                State.Display.WriteString("Points: " + State.Data.Points, new ScreenPosition(0, 0.5, -5, 0.5), AnchorPoint.Middle);

                State.Display.WriteString(Selected != 0 ? "Habits" : ">> HABITS <<", new ScreenPosition(0, 0.5, -2, 0.5), AnchorPoint.Middle);
                State.Display.WriteString(Selected != 1 ? "Statistics" : ">> STATISTICS <<", new ScreenPosition(0, 0.5, 0, 0.5), AnchorPoint.Middle);
                State.Display.WriteString(Selected != 2 ? "Achievements" : ">> ACHIEVEMENTS <<", new ScreenPosition(0, 0.5, 2, 0.5), AnchorPoint.Middle);

                // Bottom
                State.Utility.Header(State, Selected != 3 ? "Exit" : ">> EXIT <<", new ScreenPosition(0, 0.5, 0, 0), AnchorPoint.Middle, AnchorPoint.Bottom);
            }
        }
        public override void Select(AppState State)
        {
            base.Select(State);
            if (Selected == 0)
            {
                State.CurrentlyEnabledUI = "HabitManagement";
            }
            if (Selected == 3)
            {
                State.Exit = true;
            }
        }
    }
}
