using System;

namespace MeteorDuel.Core
{
    public enum MatchMode { TwoPlayers, VersusComputer }

    public enum MatchOutcome { Undecided, Player1Wins, Player2Wins, Tie }

    /// <summary>
    /// Decides when a match is over and who won. Two players: the match runs until both
    /// are out. Against the computer: it ends as soon as the human is out.
    /// </summary>
    public sealed class MatchState
    {
        /// <summary>Deaths closer together than this (one physics step) are a tie.</summary>
        public const float TieWindowSeconds = 0.021f;

        private readonly float[] diedAt = { -1f, -1f };

        public MatchState(MatchMode mode) { Mode = mode; }

        public MatchMode Mode { get; }

        public bool IsOut(int player) => diedAt[player] >= 0f;

        public bool IsOver =>
            Mode == MatchMode.VersusComputer ? IsOut(0) : IsOut(0) && IsOut(1);

        /// <summary>Records a death. Returns false if that player was already out.</summary>
        public bool RecordDeath(int player, float elapsed)
        {
            if (player < 0 || player > 1) throw new ArgumentOutOfRangeException(nameof(player));
            if (IsOut(player)) return false;
            diedAt[player] = Math.Max(0f, elapsed);
            return true;
        }

        public float SurvivalTime(int player, float elapsed) =>
            IsOut(player) ? diedAt[player] : elapsed;

        public MatchOutcome Outcome
        {
            get
            {
                if (!IsOut(0) && !IsOut(1)) return MatchOutcome.Undecided;
                if (!IsOut(0)) return MatchOutcome.Player1Wins;
                if (!IsOut(1)) return MatchOutcome.Player2Wins;
                float gap = diedAt[0] - diedAt[1];
                if (Math.Abs(gap) <= TieWindowSeconds) return MatchOutcome.Tie;
                return gap > 0f ? MatchOutcome.Player1Wins : MatchOutcome.Player2Wins;
            }
        }
    }
}
