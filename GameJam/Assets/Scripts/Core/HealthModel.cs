using System;

namespace MeteorDuel.Core
{
    public enum DamageResult { Ignored, Shielded, Hurt, Killed }

    /// <summary>
    /// A player's health. A death is reported exactly once, however many meteors
    /// land in the same frame.
    /// </summary>
    public sealed class HealthModel
    {
        private float graceUntil = float.NegativeInfinity;

        public HealthModel(int max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        public int Max { get; }
        public int Current { get; private set; }
        public bool HasShield { get; private set; }
        public bool IsDead => Current <= 0;
        public float Fraction => (float)Current / Max;

        public bool InGracePeriod(float now) => now < graceUntil;

        public DamageResult TakeDamage(int amount, float now)
        {
            if (IsDead || amount <= 0 || InGracePeriod(now)) return DamageResult.Ignored;

            graceUntil = now + GameRules.HitGraceSeconds;
            if (HasShield)
            {
                HasShield = false;
                return DamageResult.Shielded;
            }

            Current = Math.Max(0, Current - amount);
            return IsDead ? DamageResult.Killed : DamageResult.Hurt;
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;
            Current = Math.Min(Max, Current + amount);
        }

        public void GiveShield()
        {
            if (!IsDead) HasShield = true;
        }
    }
}
