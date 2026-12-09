using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FeverDream.Core
{
    /// <summary>
    /// The short loading transition between scenes: the screen fades to the dream's night purple, the next scene loads
    /// behind it, then fades back in. Built on first use and kept across scenes; runs on unscaled time so a paused menu
    /// can start it. Only <see cref="SceneFlow"/> calls it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneTransition : MonoBehaviour
    {
        private const float FadeOutSeconds = 0.22f;
        private const float FadeInSeconds = 0.35f;
        private static readonly Color CurtainColor = new Color(0.07f, 0.03f, 0.13f, 1f);

        private static SceneTransition instance;

        private Image curtain;

        public static bool IsRunning { get; private set; }

        public static void Load(string sceneName)
        {
            if (IsRunning)
            {
                return;
            }
            if (instance == null)
            {
                instance = Create();
            }
            instance.StartCoroutine(instance.Run(sceneName));
        }

        private static SceneTransition Create()
        {
            var root = new GameObject("SceneTransition", typeof(Canvas), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;

            var curtainObject = new GameObject("Curtain", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)curtainObject.transform;
            rect.SetParent(root.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var transition = root.AddComponent<SceneTransition>();
            transition.curtain = curtainObject.GetComponent<Image>();
            transition.SetAlpha(0f);
            return transition;
        }

        private IEnumerator Run(string sceneName)
        {
            IsRunning = true;
            yield return Fade(0f, 1f, FadeOutSeconds);

            GamePause.SetPaused(false);
            var loading = SceneManager.LoadSceneAsync(sceneName);
            while (loading != null && !loading.isDone)
            {
                yield return null;
            }
            // One frame for the new scene's Start calls, so the first visible frame is already set up.
            yield return null;

            yield return Fade(1f, 0f, FadeInSeconds);
            IsRunning = false;
        }

        private IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                SetAlpha(Mathf.SmoothStep(from, to, t / seconds));
                yield return null;
            }
            SetAlpha(to);
        }

        private void SetAlpha(float alpha)
        {
            var color = CurtainColor;
            color.a = alpha;
            curtain.color = color;
            // Clicks are swallowed while the screen is covered, so nothing behind the curtain reacts.
            curtain.raycastTarget = alpha > 0.01f;
            curtain.enabled = alpha > 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
            IsRunning = false;
        }
    }
}
