using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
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
    [DataContract]
    internal class Habit
    {
        [DataMember] public int Index;
        [DataMember] public string Name;
        [DataMember] public string Description;
        [DataMember] public int MaxCompletion;
        [DataMember] public Dictionary<long, int> Completion;
        [DataMember] public HabitDifficultyIndex Difficulty;
        [DataMember] public HabitTime Time;
        [DataMember] public HabitType Type;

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
        public long GetStartOfTimePeriod()
        {
            DateTime UtcNow = DateTime.UtcNow;
            if (Time == HabitTime.Monthly)
            {
                return (long)UtcNow.Year * 12 + UtcNow.Month - 1;
            }

            long CurrentUtcDay = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / (60 * 60 * 24);
            return Time == HabitTime.Weekly ? CurrentUtcDay / 7 : CurrentUtcDay;
        }
        public int GetTimeLeft()
        {
            DateTime UtcNow = DateTime.UtcNow;
            DateTime NextPeriodStart;
            if (Time == HabitTime.Monthly)
            {
                NextPeriodStart = new DateTime(UtcNow.Year, UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1);
            }
            else if (Time == HabitTime.Weekly)
            {
                long CurrentUtcDay = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / (60 * 60 * 24);
                long NextPeriodDay = (CurrentUtcDay / 7 + 1) * 7;
                DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                NextPeriodStart = UnixEpoch.AddDays(NextPeriodDay);
            }
            else
            {
                NextPeriodStart = UtcNow.Date.AddDays(1);
            }

            return (int)Math.Ceiling((NextPeriodStart - UtcNow).TotalSeconds);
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
            return AddProgress(0);
        }
        public bool ResetElapsedPeriodProgress(out int CompletedPeriods)
        {
            if (Completion == null)
            {
                Completion = new Dictionary<long, int>();
            }

            long CurrentPeriod = GetStartOfTimePeriod();
            List<long> ExpiredPeriods = Completion.Keys.Where(period => period != CurrentPeriod).ToList();
            CompletedPeriods = ExpiredPeriods.Count(period => period < CurrentPeriod && Completion[period] >= MaxCompletion);

            foreach (long period in ExpiredPeriods)
            {
                Completion.Remove(period);
            }

            if (!Completion.ContainsKey(CurrentPeriod))
            {
                Completion[CurrentPeriod] = 0;
            }

            return ExpiredPeriods.Count > 0 || CompletedPeriods > 0;
        }
        public int AddProgress(int ToAdd)
        {
            if (Completion == null)
            {
                Completion = new Dictionary<long, int>();
            }

            long StartOfTimePeriod = GetStartOfTimePeriod();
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
