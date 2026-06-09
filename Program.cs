using System;
using System.Collections.Generic;
using System.Linq;
using NumberGame.Models;
using NumberGame.Extensions;
using NumberGame.Services;

class Program
{
    static readonly Random Random = new Random();

    static void PrintLogo()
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

    static void Main()
    {
        while (true)
        {
            PrintLogo();
            Console.WriteLine("1. Play Game".PadCenter(60));
            Console.WriteLine("2. View History".PadCenter(60));
            Console.WriteLine("3. Exit".PadCenter(60));
            Console.Write("\nSelect an option: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1") PlayGame();
            else if (choice == "2") ViewHistory();
            else if (choice == "3") break;
        }
    }

    static void PlayGame()
    {
        Console.Clear();
        PrintLogo();

        int playerNum = GetPlayerCount();
        string difficulty = GetDifficulty();
        GameMode mode = GetGameMode(difficulty);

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

        DisplayLeaderboard(players, winningNumbers, mode);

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

    static void ViewHistory()
    {
        Console.Clear();
        PrintLogo();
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

        Console.WriteLine($"Your all-time personal best score is {bestScore}");
        Console.Write("\nInput 'Yes' if you want to view the details of your all-time personal best score: ");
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

    static int GetPlayerCount()
    {
        while (true)
        {
            Console.Write("How many players are playing (2-10): ");
            if (int.TryParse(Console.ReadLine(), out int playerNum) && playerNum >= 2 && playerNum <= 10)
                return playerNum;

            "Enter a valid number between 2 and 10.".Print(ConsoleColor.Red);
        }
    }

    static string GetDifficulty()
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

    static List<string> GetNumericPool(int min, int max)
    {
        List<string> pool = new List<string>();
        for (int i = min; i <= max; i++) pool.Add(i.ToString());
        return pool;
    }

    static GameMode GetGameMode(string difficulty)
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
                    AllowDuplicates = true,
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

    static string[] GetUserGuesses(GameMode mode, HashSet<string> previousGuesses)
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

                
                if (!mode.AllowDuplicates && HasDuplicate(guesses, guesses[i], i))
                {
                    $"'{guesses[i]}' appears more than once in your current guess.".Print(ConsoleColor.Red);
                    valid = false;
                    break;
                }
            }

            if (valid) return guesses;
        }
    }

    static bool HasDuplicate(string[] array, string value, int upToIndex)
    {
        for (int i = 0; i < upToIndex; i++)
            if (array[i] == value) return true;
        return false;
    }

    static string[] GetComputerGuesses(GameMode mode)
    {
        string[] result = new string[mode.GuessCount];

        for (int i = 0; i < result.Length; i++)
        {
            string value;
            do
            {
                value = mode.ValidPool[Random.Next(mode.ValidPool.Count)];
            }
            while (!mode.AllowDuplicates && HasDuplicate(result, value, i));

            result[i] = value;
        }

        return result;
    }

    static int CalculateScore(string[] guesses, string[] winningNumbers)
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

    static void DisplayLeaderboard(Player[] players, string[] winningNumbers, GameMode mode)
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

            
            for (int a = 0; a < player.GuessHistory.Count; a++)
            {
                string[] attempt = player.GuessHistory[a];
                int attemptScore = CalculateScore(attempt, winningNumbers);
                Console.WriteLine($"|      Attempt {a + 1}: {string.Join(" ", attempt),-35} Score: {attemptScore,-3} |");
            }

            Console.ForegroundColor = rowColor;
            Console.WriteLine(divider);
        }

        Console.ResetColor();
        Console.WriteLine();
    }

    static void HandleRollup(Player[] players, GameMode mode)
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