using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    internal class UiSource
    {
        public UiSource() { }
        public string Name = "Base";

        public int Selected = 0;
        public int MaxSelect = 0;

        public bool Enabled = false;
        public bool ResetsSelected = false;

        public List<TextBox> TextBoxes = new List<TextBox>();
        public TextBox SelectedTextBox;

        public List<ScrollSelection> ScrollSelections = new List<ScrollSelection>();
        public ScrollSelection SelectedScrollSelection;

        public bool IsEnabled(AppState State)
        {
            if (State.CurrentlyEnabledUI == this.Name)
            {
                if (!Enabled)
                {
                    OnEnabled(State);
                }
                return true;
            }
            if (Enabled)
            {
                OnDisabled(State);
            }
            return false;
        }
        public virtual void Initialise(AppState State)
        {
            State.UiSources.Add(this);
        }
        public virtual void Update(AppState State)
        {
            if (IsEnabled(State))
            {
                if (MaxSelect > 0)
                {
                    if (State.InputManager.IsPressed(ConsoleKey.DownArrow))
                    {
                        Selected = (Selected + 1) % MaxSelect;
                        SelectedChanged(State);
                    }
                    if (State.InputManager.IsPressed(ConsoleKey.UpArrow))
                    {
                        Selected = (Selected - 1 + MaxSelect) % MaxSelect;  
                        SelectedChanged(State);
                    }
                }

                if (SelectedScrollSelection != null)
                {
                    if (State.InputManager.IsPressed(ConsoleKey.RightArrow))
                    {
                        SelectedScrollSelection.Select(1);
                    }
                    if (State.InputManager.IsPressed(ConsoleKey.LeftArrow))
                    {
                        SelectedScrollSelection.Select(-1);
                    }
                }

                if (State.InputManager.IsPressed(ConsoleKey.Escape))
                {
                    State.CurrentlyEnabledUI = "MainMenu";
                    State.InputManager.Sink();
                }

                if (State.InputManager.IsPressed(ConsoleKey.Enter))
                {
                    Select(State);
                    State.InputManager.Sink();
                }

                if (State.InputManager.IsPressed(ConsoleKey.Backspace))
                {
                    if (SelectedTextBox != null)
                    {
                        SelectedTextBox.Backspace();
                    }
                    State.InputManager.Sink();
                }

                if (!State.InputManager.Sinked && State.InputManager.LastChar.HasValue && !char.IsControl(State.InputManager.LastChar.Value))
                {
                    Typed(State, State.InputManager.LastChar.Value);
                    State.InputManager.Sink();
                }
                
            }
        }
        public virtual void Typed(AppState State, char Input)
        {
            if (SelectedTextBox != null)
            {
                SelectedTextBox.Write(Input);
            }
            return;
        }
        public virtual void SelectedChanged(AppState State)
        {
            SelectedTextBox = null;
            for (int i = 0; i < TextBoxes.Count; i++)
            {
                if (TextBoxes[i].SelectedIndex == Selected)
                {
                    SelectedTextBox = TextBoxes[i];
                }
            }

            SelectedScrollSelection = null;
            for (int i = 0; i < ScrollSelections.Count; i++)
            {
                if (ScrollSelections[i].SelectedIndex == Selected)
                {
                    SelectedScrollSelection = ScrollSelections[i];
                }
            }
            return;
        }
        public virtual void Select(AppState State)
        {
            return;
        }

        public virtual void OnEnabled(AppState State)
        {
            Enabled = true;
            return;
        }
        public virtual void OnDisabled(AppState State)
        {
            Enabled = false;
            return;
        }
    }
}
