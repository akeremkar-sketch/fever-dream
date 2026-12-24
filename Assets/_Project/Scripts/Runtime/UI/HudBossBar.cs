using FeverDream.Enemies;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>Boss name and health at the top of the HUD. Slides in when the fight starts and out when it ends.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HudBossBar : MonoBehaviour
    {
        [SerializeField] private Text nameText;
        [SerializeField] private UiSegmentedBar bar;
        [Tooltip("Pixels it travels while it fades in.")]
        [SerializeField, Min(0f)] private float slide = 40f;

        private CanvasGroup group;
        private RectTransform rect;
        private Vector2 rest;
        private AlterEgoBoss boss;
        private float hideDelay;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            rect = (RectTransform)transform;
            rest = rect.anchoredPosition;
            group.alpha = 0f;
        }

        private void OnEnable()
        {
            AlterEgoBoss.Engaged += Show;
            AlterEgoBoss.Disengaged += Hide;
        }

        private void OnDisable()
        {
            AlterEgoBoss.Engaged -= Show;
            AlterEgoBoss.Disengaged -= Hide;
        }

        private void Show(AlterEgoBoss target)
        {
            boss = target;
            nameText.text = target.BossName;
        }

        private void Hide(AlterEgoBoss target)
        {
            if (boss != target)
            {
                return;
            }
            // The last chip empties before the bar leaves.
            bar.SetValue(target.HealthNormalized);
            boss = null;
            hideDelay = 0.8f;
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (boss != null)
            {
                bar.SetValue(boss.HealthNormalized);
            }
            else
            {
                hideDelay -= dt;
            }
            group.alpha = Mathf.MoveTowards(group.alpha, boss != null || hideDelay > 0f ? 1f : 0f, dt * 4f);
            rect.anchoredPosition = rest + Vector2.up * (slide * (1f - group.alpha));
        }
    }
}
