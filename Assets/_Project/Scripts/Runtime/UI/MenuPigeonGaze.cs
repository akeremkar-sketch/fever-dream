using FeverDream.AlterEgo;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FeverDream.UI
{
    /// <summary>
    /// The pigeon on the main menu looks at whoever sits in front of the screen, and glances at a menu entry whenever the
    /// selection moves.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuPigeonGaze : MonoBehaviour
    {
        [SerializeField] private PigeonHeadAnimator face;
        [SerializeField] private Camera view;
        [Tooltip("How long it keeps looking at a newly selected entry.")]
        [SerializeField, Min(0f)] private float glanceSeconds = 1.1f;
        [Tooltip("How far in front of the camera the menu seems to hang, in metres.")]
        [SerializeField, Min(0.1f)] private float menuDistance = 4f;

        private GameObject lastSelected;
        private Vector3 entryPoint;
        private float glanceUntil;

        private void Update()
        {
            var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected != lastSelected)
            {
                // Not for the entry that is selected when the menu opens.
                if (selected != null && lastSelected != null && TryGetPoint(selected, out entryPoint))
                {
                    glanceUntil = Time.time + glanceSeconds;
                    face.GlanceNow();
                }
                lastSelected = selected;
            }
            face.LookAt(Time.time < glanceUntil ? entryPoint : view.transform.position);
        }

        private bool TryGetPoint(GameObject entry, out Vector3 point)
        {
            var canvas = entry.GetComponentInParent<Canvas>();
            if (canvas == null || !(entry.transform is RectTransform rect))
            {
                point = default;
                return false;
            }
            var canvasCamera = canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            Vector3 screen = RectTransformUtility.WorldToScreenPoint(canvasCamera, rect.TransformPoint(rect.rect.center));
            screen.z = menuDistance;
            point = view.ScreenToWorldPoint(screen);
            return true;
        }
    }
}
