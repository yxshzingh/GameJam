using System;
using System.Collections.Generic;

namespace MeteorDuel.Core
{
    public enum BotLevel { Easy, Normal, Hard }

    public readonly struct PlayerCommand
    {
        public PlayerCommand(float move, bool jump, bool dash)
        {
            Move = move;
            Jump = jump;
            Dash = dash;
        }

        public float Move { get; }
        public bool Jump { get; }
        public bool Dash { get; }
    }

    /// <summary>Something falling, as the computer opponent sees it.</summary>
    public readonly struct Threat
    {
        public Threat(float x, float y, float velocityX, float velocityY, float radius)
        {
            X = x;
            Y = y;
            VelocityX = velocityX;
            VelocityY = velocityY;
            Radius = radius;
        }

        public float X { get; }
        public float Y { get; }
        public float VelocityX { get; }
        public float VelocityY { get; }
        public float Radius { get; }
    }

    /// <summary>
    /// The computer opponent. It scores evenly spaced spots across the arena by how soon and
    /// how closely meteors will land there, then walks to the best one. It plays by the same
    /// rules as a person: same speed, same dash, no extra information. Levels differ in
    /// how often it looks, how far ahead it looks and how well it judges distance.
    /// </summary>
    public sealed class BotBrain
    {
        private const int Spots = 35;

        private readonly Random random;
        private readonly float thinkEvery;
        private readonly float lookAhead;
        private readonly float misjudge;
        private readonly bool canDash;

        private float nextThink = float.NegativeInfinity;
        private float goalX;
        private bool wantsDash;

        public BotBrain(BotLevel level, Random random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            switch (level)
            {
                case BotLevel.Easy:
                    thinkEvery = 0.5f; lookAhead = 0.7f; misjudge = 0.9f; canDash = false; break;
                case BotLevel.Hard:
                    thinkEvery = 0.08f; lookAhead = 1.5f; misjudge = 0.08f; canDash = true; break;
                default:
                    thinkEvery = 0.35f; lookAhead = 0.9f; misjudge = 0.6f; canDash = true; break;
            }
        }

        /// <param name="pickupX">Nearest power-up worth fetching, or null.</param>
        public PlayerCommand Decide(float now, float x, IReadOnlyList<Threat> threats,
                                    float? pickupX, bool dashReady)
        {
            if (now >= nextThink)
            {
                nextThink = now + thinkEvery;
                Think(x, threats, pickupX, dashReady);
            }

            float gap = goalX - x;
            float move = Math.Abs(gap) < 0.12f ? 0f : Math.Sign(gap);
            bool dash = wantsDash && move != 0f;
            wantsDash = false;
            return new PlayerCommand(move, false, dash);
        }

        private void Think(float x, IReadOnlyList<Threat> threats, float? pickupX, bool dashReady)
        {
            float limit = GameRules.PlayerLimitX;
            var seenX = new float[threats.Count];
            var seenIn = new float[threats.Count];
            for (int i = 0; i < threats.Count; i++)
            {
                Threat t = threats[i];
                float drop = t.Y - t.Radius - (GameRules.FloorY + GameRules.PlayerHeight);
                seenIn[i] = t.VelocityY < -0.01f ? Math.Max(0f, drop / -t.VelocityY) : float.MaxValue;
                float landing = seenIn[i] < lookAhead ? t.X + t.VelocityX * seenIn[i] : t.X;
                seenX[i] = landing + ((float)random.NextDouble() * 2f - 1f) * misjudge;
            }

            float bestScore = float.MaxValue;
            for (int s = 0; s < Spots; s++)
            {
                float spot = -limit + 2f * limit * s / (Spots - 1);
                float walk = Math.Abs(spot - x);
                // Walking costs a little; standing in the middle leaves more ways out.
                float score = walk * 0.12f + Math.Abs(spot) * 0.03f;
                if (pickupX.HasValue) score += Math.Abs(spot - pickupX.Value) * 0.15f;

                for (int i = 0; i < threats.Count; i++)
                {
                    if (seenIn[i] > lookAhead) continue;
                    score += Danger(spot, x, threats[i].Radius, seenX[i], seenIn[i]);
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    goalX = spot;
                }
            }

            wantsDash = canDash && dashReady && Math.Abs(goalX - x) > 0.5f
                        && HitSoon(x, threats, seenX, seenIn);
        }

        private static float Danger(float spot, float from, float radius, float landX, float landIn)
        {
            float reach = radius + GameRules.PlayerHalfWidth + 0.15f;
            float urgency = 1f / (landIn + 0.25f);
            float danger = 0f;
            if (Math.Abs(spot - landX) < reach) danger += 4f * urgency;

            // Where would the bot be when this one lands, if it set off for the spot now?
            float travel = GameRules.MoveSpeed * landIn;
            float gap = spot - from;
            float then = Math.Abs(gap) <= travel ? spot : from + Math.Sign(gap) * travel;
            if (Math.Abs(then - landX) < reach) danger += 8f * urgency;
            return danger;
        }

        private static bool HitSoon(float x, IReadOnlyList<Threat> threats, float[] seenX, float[] seenIn)
        {
            for (int i = 0; i < threats.Count; i++)
            {
                float reach = threats[i].Radius + GameRules.PlayerHalfWidth;
                if (seenIn[i] < 0.14f && Math.Abs(seenX[i] - x) < reach) return true;
            }

            return false;
        }
    }
}
