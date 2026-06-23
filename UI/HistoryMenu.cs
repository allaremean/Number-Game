using System;
using System.Linq;
using NumberGame.Services;
using NumberGame.Extensions;

namespace NumberGame.UI
{
    public static class HistoryMenu
    {
        public static void ViewHistory()
        {
            Console.Clear();
            UIManager.PrintLogo();
            "===== HISTORY MENU =====".PadCenter(60).Print(ConsoleColor.Yellow);

            Console.Write("Enter your Player Name: ");
            string name = (Console.ReadLine() ?? "").Trim().ToLower();

            var allHistory = HistoryManager.LoadHistory();
            var userHistory = allHistory.Where(g => g.PlayerResults.ContainsKey(name)).ToList();
            var allTimeUserHistory = userHistory.ToList();

            if (userHistory.Count == 0)
            {
                $"No history found for '{name}'.".Print(ConsoleColor.Red);
                Console.WriteLine("\nPress Enter to return to Main Menu...");
                Console.ReadLine();
                return;
            }

            Console.Write("Filter by Date (YYYY-MM-DD) or press Enter for all: ");
            string dateFilter = (Console.ReadLine() ?? "").Trim();
            
            if (!string.IsNullOrEmpty(dateFilter))
            {
                if (DateTime.TryParse(dateFilter, out DateTime filterDate))
                {
                    userHistory = userHistory.Where(g => g.Timestamp.Date == filterDate.Date).ToList();
                }
                else
                {
                    "Invalid date format entered.".Print(ConsoleColor.Red);
                    Console.WriteLine("\nPress Enter to return to Main Menu...");
                    Console.ReadLine();
                    return;
                }
            }

            if (userHistory.Count == 0)
            {
                "No games found for that date.".Print(ConsoleColor.Red);
                Console.WriteLine("\nPress Enter to return to Main Menu...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nFound {userHistory.Count} game(s).");
            
            foreach (var game in userHistory)
            {
                var pResult = game.PlayerResults[name];
                Console.WriteLine($"  - {game.Timestamp}: Score = {pResult.FinalScore} (Out of {game.WinningNumbers.Length})");
            }
            Console.WriteLine();
            
            
            var bestGame = allTimeUserHistory.OrderByDescending(g => g.PlayerResults[name].FinalScore).First();
            int bestScore = bestGame.PlayerResults[name].FinalScore;

            Console.WriteLine($"Your all-time personal best score is: {bestScore}");
            Console.Write("\nInput 'Yes' if you want to view the details of your all time personal best score: ");
            if (Console.ReadLine()?.ToUpper() == "YES")
            {
                Console.WriteLine($"\nGame Played On: {bestGame.Timestamp}");
                Console.Write("Winning Numbers: ");
                string.Join(" ", bestGame.WinningNumbers).Print(ConsoleColor.Green);
                Console.WriteLine();

                var result = bestGame.PlayerResults[name];
                Console.WriteLine($"Final Score: {result.FinalScore}");
                for (int i = 0; i < result.Guesses.Count; i++)
                {
                    Console.WriteLine($"Attempt {i + 1}: {string.Join(" ", result.Guesses[i])}");
                }
            }
            else "That was not a Yes, clearly you don't want it so never mind then.".Print(ConsoleColor.Red);

            Console.WriteLine("\nPress Enter to return to Main Menu...");
            Console.ReadLine();
        }
    }
}
