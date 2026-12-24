using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// Robot süpürge. Sucks the player in while it winds up, then lunges at them. Running away sideways or dodging breaks
    /// the pull; it slides under attacks aimed too high, so look down or slam it.
    /// </summary>
    public sealed class RobotVacuum : RushingEnemy
    {
        [Tooltip("Shown while it sucks (dust streaks).")]
        [SerializeField] private ParticleSystem suctionEffect;

        protected override void TickWindup(PlayerContext target)
        {
            Vector3 toVacuum = Flat(transform.position - target.transform.position);
            float distance = toVacuum.magnitude;
            if (distance > Settings.suctionRange || distance < Settings.contactRadius || !HasLineOfSight(target))
            {
                return;
            }
            target.Movement.AddDrift(toVacuum / distance * Settings.suctionSpeed);
        }

        protected override void Update()
        {
            base.Update();
            if (suctionEffect == null)
            {
                return;
            }
            bool sucking = CurrentState == State.Windup;
            if (sucking != suctionEffect.isEmitting)
            {
                if (sucking)
                {
                    suctionEffect.Play();
                }
                else
                {
                    suctionEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }
    }
}
