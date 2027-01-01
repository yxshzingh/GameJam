using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Drops meteors and power-ups while a match is running.</summary>
    public sealed class MeteorSpawner : MonoBehaviour
    {
        [SerializeField] private Meteor meteorPrefab;

        private readonly SpawnPlanner planner = new SpawnPlanner(new System.Random());
        private readonly List<float> targets = new List<float>();
        private float nextMeteorIn = 0.5f;
        private float nextPowerUpIn;

        private void Start() => nextPowerUpIn = planner.NextPowerUpDelay();

        private void Update()
        {
            GameManager game = GameManager.Instance;
            if (game == null || !game.IsPlaying) return;

            nextMeteorIn -= Time.deltaTime * Meteor.TimeFactor;
            if (nextMeteorIn <= 0f)
            {
                DropMeteor(game);
                nextMeteorIn += Difficulty.SpawnInterval(game.Elapsed);
            }

            nextPowerUpIn -= Time.deltaTime;
            if (nextPowerUpIn <= 0f)
            {
                var position = new Vector2(planner.NextPowerUpX(), game.SpawnY);
                PowerUp.Drop(planner.NextPowerUp(), position);
                nextPowerUpIn = planner.NextPowerUpDelay();
            }
        }

        private void DropMeteor(GameManager game)
        {
            targets.Clear();
            foreach (PlayerHealth player in game.Players)
            {
                if (!player.IsDead) targets.Add(player.transform.position.x);
            }

            MeteorPlan plan = planner.NextMeteor(game.Elapsed, targets);
            Meteor meteor = Instantiate(meteorPrefab, new Vector3(plan.X, game.SpawnY, 0f),
                                        Quaternion.identity);
            meteor.Launch(plan.Kind, Vector2.down * plan.Speed);
        }
    }
}
