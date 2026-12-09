using UnityEngine;

namespace FeverDream.Enemies
{
    /// <summary>
    /// Hit and block flashes, a pulsing attack telegraph, a death shrink and the model's animations. Works per material
    /// slot, so models with several materials keep their own colours, and the tint is cleared when no effect is running.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyFeedback : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int AirborneId = Animator.StringToHash("Airborne");
        private static readonly int AttackId = Animator.StringToHash("Attack");
        private static readonly int AttackSpeedId = Animator.StringToHash("AttackSpeed");
        private static readonly int HitId = Animator.StringToHash("Hit");
        private static readonly int BlockId = Animator.StringToHash("Block");
        private static readonly int GuardBreakId = Animator.StringToHash("GuardBreak");
        private static readonly int DeathId = Animator.StringToHash("Death");
        private static readonly int LocomotionStateId = Animator.StringToHash("Locomotion");
        private static readonly int AttackStateId = Animator.StringToHash("Attack");
        private static readonly int HitStateId = Animator.StringToHash("Hit");
        private static readonly int BlockStateId = Animator.StringToHash("Block");

        [SerializeField] private Renderer[] renderers;
        [Tooltip("Shakes while the attack is telegraphed (the ringing alarm clock).")]
        [SerializeField] private Transform telegraphPart;

        [SerializeField] private Color hitColor = Color.white;
        [SerializeField] private Color blockColor = new Color(0.4f, 0.8f, 1f);
        [SerializeField] private Color telegraphColor = new Color(1f, 0.25f, 0.1f);
        [SerializeField, Min(0f)] private float flashDuration = 0.1f;
        [SerializeField, Min(0f)] private float telegraphShake = 0.04f;
        [SerializeField, Min(0.01f)] private float deathDuration = 0.45f;

        [Header("Animation")]
        [Tooltip("Optional. Plays the model's clips. Parameters its controller does not have are skipped.")]
        [SerializeField] private Animator animator;
        [Tooltip("Seconds into the attack clip where the blow lands. The clip is played faster or slower so that moment "
            + "meets the end of the wind-up, when the hit is dealt.")]
        [SerializeField, Min(0.05f)] private float attackStrikeTime = 0.5f;
        [Tooltip("How long the death clip plays before the body shrinks away.")]
        [SerializeField, Min(0f)] private float deathHold;
        [Tooltip("Share of the attack, hit or block clip after which it gives way to walking once the enemy moves again. "
            + "Keep it past the attack's blow.")]
        [SerializeField, Range(0f, 1f)] private float releaseAfter = 0.45f;
        [Tooltip("Ground speed (m/s) that counts as moving again.")]
        [SerializeField, Min(0f)] private float releaseSpeed = 0.6f;

        /// <summary>Base colour of every material slot, per renderer.</summary>
        private Color[][] baseColors;
        private MaterialPropertyBlock block;
        private MaterialPropertyBlock emptyBlock;
        private bool tinted;
        private Color flashColor;
        private float flashUntil;
        private bool telegraph;
        private bool dying;
        private float deathTime;
        private Vector3 baseScale;
        private Vector3 telegraphRestPosition;
        private Vector3 telegraphOffset;
        private Rigidbody body;
        private readonly System.Collections.Generic.HashSet<int> animatorParameters = new System.Collections.Generic.HashSet<int>();

        /// <summary>Seconds from <see cref="PlayDeath"/> until the body has shrunk away.</summary>
        public float DeathSeconds => deathHold + deathDuration;

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody>();
            if (animator != null)
            {
                foreach (AnimatorControllerParameter parameter in animator.parameters)
                {
                    animatorParameters.Add(parameter.nameHash);
                }
            }
            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>();
            }
            renderers = System.Array.FindAll(renderers, r => r != null);
            baseColors = new Color[renderers.Length][];
            for (int i = 0; i < renderers.Length; i++)
            {
                var materials = renderers[i].sharedMaterials;
                baseColors[i] = new Color[materials.Length];
                for (int slot = 0; slot < materials.Length; slot++)
                {
                    var material = materials[slot];
                    baseColors[i][slot] = material != null && material.HasProperty(BaseColorId) ? material.GetColor(BaseColorId) : Color.white;
                }
            }
            block = new MaterialPropertyBlock();
            emptyBlock = new MaterialPropertyBlock();
            baseScale = transform.localScale;
            if (telegraphPart != null)
            {
                telegraphRestPosition = telegraphPart.localPosition;
            }
        }

        public void PlayHit()
        {
            Flash(hitColor);
            Trigger(HitId);
        }

        public void PlayBlock()
        {
            Flash(blockColor);
            Trigger(BlockId);
        }

        public void PlayGuardBreak() => Trigger(GuardBreakId);

        public void SetTelegraph(bool active) => telegraph = active;

        /// <summary>Starts the attack clip so its blow lands when the wind-up of <paramref name="windupSeconds"/> ends.</summary>
        public void PlayAttack(float windupSeconds)
        {
            if (HasParameter(AttackSpeedId))
            {
                animator.SetFloat(AttackSpeedId, attackStrikeTime / Mathf.Max(0.05f, windupSeconds));
            }
            Trigger(AttackId);
        }

        public void SetAirborne(bool airborne)
        {
            if (HasParameter(AirborneId))
            {
                animator.SetBool(AirborneId, airborne);
            }
        }

        public void PlayDeath()
        {
            // Counts up from minus the hold: the shrink starts once the death clip has played for that long.
            // The killing blow can also have set Hit or GuardBreak this frame; left set, they would cut the death clip short.
            foreach (int id in new[] { AttackId, HitId, BlockId, GuardBreakId })
            {
                if (HasParameter(id))
                {
                    animator.ResetTrigger(id);
                }
            }
            Trigger(DeathId);
            dying = true;
            deathTime = -deathHold;
        }

        private void Flash(Color color)
        {
            flashColor = color;
            flashUntil = Time.time + flashDuration;
        }

        private bool HasParameter(int id) => animator != null && animatorParameters.Contains(id);

        /// <summary>
        /// The attack, hit and block clips run longer than the moves they show. Once the enemy walks again, the rest of
        /// the clip would slide across the floor, so it hands over to walking instead.
        /// </summary>
        private void ReleaseActionWhenMoving(float speed)
        {
            if (dying || speed < releaseSpeed || animator.IsInTransition(0))
            {
                return;
            }
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            bool action = state.shortNameHash == AttackStateId || state.shortNameHash == HitStateId || state.shortNameHash == BlockStateId;
            if (action && state.normalizedTime >= releaseAfter)
            {
                animator.CrossFadeInFixedTime(LocomotionStateId, 0.15f);
            }
        }

        private void Trigger(int id)
        {
            if (!dying && HasParameter(id))
            {
                animator.SetTrigger(id);
            }
        }

        private void Update()
        {
            // The telegraph shake was added on top of the animated pose last frame; take it off before the animator runs.
            if (telegraphPart != null && animator != null)
            {
                telegraphPart.localPosition -= telegraphOffset;
                telegraphOffset = Vector3.zero;
            }

            if (dying)
            {
                deathTime += Time.deltaTime;
                transform.localScale = baseScale * (1f - Mathf.Clamp01(deathTime / deathDuration));
            }

            if (HasParameter(SpeedId) && body != null)
            {
                Vector3 velocity = body.linearVelocity;
                float speed = new Vector2(velocity.x, velocity.z).magnitude;
                animator.SetFloat(SpeedId, speed, 0.1f, Time.deltaTime);
                ReleaseActionWhenMoving(speed);
            }

            bool flashing = Time.time < flashUntil;
            if (telegraph || flashing)
            {
                float pulse = telegraph ? 0.5f + 0.5f * Mathf.Sin(Time.time * 30f) : 0f;
                for (int i = 0; i < renderers.Length; i++)
                {
                    for (int slot = 0; slot < baseColors[i].Length; slot++)
                    {
                        Color color = flashing ? flashColor : Color.Lerp(baseColors[i][slot], telegraphColor, 0.4f + 0.6f * pulse);
                        block.SetColor(BaseColorId, color);
                        renderers[i].SetPropertyBlock(block, slot);
                    }
                }
                tinted = true;
            }
            else if (tinted)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    for (int slot = 0; slot < baseColors[i].Length; slot++)
                    {
                        renderers[i].SetPropertyBlock(emptyBlock, slot);
                    }
                }
                tinted = false;
            }

            // The shake is random per frame, not driven by time, so it must not move while the game is paused.
            if (telegraphPart != null && animator == null && (Time.deltaTime > 0f || !telegraph))
            {
                telegraphPart.localPosition = telegraphRestPosition + (telegraph ? Random.insideUnitSphere * telegraphShake : Vector3.zero);
            }
        }

        /// <summary>With an animator the part is a bone: the shake goes on top of its animated pose, after the animator wrote it.</summary>
        private void LateUpdate()
        {
            if (telegraphPart != null && animator != null && telegraph && Time.deltaTime > 0f)
            {
                telegraphOffset = Random.insideUnitSphere * telegraphShake;
                telegraphPart.localPosition += telegraphOffset;
            }
        }
    }
}
