using System;
using UnityEditor;
using UnityEngine;

namespace TheShade.EditorTools
{
    public sealed class AltarRuinsTexturePostprocessor : AssetPostprocessor
    {
        private static bool IsSelectedEnvironmentPath(string path)
        {
            string normalized = path.Replace('\\', '/').ToLowerInvariant();
            return normalized.Contains("altar ruins")
                || normalized.Contains("altar_ruins")
                || normalized.Contains("underhill labz")
                || normalized.Contains("underhilllabz");
        }

        private void OnPreprocessTexture()
        {
            if (!IsSelectedEnvironmentPath(assetPath))
                return;

            TextureImporter importer = assetImporter as TextureImporter;
            if (importer == null || importer.textureType == TextureImporterType.Sprite
                || importer.textureType == TextureImporterType.GUI)
                return;

            string fileName = System.IO.Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
            bool largeArchitecturalSurface =
                fileName.Contains("ground")
                || fileName.Contains("floor")
                || fileName.Contains("wall")
                || fileName.Contains("altar")
                || fileName.Contains("tile")
                || fileName.Contains("arch");

            bool isNormalMap = importer.textureType == TextureImporterType.NormalMap
                || fileName.Contains("normal")
                || fileName.Contains("_nrm");

            int maxSize = largeArchitecturalSurface ? 2048 : 1024;
            TextureImporterFormat astcFormat = largeArchitecturalSurface || isNormalMap
                ? TextureImporterFormat.ASTC_6x6
                : TextureImporterFormat.ASTC_8x8;

            importer.mipmapEnabled = true;
            importer.streamingMipmaps = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = largeArchitecturalSurface ? 8 : 4;
            importer.maxTextureSize = Mathf.Min(importer.maxTextureSize, maxSize);
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.compressionQuality = 82;

            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            android.name = "Android";
            android.overridden = true;
            android.maxTextureSize = Mathf.Min(android.maxTextureSize > 0 ? android.maxTextureSize : maxSize, maxSize);
            android.format = astcFormat;
            android.textureCompression = TextureImporterCompression.CompressedHQ;
            android.compressionQuality = 82;
            android.crunchedCompression = false;
            android.resizeAlgorithm = TextureResizeAlgorithm.Mitchell;
            importer.SetPlatformTextureSettings(android);
        }
    }
}
