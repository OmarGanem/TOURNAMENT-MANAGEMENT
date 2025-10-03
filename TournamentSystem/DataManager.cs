using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    public static class DataManager
    {
        private const string EsportsPlayersFile = "esports_players.json";
        private const string SportsPlayersFile = "sports_players.json";
        private const string EsportsTeamsFile = "esports_teams.json";
        private const string SportsTeamsFile = "sports_teams.json"; 

        // Save eSports Players
        public static void SaveEsportsPlayers(List<Player<EsportsStats>> players)
        {
            try
            {
                string json = JsonConvert.SerializeObject(players, Formatting.Indented);
                File.WriteAllText(EsportsPlayersFile, json);
                Console.WriteLine("✓ eSports players saved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error saving eSports players: {ex.Message}");
            }
        }

        // Load eSports Players
        public static List<Player<EsportsStats>> LoadEsportsPlayers()
        {
            try
            {
                if (File.Exists(EsportsPlayersFile))
                {
                    string json = File.ReadAllText(EsportsPlayersFile);
                    var players = JsonConvert.DeserializeObject<List<Player<EsportsStats>>>(json);
                    return players ?? new List<Player<EsportsStats>>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error loading eSports players: {ex.Message}");
            }
            return new List<Player<EsportsStats>>();
        }

        // Save Sports Players
        public static void SaveSportsPlayers(List<Player<SportsStats>> players)
        {
            try
            {
                string json = JsonConvert.SerializeObject(players, Formatting.Indented);
                File.WriteAllText(SportsPlayersFile, json);
                Console.WriteLine("✓ Sports players saved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error saving sports players: {ex.Message}");
            }
        }

        // Load Sports Players
        public static List<Player<SportsStats>> LoadSportsPlayers()
        {
            try
            {
                if (File.Exists(SportsPlayersFile))
                {
                    string json = File.ReadAllText(SportsPlayersFile);
                    var players = JsonConvert.DeserializeObject<List<Player<SportsStats>>>(json);
                    return players ?? new List<Player<SportsStats>>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error loading sports players: {ex.Message}");
            }
            return new List<Player<SportsStats>>();
        }

        // Save eSports Teams
        public static void SaveEsportsTeams(List<Team<EsportsStats>> teams)
        {
            try
            {
                string json = JsonConvert.SerializeObject(teams, Formatting.Indented);
                File.WriteAllText(EsportsTeamsFile, json);
                Console.WriteLine("✓ eSports teams saved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error saving eSports teams: {ex.Message}");
            }
        }

        // Load eSports Teams
        public static List<Team<EsportsStats>> LoadEsportsTeams()
        {
            try
            {
                if (File.Exists(EsportsTeamsFile))
                {
                    string json = File.ReadAllText(EsportsTeamsFile);
                    var teams = JsonConvert.DeserializeObject<List<Team<EsportsStats>>>(json);
                    return teams ?? new List<Team<EsportsStats>>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error loading eSports teams: {ex.Message}");
            }
            return new List<Team<EsportsStats>>();
        }

        // Save Sports Teams
        public static void SaveSportsTeams(List<Team<SportsStats>> teams)
        {
            try
            {
                string json = JsonConvert.SerializeObject(teams, Formatting.Indented);
                File.WriteAllText(SportsTeamsFile, json);
                Console.WriteLine("✓ Sports teams saved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error saving sports teams: {ex.Message}");
            }
        }

        // Load Sports Teams
        public static List<Team<SportsStats>> LoadSportsTeams()
        {
            try
            {
                if (File.Exists(SportsTeamsFile))
                {
                    string json = File.ReadAllText(SportsTeamsFile);
                    var teams = JsonConvert.DeserializeObject<List<Team<SportsStats>>>(json);
                    return teams ?? new List<Team<SportsStats>>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error loading sports teams: {ex.Message}");
            }
            return new List<Team<SportsStats>>();
        }

        // Save all data
        public static void SaveAllData(List<Player<EsportsStats>> esportsPlayers,
                                      List<Player<SportsStats>> sportsPlayers,
                                      List<Team<EsportsStats>> esportsTeams,
                                      List<Team<SportsStats>> sportsTeams)
        {
            Console.WriteLine("\n--- Saving all data ---");
            SaveEsportsPlayers(esportsPlayers);
            SaveSportsPlayers(sportsPlayers);
            SaveEsportsTeams(esportsTeams);
            SaveSportsTeams(sportsTeams);
        }
    }
}