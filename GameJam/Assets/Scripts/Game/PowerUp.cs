using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>A potion that drops in, rests on the ground for a while, then fades.</summary>
    public sealed class PowerUp : MonoBehaviour
    {
        private const float Size = 0.9f;
        private const float RestY = GameRules.FloorY + Size / 2f;

        private static readonly List<PowerUp> All = new List<PowerUp>();

        private PowerUpKind kind;
        private SpriteRenderer picture;
        private float restingFor;
        private bool taken;

        private void OnEnable() => All.Add(this);

        private void OnDisable() => All.Remove(this);

        public static void Drop(PowerUpKind kind, Vector2 position)
        {
            var item = new GameObject("Power-up " + kind);
            item.transform.position = position;
            item.transform.localScale = Vector3.one * Size;

            var picture = item.AddComponent<SpriteRenderer>();
            picture.sprite = GameArt.PowerUp(kind);
            picture.sortingOrder = 1;

            // Moved by script, so it only needs to notice players.
            var body = item.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = item.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = 0.5f;

            var powerUp = item.AddComponent<PowerUp>();
            powerUp.kind = kind;
            powerUp.picture = picture;
        }

        /// <summary>Where the nearest power-up is, or null if there are none.</summary>
        public static float? NearestX(float x)
        {
            float? nearest = null;
            foreach (PowerUp item in All)
            {
                float itemX = item.transform.position.x;
                if (nearest == null || Mathf.Abs(itemX - x) < Mathf.Abs(nearest.Value - x))
                    nearest = itemX;
            }

            return nearest;
        }

        private void Update()
        {
            Vector3 position = transform.position;
            if (position.y > RestY)
            {
                position.y = Mathf.Max(RestY, position.y - GameRules.PowerUpFallSpeed * Time.deltaTime);
                transform.position = position;
                return;
            }

            restingFor += Time.deltaTime;
            float left = GameRules.PowerUpRestSeconds - restingFor;
            picture.enabled = left > 1.5f || Mathf.Repeat(left, 0.25f) < 0.16f;
            if (left <= 0f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || !other.CompareTag("Player")) return;

            var player = other.GetComponent<PlayerHealth>();
            if (player.IsDead) return;

            taken = true;
            switch (kind)
            {
                case PowerUpKind.Shield: player.GiveShield(); break;
                case PowerUpKind.Heal: player.Heal(GameRules.HealAmount); break;
                case PowerUpKind.SlowTime: GameManager.Instance.SlowMeteors(); break;
            }

            GameAudio.Play(SoundSynth.Pickup);
            Destroy(gameObject);
        }
    }
}
