using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{
    enum HabitDifficultyIndex
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
    }
    enum HabitTime
    {
        Daily = 0,
        Weekly = 1,
        Monthly = 2,
    }
    enum HabitType
    {
        Completed = 0,
        NumberProgress = 1,
    }
    internal class Habit
    {
        public int Index;
        public string Name;
        public string Description;
        public int MaxCompletion;
        public int[] Completion;
        public HabitDifficultyIndex Difficulty;
        public HabitTime Time;
        public HabitType Type;

        public Habit(string Name, string Description, int MaxCompletion, int[] Completion, HabitDifficultyIndex Difficulty, HabitTime Time, HabitType Type)
        {
            this.Name = Name;
            this.Description = Description;
            this.MaxCompletion = MaxCompletion;
            this.Completion = Completion;
            this.Difficulty = Difficulty;
            this.Time = Time;
            this.Type = Type;
            this.MaxCompletion = Type == HabitType.Completed ? 1 : MaxCompletion;
        }

        public void Register(AppState State)
        {
            State.Data.RegisterHabit(this);
        }
    }
}
