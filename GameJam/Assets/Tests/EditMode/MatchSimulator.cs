using System;
using System.Collections.Generic;
using MeteorDuel.Core;

namespace MeteorDuel.Tests
{
    /// <summary>
    /// Plays one player's match with the real rules, spawner and computer opponent but without
    /// Unity, using the same speeds and sizes as the game. Power-ups are left out.
    /// </summary>
    public static class MatchSimulator
    {
        private const float Step = 0.02f;
        private const float SpawnY = 6.5f;
        private const float ShardGravity = 14f;

        private sealed class Rock
        {
            public MeteorKind Kind;
            public float X, Y, VelocityX, VelocityY;
            public MeteorSpec Spec => MeteorSpec.For(Kind);
        }

        /// <returns>Seconds survived.</returns>
        public static float Survive(int seed, float startX, BotLevel? level, float limit = 300f)
        {
            var planner = new SpawnPlanner(new Random(seed));
            BotBrain bot = level.HasValue ? new BotBrain(level.Value, new Random(seed + 1)) : null;
            var health = new HealthModel(GameRules.MaxHealth);
            var dash = new DashModel();
            var rocks = new List<Rock>();
            var threats = new List<Threat>();
            float x = startX, dashDirection = 0f, nextRock = 0.5f;

            for (float now = 0f; now < limit; now += Step)
            {
                nextRock -= Step;
                if (nextRock <= 0f)
                {
                    MeteorPlan plan = planner.NextMeteor(now, new[] { x });
                    rocks.Add(new Rock { Kind = plan.Kind, X = plan.X, Y = SpawnY, VelocityY = -plan.Speed });
                    nextRock += Difficulty.SpawnInterval(now);
                }

                if (bot != null)
                {
                    threats.Clear();
                    foreach (Rock r in rocks)
                        threats.Add(new Threat(r.X, r.Y, r.VelocityX, r.VelocityY, r.Spec.Radius));
                    PlayerCommand command = bot.Decide(now, x, threats, null, dash.Charge(now) >= 1f);
                    if (command.Dash && dash.TryStart(now)) dashDirection = command.Move;
                    float speed = dash.IsDashing(now)
                        ? dashDirection * GameRules.DashSpeed
                        : command.Move * GameRules.MoveSpeed;
                    x = Math.Max(-GameRules.PlayerLimitX, Math.Min(GameRules.PlayerLimitX, x + speed * Step));
                }

                for (int i = rocks.Count - 1; i >= 0; i--)
                {
                    Rock rock = rocks[i];
                    if (rock.Kind == MeteorKind.Shard) rock.VelocityY -= ShardGravity * Step;
                    rock.X += rock.VelocityX * Step;
                    rock.Y += rock.VelocityY * Step;

                    if (Touches(rock, x) && !dash.IsDashing(now)
                        && health.TakeDamage(rock.Spec.Damage, now) != DamageResult.Ignored)
                    {
                        rocks.RemoveAt(i);
                        if (health.IsDead) return now;
                    }
                    else if (rock.VelocityY < 0f && rock.Y - rock.Spec.Radius <= GameRules.FloorY)
                    {
                        rocks.RemoveAt(i);
                        if (rock.Kind != MeteorKind.Splitter) continue;
                        foreach (float side in new[] { -1f, 1f })
                            rocks.Add(new Rock
                            {
                                Kind = MeteorKind.Shard, X = rock.X, Y = GameRules.FloorY + 0.4f,
                                VelocityX = side * 3.2f, VelocityY = 6.5f
                            });
                    }
                }
            }

            return limit;
        }

        private static bool Touches(Rock rock, float x)
        {
            float dx = Math.Max(0f, Math.Abs(rock.X - x) - GameRules.PlayerHalfWidth);
            float bottom = GameRules.FloorY, top = bottom + GameRules.PlayerHeight;
            float dy = Math.Max(0f, Math.Max(bottom - rock.Y, rock.Y - top));
            float reach = rock.Spec.Radius * 0.85f;
            return dx * dx + dy * dy < reach * reach;
        }
    }
}
