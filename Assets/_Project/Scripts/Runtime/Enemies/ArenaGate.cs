using FeverDream.Core;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// A way out that stays shut until every enemy of its arena is down: a turnstile, a security barrier, the Aura
    /// elevator. Opening switches the blocking colliders off and slides or turns the moving parts.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ArenaGate : MonoBehaviour
    {
        [SerializeField] private EnemyArena arena;
        [Tooltip("Colliders that block the way while the gate is shut.")]
        [SerializeField] private Collider[] blockers = new Collider[0];
        [Tooltip("Parts that move when the gate opens (doors, flaps, tape).")]
        [SerializeField] private Transform[] movingParts = new Transform[0];
        [Tooltip("Local offset each moving part gets when open; the offsets are listed in the same order.")]
        [SerializeField] private Vector3[] openOffsets = new Vector3[0];
        [Tooltip("Local rotation (degrees) each moving part adds when open.")]
        [SerializeField] private Vector3[] openRotations = new Vector3[0];
        [Tooltip("Shown only while shut (a red light, a tape), and shown only when open (a green glow).")]
        [SerializeField] private GameObject[] shutOnly = new GameObject[0];
        [SerializeField] private GameObject[] openOnly = new GameObject[0];
        [SerializeField, Min(0.05f)] private float openDuration = 0.8f;
        [SerializeField] private string openMessage = "YOL AÇIK!";
        [Tooltip("Shown when the player walks up to the shut gate. {0} is how many enemies are left.")]
        [SerializeField] private string lockedMessage = "KAPI KİLİTLİ · {0} DÜŞMAN KALDI";
        [Tooltip("How close (metres) the player must come for the locked message.")]
        [SerializeField, Min(0.5f)] private float lockedHintRadius = 4.5f;
        [SerializeField, Min(0.5f)] private float lockedHintCooldown = 4f;

        private Vector3[] closedPositions;
        private Quaternion[] closedRotations;
        private float openStart = -1f;
        private float nextLockedHint;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            closedPositions = new Vector3[movingParts.Length];
            closedRotations = new Quaternion[movingParts.Length];
            for (int i = 0; i < movingParts.Length; i++)
            {
                closedPositions[i] = movingParts[i].localPosition;
                closedRotations[i] = movingParts[i].localRotation;
            }
            SetShown(false);
        }

        private void OnEnable()
        {
            if (arena != null)
            {
                arena.Cleared += Open;
            }
        }

        private void OnDisable()
        {
            if (arena != null)
            {
                arena.Cleared -= Open;
            }
        }

        private void Start()
        {
            // An arena with nothing in it (or already cleared) never fires Cleared.
            if (arena == null || arena.IsCleared)
            {
                Open();
            }
        }

        public void Open()
        {
            if (IsOpen)
            {
                return;
            }
            IsOpen = true;
            foreach (var blocker in blockers)
            {
                blocker.enabled = false;
            }
            SetShown(true);
            openStart = Time.time;
            if (!string.IsNullOrEmpty(openMessage) && arena != null && !arena.IsEmpty)
            {
                GameMessages.Post(openMessage);
            }
        }

        private void Update()
        {
            if (!IsOpen)
            {
                HintWhileLocked();
                return;
            }
            if (openStart < 0f)
            {
                return;
            }
            float t = Mathf.Clamp01((Time.time - openStart) / openDuration);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);
            for (int i = 0; i < movingParts.Length; i++)
            {
                Vector3 offset = i < openOffsets.Length ? openOffsets[i] : Vector3.zero;
                Vector3 euler = i < openRotations.Length ? openRotations[i] : Vector3.zero;
                movingParts[i].localPosition = closedPositions[i] + offset * eased;
                movingParts[i].localRotation = closedRotations[i] * Quaternion.Euler(euler * eased);
            }
            if (t >= 1f)
            {
                openStart = -1f;
            }
        }

        /// <summary>A shut gate looks like a wall; walking up to it says why it is shut and how many enemies are left.</summary>
        private void HintWhileLocked()
        {
            if (Time.time < nextLockedHint || arena == null || string.IsNullOrEmpty(lockedMessage))
            {
                return;
            }
            var player = FeverDream.Player.PlayerContext.Current;
            if (player == null)
            {
                return;
            }
            Vector3 offset = player.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > lockedHintRadius * lockedHintRadius)
            {
                return;
            }
            nextLockedHint = Time.time + lockedHintCooldown;
            GameMessages.Post(string.Format(lockedMessage, Mathf.Max(1, arena.Remaining)), 2.2f);
        }

        private void SetShown(bool open)
        {
            foreach (var go in shutOnly)
            {
                if (go != null)
                {
                    go.SetActive(!open);
                }
            }
            foreach (var go in openOnly)
            {
                if (go != null)
                {
                    go.SetActive(open);
                }
            }
        }
    }
}
