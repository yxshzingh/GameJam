using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Flying debris and camera shake.</summary>
    public static class Effects
    {
        private const int MostPieces = 120;

        internal static int Pieces;

        public static float ShakeAmount { get; private set; }

        public static void Shake(float amount) => ShakeAmount = Mathf.Max(ShakeAmount, amount);

        public static void CalmDown(float deltaTime) =>
            ShakeAmount = Mathf.MoveTowards(ShakeAmount, 0f, deltaTime);

        public static void Reset() => ShakeAmount = 0f;

        public static void Burst(Vector2 position, float size)
        {
            int count = Mathf.Min(Mathf.RoundToInt(4 + size * 8), MostPieces - Pieces);
            for (int i = 0; i < count; i++)
            {
                var piece = new GameObject("Debris").AddComponent<Debris>();
                piece.Launch(position, size);
            }
        }
    }

    public sealed class Debris : MonoBehaviour
    {
        private const float Life = 0.5f;

        private SpriteRenderer picture;
        private Vector2 velocity;
        private float age;

        private void OnEnable() => Effects.Pieces++;

        private void OnDisable() => Effects.Pieces--;

        public void Launch(Vector2 position, float size)
        {
            transform.position = position;
            transform.localScale = Vector3.one * Random.Range(0.06f, 0.14f);
            velocity = new Vector2(Random.Range(-4f, 4f), Random.Range(1f, 5f)) * (0.6f + size);
            picture = gameObject.AddComponent<SpriteRenderer>();
            picture.sprite = GameArt.Square();
            picture.color = Color.Lerp(new Color(0.35f, 0.25f, 0.18f), new Color(1f, 0.6f, 0.2f),
                                       Random.value);
            picture.sortingOrder = 4;
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age >= Life)
            {
                Destroy(gameObject);
                return;
            }

            velocity.y -= 12f * Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            Color color = picture.color;
            color.a = 1f - age / Life;
            picture.color = color;
        }
    }
}
