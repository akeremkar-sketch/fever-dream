using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// Enemy whose attack is a charge along the ground. It starts from a distance, barely steers, hurts the player once on
    /// contact and stops at ledges, at the arena's edge and at walls (where <see cref="EnemySettings.wallStunSeconds"/>
    /// can stun it).
    /// </summary>
    public abstract class RushingEnemy : EnemyBase
    {
        private Vector3 rushDirection;
        private bool contactSpent;

        protected override bool HasStrike => true;
        protected Vector3 RushDirection => rushDirection;

        /// <summary>End of the wind-up: locks the direction. The hit itself comes from <see cref="TickStrike"/>.</summary>
        protected override void PerformAttack(PlayerContext target)
        {
            Vector3 toTarget = Flat(target.transform.position - transform.position);
            rushDirection = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : transform.forward;
            contactSpent = false;
            OnRushStarted();
        }

        protected override bool TickStrike(PlayerContext target)
        {
            if (StateTime >= Settings.strikeSeconds || PathBlocked)
            {
                return false;
            }

            Vector3 toTarget = Flat(target.transform.position - transform.position);
            // Once past the player it keeps going straight instead of circling them.
            if (!contactSpent && Vector3.Dot(toTarget, rushDirection) > 0f)
            {
                rushDirection = Vector3.RotateTowards(rushDirection, toTarget.normalized,
                    Settings.strikeSteering * Mathf.Deg2Rad * Time.deltaTime, 0f);
            }
            Face(transform.position + rushDirection);

            Vector3 chest = transform.position + Vector3.up * 0.8f;
            if (Physics.Raycast(chest, rushDirection, Settings.bodyRadius + 0.45f, EnvironmentMask, QueryTriggerInteraction.Ignore))
            {
                MoveIntent = Vector3.zero;
                Body.linearVelocity = -rushDirection * 3f;
                if (Settings.wallStunSeconds > 0f)
                {
                    BeginStagger(Settings.wallStunSeconds);
                    OnWallHit();
                }
                return false;
            }

            MoveIntent = rushDirection * Settings.strikeSpeed;
            if (!contactSpent && TryContactHit(target, Settings.contactRadius, rushDirection))
            {
                contactSpent = true;
            }
            OnRushTick();
            return true;
        }

        protected virtual void OnRushStarted()
        {
        }

        protected virtual void OnRushTick()
        {
        }

        protected virtual void OnWallHit()
        {
        }
    }
}
