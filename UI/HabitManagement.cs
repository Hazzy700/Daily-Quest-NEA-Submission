using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Habit management UI source, allows the user to add, remove and view habits
// Not the cleanest solution to habit management, but the one I could come up with fastest for the time being
// May change if given time, if not it works - so its stays
// If it aint broke dont fix it

namespace Daily_Quest
{
    internal class HabitManagement : UiSource
    {
        public string HabitState = "Habit Menu";

        TextBox NameBox;
        TextBox DescriptionBox;
        TextBox MaxCompletionBox;

        ScrollSelection TypeSelection;
        ScrollSelection DifficultySelection; 
        ScrollSelection TimeSelection;

        public HabitManagement(AppState State) { 
            Initialise(State); Name = "HabitManagement"; MaxSelect = 4;

            // // ADDITION
            
            // Text boxes
            NameBox = new TextBox(0, new ScreenPosition(0, 0.5, -4, 0.33), AnchorPoint.Middle);
            DescriptionBox = new TextBox(1, new ScreenPosition(0, 0.5, 0, 0.33), AnchorPoint.Middle);
            MaxCompletionBox = new TextBox(2, new ScreenPosition(0, 0.5, 4, 0.33), AnchorPoint.Middle);

            NameBox.BaseContent = "[Habit name]";
            DescriptionBox.BaseContent = "[Habit description]";
            MaxCompletionBox.BaseContent = "[Max completion]";

            TextBoxes.Add(NameBox);
            TextBoxes.Add(DescriptionBox);
            TextBoxes.Add(MaxCompletionBox);

            // Selection Boxes
            TypeSelection = new ScrollSelection(0, new ScreenPosition(0, 0.5, -5, 0.66), AnchorPoint.Middle, new string[] { "Amount", "Completion" });
            DifficultySelection = new ScrollSelection(1, new ScreenPosition(0, 0.5, -2, 0.66), AnchorPoint.Middle, new string[] { "Easy", "Medium", "Hard" });
            TimeSelection = new ScrollSelection(2, new ScreenPosition(0, 0.5, 1, 0.66), AnchorPoint.Middle, new string[] { "Daily", "Weekly", "Monthly" });

            ScrollSelections.Add(TypeSelection);
            ScrollSelections.Add(DifficultySelection);
            ScrollSelections.Add(TimeSelection);

            SelectedChanged(State);

        }
        public override void Initialise(AppState State)
        {
            base.Initialise(State);
        }       
        public void HabitMenu(AppState State)
        {
            this.MaxSelect = 4;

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
        public void HabitAddition(AppState State)
        {
            this.MaxSelect = 8;

            State.Utility.Header(
                    State,
                    "HABIT ADDITION",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

            // Name, Description, Type, MaxCompletion, Difficulty, Time, Confirmation
            NameBox.SelectedIndex = 0; NameBox.Render(State, this);
            DescriptionBox.SelectedIndex = 1; DescriptionBox.Render(State, this);
            MaxCompletionBox.SelectedIndex = 2; MaxCompletionBox.Render(State, this);

            TypeSelection.SelectedIndex = 3; TypeSelection.Render(State, this);
            DifficultySelection.SelectedIndex = 4; DifficultySelection.Render(State, this);
            TimeSelection.SelectedIndex = 5; TimeSelection.Render(State, this);

            State.Display.WriteString(Selected != 6 ? "Create" : ">> CREATE <<", new ScreenPosition(0, 0.5, -4, 1), AnchorPoint.Middle);

            State.Utility.Header(
                State,
                Selected != 7 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public void HabitRemoval(AppState State)
        {
            State.Utility.Header(
                    State,
                    "HABIT REMOVAL",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

            

            State.Utility.Header(
                State,
                Selected != 3 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public void HabitView(AppState State)
        {
            State.Utility.Header(
                    State,
                    "HABIT VIEW",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

            

            State.Utility.Header(
                State,
                Selected != 3 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public override void Update(AppState State)
        {
            base.Update(State);
            if (base.IsEnabled(State))
            {

                // Main State
                if (this.HabitState == "Habit Menu")
                {
                    HabitMenu(State);
                }

                // Main State
                if (this.HabitState == "Habit Addition")
                {
                    HabitAddition(State);
                }

                // Main State
                if (this.HabitState == "Habit Removal")
                {
                    //HabitRemoval(State);
                }

                // Main State
                if (this.HabitState == "Habit View")
                {
                    //HabitView(State);
                }

            }

        }
        public override void Select(AppState State)
        {
            base.Select(State);
            if (this.HabitState == "Habit Menu")
            {
                if (Selected == 0)
                {
                    this.HabitState = "Habit Addition";
                }
                if (Selected == 1)
                {
                    this.HabitState = "Habit Removal";
                }
                if (Selected == 2)
                {
                    this.HabitState = "Habit View";
                }
                if (Selected == 3)
                {
                    State.CurrentlyEnabledUI = "MainMenu";
                }
            }
            else
            {
                if (Selected == this.MaxSelect - 1)
                {
                    this.HabitState = "Habit Menu";
                }
            }

            if (this.HabitState == "Habit Addition")
            {
                
            }

        }
    }
}
