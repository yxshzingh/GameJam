using System;

namespace MeteorDuel.Core
{
    /// <summary>Timing for the dash move. Players cannot be hit while dashing.</summary>
    public sealed class DashModel
    {
        private float startedAt = float.NegativeInfinity;

        public bool IsDashing(float now) => now - startedAt < GameRules.DashSeconds;

        /// <summary>0 just after a dash, 1 when the next dash is ready.</summary>
        public float Charge(float now)
        {
            float charge = (now - startedAt) / GameRules.DashCooldownSeconds;
            return Math.Max(0f, Math.Min(1f, charge));
        }

        public bool TryStart(float now)
        {
            if (Charge(now) < 1f) return false;
            startedAt = now;
            return true;
        }
    }
}
