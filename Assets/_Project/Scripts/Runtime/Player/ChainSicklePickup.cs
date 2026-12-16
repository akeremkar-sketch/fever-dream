using FeverDream.Core;
using UnityEngine;

namespace FeverDream.Player
{
    /// <summary>
    /// The Zincirli Kama hand-over in the first level: while it waits the grapple is locked, walking into it unlocks the
    /// grapple, posts a short message and shows the grapple hint. Spins and bobs like the other pickups. Levels without
    /// one keep the grapple open.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class ChainSicklePickup : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private float spinSpeed = 70f;
        [SerializeField] private float bobHeight = 0.2f;
        [SerializeField] private string message = "ZİNCİRLİ KAMA SENİN!";
        [SerializeField] private string hintKey = "E";
        [SerializeField, TextArea] private string hintText = "CAMGÖBEĞİ NOKTAYA BAK, KANCAYI AT";

        private Vector3 visualRest;
        private bool taken;

        /// <summary>Raised when the Zincirli Kama is picked up (the alter ego comments on it).</summary>
        public static event System.Action<ChainSicklePickup> AnyTaken;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            if (visual != null)
            {
                visualRest = visual.localPosition;
            }
        }

        private void Start()
        {
            // PlayerContext registers in Awake, so the player is known here.
            var player = PlayerContext.Current;
            if (player != null)
            {
                player.Movement.GrappleUnlocked = false;
            }
        }

        private void Update()
        {
            if (visual == null)
            {
                return;
            }
            visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            visual.localPosition = visualRest + Vector3.up * (Mathf.Sin(Time.time * 2f) * bobHeight);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (taken)
            {
                return;
            }
            var player = other.GetComponentInParent<PlayerContext>();
            if (player == null || player.Health.IsDead)
            {
                return;
            }
            taken = true;
            player.Movement.GrappleUnlocked = true;
            GameMessages.Post(message, 2.2f);
            GameHints.Show(hintKey, hintText, 6f);
            gameObject.SetActive(false);
            AnyTaken?.Invoke(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            AnyTaken = null;
        }
    }
}
