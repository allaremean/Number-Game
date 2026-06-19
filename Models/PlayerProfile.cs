using System;

namespace NumberGame.Models
{
    public class PlayerProfile
    {
        public string NormalizedName { get; set; } = string.Empty;
        public int TotalGamesPlayed { get; set; }
        public int TotalWins { get; set; }
        public int BestScore { get; set; }
        public int TotalScoreAllTime { get; set; }
        public double AverageScore => TotalGamesPlayed == 0 ? 0 : (double)TotalScoreAllTime / TotalGamesPlayed;
        public DateTime FirstSeen { get; set; }
        public DateTime LastSeen { get; set; }
    }
}
