using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>What was picked on the menu, carried into the game scene.</summary>
    public static class MatchSettings
    {
        private const string BestTimeKey = "BestTime";

        public const string MenuScene = "MainMenu";
        public const string GameScene = "GameScene";

        public static MatchMode Mode = MatchMode.VersusComputer;
        public static BotLevel Level = BotLevel.Normal;

        public static string OpponentName =>
            Mode == MatchMode.VersusComputer ? "Computer" : "Player 2";

        /// <summary>Longest time survived against the computer, in seconds.</summary>
        public static float BestTime => PlayerPrefs.GetFloat(BestTimeKey, 0f);

        /// <summary>Saves the time if it beats the record. Returns true if it did.</summary>
        public static bool SubmitTime(float seconds)
        {
            if (seconds <= BestTime) return false;
            PlayerPrefs.SetFloat(BestTimeKey, seconds);
            PlayerPrefs.Save();
            return true;
        }
    }
}
