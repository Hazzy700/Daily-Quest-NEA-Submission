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

        public bool IsEnabled(AppState State)
        {
            if (State.CurrentlyEnabledUI == this.Name)
            {
                return true;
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
                    if (State.InputManager.LastKey == ConsoleKey.DownArrow)
                    {
                        Selected += 1;
                    }
                    if (State.InputManager.LastKey == ConsoleKey.UpArrow)
                    {
                        Selected -= 1;
                    }
                    Selected %= MaxSelect;
                }

                if (State.InputManager.LastKey == ConsoleKey.Enter)
                {
                    Select(State);
                }
            }
        }
        public virtual void Select(AppState State)
        {
            return;
        }
    }
}
