using MeteorDuel.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MeteorDuel
{
    /// <summary>The title screen: pick an opponent and start.</summary>
    public sealed class MainMenu : MonoBehaviour
    {
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);

        private TextMeshProUGUI sound;

        private void Start()
        {
            Time.timeScale = 1f;
            GameAudio.StartMusic();

            RectTransform canvas = Ui.Canvas("Menu", 0);
            Image back = Ui.Fill(canvas, "Background", new Color(0.55f, 0.57f, 0.55f));
            back.sprite = Resources.Load<Sprite>("Art/Background");
            Ui.Fill(canvas, "Shade", new Color(0.03f, 0.04f, 0.08f, 0.6f));

            Ui.Text(canvas, GameRules.Title, 104f, Top, new Vector2(0f, -40f), new Vector2(1100f, 130f),
                    TextAlignmentOptions.Center).color = Ui.Accent;
            Ui.Text(canvas, "Dodge the sky. Outlast your rival.", 30f, Top, new Vector2(0f, -166f),
                    new Vector2(1000f, 40f), TextAlignmentOptions.Center).color = Ui.Quiet;

            Button first = AddButton(canvas, "1 player: easy", 0, () => Play(MatchMode.VersusComputer, BotLevel.Easy));
            AddButton(canvas, "1 player: normal", 1, () => Play(MatchMode.VersusComputer, BotLevel.Normal));
            AddButton(canvas, "1 player: hard", 2, () => Play(MatchMode.VersusComputer, BotLevel.Hard));
            AddButton(canvas, "2 players", 3, () => Play(MatchMode.TwoPlayers, BotLevel.Normal));
#if !UNITY_WEBGL || UNITY_EDITOR
            AddButton(canvas, "Quit", 4, Application.Quit);
#endif
            Ui.Select(first);

            Ui.Text(canvas, "Player 1:  A / D  move,  W  jump,  S  dash\n"
                            + "Player 2:  left / right  move,  up  jump,  down  dash",
                    24f, new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(1100f, 64f),
                    TextAlignmentOptions.Center);
            string best = MatchSettings.BestTime > 0f ? $"Best time: {Ui.Seconds(MatchSettings.BestTime)}" : "";
            Ui.Text(canvas, best, 22f, Vector2.zero, new Vector2(20f, 14f), new Vector2(400f, 30f),
                    TextAlignmentOptions.Left).color = Ui.Quiet;
            sound = Ui.Text(canvas, "", 22f, new Vector2(1f, 0f), new Vector2(-20f, 14f),
                            new Vector2(400f, 30f), TextAlignmentOptions.Right);
            sound.color = Ui.Quiet;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M)) GameAudio.ToggleMute();
            sound.text = GameAudio.Muted ? "M: sound is off" : "M: sound is on";
        }

        private static Button AddButton(Transform canvas, string words, int row, UnityEngine.Events.UnityAction action) =>
            Ui.Button(canvas, words, Top, new Vector2(0f, -232f - row * 70f), new Vector2(400f, 58f), action);

        private static void Play(MatchMode mode, BotLevel level)
        {
            MatchSettings.Mode = mode;
            MatchSettings.Level = level;
            SceneManager.LoadScene(MatchSettings.GameScene);
        }
    }
}
