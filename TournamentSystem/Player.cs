using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    [Serializable]
    public class Player<T> : IComparable<Player<T>> where T : IStats
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Level { get; set; }
        public T Stats { get; set; }
        public string TeamName { get; set; } // Team assignment
        public List<string> AchievementNames { get; set; }

        public Player()
        {
            AchievementNames = new List<string>();
            TeamName = "Free Agent";
        }

        public Player(string name, int age, int level, T stats)
        {
            Name = name;
            Age = age;
            Level = level;
            Stats = stats;
            TeamName = "Free Agent";
            AchievementNames = new List<string>();
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n  Player: {Name} | Age: {Age} | Level: {Level} | Team: {TeamName}");
            Stats.Display();
            if (AchievementNames.Count > 0)
            {
                Console.WriteLine($"    Achievements: {string.Join(", ", AchievementNames)}");
            }
        }

        public void UpdateStats(T newStats)
        {
            Stats = newStats;
            Level = (int)(Stats.GetOverallScore() / 10) + 1;
        }

        public int CompareTo(Player<T> other)
        {
            return Stats.GetOverallScore().CompareTo(other.Stats.GetOverallScore());
        }
    }
}