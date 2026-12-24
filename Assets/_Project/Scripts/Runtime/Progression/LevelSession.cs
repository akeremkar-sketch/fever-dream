using System;
using FeverDream.Aura;
using FeverDream.Core;
using FeverDream.Enemies;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>
    /// One per level scene, under --- GAMEPLAY ---. Gives the player the weapon and abilities chosen in the menu, keeps the run's
    /// statistics and, when the goal is reached, turns the level's Aura into stars and banks it.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed class LevelSession : MonoBehaviour
    {
        [SerializeField] private LevelDefinition level;
        [SerializeField] private LevelCatalog catalog;
        [SerializeField] private WeaponCatalog weapons;
        [Header("Intro")]
        [Tooltip("Shown in the middle of the screen when the level starts. {0} chapter, {1} name, {2} Aura for three stars.")]
        [SerializeField] private string introFormat = "BÖLÜM {0} · {1}\n3 YILDIZ İÇİN {2} AURA";
        [Tooltip("Seconds after the level starts. The HUD clears its message on its own Start, so this must be above 0.")]
        [SerializeField, Min(0.1f)] private float introDelay = 0.6f;
        [SerializeField, Min(0.5f)] private float introSeconds = 3.2f;

        private PlayerContext player;
        private float startTime;
        private bool finishPending;

        public static LevelSession Current { get; private set; }
        /// <summary>Raised once, in the LateUpdate of the frame the goal is reached (after the running combo paid out).</summary>
        public static event Action<LevelResult> Finished;

        public LevelDefinition Level => level;
        public LevelCatalog Catalog => catalog;
        public bool IsFinished { get; private set; }
        public LevelResult Result { get; private set; }
        public float ElapsedTime => IsFinished ? Result.Time : Time.time - startTime;
        public int Kills { get; private set; }
        public int BestCombo { get; private set; }
        public int Downs { get; private set; }

        private void Awake()
        {
            Current = this;
            if (level == null)
            {
                Debug.LogError($"{name}: LevelSession has no LevelDefinition assigned.", this);
            }
        }

        private void OnEnable()
        {
            LevelGoal.Reached += HandleGoal;
            EnemyBase.AnyKilled += HandleKilled;
        }

        private void OnDisable()
        {
            LevelGoal.Reached -= HandleGoal;
            EnemyBase.AnyKilled -= HandleKilled;
            if (player != null)
            {
                player.Respawner.Downed -= HandleDowned;
                player.Combo.Ended -= HandleComboEnded;
            }
        }

        private void OnDestroy()
        {
            if (Current == this)
            {
                Current = null;
            }
        }

        private void Start()
        {
            startTime = Time.time;
            if (level != null && !string.IsNullOrEmpty(introFormat))
            {
                Invoke(nameof(Announce), introDelay);
            }
            player = PlayerContext.Current;
            if (player == null)
            {
                return;
            }
            player.Respawner.Downed += HandleDowned;
            player.Combo.Ended += HandleComboEnded;

            var weapon = weapons != null ? weapons.Equipped : null;
            if (weapon != null && weapon.form != null)
            {
                player.Weapon.Equip(weapon.form, weapon.viewPrefab);
            }
            GrantAbilities();
        }

        private void GrantAbilities()
        {
            player.Movement.DoubleJumpUnlocked = GameProgress.IsAbilityActive(PlayerAbility.DoubleJump);
            player.Movement.BunnyHopUnlocked = GameProgress.IsAbilityActive(PlayerAbility.BunnyHop);
            player.Movement.LongWallRunUnlocked = GameProgress.IsAbilityActive(PlayerAbility.LongWallRun);
            player.Dodge.DoubleDashUnlocked = GameProgress.IsAbilityActive(PlayerAbility.DoubleDash);
        }

        private void Announce()
        {
            if (!IsFinished)
            {
                GameMessages.Post(string.Format(introFormat, level.chapter, level.displayName, level.ThresholdFor(level.MaxStars)), introSeconds);
            }
        }

        private void LateUpdate()
        {
            if (!finishPending)
            {
                return;
            }
            finishPending = false;
            int aura = player != null ? player.Wallet.Total : 0;
            Result = GameProgress.RecordLevel(level, aura, Time.time - startTime, Kills, BestCombo, Downs);
            Finished?.Invoke(Result);
        }

        private void HandleGoal(LevelGoal goal)
        {
            if (IsFinished || level == null)
            {
                return;
            }
            // The combo tracker pays out the running combo on the same event; recording waits for LateUpdate.
            IsFinished = true;
            finishPending = true;
            // The results open a moment later; nothing may hurt the player in that window, when pausing is no longer possible.
            if (player != null)
            {
                player.DamageReceiver.enabled = false;
            }
        }

        private void HandleKilled(EnemyBase enemy)
        {
            if (!IsFinished)
            {
                Kills++;
            }
        }

        private void HandleDowned(RespawnReason reason) => Downs++;

        private void HandleComboEnded(ComboSummary summary) => BestCombo = Mathf.Max(BestCombo, summary.Hits);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Current = null;
            Finished = null;
        }
    }
}
