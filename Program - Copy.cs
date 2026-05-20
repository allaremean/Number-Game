using System;
using System.Collections.Generic;

public static class UIExtensions
{
    public static void Print(this string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static string PadCenter(this string text, int width)
    {
        if (text == null) return string.Empty;
        if (text.Length >= width) return text;
        int left = (width - text.Length) / 2;
        return text.PadLeft(text.Length + left).PadRight(width);
    }
}

class Player
{
    public string Name;
    public List<string[]> GuessHistory = new List<string[]>();
    public int TotalScore = 0;
    public double PercentageScore = 0;
}

class GameMode
{
    public string Name;
    public int Attempts;
    public bool AllowDuplicates;
    public bool Rollup;
    public int GuessCount;
    public string RangeDescription;
    public List<string> ValidPool;
}

class Program
{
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
        PrintLogo();
        int playerNum = GetPlayerCount();

        string difficulty = GetDifficulty();

        GameMode mode = GetGameMode(difficulty);

        Console.WriteLine($"\nGame Mode Selected: {mode.Name}");

        Player[] players = new Player[playerNum];

        for (int i = 0; i < players.Length; i++)
        {
            players[i] = new Player();

            Console.Write($"\nEnter Player {i + 1} Name: ");
            players[i].Name = Console.ReadLine();
        }

        for (int round = 1; round <= mode.Attempts; round++)
        {
            Console.WriteLine();
            $"========== ROUND {round} ==========".PadCenter(60).Print(ConsoleColor.Yellow);

            string[] winningNumbers =
                GetComputerGuesses(mode);

            foreach (Player player in players)
            {
                Console.WriteLine();
                $"{player.Name}'s Turn".Print(ConsoleColor.Cyan);

                string[] guesses =
                    GetUserGuesses(mode);

                player.GuessHistory.Add(guesses);

                int roundScore =
                    CalculateScore(
                        guesses,
                        winningNumbers);

                player.TotalScore += roundScore;
            }

            Console.WriteLine();
            "===== ROUND RESULTS =====".PadCenter(60).Print(ConsoleColor.Yellow);

            Console.Write("Winning Numbers: ".PadLeft(20));
            string.Join(" ", winningNumbers).Print(ConsoleColor.Green);

            foreach (Player player in players)
            {
                string[] latestGuesses =
                    player.GuessHistory[round - 1];

                int roundScore =
                    CalculateScore(
                        latestGuesses,
                        winningNumbers);

                Console.WriteLine(
                    $"\n{player.Name}");

                Console.WriteLine(
                    "Guesses: " +
                    string.Join(" ", latestGuesses));

                Console.WriteLine(
                    $"Round Score: {roundScore}");
            }
        }

        foreach (Player player in players)
        {
            int maxPossibleScore = mode.Attempts * mode.GuessCount;

            if (maxPossibleScore > 0)
            {
                player.PercentageScore = (player.TotalScore / (double)maxPossibleScore) * 100;
            }
        }

        Array.Sort(players,
            (a, b) =>
            b.TotalScore.CompareTo(a.TotalScore));

        DisplayLeaderboard(players);

        if (mode.Rollup)
        {
            HandleRollup(players, mode);
        }
    }

    static int GetPlayerCount()
    {
        while (true)
        {
            Console.Write(
                "How many players are playing (2-10): ");

            string value = Console.ReadLine();

            int playerNum;

            if (int.TryParse(value, out playerNum))
            {
                if (playerNum >= 2 &&
                    playerNum <= 10)
                {
                    return playerNum;
                }
            }

            Console.WriteLine(
                "Enter a valid number between 2 and 10.");
        }
    }

    static string GetDifficulty()
    {
        Console.WriteLine(
            "\nChoose Difficulty:" +
            "\n Easy   (5 Rounds, Numbers 1-50)" +
            "\n Medium (3 Rounds, Numbers 0-90)" +
            "\n Hard   (1 Round, Numbers 0-150)" +
            "\n Random");

        return Console.ReadLine();
    }

    static List<string> GetNumericPool(int min, int max)
    {
        List<string> pool = new List<string>();
        for (int i = min; i <= max; i++) pool.Add(i.ToString());
        return pool;
    }

    static GameMode GetGameMode(string difficulty)
    {
        Random random = new Random();

        if (difficulty.ToLower() == "random")
        {
            string[] modes = { "easy", "medium", "hard" };
            difficulty = modes[random.Next(modes.Length)];
            $"\nRandomly Selected: {difficulty}".Print(ConsoleColor.Magenta);
        }

        switch (difficulty.ToLower())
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

    static string[] GetUserGuesses(GameMode mode)
    {
        while (true)
        {
            Console.WriteLine();
            $"Enter {mode.GuessCount} {mode.RangeDescription}:".Print(ConsoleColor.Cyan);

            string input = Console.ReadLine()?.ToUpper() ?? "";
            string[] guesses = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (guesses.Length != mode.GuessCount)
            {
                $"Enter exactly {mode.GuessCount} items.".Print(ConsoleColor.Red);
                continue;
            }

            bool valid = true;

            for (int i = 0; i < guesses.Length; i++)
            {
                if (!mode.ValidPool.Contains(guesses[i]))
                {
                    $"Invalid input: '{guesses[i]}'. Must be {mode.RangeDescription}.".Print(ConsoleColor.Red);
                    valid = false;
                    break;
                }

                if (!mode.AllowDuplicates)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (guesses[i] == guesses[j])
                        {
                            "Duplicates not allowed.".Print(ConsoleColor.Red);
                            valid = false;
                            break;
                        }
                    }
                }
            }

            if (valid)
            {
                return guesses;
            }
        }
    }

    static string[] GetComputerGuesses(GameMode mode)
    {
        string[] computerArray = new string[mode.GuessCount];
        Random random = new Random();

        for (int i = 0; i < computerArray.Length; i++)
        {
            string value;
            do
            {
                value = mode.ValidPool[random.Next(mode.ValidPool.Count)];
            }
            while (!mode.AllowDuplicates && CheckDuplicate(computerArray, value, i));

            computerArray[i] = value;
        }

        return computerArray;
    }

    static bool CheckDuplicate(
        string[] array,
        string value,
        int currentIndex)
    {
        for (int i = 0;
             i < currentIndex;
             i++)
        {
            if (array[i] == value)
            {
                return true;
            }
        }

        return false;
    }

    static int CalculateScore(string[] userArray, string[] computerArray)
    {
        int score = 0;
        bool[] computerMatched = new bool[computerArray.Length];

        for (int i = 0; i < userArray.Length; i++)
        {
            for (int j = 0; j < computerArray.Length; j++)
            {
                if (!computerMatched[j] && userArray[i] == computerArray[j])
                {
                    score++;
                    computerMatched[j] = true;
                    break;
                }
            }
        }

        return score;
    }

    static void DisplayLeaderboard(Player[] players)
    {
        Console.WriteLine();
        "============================================================".Print(ConsoleColor.Cyan);
        "FINAL LEADERBOARD".PadCenter(60).Print(ConsoleColor.Yellow);
        "============================================================".Print(ConsoleColor.Cyan);

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"| {"Rank",-4} | {"Name",-15} | {"Score",-7} | {"Win %",-7} | {"Status",-11} |");
        Console.WriteLine(new string('-', 60));
        Console.ResetColor();

        for (int i = 0; i < players.Length; i++)
        {
            ConsoleColor rowColor = i == 0 ? ConsoleColor.Green : ConsoleColor.Gray;
            string status = i == 0 ? "WINNER" : "RUNNER UP";
            if (i > 2) status = "PARTICIPANT";

            Console.ForegroundColor = rowColor;
            Console.WriteLine($"| {i + 1,-4} | {players[i].Name,-15} | {players[i].TotalScore,-7} | {players[i].PercentageScore,-6:F1}% | {status,-11} |");
            
            for (int round = 0; round < players[i].GuessHistory.Count; round++)
            {
                Console.WriteLine($"      Round {round + 1}: " + string.Join(" ", players[i].GuessHistory[round]));
            }
            Console.WriteLine(new string('-', 60));
        }
        
        Console.ResetColor();
        "============================================================".Print(ConsoleColor.Cyan);
        Console.WriteLine();
    }

    static void HandleRollup(Player[] players, GameMode mode)
    {
        int highestScore = players[0].TotalScore;
        List<Player> tiedPlayers = new List<Player>();

        foreach (Player player in players)
        {
            if (player.TotalScore == highestScore)
            {
                tiedPlayers.Add(player);
            }
        }

        while (tiedPlayers.Count > 1)
        {
            Console.WriteLine("\n===== ROLLUP ROUND =====");
            string[] winningNumbers = GetComputerGuesses(mode);
            
            int[] roundScores = new int[tiedPlayers.Count];

            for (int i = 0; i < tiedPlayers.Count; i++)
            {
                Player player = tiedPlayers[i];
                Console.WriteLine($"\n{player.Name}'s Turn");
                string[] guesses = GetUserGuesses(mode);
                roundScores[i] = CalculateScore(guesses, winningNumbers);
            }

            Console.WriteLine("\nWinning Numbers: " + string.Join(" ", winningNumbers));
            
            int maxRoundScore = -1;
            for (int i = 0; i < tiedPlayers.Count; i++)
            {
                Console.WriteLine($"{tiedPlayers[i].Name}: {roundScores[i]}");
                if (roundScores[i] > maxRoundScore)
                {
                    maxRoundScore = roundScores[i];
                }
            }

            List<Player> nextTiedPlayers = new List<Player>();
            for (int i = 0; i < tiedPlayers.Count; i++)
            {
                if (roundScores[i] == maxRoundScore)
                {
                    nextTiedPlayers.Add(tiedPlayers[i]);
                }
            }

            if (nextTiedPlayers.Count == 1)
            {
                Console.WriteLine($"\nFINAL WINNER: {nextTiedPlayers[0].Name}");
                break;
            }
            else
            {
                Console.WriteLine("\nAnother tie! Rollup continues...");
                tiedPlayers = nextTiedPlayers;
            }
        }
    }
}