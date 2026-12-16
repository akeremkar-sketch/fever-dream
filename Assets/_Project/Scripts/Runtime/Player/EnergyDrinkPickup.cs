using FeverDream.Core;
using UnityEngine;

namespace FeverDream.Player
{
    /// <summary>
    /// Jack's energy drink: walking into it refills part of the health and gives a short sugar rush, during which every
    /// combo pays more Aura. Spins and bobs while it waits; gone once drunk.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class EnergyDrinkPickup : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [Tooltip("Share of maximum health restored.")]
        [SerializeField, Range(0f, 1f)] private float heal = 0.4f;
        [SerializeField, Min(1f)] private float auraMultiplier = 1.5f;
        [SerializeField, Min(0f)] private float boostSeconds = 12f;
        [SerializeField] private float spinSpeed = 90f;
        [SerializeField] private float bobHeight = 0.25f;
        [SerializeField] private string message = "ŞEKER PATLAMASI!\nAURA x{0} · {1} SN";

        private Vector3 visualRest;

        /// <summary>Raised when any energy drink is drunk (the alter ego comments on it).</summary>
        public static event System.Action<EnergyDrinkPickup> AnyDrunk;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            if (visual != null)
            {
                visualRest = visual.localPosition;
            }
        }

        private void Update()
        {
            if (visual == null)
            {
                return;
            }
            visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            visual.localPosition = visualRest + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * bobHeight);
        }

        private void OnTriggerEnter(Collider other)
        {
            // Several player colliders can enter in the same physics step; only the first one drinks.
            if (!gameObject.activeSelf)
            {
                return;
            }
            var player = other.GetComponentInParent<PlayerContext>();
            if (player == null || player.Health.IsDead)
            {
                return;
            }
            player.Health.Heal(player.Health.Max * heal);
            player.Combo.AddAuraBoost(auraMultiplier, boostSeconds);
            GameMessages.Post(string.Format(message, auraMultiplier.ToString("0.#"), Mathf.RoundToInt(boostSeconds)), 2.2f);
            gameObject.SetActive(false);
            AnyDrunk?.Invoke(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            AnyDrunk = null;
        }
    }
}
