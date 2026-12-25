using System;
using System.IO;
using UnityEngine;

namespace TheShade.Save
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int chapterIndex;
        public string lastCheckpointId = string.Empty;
        public float masterVolume = 1f;
        public int graphicsTier = 1;
        public bool subtitlesEnabled = true;
    }

    public static class SaveGameService
    {
        private const string SaveFileName = "the-shade-save.json";
        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static PlayerSaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                    return new PlayerSaveData();

                PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));
                return data ?? new PlayerSaveData();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save data could not be read: {exception.Message}");
                return new PlayerSaveData();
            }
        }

        public static bool Save(PlayerSaveData data)
        {
            if (data == null)
                return false;

            string temporaryPath = SavePath + ".tmp";
            try
            {
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));
                if (File.Exists(SavePath))
                    File.Delete(SavePath);
                File.Move(temporaryPath, SavePath);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Save data could not be written: {exception.Message}");
                return false;
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }
    }
}
