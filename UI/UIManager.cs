using System;
using NumberGame.Models;
using NumberGame.Extensions;

namespace NumberGame.UI
{
    public static class UIManager
    {
        public static void PrintLogo()
        {
            Console.Clear();
            Console.WriteLine();
            @"  _   _                 _                  _____                     ".Print(ConsoleColor.Magenta);
            @" | \ | |               | |                |  __ \                    ".Print(ConsoleColor.Magenta);
            @" |  \| |_   _ _ __ ___ | |__   ___ _ __   | |  \/_   _  ___  ___ ___ ".Print(ConsoleColor.Magenta);
            @" | . ` | | | | '_ ` _ \| '_ \ / _ \ '__|  | | __| | | |/ _ \/ __/ __|".Print(ConsoleColor.Magenta);
            @" | |\  | |_| | | | | | | |_) |  __/ |     | |_\ \ |_| |  __/\__ \__ \".Print(ConsoleColor.Magenta);
            @" \_| \_/\__,_|_| |_| |_|_.__/ \___|_|      \____/\__,_|\___||___/___/".Print(ConsoleColor.Magenta);
            Console.WriteLine();
            "Welcome to the Number Guessing Game!".PadCenter(60).Print(ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public static void DisplayLeaderboard(Player[] players, string[] winningNumbers, GameMode mode)
        {
            Console.WriteLine();
            "============================================================".Print(ConsoleColor.Cyan);
            "FINAL LEADERBOARD".PadCenter(60).Print(ConsoleColor.Yellow);
            "============================================================".Print(ConsoleColor.Cyan);

            Console.WriteLine($"\nWinning Numbers: {string.Join("  ", winningNumbers)}\n");

            
            string header = $"| {"Rank",-4} | {"Name",-15} | {"Found",-7} | {"Out Of",-6} | {"Score %",-7} | {"Status",-11} |";
            string divider = new string('-', header.Length);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(divider);
            Console.WriteLine(header);
            Console.WriteLine(divider);
            Console.ResetColor();

            for (int i = 0; i < players.Length; i++)
            {
                Player player = players[i];
                ConsoleColor rowColor = i == 0 ? ConsoleColor.Green : ConsoleColor.Gray;

                string status = i == 0 ? "WINNER"
                              : i <= 2 ? "RUNNER UP"
                              : "PARTICIPANT";

                Console.ForegroundColor = rowColor;
                Console.WriteLine(
                    $"| {i + 1,-4} | {player.Name,-15} | {player.CorrectlyFound.Count,-7} | {mode.MaxPossibleScore,-6} | {player.PercentageScore,-6:F1}% | {status,-11} |");

                // Attempt breakdown
                for (int a = 0; a < player.GuessHistory.Count; a++)
                {
                    string[] attempt = player.GuessHistory[a];
                    int attemptScore = NumberGame.Core.GameEngine.CalculateScore(attempt, winningNumbers);
                    Console.WriteLine($"|      Attempt {a + 1}: {string.Join(" ", attempt),-35} Score: {attemptScore,-3} |");
                }

                Console.ForegroundColor = rowColor;
                Console.WriteLine(divider);
            }

            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
