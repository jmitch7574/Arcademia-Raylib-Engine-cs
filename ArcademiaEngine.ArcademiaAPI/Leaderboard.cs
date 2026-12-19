using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;

using Arcademia.Leaderboards;

using ArcademiaEngine.Core;

namespace ArcademiaEngine.ArcademiaAPI;

public static class Leaderboard
{
    static Leaderboard()
    {
    }

    public struct Entry
    {
        public int Seed { get; set; }
        public int Score { get; set; }
    }

    public struct EntryResponse
    {
        public int Seed { get; set; }
        public int Score { get; set; }
        public string? Name { get; set; }
    }

    public static void Configure()
    {
#if ARCADEMIA
        ArcademiaLeaderboards.Configure(new ArcademiaSettings
        {
            apiBase = "https://manager.arcademia.ac",
            apiKey = "YOUR_LEADERBOARD_KEY_HERE",
        });

        ConfirmConnection();
#endif
    }

    public static async void ConfirmConnection()
    {
        PingResult result = await ArcademiaLeaderboards.PingAsync();

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA LEADERBOARD API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA LEADERBOARD API: {result.ToString()}");
        }
    }

    public static async void UploadScore(int score, int seed)
    {
#if ARCADEMIA
        Entry entry = new()
        {
            Seed = seed,
            Score = score
        };

        var result = await ArcademiaLeaderboards.SubmitScoreAsync("letter-scramblers-daily-challenge", score, "LOCAL", JsonSerializer.Serialize(entry));

        if (!result.Success)
        {
            Inspector.Error($"ARCADEMIA LEADERBOARD API: {result.ToString()}");
        }
        else
        {
            Inspector.Log($"ARCADEMIA LEADERBOARD API: {result.ToString()}");
        }
#endif
    }

    public static async Task<List<EntryResponse>> GetScoresForSeed(int seed)
    {
#if ARCADEMIA
        ScoresResult result = await ArcademiaLeaderboards.GetScoresAsync("letter-scramblers-daily-challenge", new ScoreQuery().EveryScore());

        // Pre-allocate.
        List<EntryResponse> entries = new(result.Scores.Count());

        // Match seed using string, avoid expensive deserialization.
        string seedToken = $"\"Seed\": {seed}";

        foreach (BoardScore bs in result.Scores)
        {
            if (string.IsNullOrEmpty(bs.Metadata))
                continue;

            // Fast string check.
            if (!bs.Metadata.Contains(seedToken))
                continue;

            EntryResponse entry = JsonSerializer.Deserialize<EntryResponse>(bs.Metadata);
            if (entry.Seed == seed)
            {
                entry.Name = bs.PlayerName;
                entries.Add(entry);
            }
        }

        return entries;
#endif
        return [];
    }
}
