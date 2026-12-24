using System;
using System.Collections.Generic;
using FeverDream.Aura;
using FeverDream.Combat;
using FeverDream.Core;
using FeverDream.Enemies;
using FeverDream.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FeverDream.AlterEgo
{
    /// <summary>
    /// The sarcastic pigeon on the rocket saucer. Never touches gameplay (GDD 1.2): it only listens to events
    /// and speaks a line, whose tone shifts from sarcastic to panicking as Jack's total Aura grows.
    /// Lines never talk over each other: one that arrives while another is on screen waits in a short queue, and only an
    /// important line (<see cref="AlterEgoLineSet.interrupt"/>) may cut off one that is not.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AlterEgoCommentator : MonoBehaviour
    {
        private const int MaxQueued = 3;
        private const float LineGap = 0.25f;
        private const float WatchInterval = 0.25f;
        private const float EnemyRefreshInterval = 2f;

        private struct PendingLine
        {
            public AlterEgoEvent Trigger;
            public bool Important;
            public float Expires;
        }

        [SerializeField] private AlterEgoLines lines;
        [Tooltip("Layers that block the alter ego's view of an enemy (the \"first ... seen\" lines).")]
        [SerializeField] private LayerMask sightBlockers = 1 << 8;

        private readonly List<PendingLine> queue = new List<PendingLine>();
        private readonly Dictionary<int, List<int>> lineBags = new Dictionary<int, List<int>>();
        private readonly Dictionary<int, int> lastLineIndex = new Dictionary<int, int>();
        private readonly HashSet<AlterEgoEvent> spokenOnce = new HashSet<AlterEgoEvent>();
        private readonly Dictionary<AlterEgoEvent, float> nextAllowedTime = new Dictionary<AlterEgoEvent, float>();
        private readonly HashSet<EnemyArena> engagedArenas = new HashSet<EnemyArena>();
        private readonly HashSet<EnemyArena> skippedArenas = new HashSet<EnemyArena>();

        private PlayerContext player;
        private float nextLineTime;
        private bool currentImportant;
        private bool levelComplete;
        private bool respawning;

        private int downsSinceCheckpoint;
        private float lastHealthFraction = 1f;
        private Vector3 idleAnchor;
        private float idleTime;
        private bool idleSpoken;
        private float nextWatchTime;
        private float nextEnemyRefreshTime;
        private EnemyBase[] enemies = new EnemyBase[0];
        private EnemyArena[] arenas = new EnemyArena[0];
        private bool seenWorker;
        private bool seenShield;
        private bool seenClown;

        /// <summary>The active alter ego, so the HUD can find it even when it lives in another (additive) scene.</summary>
        public static AlterEgoCommentator Current { get; private set; }
        public static event Action<AlterEgoCommentator> Registered;

        /// <summary>Line text and the tier it was spoken in.</summary>
        public event Action<string, AuraTier> LineSpoken;

        public AlterEgoLines Lines => lines;

        /// <summary>Seconds the last spoken line should stay on screen (longer for long lines).</summary>
        public float CurrentLineDuration { get; private set; } = 3.5f;

        private void Awake()
        {
            Current = this;
            Registered?.Invoke(this);
        }

        private void OnDestroy()
        {
            if (Current == this)
            {
                Current = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Current = null;
            Registered = null;
        }

        private void OnEnable()
        {
            PlayerContext.Registered += Bind;
            EnemyBase.AnyKilled += HandleEnemyKilled;
            LevelGoal.Reached += HandleLevelGoal;
            EnergyDrinkPickup.AnyDrunk += HandleEnergyDrink;
            ChainSicklePickup.AnyTaken += HandleChainSickle;
            if (PlayerContext.Current != null)
            {
                Bind(PlayerContext.Current);
            }
        }

        private void OnDisable()
        {
            PlayerContext.Registered -= Bind;
            EnemyBase.AnyKilled -= HandleEnemyKilled;
            LevelGoal.Reached -= HandleLevelGoal;
            EnergyDrinkPickup.AnyDrunk -= HandleEnergyDrink;
            ChainSicklePickup.AnyTaken -= HandleChainSickle;
            Unbind();
        }

        private void Start()
        {
            arenas = FindObjectsByType<EnemyArena>(FindObjectsSortMode.None);
            Invoke(nameof(SayLevelStart), lines != null ? lines.levelStartDelay : 1f);
        }

        private void Update()
        {
            if (lines == null)
            {
                return;
            }
            if (queue.Count > 0 && Time.time >= nextLineTime)
            {
                SpeakNextQueued();
            }
            if (player == null || levelComplete)
            {
                return;
            }
            TrackIdle();
            if (Time.time >= nextWatchTime)
            {
                nextWatchTime = Time.time + WatchInterval;
                WatchEnemies();
                WatchArenas();
            }
        }

        /// <summary>Asks for a line. It plays now, waits in the queue for the current line to finish, or is dropped.</summary>
        public void Say(AlterEgoEvent trigger)
        {
            var set = lines != null ? lines.Find(trigger) : null;
            if (set == null || !IsAllowed(set) || Random.value > set.chance)
            {
                return;
            }
            if (levelComplete && trigger != AlterEgoEvent.LevelComplete)
            {
                return;
            }

            // The results screen pauses the game soon after the goal, so the last line of a level never waits.
            if (Time.time >= nextLineTime || (set.interrupt && !currentImportant) || trigger == AlterEgoEvent.LevelComplete)
            {
                Speak(set);
                return;
            }

            queue.RemoveAll(p => p.Trigger == trigger);
            if (queue.Count >= MaxQueued)
            {
                int drop = queue.FindIndex(p => !p.Important);
                if (drop < 0)
                {
                    if (!set.interrupt)
                    {
                        return;
                    }
                    drop = 0;
                }
                queue.RemoveAt(drop);
            }
            queue.Add(new PendingLine { Trigger = trigger, Important = set.interrupt, Expires = Time.time + lines.queueWindow });
        }

        private bool IsAllowed(AlterEgoLineSet set) =>
            !(set.onlyOnce && spokenOnce.Contains(set.trigger))
            && !(nextAllowedTime.TryGetValue(set.trigger, out float next) && Time.time < next);

        private void SpeakNextQueued()
        {
            queue.RemoveAll(p => p.Expires < Time.time);
            if (queue.Count == 0)
            {
                return;
            }
            int index = queue.FindIndex(p => p.Important);
            if (index < 0)
            {
                index = 0;
            }
            var pending = queue[index];
            queue.RemoveAt(index);
            var set = lines.Find(pending.Trigger);
            if (set != null && IsAllowed(set))
            {
                Speak(set);
            }
        }

        private void Speak(AlterEgoLineSet set)
        {
            AuraTier tier = player != null ? player.Wallet.Tier : AuraTier.Calm;
            string[] pool = tier switch
            {
                AuraTier.Panic => set.panic,
                AuraTier.Uneasy => set.uneasy,
                _ => set.calm,
            };
            int poolTier = (int)tier;
            if (pool == null || pool.Length == 0)
            {
                pool = set.calm;
                poolTier = (int)AuraTier.Calm;
            }
            if (pool == null || pool.Length == 0)
            {
                return;
            }

            int line = NextLineIndex((int)set.trigger * 4 + poolTier, pool.Length);
            if (set.onlyOnce)
            {
                spokenOnce.Add(set.trigger);
            }
            if (set.minInterval > 0f)
            {
                nextAllowedTime[set.trigger] = Time.time + set.minInterval;
            }
            string text = pool[line];
            CurrentLineDuration = Mathf.Max(lines.lineDuration, text.Length / lines.charactersPerSecond);
            currentImportant = set.interrupt;
            nextLineTime = Time.time + Mathf.Max(lines.cooldown, CurrentLineDuration + LineGap);
            LineSpoken?.Invoke(text, tier);
        }

        /// <summary>Shuffle bag per event and tone: every line plays once before any repeats, never twice in a row.</summary>
        private int NextLineIndex(int key, int count)
        {
            if (!lineBags.TryGetValue(key, out var bag))
            {
                bag = new List<int>();
                lineBags[key] = bag;
            }
            bag.RemoveAll(i => i >= count);
            if (bag.Count == 0)
            {
                for (int i = 0; i < count; i++)
                {
                    bag.Add(i);
                }
                for (int i = bag.Count - 1; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (bag[i], bag[j]) = (bag[j], bag[i]);
                }
                if (count > 1 && lastLineIndex.TryGetValue(key, out int last) && bag[bag.Count - 1] == last)
                {
                    (bag[0], bag[bag.Count - 1]) = (bag[bag.Count - 1], bag[0]);
                }
            }
            int index = bag[bag.Count - 1];
            bag.RemoveAt(bag.Count - 1);
            lastLineIndex[key] = index;
            return index;
        }

        private void SayLevelStart() => Say(AlterEgoEvent.LevelStart);

        private void Bind(PlayerContext context)
        {
            if (context == player)
            {
                return;
            }
            Unbind();
            player = context;
            player.Combo.Ended += HandleComboEnded;
            player.Combo.Broken += HandleComboBroken;
            player.Respawner.Downed += HandleDowned;
            player.Respawner.Respawned += HandleRespawned;
            player.Respawner.CheckpointReached += HandleCheckpoint;
            player.Dodge.PerfectDodged += HandlePerfectDodge;
            player.Movement.StateChanged += HandleMovementState;
            player.Health.Changed += HandleHealthChanged;
            player.Weapon.MoveStarted += HandleAttack;
            lastHealthFraction = player.Health.Normalized;
            idleAnchor = player.transform.position;
        }

        private void Unbind()
        {
            if (player == null)
            {
                return;
            }
            player.Combo.Ended -= HandleComboEnded;
            player.Combo.Broken -= HandleComboBroken;
            player.Respawner.Downed -= HandleDowned;
            player.Respawner.Respawned -= HandleRespawned;
            player.Respawner.CheckpointReached -= HandleCheckpoint;
            player.Dodge.PerfectDodged -= HandlePerfectDodge;
            player.Movement.StateChanged -= HandleMovementState;
            player.Health.Changed -= HandleHealthChanged;
            player.Weapon.MoveStarted -= HandleAttack;
            player = null;
        }

        private void HandleComboEnded(ComboSummary summary)
        {
            // The combo paid out at the goal must not talk over the level-complete line.
            if (summary.Points <= 0 || levelComplete)
            {
                return;
            }
            Say(summary.Points >= lines.hugeComboPoints ? AlterEgoEvent.ComboHuge
                : summary.Points >= lines.bigComboPoints ? AlterEgoEvent.ComboBig
                : AlterEgoEvent.ComboSmall);
        }

        private void HandleComboBroken(ComboBreakReason reason, int lostPoints)
        {
            // Falls and deaths have their own lines via Downed.
            if (reason == ComboBreakReason.Damaged && lostPoints > 0)
            {
                Say(AlterEgoEvent.ComboBroken);
            }
        }

        private void HandleDowned(RespawnReason reason)
        {
            respawning = true;
            engagedArenas.Clear();
            // Whatever was waiting to be said is stale once Jack is down.
            queue.Clear();
            downsSinceCheckpoint++;
            if (lines != null && downsSinceCheckpoint % lines.repeatedDeathCount == 0
                && lines.Find(AlterEgoEvent.RepeatedDeath) != null)
            {
                Say(AlterEgoEvent.RepeatedDeath);
                return;
            }
            Say(reason == RespawnReason.FellIntoVoid ? AlterEgoEvent.FellIntoVoid : AlterEgoEvent.PlayerDied);
        }

        private void HandleRespawned(RespawnReason reason)
        {
            respawning = false;
            ResetIdle();
            lastHealthFraction = player != null ? player.Health.Normalized : 1f;
        }

        private void HandleCheckpoint(Checkpoint checkpoint)
        {
            downsSinceCheckpoint = 0;
            Say(AlterEgoEvent.CheckpointReached);
        }

        private void HandlePerfectDodge() => Say(AlterEgoEvent.PerfectDodge);

        /// <summary>Fighting on the spot is not standing around.</summary>
        private void HandleAttack(ComboMove move) => ResetIdle();

        private void HandleEnemyKilled(EnemyBase enemy) => Say(AlterEgoEvent.EnemyKilled);

        private void HandleEnergyDrink(EnergyDrinkPickup pickup) => Say(AlterEgoEvent.EnergyDrink);

        private void HandleChainSickle(ChainSicklePickup pickup) => Say(AlterEgoEvent.ChainSicklePickup);

        private void HandleMovementState(MovementState previous, MovementState next)
        {
            switch (next)
            {
                case MovementState.WallRunning:
                    Say(AlterEgoEvent.FirstWallRun);
                    break;
                case MovementState.Sliding:
                    Say(AlterEgoEvent.FirstSlide);
                    break;
                case MovementState.Grappling:
                    Say(AlterEgoEvent.FirstGrapple);
                    break;
            }
        }

        private void HandleHealthChanged(float current)
        {
            float fraction = player != null ? player.Health.Normalized : 1f;
            if (lines != null && !respawning && current > 0f
                && fraction < lines.lowHealthFraction && lastHealthFraction >= lines.lowHealthFraction)
            {
                Say(AlterEgoEvent.LowHealth);
            }
            lastHealthFraction = fraction;
        }

        private void HandleLevelGoal(LevelGoal goal)
        {
            levelComplete = true;
            queue.Clear();
            Say(AlterEgoEvent.LevelComplete);
        }

        private void ResetIdle()
        {
            idleTime = 0f;
            idleSpoken = false;
            if (player != null)
            {
                idleAnchor = player.transform.position;
            }
        }

        private void TrackIdle()
        {
            Vector3 position = player.transform.position;
            if (respawning || (position - idleAnchor).sqrMagnitude > 0.04f || player.Input.Move.sqrMagnitude > 0.01f)
            {
                ResetIdle();
                return;
            }
            idleTime += Time.deltaTime;
            if (!idleSpoken && idleTime >= lines.idleSeconds)
            {
                idleSpoken = true;
                Say(AlterEgoEvent.Idle);
            }
        }

        /// <summary>The first worker, shield and clown in sight each get a line, once per level.</summary>
        private void WatchEnemies()
        {
            if (seenWorker && seenShield && seenClown)
            {
                return;
            }
            Camera view = player.Camera != null ? player.Camera.ViewCamera : null;
            if (view == null)
            {
                return;
            }
            if (Time.time >= nextEnemyRefreshTime)
            {
                nextEnemyRefreshTime = Time.time + EnemyRefreshInterval;
                enemies = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
            }

            Vector3 eye = view.transform.position;
            float range = lines.enemySeenDistance;
            foreach (var enemy in enemies)
            {
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }
                bool shield = enemy is ToiletLidShield;
                bool clown = enemy is ClownThrower;
                bool worker = enemy is AlarmClockWorker;
                if ((shield && seenShield) || (clown && seenClown) || (worker && seenWorker) || !(shield || clown || worker))
                {
                    continue;
                }
                Vector3 target = enemy.transform.position + Vector3.up;
                if ((target - eye).sqrMagnitude > range * range)
                {
                    continue;
                }
                Vector3 viewport = view.WorldToViewportPoint(target);
                if (viewport.z <= 0f || viewport.x < 0.05f || viewport.x > 0.95f || viewport.y < 0.05f || viewport.y > 0.95f)
                {
                    continue;
                }
                if (Physics.Linecast(eye, target, sightBlockers, QueryTriggerInteraction.Ignore))
                {
                    continue;
                }
                if (shield)
                {
                    seenShield = true;
                    Say(AlterEgoEvent.FirstShieldSeen);
                }
                else if (clown)
                {
                    seenClown = true;
                    Say(AlterEgoEvent.FirstClownSeen);
                }
                else
                {
                    seenWorker = true;
                    Say(AlterEgoEvent.FirstEnemySeen);
                }
                return;
            }
        }

        /// <summary>Walking into an arena and leaving it far behind with enemies still standing counts as skipping it.</summary>
        private void WatchArenas()
        {
            if (respawning || player.Health.IsDead)
            {
                return;
            }
            Vector3 position = player.transform.position;
            foreach (var arena in arenas)
            {
                if (arena == null || arena.IsCleared || arena.IsEmpty || skippedArenas.Contains(arena))
                {
                    continue;
                }
                float outside = arena.OutsideDistance(position);
                if (outside <= 0f)
                {
                    engagedArenas.Add(arena);
                }
                else if (engagedArenas.Contains(arena) && outside > arena.DisengageMargin + lines.arenaSkipDistance)
                {
                    engagedArenas.Remove(arena);
                    skippedArenas.Add(arena);
                    Say(AlterEgoEvent.ArenaSkipped);
                }
            }
        }
    }
}
