using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    [Serializable]
    public class EsportsStats : IStats
    {
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public double WinRate { get; set; }

        public double GetOverallScore()
        {
            double kda = Deaths == 0 ? Kills + Assists : (Kills + Assists) / (double)Deaths;
            return (kda * 0.6) + (WinRate * 0.4);
        }

        public void Display()
        {
            Console.WriteLine($"    K/D/A: {Kills}/{Deaths}/{Assists} | Win Rate: {WinRate:F1}% | KDA: {GetOverallScore():F2}");
        }
    }
}
