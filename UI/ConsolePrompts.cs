using System;
using System.Collections.Generic;
using NumberGame.Models;
using NumberGame.Extensions;

namespace NumberGame.UI
{
    public static class ConsolePrompts
    {
        private static readonly Random Random = new Random();

        public static int GetPlayerCount()
        {
            while (true)
            {
                Console.Write("How many players are playing (2-10): ");
                if (int.TryParse(Console.ReadLine(), out int playerNum) && playerNum >= 2 && playerNum <= 10)
                    return playerNum;

                "Enter a valid number between 2 and 10.".Print(ConsoleColor.Red);
            }
        }

        public static string GetDifficulty()
        {
            string[] valid = { "easy", "medium", "hard", "random" };
            while (true)
            {
                Console.WriteLine(
                    "\nChoose Difficulty:" +
                    "\n Easy   (5 Attempts, Numbers 1-50,  find 4)" +
                    "\n Medium (3 Attempts, Numbers 0-90,  find 5)" +
                    "\n Hard   (1 Attempt,  Numbers 0-150, find 6)" +
                    "\n Random");

                string input = Console.ReadLine()?.ToLower().Trim() ?? "";
                if (Array.Exists(valid, d => d == input)) return input;

                "Invalid choice. Please enter Easy, Medium, Hard, or Random.".Print(ConsoleColor.Red);
            }
        }

        private static List<string> GetNumericPool(int min, int max)
        {
            List<string> pool = new List<string>();
            for (int i = min; i <= max; i++) pool.Add(i.ToString());
            return pool;
        }

        public static GameMode GetGameMode(string difficulty)
        {
            if (difficulty == "random")
            {
                string[] modes = { "easy", "medium", "hard" };
                difficulty = modes[Random.Next(modes.Length)];
                $"\nRandomly Selected: {difficulty}".Print(ConsoleColor.Magenta);
            }

            switch (difficulty)
            {
                case "easy":
                    return new GameMode
                    {
                        Name = "Easy",
                        Attempts = 5,
                        AllowDuplicates = false,
                        Rollup = false,
                        GuessCount = 4,
                        RangeDescription = "numbers between 1 and 50",
                        ValidPool = GetNumericPool(1, 50)
                    };
                case "medium":
                    return new GameMode
                    {
                        Name = "Medium",
                        Attempts = 3,
                        AllowDuplicates = false,
                        Rollup = true,
                        GuessCount = 5,
                        RangeDescription = "numbers between 0 and 90",
                        ValidPool = GetNumericPool(0, 90)
                    };
                default:
                    return new GameMode
                    {
                        Name = "Hard",
                        Attempts = 1,
                        AllowDuplicates = false,
                        Rollup = true,
                        GuessCount = 6,
                        RangeDescription = "numbers between 0 and 150",
                        ValidPool = GetNumericPool(0, 150)
                    };
            }
        }
    }
}
