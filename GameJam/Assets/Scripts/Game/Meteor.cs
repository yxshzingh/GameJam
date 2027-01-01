using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>One falling meteor. Hurts players it touches and breaks on the ground.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class Meteor : MonoBehaviour
    {
        private const float ShardGravity = 14f;
        private const float LostBelowY = GameRules.CameraBottomY - 3f;

        private static readonly List<Meteor> All = new List<Meteor>();

        private Rigidbody2D body;
        private MeteorKind kind;
        private MeteorSpec spec;
        private Vector2 velocity;
        private float spin;
        private bool broken;

        public static IReadOnlyList<Meteor> Falling => All;

        /// <summary>Below 1 while a slow-time power-up is active.</summary>
        public static float TimeFactor { get; set; } = 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            GetComponent<CircleCollider2D>().isTrigger = true;
        }

        private void OnEnable() => All.Add(this);

        private void OnDisable() => All.Remove(this);

        public void Launch(MeteorKind newKind, Vector2 newVelocity)
        {
            kind = newKind;
            spec = MeteorSpec.For(kind);
            velocity = newVelocity;
            spin = Random.Range(-140f, 140f);

            // The sprite is two units across, so this scale makes what you see match what hits.
            transform.localScale = Vector3.one * spec.Radius;
            var circle = GetComponent<CircleCollider2D>();
            circle.radius = 0.85f;
            circle.offset = Vector2.zero;

            var picture = GetComponent<SpriteRenderer>();
            picture.sprite = GameArt.Rock(kind);
            picture.color = Tint(kind);
            picture.sortingOrder = 3;
            Move();
        }

        public Threat AsThreat()
        {
            Vector2 position = transform.position;
            return new Threat(position.x, position.y, velocity.x * TimeFactor,
                              velocity.y * TimeFactor, spec.Radius);
        }

        private void FixedUpdate()
        {
            if (kind == MeteorKind.Shard)
                velocity.y -= ShardGravity * TimeFactor * Time.fixedDeltaTime;
            Move();
            if (transform.position.y < LostBelowY) Destroy(gameObject);
        }

        private void Move() => body.linearVelocity = velocity * TimeFactor;

        private void Update() => transform.Rotate(0f, 0f, spin * TimeFactor * Time.deltaTime);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (broken) return;

            if (other.CompareTag("Player"))
            {
                // Not marked as broken yet: if both players overlap, both are hit.
                DamageResult result = other.GetComponent<PlayerHealth>().TakeDamage(spec.Damage);
                if (result == DamageResult.Ignored) return;
                Effects.Burst(transform.position, spec.Radius);
                Destroy(gameObject);
            }
            else if (other.CompareTag("Ground") && velocity.y < 0f)
            {
                broken = true;
                HitGround();
                Destroy(gameObject);
            }
        }

        private void HitGround()
        {
            Effects.Burst(transform.position, spec.Radius);
            if (kind == MeteorKind.Shard) return;

            GameAudio.Play(SoundSynth.Impact, spec.Radius * 0.5f);
            if (kind == MeteorKind.Giant) Effects.Shake(0.25f);
            if (kind != MeteorKind.Splitter) return;

            var start = new Vector3(transform.position.x, GameRules.FloorY + 0.4f, 0f);
            foreach (float side in new[] { -1f, 1f })
            {
                Meteor shard = Instantiate(this, start, Quaternion.identity);
                shard.broken = false;
                shard.Launch(MeteorKind.Shard, new Vector2(side * 3.2f, 6.5f));
            }
        }

        private static Color Tint(MeteorKind kind)
        {
            switch (kind)
            {
                case MeteorKind.Fast: return new Color(1f, 0.65f, 0.45f);
                case MeteorKind.Splitter:
                case MeteorKind.Shard: return new Color(0.75f, 0.85f, 1f);
                case MeteorKind.Giant: return new Color(1f, 0.85f, 0.8f);
                default: return Color.white;
            }
        }
    }
}
