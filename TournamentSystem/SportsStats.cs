using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    [Serializable]
    public class SportsStats : IStats
    {
        public int Goals { get; set; }
        public int Matches { get; set; }
        public int Wins { get; set; }
        public double AverageRating { get; set; }

        public double GetOverallScore()
        {
            double winRate = Matches == 0 ? 0 : (Wins / (double)Matches) * 100;
            return (winRate * 0.5) + (AverageRating * 10 * 0.3) + (Goals * 0.2);
        }

        public void Display()
        {
            Console.WriteLine($"    Goals: {Goals} | Matches: {Matches} | Wins: {Wins} | Rating: {AverageRating:F1}");
        }
    }
}
