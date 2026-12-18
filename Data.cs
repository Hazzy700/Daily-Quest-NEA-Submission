using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{

    internal class SavedData
    {
        public List<Habit> Habits;
        public List<Habit> CompletedHabits;
        public int DailyStreak;
        public int Points;
        public int HabitIndex;

        public SavedData()
        {
            Habits = new List<Habit>();
            CompletedHabits = new List<Habit>();
            DailyStreak = 0;
            Points = 0;
            HabitIndex = 0;

            Load();
        }

        public void RegisterHabit(Habit Habit)
        {
            Habits.Add(Habit);
            Habit.Index = HabitIndex;
            HabitIndex++;
        }

        public void CompleteHabit(Habit Habit)
        {
            CompletedHabits.Add(Habit);
            Habits.Remove(Habit);
        }
        public void CompleteHabit(int Index)
        {
            for (int i = 0; i < Habits.Count; i++)
            {
                if (Habits[i].Index == Index)
                {
                    CompletedHabits.Add(Habits[i]);
                    Habits.RemoveAt(i);
                    break;
                }
            }
        }

        public void Save()
        {
            // Save data to file
        }
        public void Load()
        {
            // Load data from file
        }
    }
}
