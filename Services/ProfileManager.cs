using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NumberGame.Models;

namespace NumberGame.Services
{
    public static class ProfileManager
    {
        private static readonly string DataDirectory = "Data";
        private static readonly string FilePath = Path.Combine(DataDirectory, "profiles.json");

        public static Dictionary<string, PlayerProfile> LoadProfiles()
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            if (!File.Exists(FilePath))
                return new Dictionary<string, PlayerProfile>();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<Dictionary<string, PlayerProfile>>(json) ?? new Dictionary<string, PlayerProfile>();
            }
            catch
            {
                return new Dictionary<string, PlayerProfile>();
            }
        }

        public static void SaveProfiles(Dictionary<string, PlayerProfile> profiles)
        {
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            string json = JsonSerializer.Serialize(profiles, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static PlayerProfile GetOrCreateProfile(string name)
        {
            var profiles = LoadProfiles();
            string normalized = name.Trim().ToLower();

            if (profiles.ContainsKey(normalized))
            {
                var profile = profiles[normalized];
                profile.LastSeen = DateTime.Now;
                SaveProfiles(profiles);
                return profile;
            }

            var newProfile = new PlayerProfile
            {
                NormalizedName = normalized,
                FirstSeen = DateTime.Now,
                LastSeen = DateTime.Now,
                TotalGamesPlayed = 0,
                TotalWins = 0,
                BestScore = 0,
                TotalScoreAllTime = 0
            };

            profiles[normalized] = newProfile;
            SaveProfiles(profiles);
            return newProfile;
        }

        public static void UpdateProfile(string name, bool isWinner, int score)
        {
            var profiles = LoadProfiles();
            string normalized = name.Trim().ToLower();

            if (profiles.ContainsKey(normalized))
            {
                var profile = profiles[normalized];
                profile.TotalGamesPlayed++;
                if (isWinner) profile.TotalWins++;
                if (score > profile.BestScore) profile.BestScore = score;
                profile.TotalScoreAllTime += score;
                profile.LastSeen = DateTime.Now;

                SaveProfiles(profiles);
            }
        }
    }
}
