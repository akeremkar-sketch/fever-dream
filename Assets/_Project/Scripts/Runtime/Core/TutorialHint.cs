using UnityEngine;

namespace FeverDream.Core
{
    /// <summary>
    /// A trigger box along the level that teaches one move the first time the player walks in. Place them in the order the
    /// level introduces its moves; each shows once per run.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class TutorialHint : MonoBehaviour
    {
        [Tooltip("Key label on the hint card, as the controls list writes it (SPACE, SOL TIK).")]
        [SerializeField] private string key = "SPACE";
        [SerializeField, TextArea] private string text = "ZIPLA";
        [SerializeField, Min(1f)] private float seconds = 5f;
        [SerializeField] private string playerTag = "Player";

        private bool shown;

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void Start()
        {
            // A player that spawns inside the box never "enters" it, so the level's first hint checks once here.
            var box = GetComponent<BoxCollider>();
            var hits = Physics.OverlapBox(transform.TransformPoint(box.center), Vector3.Scale(box.size, transform.lossyScale) * 0.5f,
                transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.CompareTag(playerTag))
                {
                    Show();
                    return;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(playerTag))
            {
                Show();
            }
        }

        private void Show()
        {
            if (shown)
            {
                return;
            }
            shown = true;
            GameHints.Show(key, text, seconds);
        }

        private void OnDrawGizmos()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null)
            {
                return;
            }
            Gizmos.color = new Color(0.3f, 0.92f, 1f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
