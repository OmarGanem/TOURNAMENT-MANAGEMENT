using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    public class Tournament<T> where T : IStats
    {
        public string Name { get; set; }
        public string GameType { get; set; }
        public List<Team<T>> Participants { get; set; }
        public Dictionary<string, int> Standings { get; set; }

        public Tournament(string name, string gameType)
        {
            Name = name;
            GameType = gameType;
            Participants = new List<Team<T>>();
            Standings = new Dictionary<string, int>();
        }

        public void RegisterParticipant(Team<T> team)
        {
            Participants.Add(team);
            Standings[team.Name] = 0;
            Console.WriteLine($"✓ Team {team.Name} registered in tournament {Name}");
        }

        public void UpdateResult(string teamName, int points)
        {
            if (Standings.ContainsKey(teamName))
            {
                Standings[teamName] += points;
                Console.WriteLine($"✓ {teamName}: +{points} points");
            }
        }

        public void ShowClassification()
        {
            Console.WriteLine($"\n╔═══════════════════════════════════════╗");
            Console.WriteLine($"║  STANDINGS: {Name.ToUpper()}");
            Console.WriteLine($"║  Type: {GameType}");
            Console.WriteLine($"╚═══════════════════════════════════════╝");

            var sorted = Standings.OrderByDescending(kv => kv.Value).ToList();
            int position = 1;

            foreach (var team in sorted)
            {
                string medal = position == 1 ? "🥇" : position == 2 ? "🥈" : position == 3 ? "🥉" : "  ";
                Console.WriteLine($"  {medal} {position}. {team.Key,-25} {team.Value} pts");
                position++;
            }
        }

        public void SimulateMatch(Team<T> team1, Team<T> team2, List<Player<T>> allPlayers)
        {
            Random rand = new Random();
            double score1 = team1.CalculateAverage(allPlayers) + rand.Next(-10, 11);
            double score2 = team2.CalculateAverage(allPlayers) + rand.Next(-10, 11);

            Console.WriteLine($"\nMATCH: {team1.Name} vs {team2.Name}");
            Console.WriteLine($"Score: {score1:F1} - {score2:F1}");

            if (score1 > score2)
            {
                UpdateResult(team1.Name, 3);
                Console.WriteLine($"Winner: {team1.Name}");
            }
            else if (score2 > score1)
            {
                UpdateResult(team2.Name, 3);
                Console.WriteLine($"Winner: {team2.Name}");
            }
            else
            {
                UpdateResult(team1.Name, 1);
                UpdateResult(team2.Name, 1);
                Console.WriteLine($"Draw");
            }
        }
    }
}
