using FeverDream.Aura;
using FeverDream.Core;
using FeverDream.Enemies;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.AlterEgo
{
    /// <summary>
    /// Shows the fight on the boss's face: it glares at the player, goes dizzy while its engines are stalled, flinches when
    /// hit and moves its beak with its lines.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AlterEgoBoss), typeof(Health))]
    public sealed class AlterEgoBossFace : MonoBehaviour
    {
        [SerializeField] private PigeonHeadAnimator face;

        private AlterEgoBoss boss;
        private Health health;
        private AlterEgoCommentator commentator;
        private float lastHealth;

        private void Awake()
        {
            boss = GetComponent<AlterEgoBoss>();
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            lastHealth = health.Current;
            health.Changed += HandleHealthChanged;
            AlterEgoCommentator.Registered += Bind;
            Bind(AlterEgoCommentator.Current);
        }

        private void OnDisable()
        {
            health.Changed -= HandleHealthChanged;
            AlterEgoCommentator.Registered -= Bind;
            Bind(null);
        }

        private void Bind(AlterEgoCommentator next)
        {
            if (commentator != null)
            {
                commentator.LineSpoken -= HandleLine;
            }
            commentator = next;
            if (commentator != null)
            {
                commentator.LineSpoken += HandleLine;
            }
        }

        private void HandleLine(string line, AuraTier tier) => face.Speak(commentator.CurrentLineDuration * 0.8f);

        private void HandleHealthChanged(float current)
        {
            if (current < lastHealth)
            {
                face.Flinch();
            }
            lastHealth = current;
        }

        private void Update()
        {
            face.Mood = health.IsDead || boss.IsStalled ? PigeonMood.Dizzy : boss.IsFighting ? PigeonMood.Angry : PigeonMood.Smug;
            var player = PlayerContext.Current;
            face.LookAt(player != null ? player.Camera.ViewCamera.transform.position : (Vector3?)null);
        }
    }
}
