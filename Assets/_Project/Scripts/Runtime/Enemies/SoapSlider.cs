using FeverDream.Core;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// Sabun. Slides past the player and leaves puddles of suds (<see cref="SoapSlick"/>) that take the grip out of the
    /// floor. Weak on its own, but it turns the arena against the player.
    /// </summary>
    public sealed class SoapSlider : RushingEnemy
    {
        [SerializeField] private SoapSlick slickPrefab;
        [Tooltip("Metres between two puddles along the slide.")]
        [SerializeField, Min(0.5f)] private float slickSpacing = 3.2f;

        private Vector3 lastSlick;

        protected override void OnRushStarted() => DropSlick();

        protected override void OnRushTick()
        {
            if (Flat(transform.position - lastSlick).sqrMagnitude >= slickSpacing * slickSpacing)
            {
                DropSlick();
            }
        }

        private void DropSlick()
        {
            lastSlick = transform.position;
            if (slickPrefab == null
                || !Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out var hit, 1.5f, EnvironmentMask, QueryTriggerInteraction.Ignore))
            {
                return;
            }
            Instantiate(slickPrefab, hit.point, Quaternion.LookRotation(RushDirection), RuntimeHierarchy.GetGroup("Hazards"));
        }
    }
}
