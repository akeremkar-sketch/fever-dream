using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Combat
{
    /// <summary>
    /// Procedural first-person swings: wind-up during startup, a fast sweep along the equipped form's
    /// <see cref="WeaponMotion"/> path at the hit frame, then settle back. Uses scaled time so hit stop freezes the
    /// blade mid-swing.
    /// The only component that poses the weapon view: between swings it eases to the rest pose, or shows the pose
    /// <see cref="WeaponInspect"/> hands it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeaponSwingAnimator : MonoBehaviour
    {
        [SerializeField] private TsunagiWeapon weapon;
        [SerializeField] private TrailRenderer trail;
        [Tooltip("Optional cosmetic inspect. Found on this object when empty.")]
        [SerializeField] private WeaponInspect inspect;

        [Header("Idle")]
        [SerializeField] private Vector3 idlePosition = new Vector3(0.32f, -0.32f, 0.5f);
        [SerializeField] private Vector3 idleEuler = new Vector3(-20f, -12f, 0f);
        [SerializeField, Min(0f)] private float idleSharpness = 14f;
        [SerializeField, Min(0f)] private float bobAmount = 0.015f;
        [SerializeField, Min(0f)] private float bobFrequency = 9f;

        [Header("Swing")]
        [Tooltip("Seconds in which a swing or an inspect that starts with the blade away from the rest pose (mid-inspect, "
            + "still easing back) pulls it onto its own path. A swing never takes longer than its wind-up.")]
        [SerializeField, Min(0.01f)] private float handOverDuration = 0.06f;

        private PlayerMovement movement;
        private ComboMove move;
        private WeaponMotion.Swing swing;
        private float elapsed;
        private bool playing;
        private Quaternion grip = Quaternion.identity;
        private float bobPhase;
        private Vector3 handOverPosition;
        private Quaternion handOverRotation = Quaternion.identity;
        private float handOver;

        private void Awake()
        {
            if (weapon == null)
            {
                weapon = GetComponentInParent<TsunagiWeapon>();
            }
            if (inspect == null)
            {
                inspect = GetComponent<WeaponInspect>();
            }
            movement = GetComponentInParent<PlayerMovement>();
            ReadGrip(transform.childCount > 0 ? transform.GetChild(0).gameObject : null);
            transform.localPosition = idlePosition;
            transform.localRotation = IdleRotation;
            SetTrail(false);
        }

        private void OnEnable()
        {
            weapon.MoveStarted += Play;
        }

        private void OnDisable()
        {
            weapon.MoveStarted -= Play;
        }

        private void Play(ComboMove next)
        {
            WeaponMotion motion = weapon.Form != null ? weapon.Form.motion : null;
            swing = motion != null ? motion.Find(next.swing) : null;
            if (swing == null || swing.path == null || swing.path.Length == 0)
            {
                Debug.LogWarning($"{name}: {(motion != null ? motion.name : "no weapon motion")} has no {next.swing} swing.", this);
                playing = false;
                return;
            }
            move = next;
            elapsed = 0f;
            playing = true;
            // The wind-up is written from the idle pose, but the blade can be anywhere: mid-inspect, or still easing back.
            BeginHandOver(idlePosition, IdleRotation);
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            Vector3 restPosition = idlePosition + Bob(dt);
            if (!playing)
            {
                if (inspect != null)
                {
                    // The inspect keys are written for the blade as mounted, so they start from the rest pose without the grip.
                    if (inspect.Step(dt, restPosition, idleEuler,
                        out Vector3 inspectPosition, out Quaternion inspectRotation, out bool inspectTrail))
                    {
                        // Every round starts from the rest pose; the blade may be elsewhere (still easing back, or at
                        // the end of a held round whose keys do not come home).
                        if (inspect.RoundBegan)
                        {
                            BeginHandOver(restPosition, Quaternion.Euler(idleEuler));
                        }
                        Write(inspectPosition, inspectRotation, dt, handOverDuration);
                        SetTrail(inspectTrail);
                        return;
                    }
                }

                float blend = 1f - Mathf.Exp(-idleSharpness * dt);
                transform.localPosition = Vector3.Lerp(transform.localPosition, restPosition, blend);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, IdleRotation, blend);
                SetTrail(false);
                return;
            }

            elapsed += dt;
            WeaponMotion.Pose from = swing.windup;
            WeaponMotion.Pose to = swing.path[swing.path.Length - 1];
            float windup = Mathf.Max(move.startup, 0.0001f);
            float sweep = Mathf.Min(swing.sweepDuration, Mathf.Max(move.recovery, 0.0001f));
            float settle = Mathf.Max(move.recovery - sweep, 0.0001f);

            Vector3 position;
            Quaternion rotation;
            // To and from the rest pose by the shortest way round (a held grip can stand near a quarter turn of pitch,
            // where Euler blends tumble); the sweep itself blends per axis, so a spin can turn more than half a turn.
            if (elapsed < windup)
            {
                float t = Smooth(elapsed / windup);
                position = Vector3.Lerp(idlePosition, from.position, t);
                rotation = Quaternion.Slerp(IdleRotation, Quaternion.Euler(from.euler), t);
                SetTrail(false);
            }
            else if (elapsed < windup + sweep)
            {
                SamplePath(WeaponMotion.Apply(swing.sweepEase, (elapsed - windup) / sweep), out position, out rotation);
                SetTrail(true);
            }
            else if (elapsed < windup + sweep + settle)
            {
                float t = Smooth((elapsed - windup - sweep) / settle);
                position = Vector3.Lerp(to.position, restPosition, t);
                // The shortest way round also keeps a 360° spin from unwinding backwards.
                rotation = Quaternion.Slerp(Quaternion.Euler(to.euler), IdleRotation, t);
                SetTrail(t < 0.3f);
            }
            else
            {
                playing = false;
                return;
            }

            // Gone before the wind-up ends, so the blade is on the swing's own path at the hit frame.
            Write(position, rotation, dt, Mathf.Min(handOverDuration, windup));
        }

        /// <summary>
        /// Remembers how far the blade is from the pose the swing or inspect that takes over starts at;
        /// <see cref="Write"/> fades that difference out instead of letting the blade jump.
        /// </summary>
        private void BeginHandOver(Vector3 startPosition, Quaternion startRotation)
        {
            handOverPosition = transform.localPosition - startPosition;
            handOverRotation = transform.localRotation * Quaternion.Inverse(startRotation);
            handOver = 1f;
        }

        /// <summary>Poses the weapon view for a swing or an inspect. Besides the idle easing, nothing else writes it.</summary>
        private void Write(Vector3 position, Quaternion rotation, float dt, float handOverTime)
        {
            if (handOver > 0f)
            {
                handOver = Mathf.Max(0f, handOver - dt / handOverTime);
                // Squared: most of the gap closes in the first frames, so the take-over reads as a whip, not a drift.
                float weight = handOver * handOver;
                position += handOverPosition * weight;
                rotation = Quaternion.Slerp(Quaternion.identity, handOverRotation, weight) * rotation;
            }
            transform.localPosition = position;
            transform.localRotation = rotation;
        }

        private Vector3 Bob(float dt)
        {
            if (movement == null || !movement.IsGrounded || movement.HorizontalSpeed < 1f)
            {
                return Vector3.zero;
            }
            bobPhase += dt * bobFrequency * Mathf.Clamp(movement.HorizontalSpeed / 6.5f, 0.5f, 2f);
            return new Vector3(Mathf.Cos(bobPhase) * bobAmount, Mathf.Abs(Mathf.Sin(bobPhase)) * bobAmount, 0f);
        }

        /// <summary>
        /// Replaces the weapon model under this holder with an instance of the prefab and takes over its TrailRenderer.
        /// </summary>
        public void ReplaceView(GameObject viewPrefab)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
            var view = Instantiate(viewPrefab, transform, false);
            view.name = viewPrefab.name;
            ReadGrip(view);
            trail = view.GetComponentInChildren<TrailRenderer>(true);
            SetTrail(false);
        }

        /// <summary>The rest pose, with the equipped view held as its <see cref="WeaponGrip"/> asks.</summary>
        private Quaternion IdleRotation => Quaternion.Euler(idleEuler) * grip;

        private void ReadGrip(GameObject view)
        {
            grip = view != null && view.TryGetComponent(out WeaponGrip held) ? held.IdleRotation : Quaternion.identity;
        }

        private void SetTrail(bool emitting)
        {
            if (trail != null)
            {
                trail.emitting = emitting;
            }
        }

        /// <summary>
        /// The pose at <paramref name="u"/> (0 at the wind-up, 1 at the last path pose; an overshooting ease runs past
        /// it). Each pose to pose step takes an equal share; the position follows a Catmull-Rom curve through them so
        /// the blade travels in arcs, the angles blend per axis.
        /// </summary>
        private void SamplePath(float u, out Vector3 position, out Quaternion rotation)
        {
            int count = swing.path.Length;
            float scaled = u * count;
            int segment = Mathf.Clamp(Mathf.FloorToInt(scaled), 0, count - 1);
            float t = scaled - segment;
            Vector3 p1 = PathPose(segment - 1).position;
            Vector3 p2 = PathPose(segment).position;
            Vector3 p0 = segment > 0 ? PathPose(segment - 2).position : p1;
            Vector3 p3 = segment < count - 1 ? PathPose(segment + 1).position : p2;
            position = 0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t
                + (3f * p1 - p0 - 3f * p2 + p3) * t * t * t);
            rotation = Quaternion.Euler(Vector3.LerpUnclamped(PathPose(segment - 1).euler, PathPose(segment).euler, t));
        }

        /// <summary>Path pose by index, where -1 is the wind-up.</summary>
        private WeaponMotion.Pose PathPose(int index) => index < 0 ? swing.windup : swing.path[index];

        private static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
