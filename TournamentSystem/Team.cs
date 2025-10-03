using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    [Serializable]
    public class Team<T> where T : IStats
    {
        public string Name { get; set; }
        public List<string> PlayerNames { get; set; } // Store player names instead of objects

        public Team()
        {
            PlayerNames = new List<string>();
        }

        public Team(string name)
        {
            Name = name;
            PlayerNames = new List<string>();
        }

        public void AddPlayer(string playerName)
        {
            if (!PlayerNames.Contains(playerName))
            {
                PlayerNames.Add(playerName);
                Console.WriteLine($"✓ {playerName} added to team {Name}");
            }
            else
            {
                Console.WriteLine($"✗ {playerName} is already on this team");
            }
        }

        public void RemovePlayer(string playerName)
        {
            if (PlayerNames.Remove(playerName))
            {
                Console.WriteLine($"✓ {playerName} removed from team {Name}");
            }
            else
            {
                Console.WriteLine($"✗ Player {playerName} not found in team");
            }
        }

        public void ShowTeam(List<Player<T>> allPlayers)
        {
            Console.WriteLine($"\n═══════════════════════════════════════");
            Console.WriteLine($"  TEAM: {Name.ToUpper()}");
            Console.WriteLine($"═══════════════════════════════════════");
            Console.WriteLine($"  Total players: {PlayerNames.Count}");

            var teamPlayers = allPlayers.Where(p => PlayerNames.Contains(p.Name)).ToList();

            if (teamPlayers.Count > 0)
            {
                double average = teamPlayers.Average(p => p.Stats.GetOverallScore());
                Console.WriteLine($"  Team average: {average:F2}");
                Console.WriteLine($"───────────────────────────────────────");

                foreach (var player in teamPlayers.OrderByDescending(p => p.Stats.GetOverallScore()))
                {
                    player.ShowInfo();
                }
            }
            else
            {
                Console.WriteLine("  No players in this team");
            }
        }

        public double CalculateAverage(List<Player<T>> allPlayers)
        {
            var teamPlayers = allPlayers.Where(p => PlayerNames.Contains(p.Name)).ToList();
            if (teamPlayers.Count == 0) return 0;
            return teamPlayers.Average(p => p.Stats.GetOverallScore());
        }
    }
}