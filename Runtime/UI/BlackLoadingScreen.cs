using System.Threading.Tasks;
using UnityEngine;

namespace Mwm.Scene.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup), typeof(UnityEngine.UI.GraphicRaycaster))]
    public sealed class BlackLoadingScreen : MonoBehaviour, ISceneLoadingScreen
    {
        [SerializeField, Min(0f)] private float fadeDuration = 0.35f;
        [SerializeField] private int sortingOrder = 9999;

        private CanvasGroup group;

        private void Awake()
        {
            if (transform.parent != null)
            {
                Debug.LogError("Place BlackLoadingScreen on a dedicated root GameObject.", this);
                enabled = false;
                return;
            }

            DontDestroyOnLoad(gameObject);

            Canvas canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            group = GetComponent<CanvasGroup>();
            group.interactable = false;
            group.alpha = 0f;
            group.blocksRaycasts = false;

            var background = new GameObject("Black Background", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            var rect = (RectTransform)background.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = background.GetComponent<UnityEngine.UI.Image>();
            image.color = Color.black;
            image.raycastTarget = true;
        }

        public Task ShowAsync()
        {
            if (!this || !isActiveAndEnabled)
                return Task.CompletedTask;

            group.blocksRaycasts = true;
            return FadeAsync(1f);
        }

        public void ReportProgress(float progress)
        {
            // This screen has no progress indicator.
        }

        public async Task HideAsync()
        {
            if (!this || !isActiveAndEnabled)
                return;

            await FadeAsync(0f);
            if (this && isActiveAndEnabled)
                group.blocksRaycasts = false;
        }

        private void OnDisable()
        {
            if (!group)
                return;

            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        private async Task FadeAsync(float targetAlpha)
        {
            float initialAlpha = group.alpha;
            float duration = fadeDuration;
            if (duration <= 0f || initialAlpha == targetAlpha)
            {
                group.alpha = targetAlpha;
                return;
            }

            double startedAt = Time.realtimeSinceStartupAsDouble;
            while (this && isActiveAndEnabled)
            {
                float elapsed = (float)(Time.realtimeSinceStartupAsDouble - startedAt);
                float progress = Mathf.Clamp01(elapsed / duration);
                group.alpha = Mathf.Lerp(initialAlpha, targetAlpha, progress);
                if (progress >= 1f)
                    return;

                await Awaitable.NextFrameAsync();
            }
        }
    }
}
