using FeverDream.AlterEgo;
using UnityEditor;
using UnityEngine;

namespace FeverDream.EditorTools.Setup
{
    /// <summary>
    /// Writes <see cref="DefaultAlterEgoLines"/> into SO_AlterEgo_Pigeon, replacing whatever lines it has. Use it when the
    /// default lines were updated (for example from the D2 line list); edits made in the asset are lost.
    /// </summary>
    public static class AlterEgoLinesReset
    {
        public const string PigeonPath = "Assets/_Project/Data/AlterEgo/SO_AlterEgo_Pigeon.asset";

        [MenuItem("Fever Dream/Setup/Reset Alter Ego Lines", priority = 20)]
        private static void ResetFromMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Alter ego lines: leave Play mode first.");
                return;
            }
            if (!EditorUtility.DisplayDialog("Reset Alter Ego Lines",
                    "SO_AlterEgo_Pigeon will get the default lines. Lines edited in the asset are lost.", "Reset", "Cancel"))
            {
                return;
            }
            Apply();
        }

        /// <summary>Also the batchmode entry point (-executeMethod FeverDream.EditorTools.Setup.AlterEgoLinesReset.Apply).</summary>
        public static void Apply()
        {
            var lines = AssetDatabase.LoadAssetAtPath<AlterEgoLines>(PigeonPath);
            if (lines == null)
            {
                Debug.LogError($"Alter ego lines: {PigeonPath} not found. Run Fever Dream/Setup/Create Missing Data first.");
                return;
            }
            Undo.RecordObject(lines, "Reset Alter Ego Lines");
            DefaultAlterEgoLines.Fill(lines);
            EditorUtility.SetDirty(lines);
            AssetDatabase.SaveAssets();
            Debug.Log($"Alter ego lines: {PigeonPath} now has {lines.lineSets.Length} events.");
        }
    }
}
