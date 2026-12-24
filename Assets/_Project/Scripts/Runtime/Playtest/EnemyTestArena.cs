using System;
using System.Text;
using FeverDream.Core;
using FeverDream.Enemies;
using FeverDream.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FeverDream.Playtest
{
    /// <summary>
    /// Enemy test arena: number keys drop the chosen enemy into the <see cref="EnemyArena"/> in front of the player, 0
    /// removes them all and H heals the player. The panel lists the keys and how many of each enemy are standing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyTestArena : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public EnemyBase prefab;
            public string label;
        }

        [SerializeField] private EnemyArena arena;
        [Tooltip("Key 1 spawns the first entry, key 2 the second, up to 9.")]
        [SerializeField] private Entry[] enemies = new Entry[0];
        [SerializeField] private Text panelText;
        [SerializeField, Min(1)] private int maxAlive = 20;
        [SerializeField, Min(2f)] private float spawnDistance = 9f;
        [SerializeField] private LayerMask environmentMask = 1 << 8;

        private readonly StringBuilder text = new StringBuilder();
        private int[] standing;
        private float nextRefresh;

        private void Awake()
        {
            standing = new int[enemies.Length];
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                Refresh();
            }
            var keyboard = Keyboard.current;
            var player = PlayerContext.Current;
            if (keyboard == null || player == null || GamePause.IsPaused)
            {
                return;
            }
            for (int i = 0; i < enemies.Length && i < 9; i++)
            {
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                {
                    Spawn(i, player);
                }
            }
            if (keyboard.digit0Key.wasPressedThisFrame || keyboard.numpad0Key.wasPressedThisFrame)
            {
                Clear();
            }
            if (keyboard.hKey.wasPressedThisFrame && !player.Health.IsDead)
            {
                player.Health.Restore();
            }
        }

        private void Spawn(int index, PlayerContext player)
        {
            if (arena.GetComponentsInChildren<EnemyBase>().Length >= maxAlive)
            {
                GameMessages.Post("ARENA DOLU");
                return;
            }
            if (!TryFindSpot(player.transform, out Vector3 spot))
            {
                GameMessages.Post("BURADA YER YOK");
                return;
            }
            Vector3 toPlayer = player.transform.position - spot;
            toPlayer.y = 0f;
            Instantiate(enemies[index].prefab, spot, Quaternion.LookRotation(toPlayer), arena.transform);
            nextRefresh = 0f;
        }

        /// <summary>Straight ahead of the player first, then further and further to the sides.</summary>
        private bool TryFindSpot(Transform player, out Vector3 spot)
        {
            for (int step = 0; step < 24; step++)
            {
                float angle = (step + 1) / 2 * 15f * (step % 2 == 0 ? 1f : -1f);
                Vector3 direction = Quaternion.Euler(0f, player.eulerAngles.y + angle, 0f) * Vector3.forward;
                Vector3 origin = player.position + direction * spawnDistance + Vector3.up * 3f;
                if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 12f, environmentMask, QueryTriggerInteraction.Ignore)
                    || !arena.Contains(hit.point + Vector3.up)
                    || Physics.CheckCapsule(hit.point + Vector3.up * 0.9f, hit.point + Vector3.up * 1.8f, 0.7f, ~(1 << 2), QueryTriggerInteraction.Ignore))
                {
                    continue;
                }
                spot = hit.point;
                return true;
            }
            spot = default;
            return false;
        }

        private void Clear()
        {
            foreach (var enemy in arena.GetComponentsInChildren<EnemyBase>())
            {
                Destroy(enemy.gameObject);
            }
            nextRefresh = 0f;
        }

        private void Refresh()
        {
            nextRefresh = Time.unscaledTime + 0.25f;
            Array.Clear(standing, 0, standing.Length);
            foreach (var enemy in arena.GetComponentsInChildren<EnemyBase>())
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    if (!enemy.IsDead && enemy.Settings == enemies[i].prefab.Settings)
                    {
                        standing[i]++;
                    }
                }
            }
            text.Clear();
            for (int i = 0; i < enemies.Length; i++)
            {
                text.Append(i + 1).Append("  ").Append(enemies[i].label);
                if (standing[i] > 0)
                {
                    text.Append("  x").Append(standing[i]);
                }
                text.Append('\n');
            }
            text.Append("\n0  HEPSİNİ SİL\nH  CANI DOLDUR");
            panelText.text = text.ToString();
        }
    }
}
