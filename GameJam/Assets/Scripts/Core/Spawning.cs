using System;
using System.Collections.Generic;

namespace MeteorDuel.Core
{
    public enum MeteorKind { Normal, Fast, Splitter, Giant, Shard }

    public enum PowerUpKind { Shield, Heal, SlowTime }

    public readonly struct MeteorSpec
    {
        public MeteorSpec(float radius, int damage, float speedFactor)
        {
            Radius = radius;
            Damage = damage;
            SpeedFactor = speedFactor;
        }

        public float Radius { get; }
        public int Damage { get; }
        public float SpeedFactor { get; }

        public static MeteorSpec For(MeteorKind kind)
        {
            switch (kind)
            {
                case MeteorKind.Fast: return new MeteorSpec(0.32f, 15, 1.6f);
                case MeteorKind.Splitter: return new MeteorSpec(0.55f, 20, 0.9f);
                case MeteorKind.Giant: return new MeteorSpec(0.95f, 35, 0.75f);
                case MeteorKind.Shard: return new MeteorSpec(0.22f, 10, 1f);
                default: return new MeteorSpec(0.45f, 20, 1f);
            }
        }
    }

    /// <summary>How hard the game is after a given number of seconds.</summary>
    public static class Difficulty
    {
        /// <summary>0 at the start, rising towards 1 but never reaching it.</summary>
        public static float Ramp(float elapsed) =>
            1f - (float)Math.Exp(-Math.Max(0f, elapsed) / 55f);

        public static float SpawnInterval(float elapsed) => Lerp(0.62f, 0.15f, Ramp(elapsed));

        public static float FallSpeed(float elapsed) => Lerp(4.5f, 11f, Ramp(elapsed));

        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }

    public readonly struct MeteorPlan
    {
        public MeteorPlan(MeteorKind kind, float x, float speed)
        {
            Kind = kind;
            X = x;
            Speed = speed;
        }

        public MeteorKind Kind { get; }
        public float X { get; }
        public float Speed { get; }
    }

    /// <summary>
    /// Chooses what falls and where. Meteors cover the arena from wall to wall, and every
    /// fourth one is aimed at a player, so no spot is safe to stand in.
    /// </summary>
    public sealed class SpawnPlanner
    {
        public const int AimEvery = 4;
        private const float AimSpread = 0.5f;

        private readonly Random random;
        private int count;
        private int nextTarget;

        public SpawnPlanner(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public MeteorPlan NextMeteor(float elapsed, IReadOnlyList<float> targets)
        {
            count++;
            float x;
            if (count % AimEvery == 0 && targets != null && targets.Count > 0)
            {
                x = targets[nextTarget++ % targets.Count] + Range(-AimSpread, AimSpread);
            }
            else
            {
                x = Range(-GameRules.ArenaHalfWidth, GameRules.ArenaHalfWidth);
            }

            x = Math.Max(-GameRules.ArenaHalfWidth, Math.Min(GameRules.ArenaHalfWidth, x));
            MeteorKind kind = PickKind(elapsed);
            float speed = Difficulty.FallSpeed(elapsed) * MeteorSpec.For(kind).SpeedFactor
                          * Range(0.9f, 1.1f);
            return new MeteorPlan(kind, x, speed);
        }

        public float NextPowerUpDelay() => Range(7f, 11f);

        public PowerUpKind NextPowerUp() => (PowerUpKind)random.Next(3);

        public float NextPowerUpX() => Range(-GameRules.PlayerLimitX, GameRules.PlayerLimitX);

        private MeteorKind PickKind(float elapsed)
        {
            double roll = random.NextDouble();
            if (elapsed >= 30f && roll < 0.12) return MeteorKind.Giant;
            if (elapsed >= 18f && roll >= 0.12 && roll < 0.30) return MeteorKind.Splitter;
            if (elapsed >= 8f && roll >= 0.30 && roll < 0.55) return MeteorKind.Fast;
            return MeteorKind.Normal;
        }

        private float Range(float min, float max) =>
            min + (max - min) * (float)random.NextDouble();
    }
}
