using UnityEngine;

namespace FeverDream.Combat
{
    /// <summary>
    /// How a weapon view sits in the hand at rest. The swings are written for a blade whose cutting side faces the
    /// view's -Y, so a model is mounted that way to lead every swing with its edge. A weapon that looks better turned
    /// at rest (the scythe's blade lying flat instead of hanging down) turns about its length here, between swings only.
    /// </summary>
    public sealed class WeaponGrip : MonoBehaviour
    {
        [SerializeField, Tooltip("Degrees about the view's forward axis while not swinging.")]
        private float idleRoll;

        public float IdleRoll => idleRoll;
    }
}
