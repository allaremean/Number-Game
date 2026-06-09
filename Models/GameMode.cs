using System.Collections.Generic;

namespace NumberGame.Models
{
    public class GameMode
    {
        public string Name { get; set; }
        public int Attempts { get; set; }
        public bool AllowDuplicates { get; set; }
        public bool Rollup { get; set; }
        public int GuessCount { get; set; }
        public string RangeDescription { get; set; }
        public List<string> ValidPool { get; set; }
        public int MaxPossibleScore => GuessCount;
    }
}
