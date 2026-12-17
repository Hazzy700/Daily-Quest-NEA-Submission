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
                        Selected += 1;
                    }
                    if (State.InputManager.IsPressed(ConsoleKey.UpArrow))
                    {
                        Selected -= 1;
                    }
                    Selected %= MaxSelect;
                }

                if (State.InputManager.IsPressed(ConsoleKey.Enter))
                {
                    Select(State);
                    State.InputManager.Sink();
                }
            }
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
