using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// A stat out of a few points, drawn as separate segments inside a framed track. Whole segments read at a glance and
    /// keep the fill inside the frame; a stretched fill image cut square at its end did neither.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiStatBar : MonoBehaviour
    {
        [Tooltip("One image per point, left to right.")]
        [SerializeField] private Image[] segments = new Image[5];
        [Tooltip("Opacity of the colour on segments above the value.")]
        [SerializeField, Range(0f, 1f)] private float emptyAlpha = 0.16f;

        public int Max => segments.Length;

        public void Show(int value, Color color)
        {
            Color empty = new Color(color.r, color.g, color.b, color.a * emptyAlpha);
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].color = i < value ? color : empty;
            }
        }
    }
}
