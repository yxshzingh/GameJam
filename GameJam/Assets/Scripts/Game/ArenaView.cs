using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>
    /// Keeps the whole arena on screen at any window shape, and the background behind it.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaView : MonoBehaviour
    {
        private Camera view;
        private SpriteRenderer background;

        /// <summary>Just above the top of the screen, where meteors appear.</summary>
        public float SpawnY => GameRules.CameraY(view.orthographicSize)
                               + view.orthographicSize + GameRules.SpawnHeadroom;

        public void Setup(SpriteRenderer backgroundPicture)
        {
            view = GetComponent<Camera>();
            background = backgroundPicture;
            if (background != null) background.sortingOrder = -10;
            Fit();
        }

        private void LateUpdate()
        {
            Effects.CalmDown(Time.unscaledDeltaTime);
            Fit();
        }

        private void Fit()
        {
            float size = GameRules.CameraSize(view.aspect);
            view.orthographicSize = size;
            var centre = new Vector2(0f, GameRules.CameraY(size));
            Vector2 shake = Time.timeScale > 0f ? Random.insideUnitCircle * Effects.ShakeAmount : Vector2.zero;
            transform.position = new Vector3(centre.x + shake.x, centre.y + shake.y, -10f);

            if (background == null || background.sprite == null) return;
            Vector2 picture = background.sprite.bounds.size;
            float scale = Mathf.Max(size * 2f * view.aspect / picture.x, size * 2f / picture.y) * 1.06f;
            background.transform.localScale = new Vector3(scale, scale, 1f);
            background.transform.position = new Vector3(centre.x, centre.y, 5f);
        }
    }
}
