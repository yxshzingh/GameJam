using System.Collections;
using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MeteorDuel
{
    /// <summary>Runs one match, from the countdown to the result.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : MonoBehaviour
    {
        private const float ResultDelay = 1.1f;

        [SerializeField] private PlayerHealth player1;
        [SerializeField] private PlayerHealth player2;
        [SerializeField] private SpriteRenderer background;

        private readonly PlayerHealth[] players = new PlayerHealth[2];
        private MatchState match;
        private ArenaView arena;
        private Hud hud;
        private float startedAt;
        private float finishedAt;
        private float slowUntil;
        private bool paused;

        public static GameManager Instance { get; private set; }

        public static bool MatchIsOver => Instance != null && Instance.match.IsOver;

        public IReadOnlyList<PlayerHealth> Players => players;
        public bool HasStarted { get; private set; }
        public bool IsPlaying => HasStarted && !match.IsOver;
        public float SpawnY => arena.SpawnY;
        public MatchState Match => match;

        /// <summary>Seconds since the countdown ended, frozen once the match is over.</summary>
        public float Elapsed => !HasStarted ? 0f : match.IsOver ? finishedAt : Time.time - startedAt;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            Meteor.TimeFactor = 1f;
            Effects.Reset();

            match = new MatchState(MatchSettings.Mode);
            players[0] = player1;
            players[1] = player2;
            for (int i = 0; i < players.Length; i++) SetUpPlayer(i);
            Physics2D.IgnoreLayerCollision(player1.gameObject.layer, player2.gameObject.layer);

            arena = Camera.main.gameObject.AddComponent<ArenaView>();
            arena.Setup(background);
            hud = Hud.Create(this);
        }

        private void SetUpPlayer(int index)
        {
            PlayerHealth player = players[index];
            float side = index == 0 ? -1f : 1f;
            player.Setup(index);
            player.transform.position = new Vector3(side * GameRules.PlayerStartX, GameRules.FloorY, 0f);
            player.gameObject.AddComponent<PlayerVisuals>();
            player.Died += OnPlayerDied;
            player.Hit += OnPlayerHit;

            IPlayerInput input;
            if (index == 0) input = KeyboardInput.Wasd();
            else if (MatchSettings.Mode == MatchMode.VersusComputer) input = new ComputerInput(MatchSettings.Level);
            else input = KeyboardInput.Arrows();
            player.GetComponent<PlayerController>().Setup(input, -side);
        }

        private IEnumerator Start()
        {
            GameAudio.StartMusic();
            for (int count = 3; count > 0; count--)
            {
                hud.ShowBanner(count.ToString(), 1f);
                GameAudio.Play(SoundSynth.Countdown);
                yield return new WaitForSeconds(0.7f);
            }

            hud.ShowBanner("Survive!", 0.8f);
            GameAudio.Play(SoundSynth.Go);
            startedAt = Time.time;
            HasStarted = true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M)) GameAudio.ToggleMute();
            if (Input.GetKeyDown(KeyCode.R) && (paused || match.IsOver))
            {
                Rematch();
                return;
            }

            if (!match.IsOver && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
                TogglePause();
            Meteor.TimeFactor = Time.time < slowUntil ? GameRules.SlowFactor : 1f;
        }

        public void TogglePause()
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            hud.ShowPause(paused);
        }

        public void SlowMeteors()
        {
            slowUntil = Time.time + GameRules.SlowSeconds;
            hud.ShowBanner("Slow time!", 1f);
        }

        public void Rematch() => Open(MatchSettings.GameScene);

        public static void OpenMenu() => Open(MatchSettings.MenuScene);

        private static void Open(string scene)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }

        private static void OnPlayerHit(PlayerHealth player, DamageResult result) =>
            Effects.Shake(result == DamageResult.Shielded ? 0.1f : 0.22f);

        private void OnPlayerDied(PlayerHealth player)
        {
            float now = Elapsed;
            if (!match.RecordDeath(player.Index, now)) return;

            if (match.IsOver)
            {
                finishedAt = now;
                StartCoroutine(ShowResult());
                return;
            }

            string name = player.Index == 0 ? "Player 1" : MatchSettings.OpponentName;
            hud.ShowBanner(name + " is out!", 1.6f);
        }

        private IEnumerator ShowResult()
        {
            yield return new WaitForSeconds(ResultDelay);

            string title;
            switch (match.Outcome)
            {
                case MatchOutcome.Player1Wins: title = "Player 1 wins!"; break;
                case MatchOutcome.Player2Wins: title = MatchSettings.OpponentName + " wins!"; break;
                default: title = "It's a tie!"; break;
            }

            string details = $"Player 1: {Ui.Seconds(match.SurvivalTime(0, finishedAt))}\n"
                           + $"{MatchSettings.OpponentName}: {Ui.Seconds(match.SurvivalTime(1, finishedAt))}";
            if (MatchSettings.Mode == MatchMode.VersusComputer)
            {
                bool record = MatchSettings.SubmitTime(match.SurvivalTime(0, finishedAt));
                details += record ? "\nNew best time!" : $"\nBest: {Ui.Seconds(MatchSettings.BestTime)}";
            }

            GameAudio.Play(SoundSynth.Win);
            hud.ShowResult(title, details);
        }
    }
}
