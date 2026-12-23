using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>A puddle of suds: whoever runs through it keeps sliding. Grows in, lies a while and dries up.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class SoapSlick : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float lifetime = 7f;
        [SerializeField, Min(0.05f)] private float growSeconds = 0.25f;
        [SerializeField, Min(0.05f)] private float drySeconds = 0.8f;
        [Tooltip("How long the floor stays slippery after leaving the puddle.")]
        [SerializeField, Min(0.02f)] private float afterglow = 0.18f;

        private Vector3 fullScale;
        private float age;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            fullScale = transform.localScale;
            transform.localScale = Vector3.zero;
        }

        private void Update()
        {
            age += Time.deltaTime;
            float size = Mathf.Min(Mathf.Clamp01(age / growSeconds), Mathf.Clamp01((lifetime - age) / drySeconds));
            transform.localScale = fullScale * size;
            if (age >= lifetime)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            var player = other.GetComponentInParent<PlayerContext>();
            if (player != null)
            {
                player.Movement.SetSlippery(afterglow);
            }
        }
    }
}
