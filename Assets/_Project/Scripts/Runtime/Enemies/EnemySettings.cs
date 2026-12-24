using UnityEngine;

namespace FeverDream.Enemies
{
    [CreateAssetMenu(menuName = "Fever Dream/Enemies/Enemy Settings", fileName = "SO_Enemy")]
    public sealed class EnemySettings : ScriptableObject
    {
        public string displayName = "Düşman";

        [Header("Health")]
        [Min(1f)] public float maxHealth = 40f;

        [Header("Movement")]
        [Min(0f)] public float moveSpeed = 3.5f;
        [Min(0f)] public float acceleration = 20f;
        [Tooltip("How fast knockback slides to a stop.")]
        [Min(0f)] public float groundFriction = 14f;
        [Min(0f)] public float turnSpeed = 540f;
        [Min(0f)] public float detectionRange = 22f;
        public float gravity = -25f;
        [Tooltip("Half the body's width. Wide enemies stop further from ledges and the arena's edge.")]
        [Min(0.1f)] public float bodyRadius = 0.6f;

        [Header("Attack")]
        [Min(0f)] public float attackRange = 2.2f;
        [Tooltip("Extra reach in which a dodging player still counts as evading the attack (perfect dodge).")]
        [Min(0f)] public float dodgeLeniency = 2.5f;
        [Tooltip("Telegraph time before the hit lands.")]
        [Min(0f)] public float attackWindup = 0.75f;
        [Min(0f)] public float attackRecovery = 0.6f;
        [Min(0f)] public float attackCooldown = 1.5f;
        [Min(0f)] public float attackDamage = 12f;
        [Min(0f)] public float attackKnockback = 7f;

        [Header("Hit Reactions")]
        [Min(0f)] public float staggerDuration = 0.35f;
        [Range(0f, 1f)] public float knockbackResistance;
        [Range(0f, 1f)] public float launchResistance;
        [Tooltip("Upward speed when hit in the air (juggle).")]
        [Min(0f)] public float juggleUpSpeed = 2.5f;
        [Min(0f)] public float airHoldDuration = 0.6f;
        [Range(0f, 1f)] public float airHoldGravityScale = 0.1f;

        [Tooltip("Stagger multiplier when a hit interrupts the attack telegraph (the alarm clock's weak point).")]
        [Min(1f)] public float windupInterruptStaggerMultiplier = 1f;

        [Header("Guard (toilet lid shield)")]
        [Min(0f)] public float guardBreakDuration = 2.5f;
        [Tooltip("Dot product threshold for a hit to count as coming from the front.")]
        [Range(-1f, 1f)] public float guardFrontArc = 0.3f;

        [Header("Ranged (clown)")]
        [Min(0f)] public float preferredDistance = 11f;
        [Min(0f)] public float projectileSpeed = 15f;
        [Tooltip("Gravity on the thrown pie. The clown compensates for it when aiming.")]
        public float projectileGravity = -5f;
        [Min(0.1f)] public float projectileLifetime = 6f;
        [Min(0.1f)] public float strafeSwitchInterval = 1.6f;
        [Tooltip("How much of the player's horizontal velocity is led when aiming.")]
        [Range(0f, 1f)] public float aimLeadFactor = 0.5f;
        [Tooltip("Projectiles per attack, spread over the fan angle.")]
        [Min(1)] public int projectileCount = 1;
        [Tooltip("Total angle of the fan in degrees.")]
        [Range(0f, 180f)] public float projectileFanAngle;

        [Header("Strike (charge, slide, leap)")]
        [Min(0f)] public float strikeSpeed = 13f;
        [Min(0f)] public float strikeAcceleration = 90f;
        [Min(0f)] public float strikeSeconds = 0.9f;
        [Tooltip("Degrees per second the charge may still turn after the player.")]
        [Min(0f)] public float strikeSteering = 20f;
        [Tooltip("Flat distance from the body's centre at which it hits the player.")]
        [Min(0f)] public float contactRadius = 1.4f;
        [Tooltip("Height difference up to which it hits: a player who jumps higher is safe.")]
        [Min(0f)] public float contactHeight = 1.2f;
        [Tooltip("Stun after charging into a wall (the shopping cart's weak point). 0: just stops.")]
        [Min(0f)] public float wallStunSeconds;
        [Tooltip("Leap only: upward speed at take-off.")]
        [Min(0f)] public float leapUpSpeed = 9f;

        [Header("Suction (robot vacuum)")]
        [Tooltip("Speed (m/s) at which the wind-up drags the player in. Below walking speed the player can resist.")]
        [Min(0f)] public float suctionSpeed;
        [Min(0f)] public float suctionRange = 9f;
    }
}
