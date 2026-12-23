using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// Zımba. Opens its jaws, leaps at where the player stands and snaps shut on landing. Weak point: in the air it cannot
    /// change course; a hit there starts a juggle, and stepping aside leaves it stuck in its recovery.
    /// </summary>
    public sealed class StaplerHopper : EnemyBase
    {
        private const float MinAirSeconds = 0.15f;

        private Vector3 leapDirection;
        private bool contactSpent;

        protected override bool HasStrike => true;

        protected override void PerformAttack(PlayerContext target)
        {
            Vector3 toTarget = Flat(target.transform.position - transform.position);
            float distance = toTarget.magnitude;
            leapDirection = distance > 0.1f ? toTarget / distance : transform.forward;
            contactSpent = false;

            float airSeconds = 2f * Settings.leapUpSpeed / -Settings.gravity;
            // Land on the player, or as far as the leap reaches; never outside the arena.
            float reach = Mathf.Min(distance, Settings.strikeSpeed * airSeconds);
            while (reach > 0f && !CanLandAt(transform.position + leapDirection * reach))
            {
                reach -= 0.5f;
            }
            Body.linearVelocity = leapDirection * (Mathf.Max(0f, reach) / airSeconds) + Vector3.up * Settings.leapUpSpeed;
        }

        protected override bool TickStrike(PlayerContext target)
        {
            MoveIntent = Vector3.zero;
            if (!contactSpent && Body.linearVelocity.y < 0f && TryContactHit(target, Settings.contactRadius, leapDirection))
            {
                contactSpent = true;
            }
            bool landed = IsGrounded && StateTime > MinAirSeconds && Body.linearVelocity.y <= 0.05f;
            return !landed && StateTime < Settings.strikeSeconds;
        }

        private bool CanLandAt(Vector3 point) =>
            (Arena == null || Arena.Contains(point + Vector3.up * 0.1f))
            && Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, 1.5f, EnvironmentMask, QueryTriggerInteraction.Ignore);
    }
}
