using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace Daily_Quest
{

    [DataContract]
    internal class SavedData
    {
        private static readonly string SavePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SaveData.json");

        [DataMember] public List<Habit> Habits;
        [DataMember] public List<Habit> CompletedHabits;
        [DataMember] public int DailyStreak;
        [DataMember] public int Points;
        [DataMember] public int HabitIndex;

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

        public bool RemoveHabit(int index)
        {
            int habitPosition = Habits.FindIndex(habit => habit.Index == index);
            if (habitPosition < 0)
            {
                return false;
            }

            Habits.RemoveAt(habitPosition);
            return true;
        }

        public void CompleteHabit(Habit Habit)
        {
            if (Habit == null || !Habits.Remove(Habit))
            {
                return;
            }

            CompletedHabits.Add(Habit);
            Points = checked(Points + GetCompletionReward(Habit));
        }
        public void CompleteHabit(int Index)
        {
            Habit habit = Habits.FirstOrDefault(item => item.Index == Index);
            CompleteHabit(habit);
        }

        private static int GetCompletionReward(Habit Habit)
        {
            int DifficultyPoints = Habit.Difficulty == HabitDifficultyIndex.Easy ? 10
                : Habit.Difficulty == HabitDifficultyIndex.Medium ? 20
                : 30;
            int TimeMultiplier = Habit.Time == HabitTime.Daily ? 1
                : Habit.Time == HabitTime.Weekly ? 2
                : 4;

            return DifficultyPoints * TimeMultiplier;
        }

        private bool ResetExpiredHabitProgress()
        {
            bool Changed = false;
            foreach (Habit Habit in Habits)
            {
                int CompletedPeriods;
                if (Habit.ResetElapsedPeriodProgress(out CompletedPeriods))
                {
                    Changed = true;
                }

                if (CompletedPeriods > 0)
                {
                    int RewardPerPeriod = GetCompletionReward(Habit);
                    Points = checked(Points + RewardPerPeriod * CompletedPeriods);
                    Changed = true;
                }
            }

            return Changed;
        }

        public void Save()
        {
            string TemporaryPath = SavePath + ".tmp";
            var Serializer = new DataContractJsonSerializer(typeof(SavedData));

            using (var Stream = new FileStream(TemporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                Serializer.WriteObject(Stream, this);
            }

            if (File.Exists(SavePath))
            {
                File.Replace(TemporaryPath, SavePath, null);
            }
            else
            {
                File.Move(TemporaryPath, SavePath);
            }
        }
        public void Load()
        {
            if (File.Exists(SavePath))
            {
                string Json = File.ReadAllText(SavePath);
                if (!string.IsNullOrWhiteSpace(Json))
                {
                    var Serializer = new DataContractJsonSerializer(typeof(SavedData));
                    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(Json)))
                    {
                        var LoadedData = (SavedData)Serializer.ReadObject(stream);
                        Habits = LoadedData.Habits ?? new List<Habit>();
                        CompletedHabits = LoadedData.CompletedHabits ?? new List<Habit>();
                        DailyStreak = LoadedData.DailyStreak;
                        Points = LoadedData.Points;
                        HabitIndex = Math.Max(LoadedData.HabitIndex, Habits.Select(habit => habit.Index + 1).DefaultIfEmpty(0).Max());
                    }
                }
            }

            if (ResetExpiredHabitProgress())
            {
                Save();
            }
        }
    }
}
