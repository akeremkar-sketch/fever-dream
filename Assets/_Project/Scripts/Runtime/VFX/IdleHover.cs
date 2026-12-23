using UnityEngine;

namespace FeverDream.VFX
{
    /// <summary>
    /// Keeps a prop alive in place: it bobs up and down and rocks around its pivot. Slow and wide reads as floating, fast
    /// and small as fidgeting. Purely visual.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IdleHover : MonoBehaviour
    {
        [Tooltip("Height of the bob in metres, up and down from the resting place.")]
        [SerializeField, Min(0f)] private float bobHeight = 0.12f;
        [Tooltip("Rocking in degrees around the prop's own axes (x nods, y turns, z leans).")]
        [SerializeField] private Vector3 rockDegrees = new Vector3(2f, 4f, 3f);
        [SerializeField, Min(0.05f)] private float period = 3f;

        private Vector3 restPosition;
        private Quaternion restRotation;

        private void Awake()
        {
            restPosition = transform.localPosition;
            restRotation = transform.localRotation;
        }

        private void Update()
        {
            float angle = Time.time / period * Mathf.PI * 2f;
            transform.localPosition = restPosition + Vector3.up * (Mathf.Sin(angle) * bobHeight);
            // Each axis has its own pace, so the motion never looks like a loop.
            var rock = new Vector3(Mathf.Sin(angle * 0.7f + 1f) * rockDegrees.x, Mathf.Sin(angle * 0.45f) * rockDegrees.y, Mathf.Sin(angle * 0.85f + 2f) * rockDegrees.z);
            transform.localRotation = restRotation * Quaternion.Euler(rock);
        }
    }
}
