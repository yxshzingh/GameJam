using System;
using System.Collections.Generic;
using System.Linq;
using MeteorDuel.Core;
using NUnit.Framework;

namespace MeteorDuel.Tests
{
    public class HealthTests
    {
        [Test]
        public void TwoHitsInTheSameFrameKillOnlyOnce()
        {
            var health = new HealthModel(20);
            Assert.AreEqual(DamageResult.Killed, health.TakeDamage(20, 1f));
            Assert.AreEqual(DamageResult.Ignored, health.TakeDamage(20, 1f));
            Assert.AreEqual(DamageResult.Ignored, health.TakeDamage(20, 9f));
        }

        [Test]
        public void HitsDuringTheGracePeriodAreIgnored()
        {
            var health = new HealthModel(100);
            Assert.AreEqual(DamageResult.Hurt, health.TakeDamage(20, 1f));
            Assert.AreEqual(DamageResult.Ignored, health.TakeDamage(20, 1.3f));
            Assert.AreEqual(DamageResult.Hurt, health.TakeDamage(20, 1f + GameRules.HitGraceSeconds));
            Assert.AreEqual(60, health.Current);
        }

        [Test]
        public void ShieldTakesExactlyOneHit()
        {
            var health = new HealthModel(100);
            health.GiveShield();
            Assert.AreEqual(DamageResult.Shielded, health.TakeDamage(35, 0f));
            Assert.AreEqual(100, health.Current);
            Assert.AreEqual(DamageResult.Hurt, health.TakeDamage(35, 5f));
        }

        [Test]
        public void HealingStopsAtFullAndCannotRevive()
        {
            var health = new HealthModel(100);
            health.TakeDamage(10, 0f);
            health.Heal(30);
            Assert.AreEqual(100, health.Current);
            health.TakeDamage(100, 5f);
            health.Heal(30);
            Assert.IsTrue(health.IsDead);
        }
    }

    public class DashTests
    {
        [Test]
        public void DashNeedsToRecharge()
        {
            var dash = new DashModel();
            Assert.IsTrue(dash.TryStart(1f));
            Assert.IsTrue(dash.IsDashing(1.1f));
            Assert.IsFalse(dash.IsDashing(1.3f));
            Assert.IsFalse(dash.TryStart(1.5f));
            Assert.IsTrue(dash.TryStart(1f + GameRules.DashCooldownSeconds + 0.01f));
        }
    }

    public class MatchTests
    {
        [Test]
        public void TwoPlayerMatchRunsUntilBothAreOut()
        {
            var match = new MatchState(MatchMode.TwoPlayers);
            Assert.IsTrue(match.RecordDeath(0, 10f));
            Assert.IsFalse(match.IsOver);
            Assert.IsTrue(match.RecordDeath(1, 15f));
            Assert.IsTrue(match.IsOver);
            Assert.AreEqual(MatchOutcome.Player2Wins, match.Outcome);
        }

        [Test]
        public void TheSamePlayerCannotBeCountedTwice()
        {
            // The original bug: one player dying twice in a frame ended the match.
            var match = new MatchState(MatchMode.TwoPlayers);
            match.RecordDeath(0, 10f);
            Assert.IsFalse(match.RecordDeath(0, 10f));
            Assert.IsFalse(match.IsOver);
            Assert.AreEqual(MatchOutcome.Player2Wins, match.Outcome);
        }

        [Test]
        public void DyingTogetherIsATie()
        {
            var match = new MatchState(MatchMode.TwoPlayers);
            match.RecordDeath(0, 10f);
            match.RecordDeath(1, 10f);
            Assert.AreEqual(MatchOutcome.Tie, match.Outcome);
        }

        [Test]
        public void ComputerMatchEndsWithTheHuman()
        {
            var match = new MatchState(MatchMode.VersusComputer);
            match.RecordDeath(1, 5f);
            Assert.IsFalse(match.IsOver);
            match.RecordDeath(0, 8f);
            Assert.IsTrue(match.IsOver);
            Assert.AreEqual(MatchOutcome.Player1Wins, match.Outcome);

            var lost = new MatchState(MatchMode.VersusComputer);
            lost.RecordDeath(0, 8f);
            Assert.IsTrue(lost.IsOver);
            Assert.AreEqual(MatchOutcome.Player2Wins, lost.Outcome);
        }
    }

    public class ArenaTests
    {
        [TestCase(21f / 9f)]
        [TestCase(16f / 9f)]
        [TestCase(16f / 10f)]
        [TestCase(4f / 3f)]
        [TestCase(1f)]
        [TestCase(9f / 16f)]
        public void WholeArenaIsVisibleAtAnyShape(float aspect)
        {
            float halfWidth = GameRules.CameraSize(aspect) * aspect;
            Assert.GreaterOrEqual(halfWidth, GameRules.ArenaHalfWidth);
            Assert.Less(GameRules.PlayerStartX + GameRules.PlayerHalfWidth, halfWidth);
        }

        [Test]
        public void FloorStaysAtTheBottomOfTheScreen()
        {
            foreach (float aspect in new[] { 0.5f, 1f, 1.78f, 2.4f })
            {
                float size = GameRules.CameraSize(aspect);
                Assert.AreEqual(GameRules.CameraBottomY, GameRules.CameraY(size) - size, 0.001f);
            }
        }
    }

    public class SpawningTests
    {
        [Test]
        public void MeteorsReachBothWallsAndStayInside()
        {
            var planner = new SpawnPlanner(new Random(1));
            List<MeteorPlan> plans = Enumerable.Range(0, 2000)
                .Select(_ => planner.NextMeteor(0f, new float[0])).ToList();
            float reach = MeteorSpec.For(MeteorKind.Normal).Radius;
            Assert.IsTrue(plans.Any(p => p.X - reach < -GameRules.PlayerLimitX));
            Assert.IsTrue(plans.Any(p => p.X + reach > GameRules.PlayerLimitX));
            Assert.IsTrue(plans.All(p => Math.Abs(p.X) <= GameRules.ArenaHalfWidth));
        }

        [Test]
        public void DifficultyOnlyEverRises()
        {
            for (int t = 0; t < 300; t++)
            {
                Assert.Less(Difficulty.SpawnInterval(t + 1), Difficulty.SpawnInterval(t));
                Assert.Greater(Difficulty.FallSpeed(t + 1), Difficulty.FallSpeed(t));
            }
        }

        [Test]
        public void NewMeteorKindsArriveOverTime()
        {
            CollectionAssert.AreEquivalent(new[] { MeteorKind.Normal }, KindsAt(0f));
            CollectionAssert.AreEquivalent(
                new[] { MeteorKind.Normal, MeteorKind.Fast, MeteorKind.Splitter, MeteorKind.Giant },
                KindsAt(60f));
        }

        private static IEnumerable<MeteorKind> KindsAt(float elapsed)
        {
            var planner = new SpawnPlanner(new Random(2));
            return Enumerable.Range(0, 500).Select(_ => planner.NextMeteor(elapsed, null).Kind).Distinct();
        }
    }

    public class SimulatedMatchTests
    {
        private const int Matches = 40;

        [TestCase(-GameRules.PlayerLimitX)]
        [TestCase(0f)]
        [TestCase(GameRules.PlayerLimitX)]
        public void NobodySurvivesByStandingStill(float x)
        {
            for (int seed = 0; seed < Matches; seed++)
                Assert.Less(MatchSimulator.Survive(seed, x, null), 60f);
        }

        [Test]
        public void HarderComputersLastLonger()
        {
            float idle = Median(null);
            float easy = Median(BotLevel.Easy);
            float normal = Median(BotLevel.Normal);
            float hard = Median(BotLevel.Hard);
            TestContext.WriteLine($"Median seconds survived: idle {idle:0.0}, easy {easy:0.0}, "
                                  + $"normal {normal:0.0}, hard {hard:0.0}");
            Assert.Greater(easy, idle);
            Assert.Greater(normal, easy * 1.15f);
            Assert.Greater(hard, normal * 1.15f);
            Assert.Less(hard, 240f, "The hard computer must be beatable.");
        }

        private static float Median(BotLevel? level) =>
            Enumerable.Range(0, Matches).Select(seed => MatchSimulator.Survive(seed, 4f, level))
                .OrderBy(t => t).ElementAt(Matches / 2);
    }

    public class SoundTests
    {
        [Test]
        public void EverySoundIsAudibleAndNeverClips()
        {
            var sounds = new Func<float[]>[]
            {
                SoundSynth.Jump, SoundSynth.Dash, SoundSynth.Hurt, SoundSynth.Death, SoundSynth.Impact,
                SoundSynth.Pickup, SoundSynth.Shield, SoundSynth.Countdown, SoundSynth.Go,
                SoundSynth.Click, SoundSynth.Win, SoundSynth.Music
            };
            foreach (Func<float[]> sound in sounds)
            {
                float[] data = sound();
                Assert.Greater(data.Max(), 0.05f, sound.Method.Name);
                Assert.LessOrEqual(data.Max(s => Math.Abs(s)), 1f, sound.Method.Name);
                Assert.Less(Math.Abs(data[data.Length - 1]), 0.02f, sound.Method.Name);
            }
        }
    }
}
