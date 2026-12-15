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
            
        }
    }
}
