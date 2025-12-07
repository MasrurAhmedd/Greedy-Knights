using System.Collections.Generic;
using System.Linq;

namespace MASRUR
{
    public static class Leaderboard
    {
        private static List<(string Name, int Score)> entries = new List<(string, int)>();

        public static void AddEntry(string name, int score)
        {
            entries.Add((name, score));
            entries = entries.OrderByDescending(e => e.Score).Take(10).ToList();
        }

        public static List<(string Name, int Score)> GetTop() => new List<(string, int)>(entries);
    }
}