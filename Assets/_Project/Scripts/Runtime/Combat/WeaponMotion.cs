using System;
using UnityEngine;

namespace FeverDream.Combat
{
    /// <summary>
    /// How one weapon moves in first person: a pose path for each swing type its moves use, and its inspect.
    /// Poses are in the weapon holder's space (the camera's), for the view as mounted: cutting side on the view's -Y,
    /// blade length along +Z. <see cref="WeaponSwingAnimator"/> plays the swings, <see cref="WeaponInspect"/> the inspect.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Motion_", menuName = "Fever Dream/Combat/Weapon Motion")]
    public sealed class WeaponMotion : ScriptableObject
    {
        /// <summary>Stored by number: give new eases a new number, never renumber or reuse an existing one.</summary>
        public enum Ease
        {
            Linear = 0,
            In = 1,
            Out = 2,
            InOut = 3,
            OutBack = 4,
        }

        [Serializable]
        public struct Pose
        {
            [Tooltip("Metres, in the camera's space: X right, Y up, Z forward.")]
            public Vector3 position;
            [Tooltip("Degrees. X pitches the blade, Y turns it left and right, Z rolls it around its length. "
                + "Blended per axis, so a path can turn more than half a turn: -260 after 100 is a whole spin.")]
            public Vector3 euler;

            public Pose(Vector3 position, Vector3 euler)
            {
                this.position = position;
                this.euler = euler;
            }
        }

        [Serializable]
        public sealed class Swing
        {
            public SwingType swing;
            [Tooltip("Reached from the rest pose during the move's startup; the hit lands as the sweep leaves it.")]
            public Pose windup;
            [Tooltip("Poses the blade passes through after the wind-up, in order. The last is where the sweep ends; "
                + "the move's recovery then eases it home.")]
            public Pose[] path = new Pose[1];
            [Tooltip("Seconds from the wind-up pose to the last path pose. Never longer than the move's recovery.")]
            [Min(0.01f)] public float sweepDuration = 0.08f;
            public Ease sweepEase = Ease.Out;
        }

        [Serializable]
        public struct InspectKey
        {
            [Tooltip("Seconds it takes to reach this pose from the previous one.")]
            [Min(0f)] public float duration;
            [Tooltip("Metres the balance point moves away from where it rests, in the camera's space.")]
            public Vector3 offset;
            [Tooltip("Degrees added to the rest pose (the mounting, without the grip). X and Y aim the blade, Z rolls "
                + "it around its own length. Whole turns count: -720 on X is two spins.")]
            public Vector3 euler;
            public Ease moveEase;
            public Ease turnEase;
            [Tooltip("Blade trail while moving into this pose.")]
            public bool trail;
        }

        [SerializeField] private Swing[] swings = new Swing[0];

        [Header("Inspect")]
        [Tooltip("Point the inspect turns the weapon around, in metres along the view's length from its origin.")]
        [SerializeField] private float balancePoint = 0.28f;
        [Tooltip("Poses in order, starting from the rest pose. End on the rest pose again (no offset, whole turns only) "
            + "for a seamless finish and loop; anything else is eased home, or into the next round.")]
        [SerializeField] private InspectKey[] inspect = new InspectKey[0];

        public float BalancePoint => balancePoint;
        public int InspectLength => inspect.Length;

        public InspectKey GetInspectKey(int index) => inspect[index];

        /// <summary>The path for a swing type, or null when this weapon has none.</summary>
        public Swing Find(SwingType type)
        {
            foreach (Swing swing in swings)
            {
                if (swing.swing == type)
                {
                    return swing;
                }
            }
            return null;
        }

        public static float Apply(Ease ease, float t)
        {
            switch (ease)
            {
                case Ease.In:
                    return t * t;
                case Ease.Out:
                    return 1f - (1f - t) * (1f - t) * (1f - t);
                case Ease.InOut:
                    return t * t * (3f - 2f * t);
                case Ease.OutBack:
                    // Runs about 10 % past the pose and comes back: the give of a catch.
                    return 1f + 2.70158f * (t - 1f) * (t - 1f) * (t - 1f) + 1.70158f * (t - 1f) * (t - 1f);
                default:
                    return t;
            }
        }
    }
}
