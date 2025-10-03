using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    class Program
    {
        static List<Player<EsportsStats>> esportsPlayers = new List<Player<EsportsStats>>();
        static List<Player<SportsStats>> sportsPlayers = new List<Player<SportsStats>>();
        static List<Team<EsportsStats>> esportsTeams = new List<Team<EsportsStats>>();
        static List<Team<SportsStats>> sportsTeams = new List<Team<SportsStats>>();
        static Queue<Player<EsportsStats>> trainingQueue = new Queue<Player<EsportsStats>>();
        static Stack<Player<EsportsStats>> historicalPlayers = new Stack<Player<EsportsStats>>();
        static List<Achievement<Player<EsportsStats>>> achievements = new List<Achievement<Player<EsportsStats>>>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InitializeAchievements();
            LoadAllData();
            ShowMenu();
        }

        static void InitializeAchievements()
        {
            achievements.Add(new Achievement<Player<EsportsStats>>(
                "Mike", "Reach level 5",
                p => p.Level >= 5
            ));
            achievements.Add(new Achievement<Player<EsportsStats>>(
                "Could do better", "KDA > 3.0",
                p => p.Stats.GetOverallScore() >= 3.0
            ));
            achievements.Add(new Achievement<Player<EsportsStats>>(
                "King Slayer", "Win rate greater than 60%",
                p => p.Stats.WinRate >= 60
            ));
        }

        static void LoadAllData()
        {
            Console.WriteLine("\n--- saved data ---");
            esportsPlayers = DataManager.LoadEsportsPlayers();
            sportsPlayers = DataManager.LoadSportsPlayers();
            esportsTeams = DataManager.LoadEsportsTeams();
            sportsTeams = DataManager.LoadSportsTeams();
        }

        static void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║     TOURNAMENT MANAGEMENT                      ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.WriteLine("  PLAYER MANAGEMENT:");
                Console.WriteLine("  1.  Create eSports Player");
                Console.WriteLine("  2.  Create Sports Player");
                Console.WriteLine("  3.  Delete Player");
                Console.WriteLine("  4.  View All Players");
                Console.WriteLine("\n  TEAM MANAGEMENT:");
                Console.WriteLine("  5.  Create Team");
                Console.WriteLine("  6.  Assign Player to Team");
                Console.WriteLine("  7.  Delete Team");
                Console.WriteLine("  8.  View All Teams");
                Console.WriteLine("\n  TOURNAMENT & STATS:");
                Console.WriteLine("  9.  Create Tournament and Simulate Matches");
                Console.WriteLine("  10. View Player Rankings (LINQ)");
                Console.WriteLine("  11. Compare Two Players");
                Console.WriteLine("\n  DATA MANAGEMENT:");
                Console.WriteLine("  12. Save All Data");
                Console.WriteLine("  13. Exit (Auto-save)");
                Console.WriteLine("════════════════════════════════════════════════");
                Console.Write("Select an option: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1": CreateEsportsPlayer(); break;
                    case "2": CreateSportsPlayer(); break;
                    case "3": DeletePlayer(); break;
                    case "4": ViewAllPlayers(); break;
                    case "5": CreateTeam(); break;
                    case "6": AssignPlayerToTeam(); break;
                    case "7": DeleteTeam(); break;
                    case "8": ViewAllTeams(); break;
                    case "9": CreateTournamentAndSimulate(); break;
                    case "10": ShowRanking(); break;
                    case "11": ComparePlayers(); break;
                    case "12": SaveAllData(); break;
                    case "13":
                        SaveAllData();
                        return;
                    default:
                        Console.WriteLine("\n✗ Invalid option");
                        break;
                }
            }
        }

        static void CreateEsportsPlayer()
        {
            Console.WriteLine("\n--- CREATE ESPORTS PLAYER ---");
            Console.Write("Name: ");
            string name = Console.ReadLine();

            // Check if player already exists
            if (esportsPlayers.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"✗ Player with name '{name}' already exists");
                return;
            }

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Kills: ");
            int kills = int.Parse(Console.ReadLine());
            Console.Write("Deaths: ");
            int deaths = int.Parse(Console.ReadLine());
            Console.Write("Assists: ");
            int assists = int.Parse(Console.ReadLine());
            Console.Write("Win Rate (%): ");
            double winRate = double.Parse(Console.ReadLine());

            // Option to assign to team
            Console.Write("\nAssign to a team? (y/n): ");
            string assignTeam = Console.ReadLine()?.ToLower();
            string teamName = "Free Agent";

            if (assignTeam == "y" && esportsTeams.Count > 0)
            {
                Console.WriteLine("\nAvailable eSports Teams:");
                for (int i = 0; i < esportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {esportsTeams[i].Name}");
                }
                Console.Write("Select team number: ");
                int teamIndex = int.Parse(Console.ReadLine()) - 1;

                if (teamIndex >= 0 && teamIndex < esportsTeams.Count)
                {
                    teamName = esportsTeams[teamIndex].Name;
                    esportsTeams[teamIndex].AddPlayer(name);
                }
            }

            var stats = new EsportsStats { Kills = kills, Deaths = deaths, Assists = assists, WinRate = winRate };
            var player = new Player<EsportsStats>(name, age, 1, stats);
            player.UpdateStats(stats);
            player.TeamName = teamName;

            // Assign achievements
            foreach (var achievement in achievements)
            {
                if (achievement.CheckAndAward(player))
                {
                    player.AchievementNames.Add(achievement.Name);
                }
            }

            esportsPlayers.Add(player);
            trainingQueue.Enqueue(player);
            historicalPlayers.Push(player);

            Console.WriteLine($"\n✓ Player {name} created with level {player.Level}");
            player.ShowInfo();
        }

        static void CreateSportsPlayer()
        {
            Console.WriteLine("\n--- CREATE SPORTS PLAYER ---");
            Console.Write("Name: ");
            string name = Console.ReadLine();

            // Check if player already exists
            if (sportsPlayers.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"✗ Player with name '{name}' already exists");
                return;
            }

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Goals: ");
            int goals = int.Parse(Console.ReadLine());
            Console.Write("Matches played: ");
            int matches = int.Parse(Console.ReadLine());
            Console.Write("Wins: ");
            int wins = int.Parse(Console.ReadLine());
            Console.Write("Average rating (0-10): ");
            double rating = double.Parse(Console.ReadLine());

            // Option to assign to team
            Console.Write("\nAssign to a team? (y/n): ");
            string assignTeam = Console.ReadLine()?.ToLower();
            string teamName = "Free Agent";

            if (assignTeam == "y" && sportsTeams.Count > 0)
            {
                Console.WriteLine("\nAvailable Sports Teams:");
                for (int i = 0; i < sportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {sportsTeams[i].Name}");
                }
                Console.Write("Select team number: ");
                int teamIndex = int.Parse(Console.ReadLine()) - 1;

                if (teamIndex >= 0 && teamIndex < sportsTeams.Count)
                {
                    teamName = sportsTeams[teamIndex].Name;
                    sportsTeams[teamIndex].AddPlayer(name);
                }
            }

            var stats = new SportsStats { Goals = goals, Matches = matches, Wins = wins, AverageRating = rating };
            var player = new Player<SportsStats>(name, age, 1, stats);
            player.UpdateStats(stats);
            player.TeamName = teamName;

            sportsPlayers.Add(player);

            Console.WriteLine($"\n✓ Player {name} created with level {player.Level}");
            player.ShowInfo();
        }

        static void DeletePlayer()
        {
            Console.WriteLine("\n--- DELETE PLAYER ---");
            Console.WriteLine("1. Delete eSports Player");
            Console.WriteLine("2. Delete Sports Player");
            Console.Write("Select type: ");
            string type = Console.ReadLine();

            if (type == "1")
            {
                if (esportsPlayers.Count == 0)
                {
                    Console.WriteLine("✗ No eSports players available");
                    return;
                }

                Console.WriteLine("\nAvailable eSports Players:");
                for (int i = 0; i < esportsPlayers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {esportsPlayers[i].Name} (Team: {esportsPlayers[i].TeamName})");
                }

                Console.Write("Select player number to delete: ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < esportsPlayers.Count)
                {
                    var player = esportsPlayers[index];

                    // Remove from team if assigned
                    if (player.TeamName != "Free Agent")
                    {
                        var team = esportsTeams.FirstOrDefault(t => t.Name == player.TeamName);
                        team?.RemovePlayer(player.Name);
                    }

                    esportsPlayers.RemoveAt(index);
                    Console.WriteLine($"✓ Player {player.Name} deleted successfully");
                }
            }
            else if (type == "2")
            {
                if (sportsPlayers.Count == 0)
                {
                    Console.WriteLine("✗ No sports players available");
                    return;
                }

                Console.WriteLine("\nAvailable Sports Players:");
                for (int i = 0; i < sportsPlayers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {sportsPlayers[i].Name} (Team: {sportsPlayers[i].TeamName})");
                }

                Console.Write("Select player number to delete: ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < sportsPlayers.Count)
                {
                    var player = sportsPlayers[index];

                    // Remove from team if assigned
                    if (player.TeamName != "Free Agent")
                    {
                        var team = sportsTeams.FirstOrDefault(t => t.Name == player.TeamName);
                        team?.RemovePlayer(player.Name);
                    }

                    sportsPlayers.RemoveAt(index);
                    Console.WriteLine($"✓ Player {player.Name} deleted successfully");
                }
            }
        }

        static void ViewAllPlayers()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║              ALL PLAYERS                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");

            Console.WriteLine("\n--- ESPORTS PLAYERS ---");
            if (esportsPlayers.Count == 0)
            {
                Console.WriteLine("  No eSports players registered");
            }
            else
            {
                foreach (var player in esportsPlayers.OrderByDescending(p => p.Stats.GetOverallScore()))
                {
                    player.ShowInfo();
                }
            }

            Console.WriteLine("\n--- SPORTS PLAYERS ---");
            if (sportsPlayers.Count == 0)
            {
                Console.WriteLine("  No sports players registered");
            }
            else
            {
                foreach (var player in sportsPlayers.OrderByDescending(p => p.Stats.GetOverallScore()))
                {
                    player.ShowInfo();
                }
            }
        }

        static void CreateTeam()
        {
            Console.WriteLine("\n--- CREATE TEAM ---");
            Console.Write("eSports (1) or Sports (2)?: ");
            string type = Console.ReadLine();
            Console.Write("Team name: ");
            string teamName = Console.ReadLine();

            if (type == "1")
            {
                if (esportsTeams.Any(t => t.Name.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"✗ Team '{teamName}' already exists");
                    return;
                }
                esportsTeams.Add(new Team<EsportsStats>(teamName));
                Console.WriteLine($"✓ eSports team '{teamName}' created");
            }
            else if (type == "2")
            {
                if (sportsTeams.Any(t => t.Name.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"✗ Team '{teamName}' already exists");
                    return;
                }
                sportsTeams.Add(new Team<SportsStats>(teamName));
                Console.WriteLine($"✓ Sports team '{teamName}' created");
            }
        }

        static void AssignPlayerToTeam()
        {
            Console.WriteLine("\n--- ASSIGN PLAYER TO TEAM ---");
            Console.WriteLine("1. Assign eSports Player");
            Console.WriteLine("2. Assign Sports Player");
            Console.Write("Select type: ");
            string type = Console.ReadLine();

            if (type == "1")
            {
                if (esportsPlayers.Count == 0)
                {
                    Console.WriteLine("✗ No eSports players available");
                    return;
                }
                if (esportsTeams.Count == 0)
                {
                    Console.WriteLine("✗ No eSports teams available");
                    return;
                }

                Console.WriteLine("\nAvailable Players:");
                for (int i = 0; i < esportsPlayers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {esportsPlayers[i].Name} (Current: {esportsPlayers[i].TeamName})");
                }
                Console.Write("Select player number: ");
                int playerIndex = int.Parse(Console.ReadLine()) - 1;

                if (playerIndex < 0 || playerIndex >= esportsPlayers.Count) return;

                Console.WriteLine("\nAvailable Teams:");
                for (int i = 0; i < esportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {esportsTeams[i].Name}");
                }
                Console.Write("Select team number: ");
                int teamIndex = int.Parse(Console.ReadLine()) - 1;

                if (teamIndex >= 0 && teamIndex < esportsTeams.Count)
                {
                    var player = esportsPlayers[playerIndex];
                    var newTeam = esportsTeams[teamIndex];

                    // Remove from old team if not free agent
                    if (player.TeamName != "Free Agent")
                    {
                        var oldTeam = esportsTeams.FirstOrDefault(t => t.Name == player.TeamName);
                        oldTeam?.RemovePlayer(player.Name);
                    }

                    // Add to new team
                    newTeam.AddPlayer(player.Name);
                    player.TeamName = newTeam.Name;
                    Console.WriteLine($"✓ {player.Name} assigned to {newTeam.Name}");
                }
            }
            else if (type == "2")
            {
                if (sportsPlayers.Count == 0)
                {
                    Console.WriteLine("✗ No sports players available");
                    return;
                }
                if (sportsTeams.Count == 0)
                {
                    Console.WriteLine("✗ No sports teams available");
                    return;
                }

                Console.WriteLine("\nAvailable Players:");
                for (int i = 0; i < sportsPlayers.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {sportsPlayers[i].Name} (Current: {sportsPlayers[i].TeamName})");
                }
                Console.Write("Select player number: ");
                int playerIndex = int.Parse(Console.ReadLine()) - 1;

                if (playerIndex < 0 || playerIndex >= sportsPlayers.Count) return;

                Console.WriteLine("\nAvailable Teams:");
                for (int i = 0; i < sportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {sportsTeams[i].Name}");
                }
                Console.Write("Select team number: ");
                int teamIndex = int.Parse(Console.ReadLine()) - 1;

                if (teamIndex >= 0 && teamIndex < sportsTeams.Count)
                {
                    var player = sportsPlayers[playerIndex];
                    var newTeam = sportsTeams[teamIndex];

                    // Remove from old team if not free agent
                    if (player.TeamName != "Free Agent")
                    {
                        var oldTeam = sportsTeams.FirstOrDefault(t => t.Name == player.TeamName);
                        oldTeam?.RemovePlayer(player.Name);
                    }

                    // Add to new team
                    newTeam.AddPlayer(player.Name);
                    player.TeamName = newTeam.Name;
                    Console.WriteLine($"✓ {player.Name} assigned to {newTeam.Name}");
                }
            }
        }

        static void DeleteTeam()
        {
            Console.WriteLine("\n--- DELETE TEAM ---");
            Console.WriteLine("1. Delete eSports Team");
            Console.WriteLine("2. Delete Sports Team");
            Console.Write("Select type: ");
            string type = Console.ReadLine();

            if (type == "1")
            {
                if (esportsTeams.Count == 0)
                {
                    Console.WriteLine("✗ No eSports teams available");
                    return;
                }

                Console.WriteLine("\nAvailable eSports Teams:");
                for (int i = 0; i < esportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {esportsTeams[i].Name} ({esportsTeams[i].PlayerNames.Count} players)");
                }

                Console.Write("Select team number to delete: ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < esportsTeams.Count)
                {
                    var team = esportsTeams[index];

                    // Set all players in this team to Free Agent
                    foreach (var player in esportsPlayers.Where(p => p.TeamName == team.Name))
                    {
                        player.TeamName = "Free Agent";
                    }

                    esportsTeams.RemoveAt(index);
                    Console.WriteLine($"✓ Team {team.Name} deleted successfully (players set to Free Agent)");
                }
            }
            else if (type == "2")
            {
                if (sportsTeams.Count == 0)
                {
                    Console.WriteLine("✗ No sports teams available");
                    return;
                }

                Console.WriteLine("\nAvailable Sports Teams:");
                for (int i = 0; i < sportsTeams.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {sportsTeams[i].Name} ({sportsTeams[i].PlayerNames.Count} players)");
                }

                Console.Write("Select team number to delete: ");
                int index = int.Parse(Console.ReadLine()) - 1;

                if (index >= 0 && index < sportsTeams.Count)
                {
                    var team = sportsTeams[index];

                    // Set all players in this team to Free Agent
                    foreach (var player in sportsPlayers.Where(p => p.TeamName == team.Name))
                    {
                        player.TeamName = "Free Agent";
                    }

                    sportsTeams.RemoveAt(index);
                    Console.WriteLine($"✓ Team {team.Name} deleted successfully (players set to Free Agent)");
                }
            }
        }

        static void ViewAllTeams()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║                ALL TEAMS                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");

            Console.WriteLine("\n--- ESPORTS TEAMS ---");
            if (esportsTeams.Count == 0)
            {
                Console.WriteLine("  No eSports teams registered");
            }
            else
            {
                foreach (var team in esportsTeams)
                {
                    team.ShowTeam(esportsPlayers);
                }
            }

            Console.WriteLine("\n--- SPORTS TEAMS ---");
            if (sportsTeams.Count == 0)
            {
                Console.WriteLine("  No sports teams registered");
            }
            else
            {
                foreach (var team in sportsTeams)
                {
                    team.ShowTeam(sportsPlayers);
                }
            }
        }

        static void CreateTournamentAndSimulate()
        {
            if (esportsTeams.Count < 2)
            {
                Console.WriteLine("\n✗ You need at least 2 eSports teams");
                return;
            }

            Console.Write("\nTournament name: ");
            string tournamentName = Console.ReadLine();
            Console.Write("Game type (e.g., League of Legends, Valorant): ");
            string gameType = Console.ReadLine();

            var tournament = new Tournament<EsportsStats>(tournamentName, gameType);

            Console.WriteLine("\nSelect teams for tournament:");
            for (int i = 0; i < esportsTeams.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {esportsTeams[i].Name}");
            }

            Console.Write("\nHow many teams will participate? ");
            int numTeams = int.Parse(Console.ReadLine());

            List<Team<EsportsStats>> selectedTeams = new List<Team<EsportsStats>>();

            for (int i = 0; i < numTeams; i++)
            {
                Console.Write($"Select team #{i + 1}: ");
                int teamIndex = int.Parse(Console.ReadLine()) - 1;

                if (teamIndex >= 0 && teamIndex < esportsTeams.Count)
                {
                    var team = esportsTeams[teamIndex];
                    if (!selectedTeams.Contains(team))
                    {
                        tournament.RegisterParticipant(team);
                        selectedTeams.Add(team);
                    }
                    else
                    {
                        Console.WriteLine("✗ Team already selected, choose another");
                        i--;
                    }
                }
            }

            Console.WriteLine("\n--- SIMULATING MATCHES ---");
            for (int i = 0; i < selectedTeams.Count - 1; i++)
            {
                for (int j = i + 1; j < selectedTeams.Count; j++)
                {
                    tournament.SimulateMatch(selectedTeams[i], selectedTeams[j], esportsPlayers);
                    System.Threading.Thread.Sleep(500); // Small delay for readability
                }
            }

            tournament.ShowClassification();
        }

        static void ShowRanking()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║        GLOBAL PLAYER RANKINGS (LINQ)          ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");

            if (esportsPlayers.Count == 0)
            {
                Console.WriteLine("\n✗ No eSports players available");
                return;
            }

            var allPlayers = esportsPlayers
                .OrderByDescending(p => p.Stats.GetOverallScore())
                .Take(10);

            int rank = 1;
            foreach (var player in allPlayers)
            {
                Console.WriteLine($"\n  #{rank} - {player.Name}");
                Console.WriteLine($"       Score: {player.Stats.GetOverallScore():F2}");
                Console.WriteLine($"       Level: {player.Level}");
                Console.WriteLine($"       Team: {player.TeamName}");
                rank++;
            }

            // LINQ filters
            Console.WriteLine("\n--- TOP PLAYERS (Win Rate > 60%) ---");
            var topPlayers = esportsPlayers
                .Where(p => p.Stats.WinRate > 60)
                .OrderByDescending(p => p.Stats.WinRate);

            if (topPlayers.Any())
            {
                foreach (var player in topPlayers)
                {
                    Console.WriteLine($"  • {player.Name} - {player.Stats.WinRate}% WR");
                }
            }
            else
            {
                Console.WriteLine("  No players meet this criteria");
            }

            // Players by team
            Console.WriteLine("\n--- PLAYERS BY TEAM (LINQ GroupBy) ---");
            var groupedByTeam = esportsPlayers
                .GroupBy(p => p.TeamName)
                .OrderByDescending(g => g.Average(p => p.Stats.GetOverallScore()));

            foreach (var group in groupedByTeam)
            {
                Console.WriteLine($"\n  Team: {group.Key}");
                Console.WriteLine($"  Players: {group.Count()}");
                Console.WriteLine($"  Average Score: {group.Average(p => p.Stats.GetOverallScore()):F2}");
            }
        }

        static void ComparePlayers()
        {
            if (esportsPlayers.Count < 2)
            {
                Console.WriteLine("\n✗ You need at least 2 players");
                return;
            }

            Console.WriteLine("\n--- AVAILABLE PLAYERS ---");
            for (int i = 0; i < esportsPlayers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {esportsPlayers[i].Name} (Score: {esportsPlayers[i].Stats.GetOverallScore():F2})");
            }

            Console.Write("\nSelect first player (number): ");
            int idx1 = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Select second player (number): ");
            int idx2 = int.Parse(Console.ReadLine()) - 1;

            if (idx1 < 0 || idx1 >= esportsPlayers.Count || idx2 < 0 || idx2 >= esportsPlayers.Count)
            {
                Console.WriteLine("✗ Invalid selection");
                return;
            }

            var player1 = esportsPlayers[idx1];
            var player2 = esportsPlayers[idx2];

            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║              PLAYER COMPARISON                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");

            Console.WriteLine("\n--- PLAYER 1 ---");
            player1.ShowInfo();

            Console.WriteLine("\n--- PLAYER 2 ---");
            player2.ShowInfo();

            var winner = GenericMethods.CompareScores(player1.Stats, player2.Stats);
            var winnerPlayer = winner == player1.Stats ? player1 : player2;

            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine($"║   BEST SCORE: {winnerPlayer.Name.ToUpper()}");
            Console.WriteLine($"║     Score: {winner.GetOverallScore():F2}");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
        }

        static void SaveAllData()
        {
            DataManager.SaveAllData(esportsPlayers, sportsPlayers, esportsTeams, sportsTeams);
            Console.WriteLine("\n✓ All data saved successfully!");
        }
    }
}
