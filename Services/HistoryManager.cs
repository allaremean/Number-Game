using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NumberGame.Models;

namespace NumberGame.Services
{
    public static class HistoryManager
    {
        private static readonly string DataDirectory = "Data";
        private static readonly string FilePath = Path.Combine(DataDirectory, "game_history.json");

        public static List<GameRecord> LoadHistory()
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            if (!File.Exists(FilePath))
                return new List<GameRecord>();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<GameRecord>>(json) ?? new List<GameRecord>();
            }
            catch
            {
                return new List<GameRecord>();
            }
        }

        public static void SaveHistory(List<GameRecord> history)
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            string json = JsonSerializer.Serialize(history, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static void LogGame(GameRecord record)
        {
            var history = LoadHistory();
            history.Add(record);
            SaveHistory(history);
        }
    }
}
