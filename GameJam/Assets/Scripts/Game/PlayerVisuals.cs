using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Plays the knight's animations and shows shields, hits and dashes.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerVisuals : MonoBehaviour
    {
        private static readonly Color ShieldTint = new Color(0.45f, 0.8f, 1f);
        private static readonly Color DashTint = new Color(1f, 1f, 1f, 0.55f);

        private SpriteRenderer body;
        private PlayerController controller;
        private PlayerHealth health;
        private Sprite[] frames;
        private string action;
        private float actionStartedAt;

        private void Awake()
        {
            body = GetComponent<SpriteRenderer>();
            controller = GetComponent<PlayerController>();
            health = GetComponent<PlayerHealth>();
            body.sortingOrder = 2;
        }

        private void LateUpdate()
        {
            Choose(out string next, out float framesPerSecond, out bool loop);
            if (next != action)
            {
                action = next;
                actionStartedAt = Time.time;
                frames = GameArt.Knight(health.Index, action);
            }

            int frame = (int)((Time.time - actionStartedAt) * framesPerSecond);
            body.sprite = frames[loop ? frame % frames.Length : Mathf.Min(frame, frames.Length - 1)];
            body.flipX = controller.Facing < 0f;
            body.color = Tint();
        }

        private void Choose(out string next, out float framesPerSecond, out bool loop)
        {
            loop = true;
            framesPerSecond = 12f;
            if (health.IsDead)
            {
                next = "Death";
                loop = false;
            }
            else if (controller.IsDashing)
            {
                next = "Dash";
            }
            else if (!controller.IsGrounded)
            {
                next = controller.Velocity.y > 0f ? "Jump" : "Fall";
            }
            else if (Mathf.Abs(controller.Velocity.x) > 0.1f)
            {
                next = "Run";
                framesPerSecond = 16f;
            }
            else
            {
                next = "Idle";
                framesPerSecond = 8f;
            }
        }

        private Color Tint()
        {
            if (health.IsDead) return Color.gray;
            if (controller.IsDashing) return DashTint;
            if (health.IsRecovering && Mathf.Repeat(Time.time, 0.16f) < 0.08f)
                return new Color(1f, 0.35f, 0.35f, 0.7f);
            return health.HasShield ? ShieldTint : Color.white;
        }
    }
}
