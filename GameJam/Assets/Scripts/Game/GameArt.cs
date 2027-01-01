using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Loads the art in Assets/Resources/Art and cuts it into sprites.</summary>
    public static class GameArt
    {
        private const int KnightFrameWidth = 120;

        // The knight is not centred in its frame: its middle is 54.5 of 120 pixels across.
        private static readonly Vector2 KnightPivot = new Vector2(54.5f / KnightFrameWidth, 0f);

        private static readonly Dictionary<string, Sprite[]> Cache = new Dictionary<string, Sprite[]>();

        public static Sprite[] Knight(int player, string action)
        {
            string path = $"Art/Knight{player + 1}/{action}";
            if (TryGetCached(path, out Sprite[] frames)) return frames;

            Texture2D sheet = Load(path);
            frames = new Sprite[sheet.width / KnightFrameWidth];
            for (int i = 0; i < frames.Length; i++)
            {
                var area = new Rect(i * KnightFrameWidth, 0, KnightFrameWidth, sheet.height);
                frames[i] = Sprite.Create(sheet, area, KnightPivot, 100f, 0, SpriteMeshType.FullRect);
            }

            Cache[path] = frames;
            return frames;
        }

        /// <summary>A rock that is two units across, so its scale equals its radius.</summary>
        public static Sprite Rock(MeteorKind kind)
        {
            string key = "rock-" + kind;
            if (TryGetCached(key, out Sprite[] cached)) return cached[0];

            // Left, top, width and height in Asteroids.png, measured from the top.
            RectInt cut;
            switch (kind)
            {
                case MeteorKind.Fast: cut = new RectInt(67, 69, 54, 52); break;
                case MeteorKind.Splitter: cut = new RectInt(273, 12, 100, 107); break;
                case MeteorKind.Giant: cut = new RectInt(24, 276, 222, 227); break;
                case MeteorKind.Shard: cut = new RectInt(3, 4, 26, 25); break;
                default: cut = new RectInt(18, 144, 100, 99); break;
            }

            Texture2D sheet = Load("Art/Asteroids");
            var area = new Rect(cut.x, sheet.height - cut.y - cut.height, cut.width, cut.height);
            Sprite sprite = Sprite.Create(sheet, area, new Vector2(0.5f, 0.5f),
                                          Mathf.Max(cut.width, cut.height) / 2f, 0,
                                          SpriteMeshType.FullRect);
            Cache[key] = new[] { sprite };
            return sprite;
        }

        public static Sprite PowerUp(PowerUpKind kind)
        {
            string path = "Art/Potions/" + kind;
            if (TryGetCached(path, out Sprite[] cached)) return cached[0];

            Texture2D image = Load(path);
            var area = new Rect(0, 0, image.width, image.height);
            Sprite sprite = Sprite.Create(image, area, new Vector2(0.5f, 0.5f), image.height, 0,
                                          SpriteMeshType.FullRect);
            Cache[path] = new[] { sprite };
            return sprite;
        }

        /// <summary>A plain white square, one unit across.</summary>
        public static Sprite Square()
        {
            if (TryGetCached("square", out Sprite[] cached)) return cached[0];

            Texture2D white = Texture2D.whiteTexture;
            Sprite sprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                                          new Vector2(0.5f, 0.5f), white.width, 0,
                                          SpriteMeshType.FullRect);
            Cache["square"] = new[] { sprite };
            return sprite;
        }

        private static bool TryGetCached(string key, out Sprite[] sprites) =>
            Cache.TryGetValue(key, out sprites) && sprites[0] != null;

        private static Texture2D Load(string path)
        {
            var texture = Resources.Load<Texture2D>(path);
            if (texture == null)
                throw new MissingReferenceException($"Missing art: Assets/Resources/{path}");
            return texture;
        }
    }
}
