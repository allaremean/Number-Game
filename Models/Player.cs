using System.Collections.Generic;

namespace NumberGame.Models
{
    public class Player
    {
        public string Name { get; set; }
        public List<string[]> GuessHistory { get; } = new List<string[]>();
        public HashSet<string> AllGuessedNumbers { get; } = new HashSet<string>();
        public HashSet<string> CorrectlyFound { get; } = new HashSet<string>();
        public double PercentageScore { get; set; }
    }
}
