using System;
using System.IO;
using UnityEngine;

namespace TheShade.Save
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = 1;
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
        private static string TemporaryPath => SavePath + ".tmp";
        private static string BackupPath => SavePath + ".bak";

        public static PlayerSaveData Load()
        {
            PlayerSaveData data = TryRead(SavePath);
            if (data == null)
                data = TryRead(BackupPath);

            if (data == null)
                return new PlayerSaveData();

            data.schemaVersion = Mathf.Max(1, data.schemaVersion);
            data.chapterIndex = Mathf.Max(0, data.chapterIndex);
            data.masterVolume = Mathf.Clamp01(data.masterVolume);
            data.graphicsTier = Mathf.Clamp(data.graphicsTier, 0, 2);
            data.lastCheckpointId = data.lastCheckpointId ?? string.Empty;
            return data;
        }

        public static bool Save(PlayerSaveData data)
        {
            if (data == null)
                return false;

            data.schemaVersion = 1;
            data.chapterIndex = Mathf.Max(0, data.chapterIndex);
            data.masterVolume = Mathf.Clamp01(data.masterVolume);
            data.graphicsTier = Mathf.Clamp(data.graphicsTier, 0, 2);
            data.lastCheckpointId = data.lastCheckpointId ?? string.Empty;

            bool movedExistingSaveToBackup = false;

            try
            {
                string directory = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                using (FileStream stream = new FileStream(
                    TemporaryPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(JsonUtility.ToJson(data, true));
                    writer.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(BackupPath))
                    File.Delete(BackupPath);

                if (File.Exists(SavePath))
                {
                    File.Move(SavePath, BackupPath);
                    movedExistingSaveToBackup = true;
                }

                File.Move(TemporaryPath, SavePath);

                if (File.Exists(BackupPath))
                    File.Delete(BackupPath);

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Save data could not be committed: {exception.Message}");

                if (movedExistingSaveToBackup
                    && !File.Exists(SavePath)
                    && File.Exists(BackupPath))
                {
                    try
                    {
                        File.Move(BackupPath, SavePath);
                    }
                    catch (Exception restoreException)
                    {
                        Debug.LogError($"Previous save could not be restored: {restoreException.Message}");
                    }
                }

                return false;
            }
            finally
            {
                if (File.Exists(TemporaryPath))
                    File.Delete(TemporaryPath);
            }
        }

        private static PlayerSaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                return JsonUtility.FromJson<PlayerSaveData>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save data could not be read from {path}: {exception.Message}");
                return null;
            }
        }
    }
}
