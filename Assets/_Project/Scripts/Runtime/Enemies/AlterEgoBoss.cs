using System;
using FeverDream.Core;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// The final fight: the alter ego on its rocket saucer. It circles above the arena and fires fans of Aura bolts, then
    /// dives at the player. After its last dive the engines stall and it hangs low for a few seconds: that is the opening.
    /// Hits in the air (off a grapple or a jump) also bring it down after a few. Every lost third of its health makes the
    /// fans wider and adds a dive.
    /// </summary>
    public sealed class AlterEgoBoss : EnemyBase
    {
        private enum Phase
        {
            Waiting,
            Hover,
            Volley,
            Aim,
            Dive,
            Stalled,
        }

        [SerializeField] private string bossName = "ALTER EGO";
        [SerializeField] private PieProjectile boltPrefab;
        [SerializeField] private Transform muzzle;
        [Tooltip("Tilted and shaken by the flight; the model hangs below it.")]
        [SerializeField] private Transform visual;

        [Header("Flight")]
        [Tooltip("Height of the saucer above the arena floor while it circles.")]
        [SerializeField, Min(1f)] private float hoverHeight = 4.2f;
        [SerializeField, Min(1f)] private float orbitRadius = 9f;
        [SerializeField, Min(0f)] private float orbitDegreesPerSecond = 38f;
        [SerializeField, Min(1f)] private float flightAcceleration = 26f;
        [Tooltip("Height of the saucer above the floor during a dive and while stalled.")]
        [SerializeField, Min(0f)] private float lowHeight = 0.7f;
        [Tooltip("Never circles closer to the player than this, so the saucer does not hang over their head and fill the view.")]
        [SerializeField, Min(0f)] private float circleClearance = 7f;
        [Tooltip("Distance it slides away to while it sinks after a stall.")]
        [SerializeField, Min(0f)] private float stalledClearance = 2.8f;
        [Tooltip("Stays at least this high until it has slid clear of the player, so it never sinks onto their head.")]
        [SerializeField, Min(0f)] private float overheadHeight = 3f;

        [Header("Attacks")]
        [SerializeField, Min(0.1f)] private float hoverSeconds = 2.1f;
        [SerializeField, Min(1)] private int volleysBeforeDive = 2;
        [Tooltip("Bolts per volley, dives per round: one entry per health third.")]
        [SerializeField] private int[] boltsPerVolley = { 3, 5, 7 };
        [SerializeField] private int[] divesPerRound = { 1, 2, 3 };
        [SerializeField, Min(0.1f)] private float aimSeconds = 0.75f;
        [SerializeField, Min(0.5f)] private float stalledSeconds = 4.5f;
        [Tooltip("Hits it takes in the air before it stalls.")]
        [SerializeField, Min(1)] private int airHitsToStall = 3;
        [SerializeField] private string stalledMessage = "MOTOR TEKLEDİ! VUR!";

        private Phase phase;
        private float phaseTime;
        private float orbitAngle;
        private int volleysLeft;
        private int divesLeft;
        private int airHits;
        private bool contactSpent;
        private Vector3 diveDirection;
        private Vector3 targetVelocity;

        /// <summary>The boss that is fighting right now, or null.</summary>
        public static event Action<AlterEgoBoss> Engaged;
        /// <summary>The fight ended: the boss fell, or the player died and it went back to waiting.</summary>
        public static event Action<AlterEgoBoss> Disengaged;

        public string BossName => bossName;
        public float HealthNormalized => Health.Normalized;
        public bool IsStalled => phase == Phase.Stalled;
        public bool IsFighting => phase != Phase.Waiting;

        private int HealthThird => Health.Normalized > 0.66f ? 0 : Health.Normalized > 0.33f ? 1 : 2;
        private Vector3 FloorCenter => Arena != null ? new Vector3(Arena.Center.x, HomePosition.y, Arena.Center.z) : HomePosition;

        protected override void Update()
        {
            if (IsDead)
            {
                // The saucer spins out while the feedback shrinks it.
                transform.Rotate(0f, 720f * Time.deltaTime, 0f);
                return;
            }

            phaseTime += Time.deltaTime;
            var target = PlayerContext.Current;
            bool hasTarget = target != null && !target.Health.IsDead;
            if (phase == Phase.Waiting)
            {
                targetVelocity = Vector3.zero;
                if (hasTarget && CanEngage(target, false))
                {
                    StartRound();
                    Engaged?.Invoke(this);
                }
            }
            else if (hasTarget)
            {
                TickPhase(target);
            }
            else
            {
                targetVelocity = Vector3.zero;
            }

            if (Feedback != null)
            {
                Feedback.SetTelegraph(phase == Phase.Volley || phase == Phase.Aim);
            }
            TiltVisual();
        }

        protected override void FixedUpdate()
        {
            if (IsDead)
            {
                return;
            }
            float acceleration = phase == Phase.Dive ? Settings.strikeAcceleration : flightAcceleration;
            Body.linearVelocity = Vector3.MoveTowards(Body.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            Turn(Time.fixedDeltaTime);
        }

        private void TickPhase(PlayerContext target)
        {
            Vector3 targetPosition = target.transform.position;
            switch (phase)
            {
                case Phase.Hover:
                    Face(targetPosition);
                    Orbit(targetPosition);
                    if (phaseTime >= hoverSeconds)
                    {
                        SetPhase(volleysLeft > 0 ? Phase.Volley : Phase.Aim);
                    }
                    break;
                case Phase.Volley:
                    Face(targetPosition);
                    Orbit(targetPosition);
                    if (phaseTime >= Settings.attackWindup)
                    {
                        Fire(target);
                        volleysLeft--;
                        SetPhase(Phase.Hover);
                    }
                    break;
                case Phase.Aim:
                    // Backs up a little and drops to the player's height before it comes.
                    Face(targetPosition);
                    FlyTo(transform.position + AwayFrom(targetPosition) * 1.5f, FloorBelow() + lowHeight + 1.2f, Settings.moveSpeed);
                    if (phaseTime >= aimSeconds)
                    {
                        diveDirection = -AwayFrom(targetPosition);
                        contactSpent = false;
                        divesLeft--;
                        SetPhase(Phase.Dive);
                    }
                    break;
                case Phase.Dive:
                    TickDive(target);
                    break;
                case Phase.Stalled:
                    Face(targetPosition);
                    // Only while it sinks: afterwards it holds still so the player can walk up and hit it.
                    float floor = FloorBelow();
                    bool sinking = transform.position.y > floor + lowHeight + 0.3f;
                    bool overhead = sinking && Flat(transform.position - targetPosition).magnitude < Settings.bodyRadius + 0.6f;
                    FlyTo(sinking ? KeepClear(transform.position, targetPosition, stalledClearance) : transform.position,
                        floor + (overhead ? overheadHeight : lowHeight), sinking ? Settings.strikeSpeed : Settings.moveSpeed);
                    if (phaseTime >= stalledSeconds)
                    {
                        StartRound();
                    }
                    break;
            }
        }

        private void TickDive(PlayerContext target)
        {
            Face(transform.position + diveDirection);
            float climb = (FloorBelow() + lowHeight - transform.position.y) * 6f;
            targetVelocity = diveDirection * Settings.strikeSpeed + Vector3.up * climb;
            if (!contactSpent && TryContactHit(target, Settings.contactRadius, diveDirection))
            {
                contactSpent = true;
            }

            Vector3 ahead = transform.position + diveDirection * (Settings.bodyRadius + 0.8f);
            bool blocked = (Arena != null && !Arena.Contains(ahead))
                || Physics.Raycast(transform.position + Vector3.up * 0.8f, diveDirection, Settings.bodyRadius + 0.8f, EnvironmentMask, QueryTriggerInteraction.Ignore);
            if (!blocked && phaseTime < Settings.strikeSeconds)
            {
                return;
            }
            if (divesLeft > 0)
            {
                SetPhase(Phase.Aim);
            }
            else
            {
                Stall();
            }
        }

        private void Orbit(Vector3 playerPosition)
        {
            orbitAngle += orbitDegreesPerSecond * (1f + 0.25f * HealthThird) * Time.deltaTime;
            Vector3 offset = Quaternion.Euler(0f, orbitAngle, 0f) * Vector3.forward * orbitRadius;
            FlyTo(KeepClear(FloorCenter + offset, playerPosition, circleClearance), HomePosition.y + hoverHeight + Mathf.Sin(Time.time * 1.7f) * 0.5f, Settings.moveSpeed);
        }

        /// <summary>Horizontal direction from the player to the saucer; its own back when it is right above them.</summary>
        private Vector3 AwayFrom(Vector3 playerPosition)
        {
            Vector3 away = Flat(transform.position - playerPosition);
            return away.sqrMagnitude > 0.04f ? away.normalized : -transform.forward;
        }

        /// <summary>Moves a flight target out of the circle around the player, to the side that is still inside the arena.</summary>
        private Vector3 KeepClear(Vector3 point, Vector3 playerPosition, float clearance)
        {
            Vector3 offset = Flat(point - playerPosition);
            if (offset.sqrMagnitude >= clearance * clearance)
            {
                return point;
            }
            Vector3 outward = offset.sqrMagnitude > 0.04f ? offset.normalized : AwayFrom(playerPosition);
            Vector3 clear = playerPosition + outward * clearance;
            if (Arena != null && !Arena.Contains(clear + outward * Settings.bodyRadius))
            {
                clear = playerPosition - outward * clearance;
            }
            return clear;
        }

        /// <summary>
        /// Height of the ground right under the saucer. The arena has steps: measured from its own perch, a low saucer
        /// would hang at eye level over the deeper parts.
        /// </summary>
        private float FloorBelow()
        {
            return Physics.Raycast(transform.position + Vector3.up, Vector3.down, out var hit, hoverHeight + 6f, EnvironmentMask, QueryTriggerInteraction.Ignore)
                ? hit.point.y
                : HomePosition.y;
        }

        /// <summary>Steers towards a point at the given world height.</summary>
        private void FlyTo(Vector3 point, float height, float speed)
        {
            point.y = height;
            targetVelocity = Vector3.ClampMagnitude((point - transform.position) * 2.5f, speed);
        }

        private void Fire(PlayerContext target)
        {
            if (boltPrefab == null)
            {
                return;
            }
            Vector3 origin = muzzle != null ? muzzle.position : transform.position;
            Vector3 aim = target.transform.position + Vector3.up;
            Vector3 lead = Flat(target.Movement.Velocity) * (Vector3.Distance(origin, aim) / Settings.projectileSpeed * Settings.aimLeadFactor);
            Vector3 velocity = (aim + lead - origin).normalized * Settings.projectileSpeed;
            int count = boltsPerVolley[Mathf.Min(HealthThird, boltsPerVolley.Length - 1)];
            // The fan grows with the bolt count, so the gaps between bolts stay wide enough to slip through.
            float step = Settings.projectileFanAngle / 2f;
            for (int i = 0; i < count; i++)
            {
                Vector3 shot = Quaternion.AngleAxis(step * (i - (count - 1) * 0.5f), Vector3.up) * velocity;
                var bolt = Instantiate(boltPrefab, origin, Quaternion.LookRotation(shot), RuntimeHierarchy.GetGroup("Projectiles"));
                bolt.Launch(shot, gameObject, Settings.attackDamage * 0.6f, Settings.attackKnockback * 0.5f, 0f, Settings.projectileLifetime);
            }
        }

        protected override void ReactToHit(in DamageInfo info, bool interruptedWindup)
        {
            if (phase == Phase.Waiting)
            {
                StartRound();
                Engaged?.Invoke(this);
                return;
            }
            if (phase == Phase.Stalled || phase == Phase.Dive)
            {
                return;
            }
            airHits++;
            if (airHits >= airHitsToStall)
            {
                Stall();
            }
        }

        private void Stall()
        {
            airHits = 0;
            SetPhase(Phase.Stalled);
            GameMessages.Post(stalledMessage, 1.6f);
        }

        private void StartRound()
        {
            volleysLeft = volleysBeforeDive;
            divesLeft = divesPerRound[Mathf.Min(HealthThird, divesPerRound.Length - 1)];
            airHits = 0;
            Vector3 fromCenter = Flat(transform.position - FloorCenter);
            orbitAngle = fromCenter.sqrMagnitude > 0.01f ? Quaternion.LookRotation(fromCenter).eulerAngles.y : 0f;
            SetPhase(Phase.Hover);
        }

        private void SetPhase(Phase next)
        {
            phase = next;
            phaseTime = 0f;
        }

        /// <summary>Leans into its flight; while stalled it wobbles like a spinning coin.</summary>
        private void TiltVisual()
        {
            if (visual == null)
            {
                return;
            }
            Quaternion pose;
            if (phase == Phase.Stalled)
            {
                pose = Quaternion.Euler(Mathf.Sin(Time.time * 7f) * 9f, 0f, Mathf.Cos(Time.time * 7f) * 9f);
            }
            else
            {
                Vector3 local = transform.InverseTransformDirection(Body.linearVelocity);
                pose = Quaternion.Euler(Mathf.Clamp(local.z * 1.2f, -14f, 14f), 0f, Mathf.Clamp(-local.x * 2f, -20f, 20f));
            }
            visual.localRotation = Quaternion.Slerp(visual.localRotation, pose, 1f - Mathf.Exp(-6f * Time.deltaTime));
        }

        protected override void OnDied()
        {
            TimeEffects.SlowMotion(0.25f, 1.4f);
            Disengaged?.Invoke(this);
        }

        protected override void OnReset()
        {
            SetPhase(Phase.Waiting);
            targetVelocity = Vector3.zero;
            Disengaged?.Invoke(this);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            Disengaged?.Invoke(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetBossStatics()
        {
            Engaged = null;
            Disengaged = null;
        }
    }
}
