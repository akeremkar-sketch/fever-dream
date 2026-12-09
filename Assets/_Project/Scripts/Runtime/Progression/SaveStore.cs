using System;
using System.IO;
using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>
    /// Reads and writes <see cref="SaveData"/> as JSON in the player's persistent data folder. Writes go to a temporary
    /// file first, so a crash mid-write never leaves a broken save.
    /// </summary>
    public static class SaveStore
    {
        private const string FileName = "fever_dream_save.json";

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static SaveData Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                    if (data != null)
                    {
                        return data;
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"SaveStore: could not read {FilePath}, starting a new save. {exception.Message}");
            }
            KeepUnreadable();
            return new SaveData();
        }

        /// <summary>Moves a file that exists but did not load out of the way, so the next write cannot destroy it.</summary>
        private static void KeepUnreadable()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string kept = Path.Combine(Application.persistentDataPath,
                        $"fever_dream_save.unreadable.{DateTime.Now:yyyyMMdd_HHmmss}.json");
                    File.Move(FilePath, kept);
                    Debug.LogWarning($"SaveStore: the unreadable save was kept as {kept}.");
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"SaveStore: could not keep the unreadable save aside. {exception.Message}");
            }
        }

        public static void Write(SaveData data)
        {
            try
            {
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                if (File.Exists(FilePath))
                {
                    File.Replace(temp, FilePath, null);
                }
                else
                {
                    File.Move(temp, FilePath);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"SaveStore: could not write {FilePath}. {exception.Message}");
            }
        }
    }
}
