using FeverDream.Core;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Combat
{
    /// <summary>
    /// Cosmetic weapon inspect: the equipped form's <see cref="WeaponMotion"/> keys, played around its balance point
    /// (the katana pinwheels, is caught upright, shows both flats and is flicked clean). One press plays one round; while the key stays down the rounds follow each other, as in
    /// Counter-Strike. This component only decides when the inspect may run and what its pose is;
    /// <see cref="WeaponSwingAnimator"/> asks for that pose while no swing plays and stays the one writer of the weapon view.
    /// Attacks, dodges, grapples, mantles and hits end it at once. Scaled time, like the swings.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WeaponSwingAnimator))]
    public sealed class WeaponInspect : MonoBehaviour
    {
        private PlayerContext context;
        private WeaponMotion motion;
        private bool playing;
        private float elapsed;
        private int segment;
        private float segmentStart;

        public bool IsPlaying => playing;

        /// <summary>
        /// Whether the last <see cref="Step"/> that returned true began a round: a fresh press, or the next round of a
        /// held key. The swing animator then fades out whatever gap there is to the round's first pose.
        /// </summary>
        public bool RoundBegan { get; private set; }

        private void Awake()
        {
            context = GetComponentInParent<PlayerContext>();
            if (context == null)
            {
                Debug.LogError($"{name}: WeaponInspect needs a PlayerContext on a parent.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            context.Weapon.MoveStarted += HandleMoveStarted;
            context.DamageReceiver.Damaged += HandleDamaged;
            context.Respawner.Downed += HandleDowned;
        }

        private void OnDisable()
        {
            playing = false;
            if (context == null)
            {
                return;
            }
            context.Weapon.MoveStarted -= HandleMoveStarted;
            context.DamageReceiver.Damaged -= HandleDamaged;
            context.Respawner.Downed -= HandleDowned;
        }

        /// <summary>
        /// Advances the inspect by one frame and gives its pose in the weapon view's parent space. False while no inspect
        /// plays: the caller then poses the weapon itself. Only <see cref="WeaponSwingAnimator"/> calls this, once per
        /// LateUpdate in which no swing plays: after every Update, so a dodge or grapple started this frame already blocks it.
        /// </summary>
        public bool Step(float deltaTime, Vector3 restPosition, Vector3 restEuler,
            out Vector3 position, out Quaternion rotation, out bool trailOn)
        {
            position = restPosition;
            rotation = Quaternion.identity;
            trailOn = false;
            RoundBegan = false;
            if (!enabled || Blocked())
            {
                playing = false;
                return false;
            }

            if (playing)
            {
                // A second press is never read while it plays: a restart would yank the blade back out of the spin.
                elapsed += deltaTime;
            }
            else if (context.Input.InspectPressed && HasInspect())
            {
                BeginRound(0f);
            }
            else
            {
                return false;
            }

            SkipFinishedKeys();
            if (segment >= motion.InspectLength && context.Input.InspectHeld)
            {
                // The key is still down: play it again. segmentStart is the length of the whole round here, and the
                // time this frame ran past it carries into the next round, so the loop keeps its pace.
                BeginRound(elapsed - segmentStart);
                SkipFinishedKeys();
            }
            if (segment >= motion.InspectLength)
            {
                // Finished. Also where a round shorter than one frame ends up: it cannot loop.
                playing = false;
                return false;
            }

            WeaponMotion.InspectKey from = segment > 0 ? motion.GetInspectKey(segment - 1) : default;
            WeaponMotion.InspectKey to = motion.GetInspectKey(segment);
            float t = (elapsed - segmentStart) / to.duration;
            Vector3 offset = Vector3.LerpUnclamped(from.offset, to.offset, WeaponMotion.Apply(to.moveEase, t));
            // Euler angles are blended per axis, like the swings: a slerp could not hold more than half a turn.
            Vector3 euler = Vector3.LerpUnclamped(from.euler, to.euler, WeaponMotion.Apply(to.turnEase, t));

            var pivot = new Vector3(0f, 0f, motion.BalancePoint);
            rotation = Quaternion.Euler(restEuler + euler);
            position = restPosition + offset + Quaternion.Euler(restEuler) * pivot - rotation * pivot;
            trailOn = to.trail;
            return true;
        }

        private void BeginRound(float startTime)
        {
            playing = true;
            elapsed = startTime;
            segment = 0;
            segmentStart = 0f;
            RoundBegan = true;
        }

        private void SkipFinishedKeys()
        {
            while (segment < motion.InspectLength && elapsed >= segmentStart + motion.GetInspectKey(segment).duration)
            {
                segmentStart += motion.GetInspectKey(segment).duration;
                segment++;
            }
        }

        /// <summary>Takes the equipped form's motion for the round about to start; false when it has no inspect.</summary>
        private bool HasInspect()
        {
            TsunagiFormData form = context.Weapon.Form;
            motion = form != null ? form.motion : null;
            return motion != null && motion.InspectLength > 0;
        }

        /// <summary>The weapon hand is busy or gone: the states in which TsunagiWeapon and PlayerDodge refuse to act, and their own actions.</summary>
        private bool Blocked()
        {
            MovementState state = context.Movement.State;
            return context.Health.IsDead || context.Weapon.IsAttacking || context.Dodge.IsDashing
                || state == MovementState.Grappling || state == MovementState.Mantling;
        }

        // Step is not called while a swing plays, so without this the inspect would pick up again after the swing.
        private void HandleMoveStarted(ComboMove move) => playing = false;

        private void HandleDamaged(DamageInfo info) => playing = false;

        private void HandleDowned(RespawnReason reason) => playing = false;
    }
}
