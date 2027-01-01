using System;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>A player's health, shield and death.</summary>
    public sealed class PlayerHealth : MonoBehaviour
    {
        private readonly HealthModel model = new HealthModel(GameRules.MaxHealth);
        private PlayerController controller;

        /// <summary>Raised once, when this player is knocked out.</summary>
        public event Action<PlayerHealth> Died;

        /// <summary>Raised on every hit that costs health or a shield.</summary>
        public event Action<PlayerHealth, DamageResult> Hit;

        public int Index { get; private set; }
        public int Current => model.Current;
        public float Fraction => model.Fraction;
        public bool IsDead => model.IsDead;
        public bool HasShield => model.HasShield;
        public bool IsRecovering => !IsDead && model.InGracePeriod(Time.time);

        private void Awake() => controller = GetComponent<PlayerController>();

        public void Setup(int index) => Index = index;

        public DamageResult TakeDamage(int damage)
        {
            if (GameManager.MatchIsOver || controller.IsDashing) return DamageResult.Ignored;

            DamageResult result = model.TakeDamage(damage, Time.time);
            switch (result)
            {
                case DamageResult.Shielded:
                    GameAudio.Play(SoundSynth.Shield);
                    break;
                case DamageResult.Hurt:
                    GameAudio.Play(SoundSynth.Hurt);
                    break;
                case DamageResult.Killed:
                    GameAudio.Play(SoundSynth.Death);
                    break;
            }

            if (result != DamageResult.Ignored) Hit?.Invoke(this, result);
            if (result == DamageResult.Killed) Died?.Invoke(this);
            return result;
        }

        public void Heal(int amount) => model.Heal(amount);

        public void GiveShield() => model.GiveShield();
    }
}
