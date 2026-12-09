using UnityEngine;

namespace FeverDream.Combat
{
    /// <summary>
    /// How a weapon view is held at rest. The swings are written for a blade whose cutting side faces the view's -Y,
    /// so a model is mounted that way to lead every swing with its edge. A weapon that reads better held differently
    /// between swings (the scythe's blade lying flat, the chain sickle held upright with its blade forward) turns here;
    /// swings and the inspect still use the mounting.
    /// </summary>
    public sealed class WeaponGrip : MonoBehaviour
    {
        [SerializeField, Tooltip("Degrees, in the view's own axes, added to the rest pose while not swinging.")]
        private Vector3 idleEuler;

        public Quaternion IdleRotation => Quaternion.Euler(idleEuler);
    }
}
