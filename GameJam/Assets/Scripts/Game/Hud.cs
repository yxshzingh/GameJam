using MeteorDuel.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MeteorDuel
{
    /// <summary>Health bars, timer, messages, and the pause and result panels.</summary>
    public sealed class Hud : MonoBehaviour
    {
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Color Healthy = new Color(0.35f, 0.85f, 0.4f);
        private static readonly Color Hurting = new Color(0.9f, 0.25f, 0.2f);

        private readonly PlayerPanel[] panels = new PlayerPanel[2];
        private GameManager game;
        private TextMeshProUGUI timer;
        private TextMeshProUGUI banner;
        private GameObject pausePanel;
        private GameObject resultPanel;
        private Button resumeButton;
        private Button rematchButton;
        private TextMeshProUGUI resultTitle;
        private TextMeshProUGUI resultDetails;
        private float bannerUntil;

        public static Hud Create(GameManager game)
        {
            RectTransform canvas = Ui.Canvas("HUD", 0);
            var hud = canvas.gameObject.AddComponent<Hud>();
            hud.Build(canvas, game);
            return hud;
        }

        private void Build(RectTransform canvas, GameManager owner)
        {
            game = owner;
            string opponent = MatchSettings.OpponentName;
            panels[0] = new PlayerPanel(canvas, "Player 1", new Vector2(0f, 1f), 1f);
            panels[1] = new PlayerPanel(canvas, opponent, new Vector2(1f, 1f), -1f);

            timer = Ui.Text(canvas, "0.0 s", 44f, Top, new Vector2(0f, -18f), new Vector2(300f, 56f),
                            TextAlignmentOptions.Center);
            banner = Ui.Text(canvas, "", 64f, Centre, new Vector2(0f, 90f), new Vector2(1200f, 160f),
                             TextAlignmentOptions.Center);
            Ui.Text(canvas, "Esc: pause    M: sound", 18f, new Vector2(0.5f, 0f), new Vector2(0f, 10f),
                    new Vector2(600f, 26f), TextAlignmentOptions.Center).color = Ui.Quiet;

            pausePanel = MakePanel(canvas, "Paused", out resumeButton, "Resume", owner.TogglePause,
                                   out _, out TextMeshProUGUI help);
            help.text = MatchSettings.Mode == MatchMode.VersusComputer
                ? "A / D  move     W  jump     S  dash"
                : "Player 1:  A / D  move,  W  jump,  S  dash\nPlayer 2:  arrow keys,  down to dash";
            resultPanel = MakePanel(canvas, "", out rematchButton, "Rematch", owner.Rematch,
                                    out resultTitle, out resultDetails);
        }

        private static GameObject MakePanel(Transform canvas, string title, out Button mainButton,
                                            string mainWords, UnityEngine.Events.UnityAction mainAction,
                                            out TextMeshProUGUI titleText, out TextMeshProUGUI details)
        {
            Image shade = Ui.Fill(canvas, "Panel", new Color(0f, 0f, 0f, 0.45f));
            RectTransform box = Ui.Box(shade.transform, "Box", Centre, Vector2.zero, new Vector2(680f, 430f));
            Ui.Paint(box, Ui.Panel);
            titleText = Ui.Text(box, title, 56f, Top, new Vector2(0f, -28f), new Vector2(640f, 74f),
                                TextAlignmentOptions.Center);
            titleText.color = Ui.Accent;
            details = Ui.Text(box, "", 26f, Top, new Vector2(0f, -116f), new Vector2(620f, 130f),
                              TextAlignmentOptions.Center);
            var size = new Vector2(320f, 58f);
            mainButton = Ui.Button(box, mainWords, new Vector2(0.5f, 0f), new Vector2(0f, 104f), size, mainAction);
            Ui.Button(box, "Main menu", new Vector2(0.5f, 0f), new Vector2(0f, 32f), size, GameManager.OpenMenu);
            shade.gameObject.SetActive(false);
            return shade.gameObject;
        }

        private void Update()
        {
            timer.text = Ui.Seconds(game.Elapsed);
            for (int i = 0; i < panels.Length; i++) panels[i].Refresh(game.Players[i]);
            if (Time.time >= bannerUntil) banner.text = "";
        }

        public void ShowBanner(string words, float seconds)
        {
            banner.text = words;
            bannerUntil = Time.time + seconds;
        }

        public void ShowPause(bool visible)
        {
            pausePanel.SetActive(visible);
            if (visible) Ui.Select(resumeButton);
        }

        public void ShowResult(string title, string details)
        {
            banner.text = "";
            resultTitle.text = title;
            resultDetails.text = details;
            resultPanel.SetActive(true);
            Ui.Select(rematchButton);
        }

        /// <summary>One player's name, health bar and dash meter.</summary>
        private sealed class PlayerPanel
        {
            private readonly RectTransform health;
            private readonly Image healthColor;
            private readonly RectTransform dash;
            private readonly TextMeshProUGUI label;
            private readonly string name;

            public PlayerPanel(Transform canvas, string name, Vector2 corner, float inward)
            {
                this.name = name;
                bool left = inward > 0f;
                label = Ui.Text(canvas, name, 28f, corner, new Vector2(24f * inward, -14f),
                                new Vector2(380f, 36f),
                                left ? TextAlignmentOptions.Left : TextAlignmentOptions.Right);
                health = Bar(canvas, corner, new Vector2(24f * inward, -54f), new Vector2(340f, 22f), Healthy);
                healthColor = health.GetComponent<Image>();
                dash = Bar(canvas, corner, new Vector2(24f * inward, -82f), new Vector2(340f, 8f), Ui.Accent);
            }

            private static RectTransform Bar(Transform canvas, Vector2 corner, Vector2 offset,
                                             Vector2 size, Color color)
            {
                RectTransform back = Ui.Box(canvas, "Bar", corner, offset, size);
                Ui.Paint(back, new Color(0f, 0f, 0f, 0.6f));
                return Ui.Fill(back, "Fill", color).rectTransform;
            }

            public void Refresh(PlayerHealth player)
            {
                health.anchorMax = new Vector2(player.Fraction, 1f);
                healthColor.color = player.Fraction > 0.35f ? Healthy : Hurting;
                float charge = player.IsDead ? 0f : player.GetComponent<PlayerController>().DashCharge;
                dash.anchorMax = new Vector2(charge, 1f);
                label.text = player.IsDead ? name + "  OUT" : player.HasShield ? name + "  SHIELD" : name;
            }
        }
    }
}
