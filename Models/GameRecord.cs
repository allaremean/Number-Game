using System;
using System.Collections.Generic;

namespace NumberGame.Models
{
    public class PlayerRoundResult
    {
        public List<string[]> Guesses { get; set; } = new List<string[]>();
        public int FinalScore { get; set; }
    }

    public class GameRecord
    {
        public Guid GameId { get; set; }
        public DateTime Timestamp { get; set; }
        public string[] WinningNumbers { get; set; } = Array.Empty<string>();
        
        public Dictionary<string, PlayerRoundResult> PlayerResults { get; set; } = new Dictionary<string, PlayerRoundResult>();
    }
}
