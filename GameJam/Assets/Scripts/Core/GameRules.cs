using System;

namespace MeteorDuel.Core
{
    /// <summary>Numbers shared by the game, the computer opponent and the tests.</summary>
    public static class GameRules
    {
        public const string Title = "Meteor Duel";

        // Arena, in world units. The walls stand at +/- ArenaHalfWidth.
        public const float ArenaHalfWidth = 8.5f;
        public const float ArenaMargin = 0.35f;
        public const float FloorY = -4f;
        public const float CameraBottomY = -5f;
        public const float MinCameraSize = 5f;
        public const float SpawnHeadroom = 1.5f;
        public const float PlayerStartX = 4f;

        // Player.
        public const float PlayerHalfWidth = 0.3f;
        public const float PlayerHeight = 1.44f;
        public const float MoveSpeed = 7f;
        public const float JumpSpeed = 11.5f;
        public const float PlayerGravityScale = 3f;
        public const int MaxHealth = 100;
        public const float HitGraceSeconds = 0.6f;
        public const float DashSpeed = 20f;
        public const float DashSeconds = 0.16f;
        public const float DashCooldownSeconds = 1.3f;

        // Power-ups.
        public const int HealAmount = 30;
        public const float SlowSeconds = 3.5f;
        public const float SlowFactor = 0.45f;
        public const float PowerUpFallSpeed = 3f;
        public const float PowerUpRestSeconds = 6f;

        /// <summary>Furthest from the centre that a player's middle can get.</summary>
        public const float PlayerLimitX = ArenaHalfWidth - PlayerHalfWidth;

        /// <summary>Camera size that keeps the whole arena visible at any window shape.</summary>
        public static float CameraSize(float aspect)
        {
            if (aspect <= 0f) return MinCameraSize;
            return Math.Max(MinCameraSize, (ArenaHalfWidth + ArenaMargin) / aspect);
        }

        /// <summary>Camera height that keeps the floor at the bottom of the screen.</summary>
        public static float CameraY(float size) => CameraBottomY + size;
    }
}
