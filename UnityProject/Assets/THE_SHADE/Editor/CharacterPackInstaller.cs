using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TheShade.EditorTools
{
    public sealed class CharacterPackInstaller : EditorWindow
    {
        private const long MaximumVrmBytes = 128L * 1024L * 1024L;
        private const string RelativeDirectory = "Assets/StreamingAssets/Characters";
        private static readonly string[] CharacterIds = { "alloy", "digital", "altered", "xzander" };
        private static readonly string[] CharacterNames = { "Alloy — Warden", "Digital — Archivist", "Altered — Cartographer", "Xzander — Sentinel" };
        private static readonly string[] CharacterFiles = { "Alloy.vrm", "Digital.vrm", "Altered.vrm", "Xzander.vrm" };

        private enum CharacterSlot
        {
            AutoDetect = -1,
            Alloy = 0,
            Digital = 1,
            Altered = 2,
            Xzander = 3
        }

        [Serializable]
        private sealed class CatalogDocument
        {
            public int schemaVersion = 1;
            public string game = "THE SHADE — The Silent Eclipse";
            public CharacterCatalogEntry[] characters;
        }

        [Serializable]
        private sealed class CharacterCatalogEntry
        {
            public string id;
            public string displayName;
            public string fileName;
            public long byteLength;
            public string sha256;
            public bool installed;
        }

        private sealed class PendingCharacter
        {
            public int slot;
            public string sourceEntry;
            public byte[] bytes;
        }

        [SerializeField] private CharacterSlot targetSlot = CharacterSlot.AutoDetect;
        [SerializeField] private string lastArchivePath = string.Empty;

        [MenuItem("THE SHADE/Character/Install VRM Character ZIP")]
        public static void OpenInstaller()
        {
            GetWindow<CharacterPackInstaller>("Install Characters");
        }

        [MenuItem("THE SHADE/Character/Validate Installed VRM Pack")]
        public static void ValidateFromMenu()
        {
            List<string> issues = ValidateInstalledFiles();
            if (issues.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "THE SHADE — Character Pack",
                    "All four required VRM files are present and pass the GLB/VRM header checks. Hashes are recorded in CharacterCatalog.json.",
                    "OK");
                return;
            }

            EditorUtility.DisplayDialog(
                "THE SHADE — Character Pack Issues",
                issues.Count + " issue(s) found:" + Environment.NewLine + Environment.NewLine
                + "• " + string.Join(Environment.NewLine + "• ", issues),
                "OK");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("THE SHADE — VRM Character Installer", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Import the original character ZIP archives. The installer reads only .vrm entries; it does not extract arbitrary ZIP paths. A ZIP containing one unlabelled VRM can be assigned to the selected slot. A combined ZIP should use the canonical filenames or include each character name/ID in its entry path.",
                MessageType.Info);

            targetSlot = (CharacterSlot)EditorGUILayout.EnumPopup("Target for a single VRM", targetSlot);
            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Destination", RelativeDirectory, EditorStyles.wordWrappedLabel);
            }

            EditorGUILayout.Space(8f);
            if (GUILayout.Button("Select ZIP and Install", GUILayout.Height(34f)))
                InstallArchive();

            EditorGUILayout.Space(6f);
            if (GUILayout.Button("Validate all four characters"))
                ValidateFromMenu();

            EditorGUILayout.HelpBox(
                "Expected characters: Alloy (playable Warden), Digital (Archivist), Altered (Cartographer), Xzander (Sentinel). The game keeps its visible fallback hero if Alloy is missing; optional NPCs stay non-interactive until their models load.",
                MessageType.None);
        }

        private void InstallArchive()
        {
            string archivePath = EditorUtility.OpenFilePanel(
                "Choose a character ZIP archive",
                string.IsNullOrEmpty(lastArchivePath) ? string.Empty : Path.GetDirectoryName(lastArchivePath),
                "zip");
            if (string.IsNullOrEmpty(archivePath))
                return;

            lastArchivePath = archivePath;
            List<PendingCharacter> pending = new List<PendingCharacter>();
            HashSet<int> usedSlots = new HashSet<int>();

            try
            {
                using (FileStream file = File.OpenRead(archivePath))
                using (ZipArchive archive = new ZipArchive(file, ZipArchiveMode.Read, false))
                {
                    List<ZipArchiveEntry> entries = archive.Entries
                        .Where(entry => !string.IsNullOrEmpty(entry.Name)
                            && entry.FullName.EndsWith(".vrm", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (entries.Count == 0)
                        throw new InvalidDataException("The selected ZIP does not contain a .vrm file.");

                    if (entries.Count > 4)
                        throw new InvalidDataException("The ZIP contains more than four VRM files. Split it into smaller character archives.");

                    foreach (ZipArchiveEntry entry in entries)
                    {
                        int detectedSlot = DetectSlot(entry.FullName);
                        int slot = detectedSlot;

                        if (entries.Count == 1 && targetSlot != CharacterSlot.AutoDetect)
                        {
                            slot = (int)targetSlot;
                            if (detectedSlot >= 0 && detectedSlot != slot)
                                throw new InvalidDataException(
                                    "The selected archive name identifies " + CharacterFiles[detectedSlot]
                                    + " but the chosen target is " + CharacterFiles[slot] + ".");
                        }

                        if (slot < 0)
                            throw new InvalidDataException(
                                "Could not identify the character from ZIP entry '" + entry.FullName
                                + "'. Select the correct target slot and retry.");

                        if (!usedSlots.Add(slot))
                            throw new InvalidDataException("The ZIP contains more than one file for " + CharacterFiles[slot] + ".");

                        if (entry.Length < 20 || entry.Length > MaximumVrmBytes)
                            throw new InvalidDataException(
                                "The VRM entry has an unsupported size: " + entry.Length + " bytes.");

                        byte[] bytes = ReadEntry(entry);
                        string validationError;
                        if (!IsValidVrm(bytes, out validationError))
                            throw new InvalidDataException(entry.FullName + ": " + validationError);

                        pending.Add(new PendingCharacter
                        {
                            slot = slot,
                            sourceEntry = entry.FullName,
                            bytes = bytes
                        });
                    }
                }

                string[] replacements = pending
                    .Where(item => File.Exists(GetCharacterPath(item.slot)))
                    .Select(item => CharacterFiles[item.slot])
                    .ToArray();

                if (replacements.Length > 0 && !EditorUtility.DisplayDialog(
                    "Replace existing characters?",
                    "The following installed model(s) will be replaced:" + Environment.NewLine
                    + string.Join(Environment.NewLine, replacements)
                    + Environment.NewLine + Environment.NewLine
                    + "A backup will be kept under Library/THE_SHADE/CharacterBackups.",
                    "Replace", "Cancel"))
                    return;

                string destinationDirectory = GetCharacterDirectory();
                Directory.CreateDirectory(destinationDirectory);
                BackupExistingFiles(pending);

                foreach (PendingCharacter item in pending)
                    File.WriteAllBytes(GetCharacterPath(item.slot), item.bytes);

                WriteCatalog();
                AssetDatabase.Refresh();

                List<string> remaining = ValidateInstalledFiles();
                string message = "Installed " + pending.Count + " character file(s):" + Environment.NewLine
                    + string.Join(Environment.NewLine, pending.Select(item =>
                        "• " + CharacterNames[item.slot] + " (" + item.bytes.Length.ToString("N0") + " bytes)"));

                if (remaining.Count == 0)
                    message += Environment.NewLine + Environment.NewLine + "All four required characters are now valid.";
                else
                    message += Environment.NewLine + Environment.NewLine
                        + "Still missing/invalid:" + Environment.NewLine
                        + "• " + string.Join(Environment.NewLine + "• ", remaining);

                EditorUtility.DisplayDialog("THE SHADE — Character Import", message, "OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("THE SHADE character ZIP import failed: " + exception);
                EditorUtility.DisplayDialog(
                    "THE SHADE — Import Failed",
                    exception.Message + Environment.NewLine + Environment.NewLine
                    + "No files are written until every VRM entry in the selected archive has passed validation.",
                    "OK");
            }
        }

        public static List<string> ValidateInstalledFiles()
        {
            List<string> issues = new List<string>();

            for (int slot = 0; slot < CharacterFiles.Length; slot++)
            {
                string path = GetCharacterPath(slot);
                if (!File.Exists(path))
                {
                    issues.Add("Missing " + RelativeDirectory + "/" + CharacterFiles[slot] + ".");
                    continue;
                }

                FileInfo info = new FileInfo(path);
                if (info.Length < 20 || info.Length > MaximumVrmBytes)
                {
                    issues.Add(CharacterFiles[slot] + " has an unsupported file size (" + info.Length + " bytes).");
                    continue;
                }

                byte[] bytes = File.ReadAllBytes(path);
                string validationError;
                if (!IsValidVrm(bytes, out validationError))
                    issues.Add(CharacterFiles[slot] + " is not a valid GLB-based VRM: " + validationError);
            }

            return issues;
        }

        private static byte[] ReadEntry(ZipArchiveEntry entry)
        {
            using (Stream input = entry.Open())
            using (MemoryStream output = new MemoryStream((int)entry.Length))
            {
                input.CopyTo(output);
                if (output.Length != entry.Length)
                    throw new InvalidDataException("The extracted byte count does not match the ZIP entry length.");
                return output.ToArray();
            }
        }

        private static bool IsValidVrm(byte[] bytes, out string error)
        {
            error = null;
            if (bytes == null || bytes.Length < 20)
            {
                error = "File is too short to be a GLB container.";
                return false;
            }

            if (bytes[0] != (byte)'g' || bytes[1] != (byte)'l'
                || bytes[2] != (byte)'T' || bytes[3] != (byte)'F')
            {
                error = "GLB magic header 'glTF' is missing.";
                return false;
            }

            uint version = ReadUInt32(bytes, 4);
            uint declaredLength = ReadUInt32(bytes, 8);
            uint jsonLength = ReadUInt32(bytes, 12);
            uint jsonChunkType = ReadUInt32(bytes, 16);

            if (version != 2)
            {
                error = "Only GLB 2.0 VRM files are supported by this installer.";
                return false;
            }

            if (declaredLength != bytes.Length)
            {
                error = "GLB declared length does not match the actual file size.";
                return false;
            }

            if (jsonChunkType != 0x4E4F534A || jsonLength > bytes.Length - 20)
            {
                error = "The first GLB chunk is not a valid JSON chunk.";
                return false;
            }

            string json;
            try
            {
                json = new UTF8Encoding(false, true).GetString(bytes, 20, (int)jsonLength);
            }
            catch (DecoderFallbackException)
            {
                error = "The GLB JSON chunk is not valid UTF-8.";
                return false;
            }

            if (json.IndexOf("\"VRM\"", StringComparison.Ordinal) < 0
                && json.IndexOf("\"VRMC_vrm\"", StringComparison.Ordinal) < 0)
            {
                error = "The GLB JSON chunk does not declare a VRM extension.";
                return false;
            }

            return true;
        }

        private static uint ReadUInt32(byte[] bytes, int offset)
        {
            return (uint)bytes[offset]
                | ((uint)bytes[offset + 1] << 8)
                | ((uint)bytes[offset + 2] << 16)
                | ((uint)bytes[offset + 3] << 24);
        }

        private static int DetectSlot(string archiveEntryName)
        {
            string normalized = (archiveEntryName ?? string.Empty).ToLowerInvariant();

            if (normalized.Contains("alloy") || normalized.Contains("5450")) return 0;
            if (normalized.Contains("digital") || normalized.Contains("3561")) return 1;
            if (normalized.Contains("altered") || normalized.Contains("3170")) return 2;
            if (normalized.Contains("xzander") || normalized.Contains("6973")) return 3;

            string fileName = Path.GetFileNameWithoutExtension(normalized);
            if (string.Equals(fileName, "alloy", StringComparison.Ordinal)) return 0;
            if (string.Equals(fileName, "digital", StringComparison.Ordinal)) return 1;
            if (string.Equals(fileName, "altered", StringComparison.Ordinal)) return 2;
            if (string.Equals(fileName, "xzander", StringComparison.Ordinal)) return 3;

            return -1;
        }

        private static string GetCharacterDirectory()
        {
            return Path.Combine(Application.dataPath, "StreamingAssets", "Characters");
        }

        private static string GetCharacterPath(int slot)
        {
            return Path.Combine(GetCharacterDirectory(), CharacterFiles[slot]);
        }

        private static void BackupExistingFiles(List<PendingCharacter> pending)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string backupDirectory = Path.Combine(projectRoot, "Library", "THE_SHADE", "CharacterBackups");
            string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            bool hasExisting = pending.Any(item => File.Exists(GetCharacterPath(item.slot)));
            if (!hasExisting)
                return;

            Directory.CreateDirectory(backupDirectory);
            foreach (PendingCharacter item in pending)
            {
                string source = GetCharacterPath(item.slot);
                if (!File.Exists(source))
                    continue;

                string backup = Path.Combine(backupDirectory, CharacterIds[item.slot] + "-" + stamp + ".vrm");
                File.Copy(source, backup, false);
            }
        }

        private static void WriteCatalog()
        {
            CatalogDocument catalog = new CatalogDocument
            {
                characters = new CharacterCatalogEntry[CharacterFiles.Length]
            };

            for (int slot = 0; slot < CharacterFiles.Length; slot++)
            {
                string path = GetCharacterPath(slot);
                bool installed = File.Exists(path);
                byte[] bytes = installed ? File.ReadAllBytes(path) : null;
                string validationError;
                installed = installed && IsValidVrm(bytes, out validationError);

                catalog.characters[slot] = new CharacterCatalogEntry
                {
                    id = CharacterIds[slot],
                    displayName = CharacterNames[slot],
                    fileName = CharacterFiles[slot],
                    byteLength = installed ? bytes.LongLength : 0,
                    sha256 = installed ? ComputeSha256(bytes) : string.Empty,
                    installed = installed
                };
            }

            string catalogPath = Path.Combine(GetCharacterDirectory(), "CharacterCatalog.json");
            File.WriteAllText(catalogPath, JsonUtility.ToJson(catalog, true), new UTF8Encoding(false));
        }

        private static string ComputeSha256(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}