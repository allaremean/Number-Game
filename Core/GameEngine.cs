using System;
using System.Collections.Generic;
using System.Linq;
using NumberGame.Models;
using NumberGame.Extensions;
using NumberGame.Services;
using NumberGame.UI;

namespace NumberGame.Core
{
    public static class GameEngine
    {
        private static readonly Random Random = new Random();

        public static void PlayGame()
        {
            Console.Clear();
            UIManager.PrintLogo();

            int playerNum = ConsolePrompts.GetPlayerCount();
            string difficulty = ConsolePrompts.GetDifficulty();
            GameMode mode = ConsolePrompts.GetGameMode(difficulty);

            Console.WriteLine($"\nGame Mode Selected: {mode.Name}");
            Console.WriteLine($"Find {mode.GuessCount} {mode.RangeDescription}");
            Console.WriteLine($"You have {mode.Attempts} attempts each.\n");

            Player[] players = new Player[playerNum];
            HashSet<string> enteredNames = new HashSet<string>();

            for (int i = 0; i < players.Length; i++)
            {
                players[i] = new Player();
                
                while (true)
                {
                    Console.Write($"Enter Player {i + 1} Name: ");
                    string inputName = Console.ReadLine()?.Trim() ?? "Unknown";
                    
                    if (string.IsNullOrWhiteSpace(inputName))
                    {
                        "Name cannot be empty.".Print(ConsoleColor.Red);
                        continue;
                    }

                    string normalized = inputName.ToLower();

                    if (enteredNames.Contains(normalized))
                    {
                        $"The name '{inputName}' (or a variation of it) is already taken in this game. Please choose another.".Print(ConsoleColor.Red);
                        continue;
                    }

                    enteredNames.Add(normalized);
                    players[i].Name = inputName;
                    break;
                }
                
                
                ProfileManager.GetOrCreateProfile(players[i].Name);
                $"{players[i].Name}'s profile loaded.".Print(ConsoleColor.DarkGray);
            }

            
            string[] winningNumbers = GetComputerGuesses(mode);

            for (int attempt = 1; attempt <= mode.Attempts; attempt++)
            {
                Console.WriteLine();
                $"========== ATTEMPT {attempt} of {mode.Attempts} ==========".PadCenter(60).Print(ConsoleColor.Yellow);

                foreach (Player player in players)
                {
                    Console.WriteLine();
                    $"{player.Name}'s Turn".Print(ConsoleColor.Cyan);

                    if (player.AllGuessedNumbers.Count > 0)
                    {
                        Console.Write("Your previous guesses: ");
                        string.Join(" ", player.AllGuessedNumbers).Print(ConsoleColor.DarkGray);
                    }

                    string[] guesses = GetUserGuesses(mode, player.AllGuessedNumbers);
                    player.GuessHistory.Add(guesses);

                    foreach (string guess in guesses)
                    {
                        player.AllGuessedNumbers.Add(guess);

                        if (winningNumbers.Contains(guess))
                        {
                            player.CorrectlyFound.Add(guess);
                        }
                    }
                }
            }

            
            foreach (Player player in players)
            {
                player.PercentageScore = (player.CorrectlyFound.Count / (double)mode.MaxPossibleScore) * 100;
            }

           
            Array.Sort(players, (a, b) => b.CorrectlyFound.Count.CompareTo(a.CorrectlyFound.Count));

            UIManager.DisplayLeaderboard(players, winningNumbers, mode);

            if (mode.Rollup)
            {
                HandleRollup(players, mode);
            }

            
            Console.WriteLine();
            "===== CAREER SUMMARIES =====".PadCenter(60).Print(ConsoleColor.Yellow);

            GameRecord record = new GameRecord
            {
                GameId = Guid.NewGuid(),
                Timestamp = DateTime.Now,
                WinningNumbers = winningNumbers
            };

            for (int i = 0; i < players.Length; i++)
            {
                Player p = players[i];
                bool isWinner = (i == 0); 
                int finalScore = p.CorrectlyFound.Count;

                ProfileManager.UpdateProfile(p.Name, isWinner, finalScore);
                PlayerProfile profile = ProfileManager.GetOrCreateProfile(p.Name);

                Console.WriteLine($"\nProfile: {profile.NormalizedName}");
                Console.WriteLine($"  Total Games Played: {profile.TotalGamesPlayed}");
                Console.WriteLine($"  Total Wins: {profile.TotalWins}");
                Console.WriteLine($"  Best Score: {profile.BestScore}");
                Console.WriteLine($"  Avg Score: {profile.AverageScore:F1}");
                Console.WriteLine($"  Active Since: {profile.FirstSeen.ToShortDateString()}");

                
                record.PlayerResults[profile.NormalizedName] = new PlayerRoundResult
                {
                    Guesses = p.GuessHistory,
                    FinalScore = finalScore
                };
            }

            HistoryManager.LogGame(record);

            Console.WriteLine("\nPress Enter to return to Main Menu...");
            Console.ReadLine();
        }

        public static int CalculateScore(string[] guesses, string[] winningNumbers)
        {
            int score = 0;
            bool[] matched = new bool[winningNumbers.Length];

            foreach (string guess in guesses)
            {
                for (int j = 0; j < winningNumbers.Length; j++)
                {
                    if (!matched[j] && guess == winningNumbers[j])
                    {
                        score++;
                        matched[j] = true;
                        break;
                    }
                }
            }

            return score;
        }

        private static string[] GetUserGuesses(GameMode mode, HashSet<string> previousGuesses)
        {
            
            List<string> availablePool = mode.ValidPool
                .Where(n => !previousGuesses.Contains(n))
                .ToList();

            int availableCount = availablePool.Count;
            int guessCount = Math.Min(mode.GuessCount, availableCount);

            while (true)
            {
                Console.WriteLine();
                $"Enter {guessCount} {mode.RangeDescription} (cannot repeat previous guesses):".Print(ConsoleColor.Cyan);

                string input = Console.ReadLine() ?? "";
                string[] guesses = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (guesses.Length != guessCount)
                {
                    $"Enter exactly {guessCount} numbers.".Print(ConsoleColor.Red);
                    continue;
                }

                bool valid = true;

                for (int i = 0; i < guesses.Length; i++)
                {
                    
                    if (!mode.ValidPool.Contains(guesses[i]))
                    {
                        $"'{guesses[i]}' is not a valid number. Must be {mode.RangeDescription}.".Print(ConsoleColor.Red);
                        valid = false;
                        break;
                    }

                    
                    if (previousGuesses.Contains(guesses[i]))
                    {
                        $"'{guesses[i]}' was already guessed in a previous attempt.".Print(ConsoleColor.Red);
                        valid = false;
                        break;
                    }

                    
                    if (HasDuplicate(guesses, guesses[i], i))
                    {
                        $"'{guesses[i]}' appears more than once in your current guess.".Print(ConsoleColor.Red);
                        valid = false;
                        break;
                    }
                }

                if (valid) return guesses;
            }
        }

        private static bool HasDuplicate(string[] array, string value, int upToIndex)
        {
            for (int i = 0; i < upToIndex; i++)
                if (array[i] == value) return true;
            return false;
        }

        private static string[] GetComputerGuesses(GameMode mode)
        {
            string[] result = new string[mode.GuessCount];

            for (int i = 0; i < result.Length; i++)
            {
                string value;
                do
                {
                    value = mode.ValidPool[Random.Next(mode.ValidPool.Count)];
                }
                while (HasDuplicate(result, value, i));

                result[i] = value;
            }

            return result;
        }

        private static void HandleRollup(Player[] players, GameMode mode)
        {
            int highestScore = players[0].CorrectlyFound.Count;
            List<Player> tiedPlayers = players
                .Where(p => p.CorrectlyFound.Count == highestScore)
                .ToList();

            while (tiedPlayers.Count > 1)
            {
                Console.WriteLine();
                "===== ROLLUP ROUND =====".Print(ConsoleColor.Yellow);

                string[] winningNumbers = GetComputerGuesses(mode);
                int[] roundScores = new int[tiedPlayers.Count];

                for (int i = 0; i < tiedPlayers.Count; i++)
                {
                    Player player = tiedPlayers[i];
                    $"\n{player.Name}'s Turn".Print(ConsoleColor.Cyan);

                    
                    string[] guesses = GetUserGuesses(mode, new HashSet<string>());
                    player.GuessHistory.Add(guesses);

                    foreach (string guess in guesses)
                    {
                        player.AllGuessedNumbers.Add(guess);
                        if (winningNumbers.Contains(guess))
                        {
                            player.CorrectlyFound.Add(guess);
                        }
                    }

                    roundScores[i] = CalculateScore(guesses, winningNumbers);
                }

                Console.Write("\nWinning Numbers: ");
                string.Join(" ", winningNumbers).Print(ConsoleColor.Green);

                int maxRoundScore = roundScores.Max();

                for (int i = 0; i < tiedPlayers.Count; i++)
                    Console.WriteLine($"{tiedPlayers[i].Name}: {roundScores[i]}");

                List<Player> nextTied = tiedPlayers
                    .Where((p, i) => roundScores[i] == maxRoundScore)
                    .ToList();

                if (nextTied.Count == 1)
                {
                    Console.WriteLine();
                    $"FINAL WINNER: {nextTied[0].Name}".Print(ConsoleColor.Green);
                    
                    int winnerIndex = Array.IndexOf(players, nextTied[0]);
                    if (winnerIndex > 0)
                    {
                        var temp = players[0];
                        players[0] = players[winnerIndex];
                        players[winnerIndex] = temp;
                    }
                    break;
                }

                "Another tie! Rollup continues...".Print(ConsoleColor.Yellow);
                tiedPlayers = nextTied;
            }
        }
    }
}
