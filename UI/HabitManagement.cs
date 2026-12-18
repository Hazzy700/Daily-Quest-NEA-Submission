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
        int? HabitPendingDeleteIndex;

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
            TypeSelection = new ScrollSelection(0, new ScreenPosition(0, 0.5, -3, 0.66), AnchorPoint.Middle, new string[] { "Amount", "Completion" });
            DifficultySelection = new ScrollSelection(1, new ScreenPosition(0, 0.5, 0, 0.66), AnchorPoint.Middle, new string[] { "Easy", "Medium", "Hard" });
            TimeSelection = new ScrollSelection(2, new ScreenPosition(0, 0.5, 3, 0.66), AnchorPoint.Middle, new string[] { "Daily", "Weekly", "Monthly" });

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

            if (TypeSelection.GetSelection() == "Completion")
            {
                MaxCompletionBox.Content = "1 - Forced by Type ";
            }
            else if (MaxCompletionBox.Content == "1 - Forced by Type ")
            {
                MaxCompletionBox.Content = "";
            }

            // Find and remove all text in max completion box for validation (backward, such that it removes without affecting other ids next)
            for (int i = MaxCompletionBox.Content.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(MaxCompletionBox.Content[i]))
                {
                    MaxCompletionBox.Content = MaxCompletionBox.Content.Remove(i, 1);
                    break;
                }
            }

            // Name, Description, Type, MaxCompletion, Difficulty, Time, Confirmation
            NameBox.SelectedIndex = 0; NameBox.Render(State, this);
            DescriptionBox.SelectedIndex = 1; DescriptionBox.Render(State, this);
            MaxCompletionBox.SelectedIndex = 2; MaxCompletionBox.Render(State, this);

            TypeSelection.SelectedIndex = 3; TypeSelection.Render(State, this);
            DifficultySelection.SelectedIndex = 4; DifficultySelection.Render(State, this);
            TimeSelection.SelectedIndex = 5; TimeSelection.Render(State, this);

            State.Display.WriteString(Selected != 6 ? "Create" : ">> CREATE <<", new ScreenPosition(0, 0.5, -5, 1), AnchorPoint.Middle);

            State.Utility.Header(
                State,
                Selected != 7 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public void HabitRemoval(AppState State)
        {
            MaxSelect = State.Data.Habits.Count + 1;
            State.Utility.Header(
                    State,
                    "HABIT REMOVAL",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

            Habit PendingHabit = HabitPendingDeleteIndex.HasValue
                ? State.Data.Habits.FirstOrDefault(habit => habit.Index == HabitPendingDeleteIndex.Value)
                : null;

            if (HabitPendingDeleteIndex.HasValue && PendingHabit == null)
            {
                HabitPendingDeleteIndex = null;
            }

            if (PendingHabit != null)
            {
                State.Display.WriteString(
                    "Are you sure you want to delete " + PendingHabit.Name + "?",
                    new ScreenPosition(0, 0.5, -1, 0.5),
                    AnchorPoint.Middle);
                State.Display.WriteString(
                    "Press Enter again to delete, or Escape to cancel",
                    new ScreenPosition(0, 0.5, 1, 0.5),
                    AnchorPoint.Middle);
            }
            else
            {
                for (int i = 0; i < State.Data.Habits.Count; i++)
                {
                    Habit habit = State.Data.Habits[i];
                    string Label = Selected == i ? ">> " + habit.Name + " <<" : habit.Name;
                    State.Display.WriteString(
                        Label,
                        new ScreenPosition(0, 0.5, -2 + i * 2, 0.5),
                        AnchorPoint.Middle);
                }
            }

            State.Utility.Header(
                State,
                Selected != MaxSelect - 1 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public void HabitView(AppState State)
        {
            this.MaxSelect = State.Data.Habits.Count + 1;
            State.Utility.Header(
                    State,
                    "HABIT VIEW",
                    new ScreenPosition(0, 0.5, 0, 0),
                    AnchorPoint.Middle, AnchorPoint.Top
                    );

            // Clean up last frames habits

            for (int i = ScrollSelections.Count - 1; i >= 0; i--)
            {
                if (ScrollSelections[i].Type == ScrollType.Habit)
                {
                    ScrollSelections.RemoveAt(i);
                }
            }

            // Add current habits

            for (int i = 0; i < State.Data.Habits.Count; i++)
            {
                Habit CurrentHabit = State.Data.Habits[i];
                ScrollSelection HabitScroll = new ScrollSelection(i, new ScreenPosition(0, 0.5, -3 + i * 4, 0.33), AnchorPoint.Middle, CurrentHabit, ScrollType.Habit);
                ScrollSelections.Add(HabitScroll);

                HabitScroll.Render(State, this);
            }

            State.Utility.Header(
                State,
                Selected != MaxSelect - 1 ? "Back" : ">> BACK <<",
                new ScreenPosition(0, 0.5, 0, 0),
                AnchorPoint.Middle, AnchorPoint.Bottom
                );
        }
        public override void Update(AppState State)
        {
            if (HabitState == "Habit Removal")
            {
                MaxSelect = State.Data.Habits.Count + 1;
                Selected = Math.Min(Selected, MaxSelect - 1);

                if (HabitPendingDeleteIndex.HasValue && State.InputManager.IsPressed(ConsoleKey.Escape))
                {
                    HabitPendingDeleteIndex = null;
                    State.InputManager.Sink();
                }
            }
            else if (HabitState == "Habit Addition")
            {
                MaxSelect = 8;
            }
            else if (HabitState == "Habit View")
            {
                MaxSelect = State.Data.Habits.Count + 1;
                Selected = Math.Min(Selected, MaxSelect - 1);
            }
            else
            {
                MaxSelect = 4;
            }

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
                    HabitRemoval(State);
                }

                // Main State
                if (this.HabitState == "Habit View")
                {
                    HabitView(State);
                }

            }

        }
        public override void SelectedChanged(AppState State)
        {
            if (HabitState != "Habit Addition")
            {
                SelectedTextBox = null;
                SelectedScrollSelection = null;
                return;
            }

            base.SelectedChanged(State);
        }

        public override void Select(AppState State)
        {
            base.Select(State);
            if (this.HabitState == "Habit Menu")
            {
                if (Selected == 0)
                {
                    this.HabitState = "Habit Addition";
                    SelectedChanged(State);
                }
                if (Selected == 1)
                {
                    this.HabitState = "Habit Removal";
                    HabitPendingDeleteIndex = null;
                    Selected = 0;
                    SelectedChanged(State);
                }
                if (Selected == 2)
                {
                    this.HabitState = "Habit View";
                    Selected = 0;
                    SelectedChanged(State);
                }
                if (Selected == 3)
                {
                    State.CurrentlyEnabledUI = "MainMenu";
                }
            }
            else if (this.HabitState == "Habit Removal")
            {
                int habitCount = State.Data.Habits.Count;
                if (Selected == habitCount)
                {
                    this.HabitState = "Habit Menu";
                    HabitPendingDeleteIndex = null;
                    SelectedChanged(State);
                    return;
                }

                Habit selectedHabit = State.Data.Habits[Selected];
                if (HabitPendingDeleteIndex == selectedHabit.Index)
                {
                    State.Data.RemoveHabit(selectedHabit.Index);
                    HabitPendingDeleteIndex = null;
                    MaxSelect = State.Data.Habits.Count + 1;
                    Selected = Math.Min(Selected, MaxSelect - 1);
                    SelectedChanged(State);
                }
                else
                {
                    HabitPendingDeleteIndex = selectedHabit.Index;
                }

                return;
            }
            else if (Selected == this.MaxSelect - 1)
            {
                this.HabitState = "Habit Menu";
                SelectedChanged(State);
                return;
            }

            if (this.HabitState == "Habit Addition")
            {
                if (Selected == 6)
                {
                    // Create habit
                    string Name = NameBox.Content;
                    string Description = DescriptionBox.Content;

                    HabitType Type;
                    HabitDifficultyIndex Difficulty;
                    HabitTime Time;

                    if (TypeSelection.GetSelection() == "Amount")
                    {
                        Type = HabitType.NumberProgress;
                    }
                    else
                    {
                        Type = HabitType.Completed;
                    }

                    if (DifficultySelection.GetSelection() == "Easy")
                    {
                        Difficulty = HabitDifficultyIndex.Easy;
                    }
                    else if (DifficultySelection.GetSelection() == "Medium")
                    {
                        Difficulty = HabitDifficultyIndex.Medium;
                    }
                    else
                    {
                        Difficulty = HabitDifficultyIndex.Hard;
                    }

                    if (TimeSelection.GetSelection() == "Daily")
                    {
                        Time = HabitTime.Daily;
                    }
                    else if (TimeSelection.GetSelection() == "Weekly")
                    {
                        Time = HabitTime.Weekly;
                    }
                    else
                    {
                        Time = HabitTime.Monthly;
                    }

                    int MaxCompletion = Type == HabitType.NumberProgress ? int.Parse(MaxCompletionBox.Content) : 1;

                    Habit NewHabit = new Habit(Name, Description, MaxCompletion, 0, Difficulty, Time, Type);
                    NewHabit.Register(State);

                    // Reset that menu
                    NameBox.Content = "";
                    DescriptionBox.Content = "";
                    MaxCompletionBox.Content = "";
                    TypeSelection.SelectionPosition = 0;
                    DifficultySelection.SelectionPosition = 0;
                    TimeSelection.SelectionPosition = 0;

                    this.HabitState = "Habit Menu";
                }
            }

        }
    }
}
