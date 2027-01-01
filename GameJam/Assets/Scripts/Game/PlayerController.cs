using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Moves one player: running, jumping and dashing.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(PlayerHealth))]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float JumpBufferSeconds = 0.12f;
        private const float CoyoteSeconds = 0.08f;

        [SerializeField] private float moveSpeed = GameRules.MoveSpeed;
        [SerializeField] private float jumpSpeed = GameRules.JumpSpeed;

        private readonly DashModel dash = new DashModel();
        private readonly Collider2D[] touching = new Collider2D[8];

        private Rigidbody2D body;
        private BoxCollider2D box;
        private PlayerHealth health;
        private IPlayerInput input;
        private float move;
        private float dashDirection;
        private float lastGroundedAt = float.NegativeInfinity;
        private float jumpAskedAt = float.NegativeInfinity;

        public bool IsGrounded { get; private set; }
        public bool IsDashing => dash.IsDashing(Time.time);
        public float DashCharge => dash.Charge(Time.time);
        public float Facing { get; private set; } = 1f;
        public Vector2 Velocity => body.linearVelocity;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            health = GetComponent<PlayerHealth>();
            body.gravityScale = GameRules.PlayerGravityScale;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        public void Setup(IPlayerInput source, float facing)
        {
            input = source;
            Facing = facing;
        }

        private void Update()
        {
            if (input == null || health.IsDead || Time.timeScale == 0f) return;

            PlayerCommand command = input.Read(this);
            move = command.Move;
            if (move != 0f && !IsDashing) Facing = Mathf.Sign(move);
            if (command.Jump) jumpAskedAt = Time.time;
            if (command.Dash && dash.TryStart(Time.time))
            {
                dashDirection = Facing;
                GameAudio.Play(SoundSynth.Dash);
            }
        }

        private void FixedUpdate()
        {
            IsGrounded = TouchesGround();
            if (health.IsDead)
            {
                // Drop straight down and stay there.
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                return;
            }

            if (IsGrounded) lastGroundedAt = Time.time;

            if (IsDashing)
            {
                body.linearVelocity = new Vector2(dashDirection * GameRules.DashSpeed, 0f);
                return;
            }

            float upward = body.linearVelocity.y;
            bool canJump = Time.time - lastGroundedAt <= CoyoteSeconds && upward < 0.1f;
            if (canJump && Time.time - jumpAskedAt <= JumpBufferSeconds)
            {
                upward = jumpSpeed;
                jumpAskedAt = float.NegativeInfinity;
                lastGroundedAt = float.NegativeInfinity;
                GameAudio.Play(SoundSynth.Jump, 0.6f);
            }

            body.linearVelocity = new Vector2(move * moveSpeed, upward);
        }

        private bool TouchesGround()
        {
            Bounds bounds = box.bounds;
            var feet = new Vector2(bounds.center.x, bounds.min.y);
            var size = new Vector2(bounds.size.x * 0.9f, 0.1f);
            int count = Physics2D.OverlapBox(feet, size, 0f, new ContactFilter2D().NoFilter(), touching);
            for (int i = 0; i < count; i++)
            {
                if (touching[i].CompareTag("Ground")) return true;
            }

            return false;
        }
    }
}
