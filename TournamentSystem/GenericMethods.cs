using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    public static class GenericMethods
    {
        public static T CompareScores<T>(T a, T b) where T : IStats
        {
            return a.GetOverallScore() > b.GetOverallScore() ? a : b;
        }

        public static double CalculateAverage<T>(List<T> list) where T : IStats
        {
            if (list.Count == 0) return 0;
            return list.Average(item => item.GetOverallScore());
        }

        public static void PrintDetails<T>(T item)
        {
            Console.WriteLine($"\n{item}");
        }
    }
}
