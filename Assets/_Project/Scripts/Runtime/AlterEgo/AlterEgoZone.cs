using UnityEngine;

namespace FeverDream.AlterEgo
{
    /// <summary>
    /// A trigger box that makes the alter ego speak when the player walks in: secret corners (SecretFound), the shower
    /// shaft (ShowerShaft) and any other place-bound line. Speaks once per run.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class AlterEgoZone : MonoBehaviour
    {
        [SerializeField] private AlterEgoEvent trigger = AlterEgoEvent.SecretFound;
        [SerializeField] private string playerTag = "Player";

        private bool spoken;

        public AlterEgoEvent Trigger => trigger;

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (spoken || !other.CompareTag(playerTag) || AlterEgoCommentator.Current == null)
            {
                return;
            }
            spoken = true;
            AlterEgoCommentator.Current.Say(trigger);
        }

        private void OnDrawGizmos()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null)
            {
                return;
            }
            Gizmos.color = new Color(0.6f, 0.9f, 1f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
