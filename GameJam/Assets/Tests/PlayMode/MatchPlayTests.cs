using System.Collections;
using System.Linq;
using MeteorDuel.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MeteorDuel.Tests
{
    /// <summary>Loads the real scenes, so these need the Unity Editor.</summary>
    public class MatchPlayTests
    {
        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        [UnityTest]
        public IEnumerator MenuOpensWithButtons()
        {
            yield return SceneManager.LoadSceneAsync(MatchSettings.MenuScene);
            yield return null;
            Assert.GreaterOrEqual(Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None).Length, 4);
        }

        [UnityTest]
        public IEnumerator PlayersStartOnScreenAndMeteorsFall()
        {
            yield return StartMatch(MatchMode.TwoPlayers);
            foreach (PlayerHealth player in GameManager.Instance.Players)
            {
                Vector3 seen = Camera.main.WorldToViewportPoint(player.transform.position);
                Assert.That(seen.x, Is.InRange(0f, 1f));
                Assert.IsTrue(player.GetComponent<PlayerController>().IsGrounded);
            }

            yield return new WaitForSeconds(2f);
            Assert.IsNotEmpty(Meteor.Falling.ToArray());
        }

        [UnityTest]
        public IEnumerator MatchGoesOnUntilBothPlayersAreOut()
        {
            yield return StartMatch(MatchMode.TwoPlayers);
            GameManager game = GameManager.Instance;
            game.Players[0].TakeDamage(GameRules.MaxHealth);
            game.Players[0].TakeDamage(GameRules.MaxHealth);
            Assert.IsTrue(game.IsPlaying);
            yield return new WaitForSeconds(0.2f);
            while (!game.Players[1].IsDead)
            {
                game.Players[1].TakeDamage(GameRules.MaxHealth);
                yield return null;
            }

            Assert.IsFalse(game.IsPlaying);
            Assert.AreEqual(MatchOutcome.Player2Wins, game.Match.Outcome);
        }

        private static IEnumerator StartMatch(MatchMode mode)
        {
            MatchSettings.Mode = mode;
            yield return SceneManager.LoadSceneAsync(MatchSettings.GameScene);
            yield return new WaitUntil(() => GameManager.Instance.HasStarted);
        }
    }
}
