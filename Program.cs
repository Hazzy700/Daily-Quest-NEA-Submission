using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;

namespace Daily_Quest
{
    class AppState
    {
        public string CurrentlyEnabledUI;
        public SavedData Data;
        public List<UiSource> UiSources;
        public Screen Display;
        public Input InputManager;
        public bool Exit;
        public WritingUtility Utility;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Classes and other stuff
            Screen Display = new Screen();
            List<UiSource> Sources = new List<UiSource>();
            Input InputManager = new Input();

            AppState State = new AppState();
            State.CurrentlyEnabledUI = "MainMenu";
            State.Data = new SavedData();
            State.Utility = new WritingUtility();
            State.Display = Display;
            State.UiSources = Sources;
            State.InputManager = InputManager;
            State.Exit = false;
            
            // Sources
            MainMenu mainMenu = new MainMenu(State);
            HabitManagement habitManagement = new HabitManagement(State);
            Achievements achievements = new Achievements(State);
            Statistics statistics = new Statistics(State);

            // Main
            Stopwatch saveTimer = Stopwatch.StartNew();
            while (!State.Exit)
            {
                Thread.Sleep(1000 / 60);
                State.InputManager.Update();
                for (int i = 0; i < Sources.Count; i++)
                {
                    UiSource source = Sources[i];
                    source.Update(State);
                }
                Display.Update();

                if (saveTimer.Elapsed >= TimeSpan.FromSeconds(1))
                {
                    State.Data.Save();
                    saveTimer.Restart();
                }
            }

            State.Data.Save();
        }
    }
}
