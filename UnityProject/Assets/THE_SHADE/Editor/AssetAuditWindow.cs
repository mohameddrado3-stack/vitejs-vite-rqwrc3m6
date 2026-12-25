using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TheShade.EditorTools
{
    public sealed class AssetAuditWindow : EditorWindow
    {
        private Vector2 scrollPosition;
        private string lastReportPath = string.Empty;

        [MenuItem("THE SHADE/Quality/Asset Import Audit")]
        public static void Open()
        {
            GetWindow<AssetAuditWindow>("THE SHADE Asset Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("THE SHADE — Asset Quality Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Scans imported models, textures and audio for common mobile-production risks. It does not change assets.",
                MessageType.Info);

            if (GUILayout.Button("Run Audit and Save Report", GUILayout.Height(34f)))
                RunAudit();

            if (!string.IsNullOrEmpty(lastReportPath))
            {
                EditorGUILayout.Space(8f);
                EditorGUILayout.LabelField("Last report:", EditorStyles.boldLabel);
                EditorGUILayout.SelectableLabel(lastReportPath, EditorStyles.textField, GUILayout.Height(20f));

                if (GUILayout.Button("Reveal Report"))
                    EditorUtility.RevealInFinder(lastReportPath);
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            EditorGUILayout.LabelField("Audit checks", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("• Textures above 2048 px are reviewed for genuine screen-space need.");
            EditorGUILayout.LabelField("• Read/Write textures are flagged because they retain an additional CPU copy.");
            EditorGUILayout.LabelField("• Model scale, rig type and imported animation status are recorded.");
            EditorGUILayout.LabelField("• Audio load and compression settings are recorded.");
            EditorGUILayout.LabelField("• Individual source files above 5 MB are listed.");
            EditorGUILayout.EndScrollView();
        }

        private void RunAudit()
        {
            StringBuilder report = new StringBuilder(8192);
            string[] paths = AssetDatabase.GetAllAssetPaths();
            int assetCount = 0;
            int textureCount = 0;
            int modelCount = 0;
            int audioCount = 0;
            long totalSourceBytes = 0;
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;

            report.AppendLine("# THE SHADE — Asset Import Audit");
            report.AppendLine($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
            report.AppendLine($"Unity Editor: {Application.unityVersion}");
            report.AppendLine();

            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
                if (!path.StartsWith("Assets/", StringComparison.Ordinal))
                    continue;

                string absolutePath = Path.Combine(projectRoot, path);
                if (!File.Exists(absolutePath))
                    continue;

                FileInfo info = new FileInfo(absolutePath);
                totalSourceBytes += info.Length;
                assetCount++;

                if (info.Length >= 5L * 1024L * 1024L)
                    report.AppendLine($"LARGE FILE: {path} — {FormatBytes(info.Length)}");

                AssetImporter importer = AssetImporter.GetAtPath(path);

                TextureImporter texture = importer as TextureImporter;
                if (texture != null)
                {
                    textureCount++;
                    if (texture.maxTextureSize > 2048)
                        report.AppendLine($"REVIEW TEXTURE SIZE: {path} — max {texture.maxTextureSize}px");
                    if (texture.isReadable)
                        report.AppendLine($"REVIEW READ/WRITE: {path} — CPU copy remains enabled");

                    report.AppendLine(
                        $"TEXTURE: {path} | max={texture.maxTextureSize} | readable={texture.isReadable} | mipmaps={texture.mipmapEnabled} | compression={texture.textureCompression}");
                    continue;
                }

                ModelImporter model = importer as ModelImporter;
                if (model != null)
                {
                    modelCount++;
                    report.AppendLine(
                        $"MODEL: {path} | scale={model.globalScale} | rig={model.animationType} | animation={model.importAnimation} | meshCompression={model.meshCompression}");

                    if (model.animationType == ModelImporterAnimationType.None)
                        report.AppendLine($"REVIEW MODEL RIG: {path} — no imported rig type selected");
                    continue;
                }

                AudioImporter audio = importer as AudioImporter;
                if (audio != null)
                {
                    audioCount++;
                    AudioImporterSampleSettings settings = audio.defaultSampleSettings;
                    report.AppendLine(
                        $"AUDIO: {path} | load={settings.loadType} | compression={settings.compressionFormat} | quality={settings.quality:0.00} | mono={audio.forceToMono}");
                }
            }

            report.AppendLine();
            report.AppendLine("## Summary");
            report.AppendLine($"Assets scanned: {assetCount}");
            report.AppendLine($"Textures: {textureCount}");
            report.AppendLine($"Models: {modelCount}");
            report.AppendLine($"Audio files: {audioCount}");
            report.AppendLine($"Source file bytes under Assets/: {FormatBytes(totalSourceBytes)}");
            report.AppendLine();
            report.AppendLine("Source file size is not the APK size. Use the Unity Build Report and inspect the final ARM64 Release APK for packaged size.");

            string reportDirectory = Path.Combine(projectRoot, "ProductionReports");
            Directory.CreateDirectory(reportDirectory);

            lastReportPath = Path.Combine(
                reportDirectory,
                $"asset-audit-{DateTime.Now:yyyyMMdd-HHmmss}.md");

            File.WriteAllText(lastReportPath, report.ToString(), Encoding.UTF8);
            Debug.Log($"THE SHADE asset audit saved: {lastReportPath}");
            Repaint();
        }

        private static string FormatBytes(long bytes)
        {
            double mb = bytes / (1024d * 1024d);
            return mb >= 1d ? $"{mb:0.00} MB" : $"{bytes / 1024d:0.0} KB";
        }
    }
}
