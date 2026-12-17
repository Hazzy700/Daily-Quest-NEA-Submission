using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class HabitManagement : UiSource
    {
        public HabitManagement(AppState State) { Initialise(State); Name = "HabitManagement"; MaxSelect = 4; }
        public override void Initialise(AppState State)
        {
            base.Initialise(State);
        }
        public override void Update(AppState State)
        {
            base.Update(State);
            if (base.IsEnabled(State))
            {
                State.Utility.Header(
                    State, 
                    "HABIT MANAGEMENT", 
                    new ScreenPosition(0, 0.5, 0, 0), 
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

                State.Display.WriteString(Selected != 0 ? "Add Habit" : ">> ADD HABIT <<", new ScreenPosition(0, 0.5, -2, 0.5), AnchorPoint.Middle);
                State.Display.WriteString(Selected != 1 ? "Remove Habit" : ">> REMOVE HABIT <<", new ScreenPosition(0, 0.5, 0, 0.5), AnchorPoint.Middle);
                State.Display.WriteString(Selected != 2 ? "View Habits" : ">> VIEW HABITS <<", new ScreenPosition(0, 0.5, 2, 0.5), AnchorPoint.Middle);

                State.Utility.Header(
                    State,
                    Selected != 3 ? "Back" : ">> BACK <<",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Bottom
                    );
            }

        }
        public override void Select(AppState State)
        {
            base.Select(State);
            if (Selected == 0)
            {
                
            }
            if (Selected == 3)
            {
                State.CurrentlyEnabledUI = "MainMenu";
            }
        }
    }
}
