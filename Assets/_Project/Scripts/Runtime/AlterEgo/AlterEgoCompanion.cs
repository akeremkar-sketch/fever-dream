using FeverDream.Aura;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.AlterEgo
{
    /// <summary>
    /// The alter ego in person: flies in on its rocket saucer beside the speech bubble whenever it has something to say, and
    /// leaves when the line is over. Purely visual, it has no colliders and never gets in the way of a fight.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AlterEgoCommentator))]
    public sealed class AlterEgoCompanion : MonoBehaviour
    {
        [Tooltip("The model. Hidden while the alter ego is silent.")]
        [SerializeField] private Transform visual;
        [SerializeField] private PigeonHeadAnimator face;
        [Tooltip("Where it hovers while talking, in camera space (x right, y up, z forward).")]
        [SerializeField] private Vector3 talkOffset = new Vector3(-4.2f, -0.7f, 6.8f);
        [Tooltip("Where it comes from and leaves to, in camera space.")]
        [SerializeField] private Vector3 awayOffset = new Vector3(-13f, 5f, 6f);
        [SerializeField, Min(0.1f)] private float flySeconds = 0.55f;
        [Tooltip("Geometry it must not fly behind: it comes closer instead, scaled down so it looks the same size.")]
        [SerializeField] private LayerMask environmentMask = 1 << 8;
        [SerializeField, Min(0.5f)] private float minimumDistance = 1.6f;

        private AlterEgoCommentator commentator;
        private Vector3 fullScale;
        private float presence;
        private float talkUntil;
        private float shownDistance = 1f;

        private void Awake()
        {
            commentator = GetComponent<AlterEgoCommentator>();
            if (visual == null)
            {
                enabled = false;
                return;
            }
            fullScale = visual.localScale;
            visual.gameObject.SetActive(false);
        }

        private void OnEnable() => commentator.LineSpoken += HandleLine;

        private void OnDisable() => commentator.LineSpoken -= HandleLine;

        private void HandleLine(string line, AuraTier tier)
        {
            talkUntil = Time.time + commentator.CurrentLineDuration;
            // Closes its beak a little before the bubble goes.
            face.Speak(commentator.CurrentLineDuration * 0.8f);
        }

        /// <summary>After the camera has moved this frame, or the model would tremble against the view.</summary>
        private void LateUpdate()
        {
            bool talking = Time.time < talkUntil;
            presence = Mathf.MoveTowards(presence, talking ? 1f : 0f, Time.deltaTime / flySeconds);
            var player = PlayerContext.Current;
            bool shown = presence > 0f && player != null;
            if (visual.gameObject.activeSelf != shown)
            {
                visual.gameObject.SetActive(shown);
                shownDistance = 1f;
            }
            if (!shown)
            {
                return;
            }

            Transform view = player.Camera.ViewCamera.transform;
            float eased = presence * presence * (3f - 2f * presence);
            Vector3 offset = Vector3.Lerp(awayOffset, talkOffset, eased);
            offset.y += Mathf.Sin(Time.time * 2.4f) * 0.12f;
            // Follows the turn of the head but not its pitch or shake: it hovers in the world, not on the screen.
            Vector3 toPoint = Quaternion.Euler(0f, view.eulerAngles.y, 0f) * offset;

            float distance = toPoint.magnitude;
            float target = 1f;
            if (Physics.SphereCast(view.position, 0.5f, toPoint / distance, out var hit, distance, environmentMask, QueryTriggerInteraction.Ignore))
            {
                target = Mathf.Max(minimumDistance, hit.distance - 0.4f) / distance;
            }
            shownDistance = target < shownDistance ? target : Mathf.MoveTowards(shownDistance, target, Time.deltaTime * 1.5f);

            visual.position = view.position + toPoint * shownDistance;
            visual.localScale = fullScale * shownDistance;
            Vector3 toViewer = view.position - visual.position;
            toViewer.y = 0f;
            float lean = Mathf.Sin(Time.time * 2.7f) * 3f;
            visual.rotation = Quaternion.LookRotation(toViewer) * Quaternion.Euler(0f, 0f, lean + (1f - eased) * 25f);
            face.LookAt(view.position);
        }
    }
}
