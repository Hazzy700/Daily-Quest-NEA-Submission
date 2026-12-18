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
    enum TimeType
    {
        Days = 0,
        Hours = 1,
    }
    internal class Habit
    {
        public int Index;
        public string Name;
        public string Description;
        public int MaxCompletion;
        public Dictionary<long, int> Completion;
        public HabitDifficultyIndex Difficulty;
        public HabitTime Time;
        public HabitType Type;

        public Habit(string Name, string Description, int MaxCompletion, int Completion, HabitDifficultyIndex Difficulty, HabitTime Time, HabitType Type)
        {
            this.Name = Name;
            this.Description = Description;
            this.MaxCompletion = MaxCompletion;
            this.Completion = new Dictionary<long, int>();
            this.Difficulty = Difficulty;
            this.Time = Time;
            this.Type = Type;
            this.MaxCompletion = Type == HabitType.Completed ? 1 : MaxCompletion;

            AddProgress(Completion);
        }

        public void Register(AppState State)
        {
            State.Data.RegisterHabit(this);
        }
        public int GetLengthOfTimePeriod()
        {
            int TotalSecondsInTimePeriod = Time == HabitTime.Daily ? 60 * 60 * 24 : Time == HabitTime.Weekly ? 60 * 60 * 24 * 7 : -1;
            if (Time == HabitTime.Monthly)
            {
                int CurrentMonth = DateTime.UtcNow.Month;
                int CurrentYear = DateTime.UtcNow.Year;
                int TotalDaysInMonth = DateTime.DaysInMonth(CurrentYear, CurrentMonth);
                TotalSecondsInTimePeriod = 60 * 60 * 24 * TotalDaysInMonth;
            }
            return TotalSecondsInTimePeriod;
        }
        public int GetStartOfTimePeriod()
        {
            long CurrentEpochTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int TotalSecondsInTimePeriod = GetLengthOfTimePeriod();

            return (int)(CurrentEpochTime / TotalSecondsInTimePeriod);
        }
        public int GetTimeLeft()
        {
            long CurrentEpochTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int TotalSecondsInTimePeriod = GetLengthOfTimePeriod();
            return TotalSecondsInTimePeriod - (int)(CurrentEpochTime % TotalSecondsInTimePeriod);
        }
        public (TimeType, int) GetFormattedTimeLeft()
        {
            int TimeLeft = GetTimeLeft();
            if (TimeLeft < 60*60*24*2) // 2 days
            {
                return (TimeType.Hours,  TimeLeft / (60 * 60) );
            }
            else
            {
                return (TimeType.Days, TimeLeft / (60 * 60 * 24) );
            }
        }
        public int GetProgress()
        {
            AddProgress(0);
            return Completion[GetStartOfTimePeriod()];
        }
        public int AddProgress(int ToAdd)
        {
            int StartOfTimePeriod = GetStartOfTimePeriod();
            Completion[StartOfTimePeriod] = Completion.ContainsKey(StartOfTimePeriod) ? Completion[StartOfTimePeriod] : 0;
            Completion[StartOfTimePeriod] += ToAdd;
            if (Completion[StartOfTimePeriod] > MaxCompletion)
            {
                Completion[StartOfTimePeriod] = MaxCompletion;
            }
            return Completion[StartOfTimePeriod];
        }
             
    }
}
